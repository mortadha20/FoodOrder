using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using FoodOrder.Shared;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;

namespace FoodOrder.Web.Client.Services;

public sealed class JwtAuthenticationStateProvider(
    ITokenStorage storage,
    IHttpClientFactory httpClientFactory) : AuthenticationStateProvider
{
    private static readonly ClaimsPrincipal Anonymous = new(new ClaimsIdentity());

    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var tokens = await storage.GetAsync();
        if (tokens is null)
            return new AuthenticationState(Anonymous);

        if (tokens.ExpiresAt <= DateTime.UtcNow)
        {
            var refreshed = await TryRefreshAsync(tokens.RefreshToken);
            if (refreshed is null)
            {
                await storage.ClearAsync();
                return new AuthenticationState(Anonymous);
            }
            tokens = await storage.GetAsync() ?? tokens;
        }

        var principal = CreerPrincipal(tokens.AccessToken);
        return new AuthenticationState(principal);
    }

    public async Task MarkUserAsAuthenticatedAsync(AuthResponseDto response)
    {
        await storage.SetAsync(response);
        NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
    }

    public async Task LogoutAsync()
    {
        var refreshToken = await storage.GetRefreshTokenAsync();

        // Passage immédiat en état anonyme : l'UI affiche Connexion/Inscription
        // sans attendre la révocation serveur.
        await storage.ClearAsync();
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(Anonymous)));

        if (!string.IsNullOrWhiteSpace(refreshToken))
        {
            // Best-effort, en arrière-plan : un échec réseau ne doit pas bloquer le logout.
            _ = RevokeRefreshTokenAsync(refreshToken);
        }
    }

    private async Task RevokeRefreshTokenAsync(string refreshToken)
    {
        try
        {
            var client = httpClientFactory.CreateClient("FoodOrder.Api.Raw");
            await client.PostAsJsonAsync("api/auth/deconnexion", new RefreshDto { RefreshToken = refreshToken });
        }
        catch
        {
            // La révocation serveur est best-effort : l'utilisateur local est déjà déconnecté.
        }
    }

    public async Task MarkUserAsLoggedOutAsync()
    {
        await storage.ClearAsync();
        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(Anonymous)));
    }

    private async Task<AuthResponseDto?> TryRefreshAsync(string refreshToken)
    {
        try
        {
            var client = httpClientFactory.CreateClient("FoodOrder.Api.Raw");
            var response = await client.PostAsJsonAsync("api/auth/refresh", new RefreshDto { RefreshToken = refreshToken });
            if (!response.IsSuccessStatusCode)
                return null;

            var auth = await response.Content.ReadFromJsonAsync<AuthResponseDto>();
            if (auth is null)
                return null;

            await storage.SetAsync(auth);
            return auth;
        }
        catch (HttpRequestException)
        {
            return null;
        }
        catch (JSException)
        {
            return null;
        }
    }

    private static ClaimsPrincipal CreerPrincipal(string accessToken)
    {
        try
        {
            var payload = Decode(accessToken.Split('.')[1]);
            using var document = JsonDocument.Parse(payload);
            var root = document.RootElement;
            var claims = new List<Claim>();

            void Ajouter(string claimType, string jsonName)
            {
                if (root.TryGetProperty(jsonName, out var valeur) && valeur.ValueKind == JsonValueKind.String)
                    claims.Add(new Claim(claimType, valeur.GetString() ?? string.Empty));
            }

            Ajouter(ClaimTypes.NameIdentifier, "sub");
            Ajouter(ClaimTypes.Email, "email");
            Ajouter("nom", "nom");
            Ajouter("prenom", "prenom");

            if (root.TryGetProperty("role", out var roles))
            {
                if (roles.ValueKind == JsonValueKind.Array)
                {
                    foreach (var role in roles.EnumerateArray())
                        claims.Add(new Claim(ClaimTypes.Role, role.GetString() ?? string.Empty));
                }
                else if (roles.ValueKind == JsonValueKind.String)
                {
                    claims.Add(new Claim(ClaimTypes.Role, roles.GetString() ?? string.Empty));
                }
            }

            var identite = new ClaimsIdentity(claims, "Bearer", ClaimTypes.Email, ClaimTypes.Role);
            return new ClaimsPrincipal(identite);
        }
        catch
        {
            return Anonymous;
        }
    }

    private static string Decode(string segment)
    {
        var base64 = segment.Replace('-', '+').Replace('_', '/');
        while (base64.Length % 4 != 0)
            base64 += "=";
        return Encoding.UTF8.GetString(Convert.FromBase64String(base64));
    }
}
