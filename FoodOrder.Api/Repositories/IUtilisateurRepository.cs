using FoodOrder.Api.Data.Entities;

namespace FoodOrder.Api.Repositories;

public interface IUtilisateurRepository
{
    Task<RefreshToken?> GetRefreshTokenWithUserAsync(string tokenHash, CancellationToken ct = default);
    Task<RefreshToken?> GetRefreshTokenAsync(string tokenHash, CancellationToken ct = default);
    Task AddRefreshTokenAsync(RefreshToken refreshToken, CancellationToken ct = default);
    Task RevoquerRefreshTokensAsync(string utilisateurId, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
