using System.Globalization;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using FoodOrder.Shared;

namespace FoodOrder.Web.Services;

public sealed class ApiClient(IHttpClientFactory factory, ITokenProvider tokens) : IApiClient
{
    private const string RefreshPath = "api/auth/refresh";

    public Task<AuthResponseDto> InscriptionAsync(InscriptionDto dto) =>
        PostAsync<AuthResponseDto>("api/auth/inscription", dto, false);

    public Task<AuthResponseDto> ConnexionAsync(ConnexionDto dto) =>
        PostAsync<AuthResponseDto>("api/auth/connexion", dto, false);

    public async Task<AuthResponseDto> RefreshAsync(string refreshToken)
    {
        var raw = factory.CreateClient("FoodOrder.Api.Raw");
        using var response = await raw.PostAsJsonAsync(RefreshPath, new RefreshDto { RefreshToken = refreshToken });
        await EnsureSuccessAsync(response);
        var auth = await LireJsonAsync<AuthResponseDto>(response);
        tokens.SetTokens(auth.AccessToken, auth.RefreshToken);
        return auth;
    }

    public async Task DeconnexionAsync(string refreshToken)
    {
        using var response = await SendAsync(HttpMethod.Post, "api/auth/deconnexion", new RefreshDto { RefreshToken = refreshToken });
        await EnsureSuccessAsync(response);
    }

    public Task<UtilisateurDto> GetMeAsync() => GetAsync<UtilisateurDto>("api/auth/moi");

    public Task<UtilisateurDto> UpdateProfileAsync(ProfilUpdateDto dto) =>
        PutAsync<UtilisateurDto>("api/auth/moi", dto);

    public Task<PagedResult<RestaurantDto>> GetRestaurantsAsync(RestaurantQueryDto query) =>
        GetAsync<PagedResult<RestaurantDto>>("api/restaurants" + ConstruireQuery(
            ("Search", query.Search), ("Ville", query.Ville), ("Sort", query.Sort),
            ("Page", query.Page), ("PageSize", query.PageSize)));

    public Task<RestaurantDto> GetRestaurantAsync(int id) =>
        GetAsync<RestaurantDto>($"api/restaurants/{id}");

    public Task<RestaurantDto> CreateRestaurantAsync(RestaurantCreateDto dto) =>
        PostAsync<RestaurantDto>("api/restaurants", dto);

    public Task<RestaurantDto> UpdateRestaurantAsync(int id, RestaurantUpdateDto dto) =>
        PutAsync<RestaurantDto>($"api/restaurants/{id}", dto);

    public Task DeactivateRestaurantAsync(int id) => DeleteAsync($"api/restaurants/{id}");

    public Task<IReadOnlyList<CategorieDto>> GetCategoriesAsync() =>
        GetAsync<IReadOnlyList<CategorieDto>>("api/categories");

    public Task<CategorieDto> GetCategorieAsync(int id) =>
        GetAsync<CategorieDto>($"api/categories/{id}");

    public Task<CategorieDto> CreateCategorieAsync(CategorieCreateDto dto) =>
        PostAsync<CategorieDto>("api/categories", dto);

    public Task<CategorieDto> UpdateCategorieAsync(int id, CategorieUpdateDto dto) =>
        PutAsync<CategorieDto>($"api/categories/{id}", dto);

    public Task DeleteCategorieAsync(int id) => DeleteAsync($"api/categories/{id}");

    public Task<PagedResult<ProduitDto>> GetProduitsAsync(ProduitQueryDto query) =>
        GetAsync<PagedResult<ProduitDto>>("api/produits" + ConstruireQuery(
            ("Search", query.Search), ("CategorieId", query.CategorieId), ("RestaurantId", query.RestaurantId),
            ("PrixMin", query.PrixMin), ("PrixMax", query.PrixMax), ("IsAvailable", query.IsAvailable),
            ("Sort", query.Sort), ("Page", query.Page), ("PageSize", query.PageSize)));

    public Task<ProduitDto> GetProduitAsync(int id) =>
        GetAsync<ProduitDto>($"api/produits/{id}");

    public Task<ProduitDto> CreateProduitAsync(ProduitCreateDto dto) =>
        PostAsync<ProduitDto>("api/produits", dto);

    public Task<ProduitDto> UpdateProduitAsync(int id, ProduitUpdateDto dto) =>
        PutAsync<ProduitDto>($"api/produits/{id}", dto);

    public Task DeactivateProduitAsync(int id) => DeleteAsync($"api/produits/{id}");

