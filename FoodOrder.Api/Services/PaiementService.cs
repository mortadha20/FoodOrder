using FoodOrder.Api.Data;
using FoodOrder.Api.Data.Entities;
using FoodOrder.Shared;
using Microsoft.EntityFrameworkCore;

namespace FoodOrder.Api.Services;

public sealed class PaiementService(FoodOrderDbContext db, ICurrentUser currentUser) : IPaiementService
{
    public async Task<PaiementDto> CreateAsync(PaiementCreateDto dto, CancellationToken ct = default)
    {
        var commande = await db.Commandes
            .Include(c => c.Restaurant)
            .Include(c => c.Paiement)
            .FirstOrDefaultAsync(c => c.Id == dto.CommandeId, ct)
            ?? throw new NotFoundException("Commande introuvable.");

        var utilisateurId = currentUser.UserId ?? throw new ForbiddenException();
        if (!currentUser.IsInRole("Admin") && commande.UtilisateurId != utilisateurId)
            throw new ForbiddenException("Vous ne pouvez payer que vos propres commandes.");
        if (commande.Paiement is not null)
            throw new ConflictException("Un paiement existe déjà pour cette commande.");
        if (commande.Statut is StatutCommande.Annulee or StatutCommande.Refusee)
            throw new ConflictException("Cette commande est annulée ou refusée.");

        var paiement = new Paiement
        {
            CommandeId = commande.Id,
            Montant = commande.MontantTotal,
            MethodePaiement = dto.MethodePaiement.Trim(),
            StatutPaiement = StatutPaiement.Reussi,
            DatePaiement = DateTime.UtcNow,
            ReferenceTransaction = $"SIM-{Guid.NewGuid():N}"[..22]
        };

        db.Paiements.Add(paiement);
        await db.SaveChangesAsync(ct);
        return Mapping.ToDto(paiement)!;
    }

    public async Task<PaiementDto> GetByCommandeAsync(int commandeId, CancellationToken ct = default)
    {
        var commande = await db.Commandes
            .AsNoTracking()
            .Include(c => c.Restaurant)
            .Include(c => c.Paiement)
            .FirstOrDefaultAsync(c => c.Id == commandeId, ct)
            ?? throw new NotFoundException("Commande introuvable.");

        var utilisateurId = currentUser.UserId ?? throw new ForbiddenException();
        var autorise = currentUser.IsInRole("Admin")
            || commande.UtilisateurId == utilisateurId
            || (currentUser.IsInRole("RestaurantManager") && commande.Restaurant.ManagerId == utilisateurId);
        if (!autorise)
            throw new ForbiddenException("Vous ne pouvez pas consulter ce paiement.");

        return Mapping.ToDto(commande.Paiement)
            ?? throw new NotFoundException("Aucun paiement pour cette commande.");
    }
}
