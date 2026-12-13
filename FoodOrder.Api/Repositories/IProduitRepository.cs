using FoodOrder.Api.Data.Entities;
using FoodOrder.Shared;

namespace FoodOrder.Api.Repositories;

public interface IProduitRepository
{
    IQueryable<Produit> BaseQuery();
    Task<Produit?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Produit?> GetByIdWithRestaurantAsync(int id, CancellationToken ct = default);
    Task<(List<Produit> Items, int Total)> GetPagedAsync(ProduitQueryDto query, bool isAdmin, CancellationToken ct = default);
    Task<bool> CategorieExistsAsync(int categorieId, CancellationToken ct = default);
    Task AddAsync(Produit produit, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