    public Task<CommandeDto> CreateCommandeAsync(CommandeCreateDto dto) =>
        PostAsync<CommandeDto>("api/commandes", dto);

    public Task<IReadOnlyList<CommandeDto>> GetMyCommandesAsync() =>
        GetAsync<IReadOnlyList<CommandeDto>>("api/commandes/moi");

    public Task<IReadOnlyList<CommandeDto>> GetRestaurantCommandesAsync() =>
        GetAsync<IReadOnlyList<CommandeDto>>("api/commandes/restaurant");

    public Task<RestaurantStatsDto> GetRestaurantStatsAsync() =>
        GetAsync<RestaurantStatsDto>("api/commandes/statistiques");

    public Task<PagedResult<CommandeDto>> GetAllCommandesAsync(CommandeQueryDto query) =>
        GetAsync<PagedResult<CommandeDto>>("api/commandes" + ConstruireQuery(
            ("Statut", query.Statut), ("RestaurantId", query.RestaurantId),
            ("DateFrom", query.DateFrom), ("DateTo", query.DateTo),
            ("Page", query.Page), ("PageSize", query.PageSize)));

    public Task<CommandeDto> GetCommandeAsync(int id) =>
        GetAsync<CommandeDto>($"api/commandes/{id}");

    public Task<CommandeDto> UpdateStatutAsync(int id, StatutCommande statut) =>
        PutAsync<CommandeDto>($"api/commandes/{id}/statut", new CommandeStatutUpdateDto { Statut = statut });

    public Task<CommandeDto> CancelCommandeAsync(int id) =>
        PostAsync<CommandeDto>($"api/commandes/{id}/annuler", new { });

    public Task<PaiementDto> CreatePaiementAsync(PaiementCreateDto dto) =>
        PostAsync<PaiementDto>("api/paiements", dto);

    public Task<PaiementDto> GetPaiementAsync(int commandeId) =>
        GetAsync<PaiementDto>($"api/paiements/{commandeId}");

    public Task<IReadOnlyList<UtilisateurDto>> GetUtilisateursAsync() =>
        GetAsync<IReadOnlyList<UtilisateurDto>>("api/admin/utilisateurs");

    public Task<UtilisateurDto> ChangeRoleAsync(string id, string role) =>
        PutAsync<UtilisateurDto>($"api/admin/utilisateurs/{Uri.EscapeDataString(id)}/role",
            new ChangerRoleDto { Role = role });

    public Task<UtilisateurDto> SetActivationAsync(string id, bool isActive) =>
        PutAsync<UtilisateurDto>($"api/admin/utilisateurs/{Uri.EscapeDataString(id)}/activation",
            new ActivationDto { IsActive = isActive });

    public Task<PlatformStatsDto> GetPlatformStatsAsync() =>
        GetAsync<PlatformStatsDto>("api/admin/statistiques");

    private async Task<T> GetAsync<T>(string url)
    {
        using var response = await SendAsync(HttpMethod.Get, url);
        await EnsureSuccessAsync(response);
        return await LireJsonAsync<T>(response);
    }

    private async Task<T> PostAsync<T>(string url, object body, bool authentifie = true)
    {
        using var response = await SendAsync(HttpMethod.Post, url, body, authentifie);
        await EnsureSuccessAsync(response);
        return await LireJsonAsync<T>(response);
    }

    private async Task<T> PutAsync<T>(string url, object body)
    {
        using var response = await SendAsync(HttpMethod.Put, url, body);
        await EnsureSuccessAsync(response);
        return await LireJsonAsync<T>(response);
    }

    private async Task DeleteAsync(string url)
    {
        using var response = await SendAsync(HttpMethod.Delete, url);
        await EnsureSuccessAsync(response);
    }

    private async Task<HttpResponseMessage> SendAsync(HttpMethod method, string url, object? body = null, bool authentifie = true)
    {
        var response = await EnvoyerUneFoisAsync(method, url, body, authentifie);
        if (response.StatusCode != HttpStatusCode.Unauthorized || !authentifie || !PeutRafraichir(url))
        {
            return response;
        }

        response.Dispose();
        await RafraichirApres401Async();
        return await EnvoyerUneFoisAsync(method, url, body, true);
    }

    private async Task<HttpResponseMessage> EnvoyerUneFoisAsync(HttpMethod method, string url, object? body, bool authentifie)
    {
        var api = factory.CreateClient("FoodOrder.Api");
        using var request = new HttpRequestMessage(method, url);
        if (authentifie)
        {
            var accessToken = tokens.GetAccessToken();
            if (!string.IsNullOrWhiteSpace(accessToken))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            }
        }

