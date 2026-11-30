using FoodOrder.Api.Data;
using FoodOrder.Api.Data.Entities;
using FoodOrder.Shared;
using Microsoft.EntityFrameworkCore;

namespace FoodOrder.Api.Repositories;

public sealed class RestaurantRepository(FoodOrderDbContext db) : IRestaurantRepository
{
    public IQueryable<Restaurant> BaseQuery() => db.Restaurants
        .AsNoTracking()
        .Include(r => r.Manager)
        .Include(r => r.Produits);

    public async Task<Restaurant?> GetByIdAsync(int id, CancellationToken ct = default, bool noTracking = true)
    {
        var query = noTracking
            ? BaseQuery()
            : db.Restaurants.Include(r => r.Manager).Include(r => r.Produits);
        return await query.FirstOrDefaultAsync(r => r.Id == id, ct);
    }

    public async Task<(List<Restaurant> Items, int Total)> GetPagedAsync(
        RestaurantQueryDto query,
        bool includeInactive,
        CancellationToken ct = default)
    {
        var restaurants = BaseQuery();

        if (!includeInactive)
            restaurants = restaurants.Where(r => r.IsActive);

        if (!string.IsNullOrWhiteSpace(query.Search))
            restaurants = restaurants.Where(r =>
                EF.Functions.Like(r.Nom, $"%{query.Search.Trim()}%") ||
                EF.Functions.Like(r.Ville, $"%{query.Search.Trim()}%"));

        if (!string.IsNullOrWhiteSpace(query.Ville))
            restaurants = restaurants.Where(r => r.Ville == query.Ville.Trim());

        restaurants = query.Sort?.ToLowerInvariant() switch
        {
            "ville" => restaurants.OrderBy(r => r.Ville).ThenBy(r => r.Nom),
            "date" => restaurants.OrderByDescending(r => r.DateCreation),
            _ => restaurants.OrderBy(r => r.Nom)
        };

        var total = await restaurants.CountAsync(ct);
        var items = await restaurants
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(ct);

        return (items, total);
    }

    public async Task AddAsync(Restaurant restaurant, CancellationToken ct = default)
    {
        db.Restaurants.Add(restaurant);
        await db.SaveChangesAsync(ct);
    }

    public async Task<Restaurant?> FindAsync(int id, CancellationToken ct = default)
        => await db.Restaurants.FindAsync([id], ct);

    public async Task SaveChangesAsync(CancellationToken ct = default)
        => await db.SaveChangesAsync(ct);
}
