using FoodOrder.Shared;

namespace FoodOrder.Api.Services;

public interface ICategorieService
{
    Task<IReadOnlyList<CategorieDto>> GetAllAsync(CancellationToken ct = default);
    Task<CategorieDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<CategorieDto> CreateAsync(CategorieCreateDto dto, CancellationToken ct = default);
    Task<CategorieDto> UpdateAsync(int id, CategorieUpdateDto dto, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
