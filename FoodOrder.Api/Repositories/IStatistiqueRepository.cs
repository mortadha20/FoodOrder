using FoodOrder.Shared;

namespace FoodOrder.Api.Repositories;

public interface IStatistiqueRepository
{
    Task<PlatformStatsDto> GetPlatformStatsAsync(CancellationToken ct = default);
}
