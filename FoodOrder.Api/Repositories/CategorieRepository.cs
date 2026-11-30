using FoodOrder.Api.Data;
using FoodOrder.Api.Data.Entities;
using FoodOrder.Api.Mapping;
using FoodOrder.Shared;
using Microsoft.EntityFrameworkCore;
using static FoodOrder.Api.Mapping.EntityMapping;

namespace FoodOrder.Api.Repositories;

public sealed class CategorieRepository(FoodOrderDbContext db) : ICategorieRepository
{
    public async Task<IReadOnlyList<CategorieDto>> GetAllDtoAsync(CancellationToken ct = default) =>
        await db.Categories.AsNoTracking().OrderBy(c => c.Libelle)
            .Select(c => EntityMapping.ToDto(c)).ToListAsync(ct);

    public async Task<Categorie?> GetByIdAsync(int id, CancellationToken ct = default)
        => await db.Categories.FindAsync([id], ct);

    public async Task<Categorie?> GetByIdWithProduitsAsync(int id, CancellationToken ct = default)
        => await db.Categories
            .Include(c => c.Produits)
            .FirstOrDefaultAsync(c => c.Id == id, ct);

    public async Task AddAsync(Categorie categorie, CancellationToken ct = default)
    {
        db.Categories.Add(categorie);
        await db.SaveChangesAsync(ct);
    }

    public async Task SaveChangesAsync(CancellationToken ct = default)
        => await db.SaveChangesAsync(ct);

    public async Task RemoveAsync(Categorie categorie, CancellationToken ct = default)
    {
        db.Categories.Remove(categorie);
        await db.SaveChangesAsync(ct);
    }
}
