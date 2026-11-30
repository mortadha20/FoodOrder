using FoodOrder.Api.Data;
using FoodOrder.Api.Data.Entities;
using FoodOrder.Shared;
using Microsoft.EntityFrameworkCore;

namespace FoodOrder.Api.Services;

public sealed class CommandeService(FoodOrderDbContext db, ICurrentUser currentUser) : ICommandeService
{
    public async Task<CommandeDto> CreateAsync(CommandeCreateDto dto, CancellationToken ct = default)
    {
        var utilisateurId = currentUser.UserId ?? throw new ForbiddenException();

        var restaurant = await db.Restaurants
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == dto.RestaurantId, ct)
            ?? throw new NotFoundException("Restaurant introuvable.");
        if (!restaurant.IsActive)
            throw new ConflictException("Ce restaurant est actuellement fermé.");

        var lignesGroupees = dto.Lignes
            .GroupBy(l => l.ProduitId)
            .Select(g => new { ProduitId = g.Key, Quantite = g.Sum(l => l.Quantite) })
            .ToList();

        if (lignesGroupees.Count == 0 || lignesGroupees.Any(l => l.Quantite <= 0))
            throw new ConflictException("La commande doit contenir au moins un produit avec une quantité positive.");

        var ids = lignesGroupees.Select(l => l.ProduitId).ToList();
        var produits = await db.Produits
            .AsNoTracking()
            .Where(p => ids.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, ct);

        var lignes = new List<LigneCommande>();
        foreach (var ligne in lignesGroupees)
        {
            if (!produits.TryGetValue(ligne.ProduitId, out var produit))
                throw new NotFoundException($"Produit {ligne.ProduitId} introuvable.");
            if (produit.RestaurantId != restaurant.Id)
                throw new ConflictException("Une commande ne peut contenir que des produits d'un seul restaurant.");
            if (!produit.IsAvailable)
                throw new ConflictException($"Le produit « {produit.Nom} » n'est pas disponible.");
            if (ligne.Quantite > 20)
                throw new ConflictException("La quantité maximale par produit est 20.");

            lignes.Add(new LigneCommande
            {
                ProduitId = produit.Id,
                Quantite = ligne.Quantite,
                PrixUnitaire = produit.Prix
            });
        }

        var maintenant = DateTime.UtcNow;
        var tempsMax = lignes.Select(l => produits[l.ProduitId].TempsPreparation).Max();

        var commande = new Commande
        {
            UtilisateurId = utilisateurId,
            RestaurantId = restaurant.Id,
            DateCommande = maintenant,
            AdresseLivraison = dto.AdresseLivraison.Trim(),
            TelephoneLivraison = dto.TelephoneLivraison.Trim(),
            Notes = dto.Notes?.Trim(),
            Statut = StatutCommande.EnAttente,
            MontantTotal = lignes.Sum(l => l.SousTotal),
            DateLivraisonEstimee = maintenant.Add(tempsMax).AddMinutes(30),
            Lignes = lignes
        };

