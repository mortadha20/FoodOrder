using FoodOrder.Shared;

namespace FoodOrder.Web.ViewModels;

public sealed class ManagerRestaurantsViewModel
{
    public IReadOnlyList<RestaurantDto> Restaurants { get; set; } = [];

    public RestaurantUpdateDto Formulaire { get; set; } = new();

    public int? EditionId { get; set; }

    public bool EstAdmin { get; set; }
}
