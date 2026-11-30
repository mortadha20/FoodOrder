using FoodOrder.Api.Data.Entities;
using FoodOrder.Api.Mapping;
using FoodOrder.Api.Repositories;
using FoodOrder.Shared;

namespace FoodOrder.Api.Services;

public sealed class CommandeService(ICommandeRepository repository, ICurrentUser currentUser) : ICommandeService
{
    public async Task<CommandeDto> CreateAsync(CommandeCreateDto dto, CancellationToken ct = default)
    {
        var utilisateurId = currentUser.UserId ?? throw new ForbiddenException();

        var restaurant = await repository.GetRestaurantAsync(dto.RestaurantId, ct)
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
        var produits = await repository.GetProduitsByIdsAsync(ids, ct);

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

        await repository.AddAsync(commande, ct);
        var created = await repository.GetByIdAsync(commande.Id, ct)
            ?? throw new NotFoundException("Commande introuvable après création.");
        return EntityMapping.ToDto(created);
    }

    public async Task<IReadOnlyList<CommandeDto>> GetMineAsync(CancellationToken ct = default)
    {
        var utilisateurId = currentUser.UserId ?? throw new ForbiddenException();
        var commandes = await repository.GetByUtilisateurAsync(utilisateurId, ct);
        return commandes.Select(EntityMapping.ToDto).ToList();
    }

    public async Task<CommandeDto> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var commande = await repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Commande introuvable.");
        VerifierLecture(commande);
        return EntityMapping.ToDto(commande);
    }

    public async Task<PagedResult<CommandeDto>> GetAllAsync(CommandeQueryDto query, CancellationToken ct = default)
    {
        if (!currentUser.IsInRole("Admin"))
            throw new ForbiddenException("Cette liste est réservée aux administrateurs.");

        var (items, total) = await repository.GetPagedAsync(query, ct);
        return new PagedResult<CommandeDto>(items.Select(EntityMapping.ToDto).ToArray(), query.Page, query.PageSize, total);
    }

    public async Task<IReadOnlyList<CommandeDto>> GetForRestaurantAsync(CancellationToken ct = default)
    {
        var isAdmin = currentUser.IsInRole("Admin");
        var utilisateurId = isAdmin ? null : currentUser.UserId ?? throw new ForbiddenException();
        var commandes = await repository.GetForRestaurantAsync(utilisateurId, isAdmin, ct);
        return commandes.Select(EntityMapping.ToDto).ToList();
    }

    public async Task<CommandeDto> UpdateStatutAsync(int id, CommandeStatutUpdateDto dto, CancellationToken ct = default)
    {
        var commande = await repository.GetByIdAsync(id, ct, noTracking: false)
            ?? throw new NotFoundException("Commande introuvable.");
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

        await repository.SaveChangesAsync(ct);
        var updated = await repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Commande introuvable après mise à jour.");
        return EntityMapping.ToDto(updated);
    }

    public async Task<CommandeDto> CancelAsync(int id, CancellationToken ct = default)
    {
        var commande = await repository.GetByIdAsync(id, ct, noTracking: false)
            ?? throw new NotFoundException("Commande introuvable.");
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

        await repository.SaveChangesAsync(ct);
        var updated = await repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Commande introuvable après annulation.");
        return EntityMapping.ToDto(updated);
    }

    public async Task<RestaurantStatsDto> GetRestaurantStatsAsync(CancellationToken ct = default)
    {
        var utilisateurId = currentUser.UserId ?? throw new ForbiddenException();
        var isAdmin = currentUser.IsInRole("Admin");
        return await repository.GetRestaurantStatsAsync(utilisateurId, isAdmin, ct);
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
