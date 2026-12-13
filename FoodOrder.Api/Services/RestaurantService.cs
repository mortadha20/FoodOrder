using FoodOrder.Api.Data.Entities;
using FoodOrder.Api.Mapping;
using FoodOrder.Api.Repositories;
using FoodOrder.Shared;

namespace FoodOrder.Api.Services;

public sealed class RestaurantService(IRestaurantRepository repository, ICurrentUser currentUser) : IRestaurantService
{
    public async Task<PagedResult<RestaurantDto>> GetAllAsync(RestaurantQueryDto query, CancellationToken ct = default)
    {
        var includeInactive = EstGestionnaire();
        var (items, total) = await repository.GetPagedAsync(query, includeInactive, ct);
        return new PagedResult<RestaurantDto>(items.Select(EntityMapping.ToDto).ToArray(), query.Page, query.PageSize, total);
    }

    public async Task<RestaurantDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var restaurant = await repository.GetByIdAsync(id, ct);
        if (restaurant is null || (!restaurant.IsActive && !EstGestionnaire()))
            return null;
        return EntityMapping.ToDto(restaurant);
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

        await repository.AddAsync(restaurant, ct);
        var created = await repository.GetByIdAsync(restaurant.Id, ct)
            ?? throw new NotFoundException("Restaurant introuvable après création.");
        return EntityMapping.ToDto(created);
    }

    public async Task<RestaurantDto> UpdateAsync(int id, RestaurantUpdateDto dto, CancellationToken ct = default)
    {
        var restaurant = await repository.GetByIdAsync(id, ct, noTracking: false)
            ?? throw new NotFoundException("Restaurant introuvable.");
        VerifierAcces(restaurant);

        restaurant.Nom = dto.Nom.Trim();
        restaurant.Description = dto.Description?.Trim();
        restaurant.Adresse = dto.Adresse.Trim();
        restaurant.Ville = dto.Ville.Trim();
        restaurant.Telephone = dto.Telephone?.Trim();
        restaurant.ImageUrl = dto.ImageUrl?.Trim();
        if (currentUser.IsInRole("Admin"))
            restaurant.IsActive = dto.IsActive;

        await repository.SaveChangesAsync(ct);
        var updated = await repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Restaurant introuvable après mise à jour.");
        return EntityMapping.ToDto(updated);
    }

    public async Task<bool> DeactivateAsync(int id, CancellationToken ct = default)
    {
        var restaurant = await repository.FindAsync(id, ct);
        if (restaurant is null)
            return false;

        VerifierAcces(restaurant);
        restaurant.IsActive = false;
        await repository.SaveChangesAsync(ct);
        return true;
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
