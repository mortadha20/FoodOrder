using FoodOrder.Shared;

namespace FoodOrder.Api.Services;

public interface IPaiementService
{
    Task<PaiementDto> CreateAsync(PaiementCreateDto dto, CancellationToken ct = default);
    Task<PaiementDto> GetByCommandeAsync(int commandeId, CancellationToken ct = default);
}
