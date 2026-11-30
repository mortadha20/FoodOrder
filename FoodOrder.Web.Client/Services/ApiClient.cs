using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;
using FoodOrder.Shared;

namespace FoodOrder.Web.Client.Services;

public sealed class ApiClient(HttpClient http) : IApiClient
{
    public async Task<AuthResponseDto> InscriptionAsync(InscriptionDto dto) =>
        await PostAsync<AuthResponseDto>("api/auth/inscription", dto);

    public async Task<AuthResponseDto> ConnexionAsync(ConnexionDto dto) =>
        await PostAsync<AuthResponseDto>("api/auth/connexion", dto);

    public async Task<UtilisateurDto> GetMeAsync() =>
        await GetAsync<UtilisateurDto>("api/auth/moi");

    public async Task<UtilisateurDto> UpdateProfileAsync(ProfilUpdateDto dto) =>
        await PutAsync<UtilisateurDto>("api/auth/moi", dto);

    public Task<PagedResult<RestaurantDto>> GetRestaurantsAsync(RestaurantQueryDto query) =>
        GetAsync<PagedResult<RestaurantDto>>("api/restaurants" + Query(
            ("Search", query.Search), ("Ville", query.Ville), ("Sort", query.Sort),
            ("Page", query.Page), ("PageSize", query.PageSize)));

    public Task<RestaurantDto> GetRestaurantAsync(int id) => GetAsync<RestaurantDto>($"api/restaurants/{id}");

    public Task<RestaurantDto> CreateRestaurantAsync(RestaurantCreateDto dto) =>
        PostAsync<RestaurantDto>("api/restaurants", dto);

    public Task<RestaurantDto> UpdateRestaurantAsync(int id, RestaurantUpdateDto dto) =>
        PutAsync<RestaurantDto>($"api/restaurants/{id}", dto);

    public async Task DeactivateRestaurantAsync(int id) => await DeleteAsync($"api/restaurants/{id}");

    public Task<IReadOnlyList<CategorieDto>> GetCategoriesAsync() =>
        GetAsync<IReadOnlyList<CategorieDto>>("api/categories");

    public Task<CategorieDto> CreateCategorieAsync(CategorieCreateDto dto) =>
        PostAsync<CategorieDto>("api/categories", dto);

    public Task<CategorieDto> UpdateCategorieAsync(int id, CategorieUpdateDto dto) =>
        PutAsync<CategorieDto>($"api/categories/{id}", dto);

    public async Task DeleteCategorieAsync(int id) => await DeleteAsync($"api/categories/{id}");

    public Task<PagedResult<ProduitDto>> GetProduitsAsync(ProduitQueryDto query) =>
        GetAsync<PagedResult<ProduitDto>>("api/produits" + Query(
            ("Search", query.Search), ("CategorieId", query.CategorieId), ("RestaurantId", query.RestaurantId),
            ("PrixMin", query.PrixMin), ("PrixMax", query.PrixMax), ("IsAvailable", query.IsAvailable),
            ("Sort", query.Sort), ("Page", query.Page), ("PageSize", query.PageSize)));

    public Task<ProduitDto> GetProduitAsync(int id) => GetAsync<ProduitDto>($"api/produits/{id}");

    public Task<ProduitDto> CreateProduitAsync(ProduitCreateDto dto) =>
        PostAsync<ProduitDto>("api/produits", dto);

    public Task<ProduitDto> UpdateProduitAsync(int id, ProduitUpdateDto dto) =>
        PutAsync<ProduitDto>($"api/produits/{id}", dto);

    public async Task DeactivateProduitAsync(int id) => await DeleteAsync($"api/produits/{id}");

    public Task<CommandeDto> CreateCommandeAsync(CommandeCreateDto dto) =>
        PostAsync<CommandeDto>("api/commandes", dto);

    public Task<IReadOnlyList<CommandeDto>> GetMyCommandesAsync() =>
        GetAsync<IReadOnlyList<CommandeDto>>("api/commandes/moi");

    public Task<CommandeDto> GetCommandeAsync(int id) => GetAsync<CommandeDto>($"api/commandes/{id}");

    public Task<PagedResult<CommandeDto>> GetAllCommandesAsync(CommandeQueryDto query) =>
        GetAsync<PagedResult<CommandeDto>>("api/commandes" + Query(
            ("Statut", query.Statut), ("RestaurantId", query.RestaurantId),
            ("DateFrom", query.DateFrom), ("DateTo", query.DateTo),
            ("Page", query.Page), ("PageSize", query.PageSize)));

