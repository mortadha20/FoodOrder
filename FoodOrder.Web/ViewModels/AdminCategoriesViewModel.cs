using FoodOrder.Shared;

namespace FoodOrder.Web.ViewModels;

public sealed class AdminCategoriesViewModel
{
    public IReadOnlyList<CategorieDto> Categories { get; set; } = [];

    public CategorieCreateDto Formulaire { get; set; } = new();

    public int? EditionId { get; set; }
}
