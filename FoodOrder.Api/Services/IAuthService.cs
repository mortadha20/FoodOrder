using FoodOrder.Shared;

namespace FoodOrder.Api.Services;

public interface IAuthService
{
    Task<AuthResponseDto> InscriptionAsync(InscriptionDto dto);
    Task<AuthResponseDto> ConnexionAsync(ConnexionDto dto);
    Task<AuthResponseDto> RefreshAsync(string refreshToken);
    Task DeconnexionAsync(string refreshToken);
    Task<UtilisateurDto> GetProfilAsync(string utilisateurId);
    Task<UtilisateurDto> UpdateProfilAsync(string utilisateurId, ProfilUpdateDto dto);
    Task<IReadOnlyList<UtilisateurDto>> GetUtilisateursAsync();
    Task<UtilisateurDto> ChangerRoleAsync(string utilisateurId, string role);
    Task<UtilisateurDto> SetActivationAsync(string utilisateurId, bool isActive);
    Task<PlatformStatsDto> GetStatsAsync();
}
