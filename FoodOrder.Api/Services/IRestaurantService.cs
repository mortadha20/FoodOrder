using FoodOrder.Shared;

namespace FoodOrder.Api.Services;

public interface IRestaurantService
{
    Task<PagedResult<RestaurantDto>> GetAllAsync(RestaurantQueryDto query, CancellationToken ct = default);
    Task<RestaurantDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<RestaurantDto> CreateAsync(RestaurantCreateDto dto, CancellationToken ct = default);
    Task<RestaurantDto> UpdateAsync(int id, RestaurantUpdateDto dto, CancellationToken ct = default);
    Task<bool> DeactivateAsync(int id, CancellationToken ct = default);
}
