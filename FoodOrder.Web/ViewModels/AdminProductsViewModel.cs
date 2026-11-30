using FoodOrder.Shared;

namespace FoodOrder.Web.ViewModels;

public sealed class AdminProductsViewModel
{
    public IReadOnlyList<ProduitDto> Produits { get; set; } = [];

    public IReadOnlyList<RestaurantDto> Restaurants { get; set; } = [];

    public IReadOnlyList<CategorieDto> Categories { get; set; } = [];

    public ProduitCreateDto Formulaire { get; set; } = new();

    public int? EditionId { get; set; }
}
