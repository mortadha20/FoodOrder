using FoodOrder.Shared;

namespace FoodOrder.Web.ViewModels;

public sealed record ManagerDashboardViewModel(
    RestaurantStatsDto? Stats,
    IReadOnlyList<CommandeDto> Commandes);
