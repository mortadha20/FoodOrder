using FoodOrder.Api.Data.Entities;
using FoodOrder.Shared;

namespace FoodOrder.Api.Repositories;

public interface ICommandeRepository
{
    IQueryable<Commande> CommandesQuery();
    IQueryable<Commande> CommandesQueryTracking();
    Task<Commande?> GetByIdAsync(int id, CancellationToken ct = default, bool noTracking = true);
    Task<(List<Commande> Items, int Total)> GetPagedAsync(CommandeQueryDto query, CancellationToken ct = default);
    Task<List<Commande>> GetByUtilisateurAsync(string utilisateurId, CancellationToken ct = default);
    Task<List<Commande>> GetForRestaurantAsync(string? utilisateurId, bool isAdmin, CancellationToken ct = default);
    Task<RestaurantStatsDto> GetRestaurantStatsAsync(string? utilisateurId, bool isAdmin, CancellationToken ct = default);
    /// <summary>Charge les produits par leurs IDs pour la validation lors de la création d'une commande.</summary>
    Task<Dictionary<int, Produit>> GetProduitsByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default);
    /// <summary>Charge un restaurant pour la validation lors de la création d'une commande.</summary>
    Task<Restaurant?> GetRestaurantAsync(int restaurantId, CancellationToken ct = default);
    Task AddAsync(Commande commande, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
