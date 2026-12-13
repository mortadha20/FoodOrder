using FoodOrder.Api.Data;
using FoodOrder.Api.Data.Entities;
using FoodOrder.Shared;
using Microsoft.EntityFrameworkCore;

namespace FoodOrder.Api.Services;

public sealed class RestaurantService(FoodOrderDbContext db, ICurrentUser currentUser) : IRestaurantService
{
    public async Task<PagedResult<RestaurantDto>> GetAllAsync(RestaurantQueryDto query, CancellationToken ct = default)
    {
        var restaurants = BaseQuery();

        if (!EstGestionnaire())
            restaurants = restaurants.Where(r => r.IsActive);

        if (!string.IsNullOrWhiteSpace(query.Search))
            restaurants = restaurants.Where(r => EF.Functions.Like(r.Nom, $"%{query.Search.Trim()}%")
                || EF.Functions.Like(r.Ville, $"%{query.Search.Trim()}%"));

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

        return new PagedResult<RestaurantDto>(items.Select(Mapping.ToDto).ToArray(), query.Page, query.PageSize, total);
    }

    public async Task<RestaurantDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var restaurant = await BaseQuery().FirstOrDefaultAsync(r => r.Id == id, ct);
        if (restaurant is null || (!restaurant.IsActive && !EstGestionnaire()))
            return null;
        return Mapping.ToDto(restaurant);
    }

    public async Task<RestaurantDto> CreateAsync(RestaurantCreateDto dto, CancellationToken ct = default)
    {
        var utilisateurId = currentUser.UserId ?? throw new ForbiddenException();
        var restaurant = new Restaurant
        {
            Nom = dto.Nom.Trim(),
            Description = dto.Description?.Trim(),
            Adresse = dto.Adresse.Trim(),
            Ville = dto.Ville.Trim(),
            Telephone = dto.Telephone?.Trim(),
            ImageUrl = dto.ImageUrl?.Trim(),
            ManagerId = utilisateurId,
            DateCreation = DateTime.UtcNow,
            IsActive = true
        };

        db.Restaurants.Add(restaurant);
        await db.SaveChangesAsync(ct);
        return Mapping.ToDto(await ChargerAsync(restaurant.Id, ct));
    }

    public async Task<RestaurantDto> UpdateAsync(int id, RestaurantUpdateDto dto, CancellationToken ct = default)
    {
        var restaurant = await ChargerAsync(id, ct, noTracking: false);
        VerifierAcces(restaurant);

        restaurant.Nom = dto.Nom.Trim();
        restaurant.Description = dto.Description?.Trim();
        restaurant.Adresse = dto.Adresse.Trim();
        restaurant.Ville = dto.Ville.Trim();
        restaurant.Telephone = dto.Telephone?.Trim();
        restaurant.ImageUrl = dto.ImageUrl?.Trim();
        if (currentUser.IsInRole("Admin"))
            restaurant.IsActive = dto.IsActive;

        await db.SaveChangesAsync(ct);
        return Mapping.ToDto(await ChargerAsync(id, ct));
    }

    public async Task<bool> DeactivateAsync(int id, CancellationToken ct = default)
    {
        var restaurant = await db.Restaurants.FindAsync([id], ct);
        if (restaurant is null)
            return false;

        VerifierAcces(restaurant);
        restaurant.IsActive = false;
        await db.SaveChangesAsync(ct);
        return true;
    }

    private IQueryable<Restaurant> BaseQuery() => db.Restaurants
        .AsNoTracking()
        .Include(r => r.Manager)
        .Include(r => r.Produits);

    private async Task<Restaurant> ChargerAsync(int id, CancellationToken ct, bool noTracking = true)
    {
        var query = noTracking ? BaseQuery() : db.Restaurants.Include(r => r.Manager).Include(r => r.Produits);
        return await query.FirstOrDefaultAsync(r => r.Id == id, ct)
            ?? throw new NotFoundException("Restaurant introuvable.");
    }

    private bool EstGestionnaire() => currentUser.IsInRole("Admin") || currentUser.IsInRole("RestaurantManager");

    private void VerifierAcces(Restaurant restaurant)
    {
        if (currentUser.IsInRole("Admin"))
            return;
        if (!currentUser.IsInRole("RestaurantManager") || restaurant.ManagerId != currentUser.UserId)
            throw new ForbiddenException("Vous ne pouvez gérer que vos propres restaurants.");
    }
}