        if (body is not null)
        {
            request.Content = JsonContent.Create(body);
        }

        return await api.SendAsync(request);
    }

    private async Task RafraichirApres401Async()
    {
        var refreshToken = tokens.GetRefreshToken();
        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            tokens.Clear();
            throw new ApiException(401, "Session expirée. Veuillez vous reconnecter.");
        }

        try
        {
            await RefreshAsync(refreshToken);
        }
        catch (ApiException ex)
        {
            tokens.Clear();
            throw new ApiException(401, string.IsNullOrWhiteSpace(ex.Message)
                ? "Session expirée. Veuillez vous reconnecter."
                : ex.Message);
        }
        catch (Exception)
        {
            tokens.Clear();
            throw new ApiException(401, "Session expirée. Veuillez vous reconnecter.");
        }
    }

    private static bool PeutRafraichir(string url) =>
        !url.StartsWith("api/auth/inscription", StringComparison.OrdinalIgnoreCase) &&
        !url.StartsWith("api/auth/connexion", StringComparison.OrdinalIgnoreCase) &&
        !url.StartsWith("api/auth/deconnexion", StringComparison.OrdinalIgnoreCase) &&
        !url.StartsWith(RefreshPath, StringComparison.OrdinalIgnoreCase);

    private static async Task<T> LireJsonAsync<T>(HttpResponseMessage response) =>
        await response.Content.ReadFromJsonAsync<T>()
        ?? throw new ApiException(500, "Réponse API vide.");

    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var contenu = await response.Content.ReadAsStringAsync();
        var message = $"Erreur {(int)response.StatusCode}.";
        if (!string.IsNullOrWhiteSpace(contenu))
        {
            try
            {
                using var document = JsonDocument.Parse(contenu);
                var racine = document.RootElement;
                if (racine.ValueKind == JsonValueKind.Object)
                {
                    var detail = LireChaine(racine, "detail") ?? LireChaine(racine, "title");
                    if (string.IsNullOrWhiteSpace(detail) && racine.TryGetProperty("errors", out var erreurs))
                    {
                        var messages = new List<string>();
                        AplatirErreurs(erreurs, messages);
                        detail = string.Join(" ; ", messages.Where(m => !string.IsNullOrWhiteSpace(m)));
                    }

                    if (!string.IsNullOrWhiteSpace(detail))
                    {
                        message = detail;
                    }
                }
            }
            catch (JsonException)
            {
                message = contenu.Length <= 500 ? contenu : contenu[..500];
            }
        }

        throw new ApiException((int)response.StatusCode, message);
    }

    private static string? LireChaine(JsonElement element, string nom) =>
        element.TryGetProperty(nom, out var valeur) && valeur.ValueKind == JsonValueKind.String
            ? valeur.GetString()
            : null;

    private static void AplatirErreurs(JsonElement element, List<string> messages)
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.Object:
                foreach (var propriété in element.EnumerateObject())
                {
                    AplatirErreurs(propriété.Value, messages);
                }
                break;
            case JsonValueKind.Array:
                foreach (var valeur in element.EnumerateArray())
                {
                    AplatirErreurs(valeur, messages);
                }
                break;
            case JsonValueKind.String:
                var texte = element.GetString();
                if (!string.IsNullOrWhiteSpace(texte))
                {
                    messages.Add(texte);
                }
                break;
            case JsonValueKind.Number:
            case JsonValueKind.True:
            case JsonValueKind.False:
                messages.Add(element.ToString());
                break;
        }
    }

    private static string ConstruireQuery(params (string Key, object? Value)[] paires)
    {
        var parties = new List<string>();
        foreach (var (cle, valeur) in paires)
        {
            if (valeur is null)
            {
                continue;
            }

            var texte = valeur switch
            {
                bool booleen => booleen ? "true" : "false",
                DateTime date => date.ToString("o", CultureInfo.InvariantCulture),
                IFormattable formattable => formattable.ToString(null, CultureInfo.InvariantCulture),
                _ => valeur.ToString()
            };

            if (!string.IsNullOrWhiteSpace(texte))
            {
                parties.Add($"{Uri.EscapeDataString(cle)}={Uri.EscapeDataString(texte)}");
            }
        }

        return parties.Count == 0 ? string.Empty : "?" + string.Join("&", parties);
    }
}
