using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using FoodOrder.Shared;
using Microsoft.AspNetCore.Components.Authorization;

namespace FoodOrder.Web.Client.Services;

public sealed class AuthMessageHandler(
    ITokenStorage storage,
    IHttpClientFactory httpClientFactory,
    AuthenticationStateProvider authenticationStateProvider) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var tokens = await storage.GetAsync();
        if (tokens is not null && !string.IsNullOrWhiteSpace(tokens.AccessToken))
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokens.AccessToken);

        var response = await base.SendAsync(request, cancellationToken);
        if (response.StatusCode != HttpStatusCode.Unauthorized)
            return response;

        var path = request.RequestUri?.AbsolutePath ?? string.Empty;
        if (path.Contains("/api/auth/", StringComparison.OrdinalIgnoreCase))
            return response;

        var refreshToken = await storage.GetRefreshTokenAsync();
        if (string.IsNullOrWhiteSpace(refreshToken))
            return response;

        var rawClient = httpClientFactory.CreateClient("FoodOrder.Api.Raw");
        var refreshResponse = await rawClient.PostAsJsonAsync(
            "api/auth/refresh",
            new RefreshDto { RefreshToken = refreshToken },
            cancellationToken);

        if (!refreshResponse.IsSuccessStatusCode)
        {
            response.Dispose();
            if (authenticationStateProvider is JwtAuthenticationStateProvider jwt)
                await jwt.MarkUserAsLoggedOutAsync();
            return new HttpResponseMessage(HttpStatusCode.Unauthorized)
            {
                RequestMessage = request
            };
        }

        var auth = await refreshResponse.Content.ReadFromJsonAsync<AuthResponseDto>(cancellationToken);
        if (auth is null)
        {
            response.Dispose();
            return new HttpResponseMessage(HttpStatusCode.Unauthorized) { RequestMessage = request };
        }

        await storage.SetAsync(auth);
        if (authenticationStateProvider is JwtAuthenticationStateProvider provider)
            await provider.MarkUserAsAuthenticatedAsync(auth);

        response.Dispose();
        using var retry = await ClonerAsync(request, cancellationToken);
        retry.Headers.Authorization = new AuthenticationHeaderValue("Bearer", auth.AccessToken);
        return await base.SendAsync(retry, cancellationToken);
    }

    private static async Task<HttpRequestMessage> ClonerAsync(HttpRequestMessage request, CancellationToken ct)
    {
        var copie = new HttpRequestMessage(request.Method, request.RequestUri);
        foreach (var enTete in request.Headers)
            copie.Headers.TryAddWithoutValidation(enTete.Key, enTete.Value);
        if (request.Content is not null)
        {
            var contenu = await request.Content.ReadAsStringAsync(ct);
            copie.Content = new StringContent(contenu, Encoding.UTF8, "application/json");
        }
        return copie;
    }
}