        db.Commandes.Add(commande);
        await db.SaveChangesAsync(ct);
        return Mapping.ToDto(await ChargerAsync(commande.Id, ct));
    }

    public async Task<IReadOnlyList<CommandeDto>> GetMineAsync(CancellationToken ct = default)
    {
        var utilisateurId = currentUser.UserId ?? throw new ForbiddenException();
        return await CommandesQuery()
            .Where(c => c.UtilisateurId == utilisateurId)
            .OrderByDescending(c => c.DateCommande)
            .Select(c => Mapping.ToDto(c))
            .ToListAsync(ct);
    }

    public async Task<CommandeDto> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var commande = await CommandesQuery().FirstOrDefaultAsync(c => c.Id == id, ct)
            ?? throw new NotFoundException("Commande introuvable.");
        VerifierLecture(commande);
        return Mapping.ToDto(commande);
    }

    public async Task<PagedResult<CommandeDto>> GetAllAsync(CommandeQueryDto query, CancellationToken ct = default)
    {
        if (!currentUser.IsInRole("Admin"))
            throw new ForbiddenException("Cette liste est réservée aux administrateurs.");

        var commandes = CommandesQuery();
        if (query.Statut is { } statut)
            commandes = commandes.Where(c => c.Statut == statut);
        if (query.RestaurantId is { } restaurantId)
            commandes = commandes.Where(c => c.RestaurantId == restaurantId);
        if (query.DateFrom is { } from)
            commandes = commandes.Where(c => c.DateCommande >= from);
        if (query.DateTo is { } to)
            commandes = commandes.Where(c => c.DateCommande <= to);

        commandes = commandes.OrderByDescending(c => c.DateCommande);
        var total = await commandes.CountAsync(ct);
        var items = await commandes
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(ct);

        return new PagedResult<CommandeDto>(items.Select(Mapping.ToDto).ToArray(), query.Page, query.PageSize, total);
    }

    public async Task<IReadOnlyList<CommandeDto>> GetForRestaurantAsync(CancellationToken ct = default)
    {
        var commandes = CommandesQuery();
        if (!currentUser.IsInRole("Admin"))
        {
            var utilisateurId = currentUser.UserId ?? throw new ForbiddenException();
            commandes = commandes.Where(c => c.Restaurant.ManagerId == utilisateurId);
        }
        return await commandes.OrderByDescending(c => c.DateCommande)
            .Select(c => Mapping.ToDto(c)).ToListAsync(ct);
    }

    public async Task<CommandeDto> UpdateStatutAsync(int id, CommandeStatutUpdateDto dto, CancellationToken ct = default)
    {
        var commande = await ChargerAsync(id, ct, noTracking: false);
        VerifierGestion(commande);

        if (commande.Statut.EstFinal())
            throw new ConflictException("Une commande livrée, refusée ou annulée ne peut plus être modifiée.");
        if (!commande.Statut.PeutPasserA(dto.Statut))
            throw new ConflictException(
                $"Transition interdite : {commande.Statut} → {dto.Statut}. " +
                $"Transitions autorisées : {string.Join(", ", commande.Statut.Suivants())}.");

        commande.Statut = dto.Statut;
        if (dto.Statut is StatutCommande.Refusee or StatutCommande.Annulee && commande.Paiement is { StatutPaiement: StatutPaiement.Reussi })
            commande.Paiement.StatutPaiement = StatutPaiement.Rembourse;

        await db.SaveChangesAsync(ct);
        return Mapping.ToDto(await ChargerAsync(id, ct));
    }

    public async Task<CommandeDto> CancelAsync(int id, CancellationToken ct = default)
    {
        var commande = await ChargerAsync(id, ct, noTracking: false);
        var utilisateurId = currentUser.UserId ?? throw new ForbiddenException();
        var estClientProprietaire = commande.UtilisateurId == utilisateurId;

        if (!estClientProprietaire && !currentUser.IsInRole("Admin"))
        {
            if (!currentUser.IsInRole("RestaurantManager") || commande.Restaurant.ManagerId != utilisateurId)
                throw new ForbiddenException("Vous ne pouvez pas annuler cette commande.");
        }

        if (estClientProprietaire && !commande.Statut.PeutEtreAnnuleeParClient())
            throw new ConflictException("Une commande ne peut être annulée par le client que lorsqu'elle est en attente.");
        if (!commande.Statut.PeutPasserA(StatutCommande.Annulee))
            throw new ConflictException("Cette commande ne peut plus être annulée.");

        commande.Statut = StatutCommande.Annulee;
        if (commande.Paiement is { StatutPaiement: StatutPaiement.Reussi })
            commande.Paiement.StatutPaiement = StatutPaiement.Rembourse;

        await db.SaveChangesAsync(ct);
        return Mapping.ToDto(await ChargerAsync(id, ct));
    }

    public async Task<RestaurantStatsDto> GetRestaurantStatsAsync(CancellationToken ct = default)
    {
        var utilisateurId = currentUser.UserId ?? throw new ForbiddenException();
        var estAdmin = currentUser.IsInRole("Admin");
        var query = db.Commandes.AsNoTracking()
            .Include(c => c.Restaurant)
            .AsQueryable();

        if (!estAdmin)
            query = query.Where(c => c.Restaurant.ManagerId == utilisateurId);

        var commandes = await query.ToListAsync(ct);
        var restaurantNom = commandes.FirstOrDefault()?.Restaurant.Nom ?? "Mes restaurants";

        return new RestaurantStatsDto(
            0,
            restaurantNom,
            await db.Produits.CountAsync(p => estAdmin || p.Restaurant.ManagerId == utilisateurId, ct),
            commandes.Count,
            commandes.Where(c => c.Statut is not (StatutCommande.Annulee or StatutCommande.Refusee)).Sum(c => c.MontantTotal),
            commandes.Count(c => c.Statut == StatutCommande.EnAttente));
    }

    private IQueryable<Commande> CommandesQuery() => db.Commandes
        .AsNoTracking()
        .Include(c => c.Utilisateur)
        .Include(c => c.Restaurant)
        .Include(c => c.Lignes).ThenInclude(l => l.Produit)
        .Include(c => c.Paiement);

    private async Task<Commande> ChargerAsync(int id, CancellationToken ct, bool noTracking = true)
    {
        var query = noTracking ? CommandesQuery() : db.Commandes
            .Include(c => c.Utilisateur)
            .Include(c => c.Restaurant)
            .Include(c => c.Lignes).ThenInclude(l => l.Produit)
            .Include(c => c.Paiement);

        return await query.FirstOrDefaultAsync(c => c.Id == id, ct)
            ?? throw new NotFoundException("Commande introuvable.");
    }

    private void VerifierLecture(Commande commande)
    {
        if (currentUser.IsInRole("Admin"))
            return;
        var utilisateurId = currentUser.UserId;
        if (commande.UtilisateurId == utilisateurId)
            return;
        if (currentUser.IsInRole("RestaurantManager") && commande.Restaurant.ManagerId == utilisateurId)
            return;
        throw new ForbiddenException("Vous ne pouvez pas consulter cette commande.");
    }

    private void VerifierGestion(Commande commande)
    {
        if (currentUser.IsInRole("Admin"))
            return;
        var utilisateurId = currentUser.UserId;
        if (!currentUser.IsInRole("RestaurantManager") || commande.Restaurant.ManagerId != utilisateurId)
            throw new ForbiddenException("Vous ne pouvez gérer que les commandes de vos restaurants.");
    }
}
