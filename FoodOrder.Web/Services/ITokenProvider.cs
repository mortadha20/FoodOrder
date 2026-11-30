namespace FoodOrder.Web.Services;

public interface ITokenProvider
{
    string? GetAccessToken();

    string? GetRefreshToken();

    void SetTokens(string access, string refresh);

    void Clear();
}
