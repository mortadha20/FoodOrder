using FoodOrder.Api.Data.Entities;
using FoodOrder.Api.Mapping;
using FoodOrder.Api.Repositories;
using FoodOrder.Shared;

namespace FoodOrder.Api.Services;

public sealed class ProduitService(IProduitRepository repository, IRestaurantRepository restaurantRepository, ICurrentUser currentUser) : IProduitService
{
    public async Task<PagedResult<ProduitDto>> GetAllAsync(ProduitQueryDto query, CancellationToken ct = default)
    {
        if (query.PrixMin is { } min && query.PrixMax is { } max && min > max)
            throw new ConflictException("La plage de prix est invalide.");

        var isAdmin = currentUser.IsInRole("Admin");
        var (items, total) = await repository.GetPagedAsync(query, isAdmin, ct);
        return new PagedResult<ProduitDto>(items.Select(EntityMapping.ToDto).ToArray(), query.Page, query.PageSize, total);
    }

    public async Task<ProduitDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var produit = await repository.GetByIdAsync(id, ct);
        if (produit is null)
            return null;

        // Un produit d'un restaurant fermé reste visible pour l'admin et son gérant, pas pour le public.
        if (!produit.Restaurant.IsActive
            && !currentUser.IsInRole("Admin")
            && !(currentUser.IsInRole("RestaurantManager") && produit.Restaurant.ManagerId == currentUser.UserId))
            return null;

        return EntityMapping.ToDto(produit);
    }

    public async Task<ProduitDto> CreateAsync(ProduitCreateDto dto, CancellationToken ct = default)
    {
        var restaurant = await restaurantRepository.FindAsync(dto.RestaurantId, ct)
            ?? throw new NotFoundException("Restaurant introuvable.");
        VerifierAcces(restaurant);

        if (!await repository.CategorieExistsAsync(dto.CategorieId, ct))
            throw new NotFoundException("Catégorie introuvable.");

        var produit = new Produit
        {
            Nom = dto.Nom.Trim(),
            Description = dto.Description?.Trim(),
            Prix = dto.Prix,
            ImageUrl = dto.ImageUrl?.Trim(),
            IsAvailable = dto.IsAvailable,
            TempsPreparation = TimeSpan.FromMinutes(dto.TempsPreparationMinutes),
            RestaurantId = dto.RestaurantId,
            CategorieId = dto.CategorieId
        };
        await repository.AddAsync(produit, ct);
        var created = await repository.GetByIdAsync(produit.Id, ct)
            ?? throw new NotFoundException("Produit introuvable après création.");
        return EntityMapping.ToDto(created);
    }

    public async Task<ProduitDto> UpdateAsync(int id, ProduitUpdateDto dto, CancellationToken ct = default)
    {
        var produit = await repository.GetByIdWithRestaurantAsync(id, ct)
            ?? throw new NotFoundException("Produit introuvable.");
        VerifierAcces(produit.Restaurant);

        if (!await repository.CategorieExistsAsync(dto.CategorieId, ct))
            throw new NotFoundException("Catégorie introuvable.");

        if (dto.RestaurantId != produit.RestaurantId)
        {
            var nouveauRestaurant = await restaurantRepository.FindAsync(dto.RestaurantId, ct)
                ?? throw new NotFoundException("Restaurant introuvable.");
            VerifierAcces(nouveauRestaurant);
        }

        produit.Nom = dto.Nom.Trim();
        produit.Description = dto.Description?.Trim();
        produit.Prix = dto.Prix;
        produit.ImageUrl = dto.ImageUrl?.Trim();
        produit.IsAvailable = dto.IsAvailable;
        produit.TempsPreparation = TimeSpan.FromMinutes(dto.TempsPreparationMinutes);
        produit.RestaurantId = dto.RestaurantId;
        produit.CategorieId = dto.CategorieId;

        await repository.SaveChangesAsync(ct);
        var updated = await repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Produit introuvable après mise à jour.");
        return EntityMapping.ToDto(updated);
    }

    public async Task<bool> DeactivateAsync(int id, CancellationToken ct = default)
    {
        var produit = await repository.GetByIdWithRestaurantAsync(id, ct);
        if (produit is null)
            return false;
        VerifierAcces(produit.Restaurant);
        produit.IsAvailable = false;
        await repository.SaveChangesAsync(ct);
        return true;
    }

    private void VerifierAcces(Restaurant restaurant)
    {
        if (currentUser.IsInRole("Admin"))
            return;
        if (!currentUser.IsInRole("RestaurantManager") || restaurant.ManagerId != currentUser.UserId)
            throw new ForbiddenException("Vous ne pouvez gérer que les produits de vos restaurants.");
    }
}
