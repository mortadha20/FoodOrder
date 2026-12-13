using FoodOrder.Api.Data;
using FoodOrder.Api.Data.Entities;
using FoodOrder.Shared;
using Microsoft.EntityFrameworkCore;

namespace FoodOrder.Api.Services;

public sealed class ProduitService(FoodOrderDbContext db, ICurrentUser currentUser) : IProduitService
{
    public async Task<PagedResult<ProduitDto>> GetAllAsync(ProduitQueryDto query, CancellationToken ct = default)
    {
        if (query.PrixMin is { } min && query.PrixMax is { } max && min > max)
            throw new ConflictException("La plage de prix est invalide.");

        var produits = BaseQuery();

        if (!currentUser.IsInRole("Admin"))
            produits = produits.Where(p => p.Restaurant.IsActive);

        if (!string.IsNullOrWhiteSpace(query.Search))
            produits = produits.Where(p => EF.Functions.Like(p.Nom, $"%{query.Search.Trim()}%"));
        if (query.CategorieId is { } categorieId)
            produits = produits.Where(p => p.CategorieId == categorieId);
        if (query.RestaurantId is { } restaurantId)
            produits = produits.Where(p => p.RestaurantId == restaurantId);
        if (query.IsAvailable is { } disponible)
            produits = produits.Where(p => p.IsAvailable == disponible);
        if (query.PrixMin is { } prixMin)
            produits = produits.Where(p => p.Prix >= prixMin);
        if (query.PrixMax is { } prixMax)
            produits = produits.Where(p => p.Prix <= prixMax);

        produits = query.Sort?.ToLowerInvariant() switch
        {
            "prix-asc" => produits.OrderBy(p => p.Prix),
            "prix-desc" => produits.OrderByDescending(p => p.Prix),
            "nom" => produits.OrderBy(p => p.Nom),
            _ => produits.OrderByDescending(p => p.Id)
        };

        var total = await produits.CountAsync(ct);
        var items = await produits
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(ct);

        return new PagedResult<ProduitDto>(items.Select(Mapping.ToDto).ToArray(), query.Page, query.PageSize, total);
    }

    public async Task<ProduitDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var produit = await BaseQuery().FirstOrDefaultAsync(p => p.Id == id, ct);
        if (produit is null)
            return null;

        // Un produit d'un restaurant fermé reste visible pour l'admin et son gérant, pas pour le public.
        if (!produit.Restaurant.IsActive
            && !currentUser.IsInRole("Admin")
            && !(currentUser.IsInRole("RestaurantManager") && produit.Restaurant.ManagerId == currentUser.UserId))
            return null;

        return Mapping.ToDto(produit);
    }

    public async Task<ProduitDto> CreateAsync(ProduitCreateDto dto, CancellationToken ct = default)
    {
        var restaurant = await db.Restaurants.FindAsync([dto.RestaurantId], ct)
            ?? throw new NotFoundException("Restaurant introuvable.");
        VerifierAcces(restaurant);

        if (!await db.Categories.AnyAsync(c => c.Id == dto.CategorieId, ct))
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
        db.Produits.Add(produit);
        await db.SaveChangesAsync(ct);
        return Mapping.ToDto(await ChargerAsync(produit.Id, ct));
    }

    public async Task<ProduitDto> UpdateAsync(int id, ProduitUpdateDto dto, CancellationToken ct = default)
    {
        var produit = await db.Produits
            .Include(p => p.Restaurant)
            .FirstOrDefaultAsync(p => p.Id == id, ct)
            ?? throw new NotFoundException("Produit introuvable.");
        VerifierAcces(produit.Restaurant);

        if (!await db.Categories.AnyAsync(c => c.Id == dto.CategorieId, ct))
            throw new NotFoundException("Catégorie introuvable.");

        if (dto.RestaurantId != produit.RestaurantId)
        {
            var nouveauRestaurant = await db.Restaurants.FindAsync([dto.RestaurantId], ct)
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

        await db.SaveChangesAsync(ct);
        return Mapping.ToDto(await ChargerAsync(id, ct));
    }

    public async Task<bool> DeactivateAsync(int id, CancellationToken ct = default)
    {
        var produit = await db.Produits
            .Include(p => p.Restaurant)
            .FirstOrDefaultAsync(p => p.Id == id, ct);
        if (produit is null)
            return false;
        VerifierAcces(produit.Restaurant);
        produit.IsAvailable = false;
        await db.SaveChangesAsync(ct);
        return true;
    }

    private IQueryable<Produit> BaseQuery() => db.Produits
        .AsNoTracking()
        .Include(p => p.Restaurant)
        .Include(p => p.Categorie);

    private async Task<Produit> ChargerAsync(int id, CancellationToken ct) =>
        await BaseQuery().FirstAsync(p => p.Id == id, ct);

    private void VerifierAcces(Restaurant restaurant)
    {
        if (currentUser.IsInRole("Admin"))
            return;
        if (!currentUser.IsInRole("RestaurantManager") || restaurant.ManagerId != currentUser.UserId)
            throw new ForbiddenException("Vous ne pouvez gérer que les produits de vos restaurants.");
    }
}
