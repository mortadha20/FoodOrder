using FoodOrder.Web.Services;

namespace FoodOrder.Web.ViewModels;

public sealed record CartViewModel(
    IReadOnlyList<CartItem> Articles,
    int Count,
    decimal Total,
    int? RestaurantId,
    string RestaurantNom);
