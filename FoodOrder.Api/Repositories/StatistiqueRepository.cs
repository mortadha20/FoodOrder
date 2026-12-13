using FoodOrder.Api.Data;
using FoodOrder.Shared;
using Microsoft.EntityFrameworkCore;

namespace FoodOrder.Api.Repositories;

public sealed class StatistiqueRepository(FoodOrderDbContext db) : IStatistiqueRepository
{
    public async Task<PlatformStatsDto> GetPlatformStatsAsync(CancellationToken ct = default)
    {
        var restaurants = await db.Restaurants.CountAsync(ct);
        var produits = await db.Produits.CountAsync(ct);
        var commandes = await db.Commandes.CountAsync(ct);
        var utilisateurs = await db.Users.CountAsync(ct);
        // SQLite ne sait pas agréger les decimal : on calcule côté serveur après lecture.
        var montants = await db.Commandes
            .Where(c => c.Statut != StatutCommande.Annulee && c.Statut != StatutCommande.Refusee)
            .Select(c => c.MontantTotal)
            .ToListAsync(ct);
        var chiffre = montants.Sum();

        var parStatut = await db.Commandes
            .GroupBy(c => c.Statut)
            .Select(g => new StatutCommandeCountDto(g.Key, g.Count()))
            .ToListAsync(ct);

        return new PlatformStatsDto(restaurants, produits, commandes, utilisateurs, chiffre, parStatut);
    }
}
