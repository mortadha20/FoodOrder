using System.ComponentModel.DataAnnotations;
using FoodOrder.Shared;

namespace FoodOrder.Web.ViewModels;

public sealed class MenuViewModel
{
    public string? Search { get; set; }

    public int? CategorieId { get; set; }

    public int? RestaurantId { get; set; }

    public decimal? PrixMin { get; set; }

    public decimal? PrixMax { get; set; }

    public bool? IsAvailable { get; set; } = true;

    public string? Sort { get; set; } = "nom";

    [Range(1, 100)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 12;

    public IReadOnlyList<CategorieDto> Categories { get; set; } = [];

    public IReadOnlyList<RestaurantDto> Restaurants { get; set; } = [];

    public PagedResult<ProduitDto> Resultat { get; set; } =
        new([], 1, 12, 0);
}
