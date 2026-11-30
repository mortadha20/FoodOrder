using FoodOrder.Shared;

namespace FoodOrder.Web.ViewModels;

public sealed record RestaurantDetailsViewModel(
    RestaurantDto Restaurant,
    IReadOnlyList<ProduitDto> Produits);
