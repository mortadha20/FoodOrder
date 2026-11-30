using FoodOrder.Shared;
using FoodOrder.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodOrder.Web.Controllers;

[Route("produit")]
public sealed class ProductsController(IApiClient api, ISessionCart cart) : Controller
{
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        try
        {
            return View(await api.GetProduitAsync(id));
        }
        catch (ApiException ex) when (ex.StatusCode == 404)
        {
            return NotFound();
        }
        catch (ApiException ex)
        {
            TempData["Erreur"] = ex.Message;
            return Redirect("/menu");
        }
    }

    [HttpPost("{id:int}/ajouter")]
    [Authorize(Roles = "Client,RestaurantManager,Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ajouter(int id, int quantite = 1, string? returnUrl = null)
    {
        try
        {
            var produit = await api.GetProduitAsync(id);
            cart.Add(produit, quantite);
            TempData["Succes"] = "Produit ajouté au panier.";
        }
        catch (ApiException ex)
        {
            TempData["Erreur"] = ex.Message;
        }
        catch (InvalidOperationException ex)
        {
            TempData["Erreur"] = ex.Message;
        }

        return Url.IsLocalUrl(returnUrl) ? Redirect(returnUrl!) : Redirect("/cart");
    }
}
