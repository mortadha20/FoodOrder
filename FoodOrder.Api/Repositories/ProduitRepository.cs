using FoodOrder.Api.Data;
using FoodOrder.Api.Data.Entities;
using FoodOrder.Shared;
using Microsoft.EntityFrameworkCore;

namespace FoodOrder.Api.Repositories;

public sealed class ProduitRepository(FoodOrderDbContext db) : IProduitRepository
{
    public IQueryable<Produit> BaseQuery() => db.Produits
        .AsNoTracking()
        .Include(p => p.Restaurant)
        .Include(p => p.Categorie);

    public async Task<Produit?> GetByIdAsync(int id, CancellationToken ct = default)
        => await BaseQuery().FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<Produit?> GetByIdWithRestaurantAsync(int id, CancellationToken ct = default)
        => await db.Produits
            .Include(p => p.Restaurant)
            .FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<(List<Produit> Items, int Total)> GetPagedAsync(
        ProduitQueryDto query,
        bool isAdmin,
        CancellationToken ct = default)
    {
        var produits = BaseQuery();

        if (!isAdmin)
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

        return (items, total);
    }

    public async Task<bool> CategorieExistsAsync(int categorieId, CancellationToken ct = default)
        => await db.Categories.AnyAsync(c => c.Id == categorieId, ct);

    public async Task AddAsync(Produit produit, CancellationToken ct = default)
    {
        db.Produits.Add(produit);
        await db.SaveChangesAsync(ct);
    }

    public async Task SaveChangesAsync(CancellationToken ct = default)
        => await db.SaveChangesAsync(ct);
}
