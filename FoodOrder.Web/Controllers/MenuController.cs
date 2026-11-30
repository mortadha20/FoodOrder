using FoodOrder.Shared;
using FoodOrder.Web.Services;
using FoodOrder.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace FoodOrder.Web.Controllers;

public sealed class MenuController(IApiClient api) : Controller
{
    [HttpGet("/menu")]
    public async Task<IActionResult> Index(
        string? search,
        int? categorieId,
        int? restaurantId,
        decimal? prixMin,
        decimal? prixMax,
        bool? isAvailable,
        string? sort,
        int page = 1,
        int pageSize = 12)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var modele = new MenuViewModel
        {
            Search = search,
            CategorieId = categorieId,
            RestaurantId = restaurantId,
            PrixMin = prixMin,
            PrixMax = prixMax,
            IsAvailable = isAvailable,
            Sort = string.IsNullOrWhiteSpace(sort) ? "nom" : sort,
            Page = page,
            PageSize = pageSize
        };

        try
        {
            var categories = await api.GetCategoriesAsync();
            var restaurants = await api.GetRestaurantsAsync(new RestaurantQueryDto(null, null, null, 1, 100));
            modele.Categories = categories;
            modele.Restaurants = restaurants.Items;
        }
        catch (ApiException ex)
        {
            TempData["Erreur"] = ex.Message;
        }

        try
        {
            var resultat = await api.GetProduitsAsync(new ProduitQueryDto(
                search, categorieId, restaurantId, prixMin, prixMax, isAvailable, modele.Sort, page, pageSize));
            modele.Resultat = resultat;
        }
        catch (ApiException ex)
        {
            TempData["Erreur"] = ex.Message;
        }

        return View(modele);
    }
}
