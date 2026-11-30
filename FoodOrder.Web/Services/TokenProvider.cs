using Microsoft.AspNetCore.Http;

namespace FoodOrder.Web.Services;

public sealed class TokenProvider(IHttpContextAccessor accessor) : ITokenProvider
{
    private const string AccessCookie = "FoodOrder.AccessToken";
    private const string RefreshCookie = "FoodOrder.RefreshToken";

    private string? _accessToken;
    private string? _refreshToken;
    private bool _loaded;

    public string? GetAccessToken() => LireJetons().Access;

    public string? GetRefreshToken() => LireJetons().Refresh;

    public void SetTokens(string access, string refresh)
    {
        _accessToken = access;
        _refreshToken = refresh;
        _loaded = true;

        var response = accessor.HttpContext?.Response;
        if (response is null)
        {
            return;
        }

        var options = CreerOptions();
        response.Cookies.Append(AccessCookie, access, options);
        response.Cookies.Append(RefreshCookie, refresh, options);
    }

    public void Clear()
    {
        _accessToken = null;
        _refreshToken = null;
        _loaded = true;

        var response = accessor.HttpContext?.Response;
        if (response is null)
        {
            return;
        }

        var options = CreerOptions();
        response.Cookies.Delete(AccessCookie, options);
        response.Cookies.Delete(RefreshCookie, options);
    }

    private (string? Access, string? Refresh) LireJetons()
    {
        if (_loaded)
        {
            return (_accessToken, _refreshToken);
        }

        var request = accessor.HttpContext?.Request;
        _accessToken = request?.Cookies[AccessCookie];
        _refreshToken = request?.Cookies[RefreshCookie];
        _loaded = true;
        return (_accessToken, _refreshToken);
    }

    private static CookieOptions CreerOptions() => new()
    {
        HttpOnly = true,
        SameSite = SameSiteMode.Lax,
        Secure = false,
        Path = "/",
        Expires = DateTimeOffset.UtcNow.AddHours(8)
    };
}
