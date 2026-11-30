using FoodOrder.Shared;
using FoodOrder.Web.Services;
using FoodOrder.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace FoodOrder.Web.Controllers;

[Route("/")]
public sealed class HomeController(IApiClient api) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        try
        {
            var restaurants = await api.GetRestaurantsAsync(new RestaurantQueryDto(null, null, null, 1, 6));
            var produits = await api.GetProduitsAsync(new ProduitQueryDto(null, null, null, null, null, true, null, 1, 8));
            var categories = await api.GetCategoriesAsync();
            return View(new HomeViewModel(
                restaurants.Items,
                produits.Items,
                categories,
                restaurants.TotalCount,
                produits.TotalCount));
        }
        catch (ApiException ex)
        {
            TempData["Erreur"] = ex.Message;
            return View(new HomeViewModel([], [], [], 0, 0));
        }
    }
}
