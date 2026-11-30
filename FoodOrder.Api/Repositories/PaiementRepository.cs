using FoodOrder.Api.Data;
using FoodOrder.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace FoodOrder.Api.Repositories;

public sealed class PaiementRepository(FoodOrderDbContext db) : IPaiementRepository
{
    public async Task<(Commande? Commande, bool Found)> GetCommandeWithPaiementAsync(
        int commandeId,
        CancellationToken ct = default)
    {
        var commande = await db.Commandes
            .Include(c => c.Restaurant)
            .Include(c => c.Paiement)
            .FirstOrDefaultAsync(c => c.Id == commandeId, ct);
        return (commande, commande is not null);
    }

    public async Task<(Commande? Commande, bool Found)> GetCommandeWithPaiementReadonlyAsync(
        int commandeId,
        CancellationToken ct = default)
    {
        var commande = await db.Commandes
            .AsNoTracking()
            .Include(c => c.Restaurant)
            .Include(c => c.Paiement)
            .FirstOrDefaultAsync(c => c.Id == commandeId, ct);
        return (commande, commande is not null);
    }

    public async Task AddAsync(Paiement paiement, CancellationToken ct = default)
    {
        db.Paiements.Add(paiement);
        await db.SaveChangesAsync(ct);
    }

    public async Task SaveChangesAsync(CancellationToken ct = default)
        => await db.SaveChangesAsync(ct);
}
