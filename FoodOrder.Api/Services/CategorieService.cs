using FoodOrder.Api.Data;
using FoodOrder.Api.Data.Entities;
using FoodOrder.Shared;
using Microsoft.EntityFrameworkCore;

namespace FoodOrder.Api.Services;

public sealed class CategorieService(FoodOrderDbContext db) : ICategorieService
{
    public async Task<IReadOnlyList<CategorieDto>> GetAllAsync(CancellationToken ct = default) =>
        await db.Categories.AsNoTracking().OrderBy(c => c.Libelle)
            .Select(c => Mapping.ToDto(c)).ToListAsync(ct);

    public async Task<CategorieDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var categorie = await db.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id, ct);
        return categorie is null ? null : Mapping.ToDto(categorie);
    }

    public async Task<CategorieDto> CreateAsync(CategorieCreateDto dto, CancellationToken ct = default)
    {
        var categorie = new Categorie
        {
            Libelle = dto.Libelle.Trim(),
            Description = dto.Description?.Trim(),
            ImageUrl = dto.ImageUrl?.Trim()
        };
        db.Categories.Add(categorie);
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            throw new ConflictException("Une catégorie avec ce libellé existe déjà.");
        }
        return Mapping.ToDto(categorie);
    }

    public async Task<CategorieDto> UpdateAsync(int id, CategorieUpdateDto dto, CancellationToken ct = default)
    {
        var categorie = await db.Categories.FindAsync([id], ct)
            ?? throw new NotFoundException("Catégorie introuvable.");
        categorie.Libelle = dto.Libelle.Trim();
        categorie.Description = dto.Description?.Trim();
        categorie.ImageUrl = dto.ImageUrl?.Trim();
        await db.SaveChangesAsync(ct);
        return Mapping.ToDto(categorie);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var categorie = await db.Categories
            .Include(c => c.Produits)
            .FirstOrDefaultAsync(c => c.Id == id, ct);
        if (categorie is null)
            return false;
        if (categorie.Produits.Count > 0)
            throw new ConflictException("La catégorie contient des produits et ne peut pas être supprimée.");

        db.Categories.Remove(categorie);
        await db.SaveChangesAsync(ct);
        return true;
    }
}
