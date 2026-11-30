using FoodOrder.Api.Data.Entities;
using FoodOrder.Api.Mapping;
using FoodOrder.Api.Repositories;
using FoodOrder.Shared;
using Microsoft.EntityFrameworkCore;

namespace FoodOrder.Api.Services;

public sealed class CategorieService(ICategorieRepository repository) : ICategorieService
{
    public async Task<IReadOnlyList<CategorieDto>> GetAllAsync(CancellationToken ct = default) =>
        await repository.GetAllDtoAsync(ct);

    public async Task<CategorieDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var categorie = await repository.GetByIdAsync(id, ct);
        return categorie is null ? null : EntityMapping.ToDto(categorie);
    }

    public async Task<CategorieDto> CreateAsync(CategorieCreateDto dto, CancellationToken ct = default)
    {
        var categorie = new Categorie
        {
            Libelle = dto.Libelle.Trim(),
            Description = dto.Description?.Trim(),
            ImageUrl = dto.ImageUrl?.Trim()
        };
        try
        {
            await repository.AddAsync(categorie, ct);
        }
        catch (DbUpdateException)
        {
            throw new ConflictException("Une catégorie avec ce libellé existe déjà.");
        }
        return EntityMapping.ToDto(categorie);
    }

    public async Task<CategorieDto> UpdateAsync(int id, CategorieUpdateDto dto, CancellationToken ct = default)
    {
        var categorie = await repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Catégorie introuvable.");
        categorie.Libelle = dto.Libelle.Trim();
        categorie.Description = dto.Description?.Trim();
        categorie.ImageUrl = dto.ImageUrl?.Trim();
        await repository.SaveChangesAsync(ct);
        return EntityMapping.ToDto(categorie);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var categorie = await repository.GetByIdWithProduitsAsync(id, ct);
        if (categorie is null)
            return false;
        if (categorie.Produits.Count > 0)
            throw new ConflictException("La catégorie contient des produits et ne peut pas être supprimée.");

        await repository.RemoveAsync(categorie, ct);
        return true;
    }
}
