using FoodOrder.Api.Data.Entities;
using FoodOrder.Shared;

namespace FoodOrder.Api.Repositories;

public interface IRestaurantRepository
{
    IQueryable<Restaurant> BaseQuery();
    Task<Restaurant?> GetByIdAsync(int id, CancellationToken ct = default, bool noTracking = true);
    Task<(List<Restaurant> Items, int Total)> GetPagedAsync(RestaurantQueryDto query, bool includeInactive, CancellationToken ct = default);
    Task AddAsync(Restaurant restaurant, CancellationToken ct = default);
    Task<Restaurant?> FindAsync(int id, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
