using System.ComponentModel.DataAnnotations;
using FoodOrder.Shared;

namespace FoodOrder.Web.ViewModels;

public sealed class RestaurantListViewModel
{
    public string? Search { get; set; }

    public string? Ville { get; set; }

    public string? Sort { get; set; } = "nom";

    [Range(1, 100)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 9;

    public IReadOnlyList<string> Villes { get; set; } = [];

    public PagedResult<RestaurantDto> Resultat { get; set; } =
        new([], 1, 9, 0);
}