    public Task<IReadOnlyList<CommandeDto>> GetRestaurantCommandesAsync() =>
        GetAsync<IReadOnlyList<CommandeDto>>("api/commandes/restaurant");

    public Task<CommandeDto> UpdateStatutAsync(int id, StatutCommande statut) =>
        PutAsync<CommandeDto>($"api/commandes/{id}/statut", new CommandeStatutUpdateDto { Statut = statut });

    public Task<CommandeDto> CancelCommandeAsync(int id) =>
        PostAsync<CommandeDto>($"api/commandes/{id}/annuler", new { });

    public Task<RestaurantStatsDto> GetRestaurantStatsAsync() =>
        GetAsync<RestaurantStatsDto>("api/commandes/statistiques");

    public Task<PaiementDto> CreatePaiementAsync(PaiementCreateDto dto) =>
        PostAsync<PaiementDto>("api/paiements", dto);

    public Task<PaiementDto> GetPaiementAsync(int commandeId) =>
        GetAsync<PaiementDto>($"api/paiements/{commandeId}");

    public Task<IReadOnlyList<UtilisateurDto>> GetUtilisateursAsync() =>
        GetAsync<IReadOnlyList<UtilisateurDto>>("api/admin/utilisateurs");

    public Task<UtilisateurDto> ChangeRoleAsync(string id, string role) =>
        PutAsync<UtilisateurDto>($"api/admin/utilisateurs/{Uri.EscapeDataString(id)}/role", new ChangerRoleDto { Role = role });

    public Task<UtilisateurDto> SetActivationAsync(string id, bool isActive) =>
        PutAsync<UtilisateurDto>($"api/admin/utilisateurs/{Uri.EscapeDataString(id)}/activation", new ActivationDto { IsActive = isActive });

    public Task<PlatformStatsDto> GetPlatformStatsAsync() =>
        GetAsync<PlatformStatsDto>("api/admin/statistiques");

    private async Task<T> GetAsync<T>(string url)
    {
        var response = await http.GetAsync(url);
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<T>()
            ?? throw new ApiException(500, "Réponse API vide.");
    }

    private async Task<T> PostAsync<T>(string url, object body)
    {
        var response = await http.PostAsJsonAsync(url, body);
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<T>()
            ?? throw new ApiException(500, "Réponse API vide.");
    }

    private async Task<T> PutAsync<T>(string url, object body)
    {
        var response = await http.PutAsJsonAsync(url, body);
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<T>()
            ?? throw new ApiException(500, "Réponse API vide.");
    }

    private async Task DeleteAsync(string url)
    {
        var response = await http.DeleteAsync(url);
        await EnsureSuccessAsync(response);
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
            return;

        var contenu = await response.Content.ReadAsStringAsync();
        var message = $"Erreur {(int)response.StatusCode}.";
        try
        {
            using var document = JsonDocument.Parse(contenu);
            if (document.RootElement.TryGetProperty("detail", out var detail))
                message = detail.GetString() ?? message;
            else if (document.RootElement.TryGetProperty("title", out var titre))
                message = titre.GetString() ?? message;
            else if (document.RootElement.TryGetProperty("errors", out var erreurs))
                message = string.Join(" ; ", erreurs.EnumerateObject()
                    .SelectMany(p => p.Value.EnumerateArray().Select(e => e.GetString() ?? string.Empty)));
        }
        catch (JsonException)
        {
            if (!string.IsNullOrWhiteSpace(contenu))
                message = contenu;
        }
        throw new ApiException((int)response.StatusCode, message);
    }

    private static string Query(params (string Key, object? Value)[] paires)
    {
        var parties = new List<string>();
        foreach (var (cle, valeur) in paires)
        {
            if (valeur is null)
                continue;
            var texte = valeur switch
            {
                bool b => b ? "true" : "false",
                DateTime d => d.ToString("o", CultureInfo.InvariantCulture),
                IFormattable f => f.ToString(null, CultureInfo.InvariantCulture),
                _ => valeur.ToString()
            };
            if (!string.IsNullOrWhiteSpace(texte))
                parties.Add($"{Uri.EscapeDataString(cle)}={Uri.EscapeDataString(texte)}");
        }
        return parties.Count == 0 ? string.Empty : "?" + string.Join("&", parties);
    }
}
