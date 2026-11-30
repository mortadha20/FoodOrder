using FoodOrder.Api.Data;
using FoodOrder.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace FoodOrder.Api.Repositories;

public sealed class UtilisateurRepository(FoodOrderDbContext db) : IUtilisateurRepository
{
    public async Task<RefreshToken?> GetRefreshTokenWithUserAsync(string tokenHash, CancellationToken ct = default)
        => await db.RefreshTokens
            .Include(r => r.Utilisateur)
            .SingleOrDefaultAsync(r => r.TokenHash == tokenHash, ct);

    public async Task<RefreshToken?> GetRefreshTokenAsync(string tokenHash, CancellationToken ct = default)
        => await db.RefreshTokens.SingleOrDefaultAsync(r => r.TokenHash == tokenHash, ct);

    public async Task AddRefreshTokenAsync(RefreshToken refreshToken, CancellationToken ct = default)
    {
        db.RefreshTokens.Add(refreshToken);
        await db.SaveChangesAsync(ct);
    }

    public async Task RevoquerRefreshTokensAsync(string utilisateurId, CancellationToken ct = default)
    {
        var maintenant = DateTime.UtcNow;
        var tokens = await db.RefreshTokens
            .Where(r => r.UtilisateurId == utilisateurId && r.DateRevocation == null)
            .ToListAsync(ct);
        foreach (var token in tokens)
            token.DateRevocation = maintenant;
        if (tokens.Count > 0)
            await db.SaveChangesAsync(ct);
    }

    public async Task SaveChangesAsync(CancellationToken ct = default)
        => await db.SaveChangesAsync(ct);
}
