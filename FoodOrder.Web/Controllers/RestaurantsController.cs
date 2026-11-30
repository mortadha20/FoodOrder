using FoodOrder.Shared;
using FoodOrder.Web.Services;
using FoodOrder.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace FoodOrder.Web.Controllers;

public sealed class RestaurantsController(IApiClient api) : Controller
{
    [HttpGet("/restaurants")]
    public async Task<IActionResult> Index(string? search, string? ville, string? sort, int page = 1, int pageSize = 9)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);
        var modele = new RestaurantListViewModel
        {
            Search = search,
            Ville = ville,
            Sort = string.IsNullOrWhiteSpace(sort) ? "nom" : sort,
            Page = page,
            PageSize = pageSize
        };

        try
        {
            var resultat = await api.GetRestaurantsAsync(
                new RestaurantQueryDto(search, ville, modele.Sort, page, pageSize));
            var villes = resultat.Items
                .Select(r => r.Ville)
                .Where(v => !string.IsNullOrWhiteSpace(v))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Order()
                .ToList();
            if (!string.IsNullOrWhiteSpace(ville) &&
                !villes.Contains(ville, StringComparer.OrdinalIgnoreCase))
            {
                villes.Insert(0, ville);
            }

            modele.Resultat = resultat;
            modele.Villes = villes;
        }
        catch (ApiException ex)
        {
            TempData["Erreur"] = ex.Message;
        }

        return View(modele);
    }

    [HttpGet("/restaurant/{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        try
        {
            var restaurant = await api.GetRestaurantAsync(id);
            IReadOnlyList<ProduitDto> produits = [];
            try
            {
                var resultat = await api.GetProduitsAsync(
                    new ProduitQueryDto(null, null, id, null, null, true, "nom", 1, 100));
                produits = resultat.Items;
            }
            catch (ApiException ex)
            {
                TempData["Erreur"] = ex.Message;
            }

            return View(new RestaurantDetailsViewModel(restaurant, produits));
        }
        catch (ApiException ex) when (ex.StatusCode == 404)
        {
            return NotFound();
        }
        catch (ApiException ex)
        {
            TempData["Erreur"] = ex.Message;
            return Redirect("/restaurants");
        }
    }
}
