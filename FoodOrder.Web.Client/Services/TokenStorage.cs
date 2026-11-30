using System.Text.Json;
using FoodOrder.Shared;
using Microsoft.JSInterop;

namespace FoodOrder.Web.Client.Services;

public sealed record StoredTokens(string AccessToken, string RefreshToken, DateTime ExpiresAt);

public interface ITokenStorage
{
    Task<StoredTokens?> GetAsync();
    Task<string?> GetRefreshTokenAsync();
    Task SetAsync(AuthResponseDto response);
    Task SetAsync(string accessToken, string refreshToken, int expiresIn);
    Task ClearAsync();
}

public sealed class TokenStorage(IJSRuntime js) : ITokenStorage
{
    private const string Key = "foodorder.tokens";

    public async Task<StoredTokens?> GetAsync()
    {
        try
        {
            var json = await js.InvokeAsync<string?>("sessionStorage.getItem", Key);
            return string.IsNullOrWhiteSpace(json)
                ? null
                : JsonSerializer.Deserialize<StoredTokens>(json);
        }
        catch (JSException)
        {
            return null;
        }
    }

    public async Task<string?> GetRefreshTokenAsync() => (await GetAsync())?.RefreshToken;

    public Task SetAsync(AuthResponseDto response) =>
        SetAsync(response.AccessToken, response.RefreshToken, response.ExpiresIn);

    public async Task SetAsync(string accessToken, string refreshToken, int expiresIn)
    {
        var tokens = new StoredTokens(accessToken, refreshToken, DateTime.UtcNow.AddSeconds(expiresIn));
        await js.InvokeVoidAsync("sessionStorage.setItem", Key, JsonSerializer.Serialize(tokens));
    }

    public async Task ClearAsync() =>
        await js.InvokeVoidAsync("sessionStorage.removeItem", Key);
}
