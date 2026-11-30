using FoodOrder.Shared;

namespace FoodOrder.Api.Services;

public interface IProduitService
{
    Task<PagedResult<ProduitDto>> GetAllAsync(ProduitQueryDto query, CancellationToken ct = default);
    Task<ProduitDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<ProduitDto> CreateAsync(ProduitCreateDto dto, CancellationToken ct = default);
    Task<ProduitDto> UpdateAsync(int id, ProduitUpdateDto dto, CancellationToken ct = default);
    Task<bool> DeactivateAsync(int id, CancellationToken ct = default);
}
