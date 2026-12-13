using FoodOrder.Api.Data;
using FoodOrder.Api.Data.Entities;
using FoodOrder.Shared;
using Microsoft.EntityFrameworkCore;

namespace FoodOrder.Api.Repositories;

public sealed class CommandeRepository(FoodOrderDbContext db) : ICommandeRepository
{
    public IQueryable<Commande> CommandesQuery() => db.Commandes
        .AsNoTracking()
        .Include(c => c.Utilisateur)
        .Include(c => c.Restaurant)
        .Include(c => c.Lignes).ThenInclude(l => l.Produit)
        .Include(c => c.Paiement);

    public IQueryable<Commande> CommandesQueryTracking() => db.Commandes
        .Include(c => c.Utilisateur)
        .Include(c => c.Restaurant)
        .Include(c => c.Lignes).ThenInclude(l => l.Produit)
        .Include(c => c.Paiement);

    public async Task<Commande?> GetByIdAsync(int id, CancellationToken ct = default, bool noTracking = true)
    {
        var query = noTracking ? CommandesQuery() : CommandesQueryTracking();
        return await query.FirstOrDefaultAsync(c => c.Id == id, ct);
    }

    public async Task<(List<Commande> Items, int Total)> GetPagedAsync(
        CommandeQueryDto query,
        CancellationToken ct = default)
    {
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

        return (items, total);
    }

    public async Task<List<Commande>> GetByUtilisateurAsync(string utilisateurId, CancellationToken ct = default)
        => await CommandesQuery()
            .Where(c => c.UtilisateurId == utilisateurId)
            .OrderByDescending(c => c.DateCommande)
            .ToListAsync(ct);

    public async Task<List<Commande>> GetForRestaurantAsync(
        string? utilisateurId,
        bool isAdmin,
        CancellationToken ct = default)
    {
        var commandes = CommandesQuery();
        if (!isAdmin && utilisateurId is not null)
            commandes = commandes.Where(c => c.Restaurant.ManagerId == utilisateurId);
        return await commandes.OrderByDescending(c => c.DateCommande).ToListAsync(ct);
    }

    public async Task<RestaurantStatsDto> GetRestaurantStatsAsync(
        string? utilisateurId,
        bool isAdmin,
        CancellationToken ct = default)
    {
        var query = db.Commandes.AsNoTracking()
            .Include(c => c.Restaurant)
            .AsQueryable();

        if (!isAdmin)
            query = query.Where(c => c.Restaurant.ManagerId == utilisateurId);

        var commandes = await query.ToListAsync(ct);
        var restaurantNom = commandes.FirstOrDefault()?.Restaurant.Nom ?? "Mes restaurants";

        return new RestaurantStatsDto(
            0,
            restaurantNom,
            await db.Produits.CountAsync(p => isAdmin || p.Restaurant.ManagerId == utilisateurId, ct),
            commandes.Count,
            commandes.Where(c => c.Statut is not (StatutCommande.Annulee or StatutCommande.Refusee)).Sum(c => c.MontantTotal),
            commandes.Count(c => c.Statut == StatutCommande.EnAttente));
    }

    public async Task<Dictionary<int, Produit>> GetProduitsByIdsAsync(
        IEnumerable<int> ids,
        CancellationToken ct = default)
        => await db.Produits
            .AsNoTracking()
            .Where(p => ids.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, ct);

    public async Task<Restaurant?> GetRestaurantAsync(int restaurantId, CancellationToken ct = default)
        => await db.Restaurants
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == restaurantId, ct);

    public async Task AddAsync(Commande commande, CancellationToken ct = default)
    {
        db.Commandes.Add(commande);
        await db.SaveChangesAsync(ct);
    }

    public async Task SaveChangesAsync(CancellationToken ct = default)
        => await db.SaveChangesAsync(ct);
}
