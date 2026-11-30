using FoodOrder.Shared;

namespace FoodOrder.Web.Services;

public interface IApiClient
{
    Task<AuthResponseDto> InscriptionAsync(InscriptionDto dto);

    Task<AuthResponseDto> ConnexionAsync(ConnexionDto dto);

    Task<AuthResponseDto> RefreshAsync(string refreshToken);

    Task DeconnexionAsync(string refreshToken);

    Task<UtilisateurDto> GetMeAsync();

    Task<UtilisateurDto> UpdateProfileAsync(ProfilUpdateDto dto);

    Task<PagedResult<RestaurantDto>> GetRestaurantsAsync(RestaurantQueryDto query);

    Task<RestaurantDto> GetRestaurantAsync(int id);

    Task<RestaurantDto> CreateRestaurantAsync(RestaurantCreateDto dto);

    Task<RestaurantDto> UpdateRestaurantAsync(int id, RestaurantUpdateDto dto);

    Task DeactivateRestaurantAsync(int id);

    Task<IReadOnlyList<CategorieDto>> GetCategoriesAsync();

    Task<CategorieDto> GetCategorieAsync(int id);

    Task<CategorieDto> CreateCategorieAsync(CategorieCreateDto dto);

    Task<CategorieDto> UpdateCategorieAsync(int id, CategorieUpdateDto dto);

    Task DeleteCategorieAsync(int id);

    Task<PagedResult<ProduitDto>> GetProduitsAsync(ProduitQueryDto query);

    Task<ProduitDto> GetProduitAsync(int id);

    Task<ProduitDto> CreateProduitAsync(ProduitCreateDto dto);

    Task<ProduitDto> UpdateProduitAsync(int id, ProduitUpdateDto dto);

    Task DeactivateProduitAsync(int id);

    Task<CommandeDto> CreateCommandeAsync(CommandeCreateDto dto);

    Task<IReadOnlyList<CommandeDto>> GetMyCommandesAsync();

    Task<IReadOnlyList<CommandeDto>> GetRestaurantCommandesAsync();

    Task<RestaurantStatsDto> GetRestaurantStatsAsync();

    Task<PagedResult<CommandeDto>> GetAllCommandesAsync(CommandeQueryDto query);

    Task<CommandeDto> GetCommandeAsync(int id);

    Task<CommandeDto> UpdateStatutAsync(int id, StatutCommande statut);

    Task<CommandeDto> CancelCommandeAsync(int id);

    Task<PaiementDto> CreatePaiementAsync(PaiementCreateDto dto);

    Task<PaiementDto> GetPaiementAsync(int commandeId);

    Task<IReadOnlyList<UtilisateurDto>> GetUtilisateursAsync();

    Task<UtilisateurDto> ChangeRoleAsync(string id, string role);

    Task<UtilisateurDto> SetActivationAsync(string id, bool isActive);

    Task<PlatformStatsDto> GetPlatformStatsAsync();
}
