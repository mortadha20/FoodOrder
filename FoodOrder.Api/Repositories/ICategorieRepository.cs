using FoodOrder.Api.Data.Entities;
using FoodOrder.Shared;

namespace FoodOrder.Api.Repositories;

public interface ICategorieRepository
{
    Task<IReadOnlyList<CategorieDto>> GetAllDtoAsync(CancellationToken ct = default);
    Task<Categorie?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Categorie?> GetByIdWithProduitsAsync(int id, CancellationToken ct = default);
    Task AddAsync(Categorie categorie, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
    Task RemoveAsync(Categorie categorie, CancellationToken ct = default);
}
