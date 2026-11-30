using System.Security.Claims;

namespace FoodOrder.Api.Services;

public sealed class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    public string? UserId => accessor.HttpContext?.User.FindFirstValue("sub");

    public bool IsInRole(string role) => accessor.HttpContext?.User.IsInRole(role) ?? false;
}
