using FoodOrder.Shared;

namespace FoodOrder.Api.Services;

public interface ICommandeService
{
    Task<CommandeDto> CreateAsync(CommandeCreateDto dto, CancellationToken ct = default);
    Task<IReadOnlyList<CommandeDto>> GetMineAsync(CancellationToken ct = default);
    Task<CommandeDto> GetByIdAsync(int id, CancellationToken ct = default);
    Task<PagedResult<CommandeDto>> GetAllAsync(CommandeQueryDto query, CancellationToken ct = default);
    Task<IReadOnlyList<CommandeDto>> GetForRestaurantAsync(CancellationToken ct = default);
    Task<CommandeDto> UpdateStatutAsync(int id, CommandeStatutUpdateDto dto, CancellationToken ct = default);
    Task<CommandeDto> CancelAsync(int id, CancellationToken ct = default);
    Task<RestaurantStatsDto> GetRestaurantStatsAsync(CancellationToken ct = default);
}
