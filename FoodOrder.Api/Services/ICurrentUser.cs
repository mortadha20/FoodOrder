namespace FoodOrder.Api.Services;

public interface ICurrentUser
{
    string? UserId { get; }
    bool IsInRole(string role);
}
