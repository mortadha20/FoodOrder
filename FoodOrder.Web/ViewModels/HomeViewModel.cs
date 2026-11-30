using FoodOrder.Shared;

namespace FoodOrder.Web.ViewModels;

public sealed record HomeViewModel(
    IReadOnlyList<RestaurantDto> Restaurants,
    IReadOnlyList<ProduitDto> Produits,
    IReadOnlyList<CategorieDto> Categories,
    int RestaurantsTotal,
    int ProduitsTotal);
