using FoodOrder.Shared;

namespace FoodOrder.Web.Client.Services;

public sealed class ApiException(int statusCode, string message) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}

public interface IApiClient
{
    Task<AuthResponseDto> InscriptionAsync(InscriptionDto dto);
    Task<AuthResponseDto> ConnexionAsync(ConnexionDto dto);
    Task<UtilisateurDto> GetMeAsync();
    Task<UtilisateurDto> UpdateProfileAsync(ProfilUpdateDto dto);

    Task<PagedResult<RestaurantDto>> GetRestaurantsAsync(RestaurantQueryDto query);
    Task<RestaurantDto> GetRestaurantAsync(int id);
    Task<RestaurantDto> CreateRestaurantAsync(RestaurantCreateDto dto);
    Task<RestaurantDto> UpdateRestaurantAsync(int id, RestaurantUpdateDto dto);
    Task DeactivateRestaurantAsync(int id);

    Task<IReadOnlyList<CategorieDto>> GetCategoriesAsync();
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
    Task<CommandeDto> GetCommandeAsync(int id);
    Task<PagedResult<CommandeDto>> GetAllCommandesAsync(CommandeQueryDto query);
    Task<IReadOnlyList<CommandeDto>> GetRestaurantCommandesAsync();
    Task<CommandeDto> UpdateStatutAsync(int id, StatutCommande statut);
    Task<CommandeDto> CancelCommandeAsync(int id);
    Task<RestaurantStatsDto> GetRestaurantStatsAsync();

    Task<PaiementDto> CreatePaiementAsync(PaiementCreateDto dto);
    Task<PaiementDto> GetPaiementAsync(int commandeId);

    Task<IReadOnlyList<UtilisateurDto>> GetUtilisateursAsync();
    Task<UtilisateurDto> ChangeRoleAsync(string id, string role);
    Task<UtilisateurDto> SetActivationAsync(string id, bool isActive);
    Task<PlatformStatsDto> GetPlatformStatsAsync();
}
