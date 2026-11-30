using FoodOrder.Web.Services;
using FoodOrder.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodOrder.Web.Controllers;

[Authorize(Roles = "Client,RestaurantManager,Admin")]
[Route("cart")]
public sealed class CartController(ISessionCart cart) : Controller
{
    [HttpGet("")]
    public IActionResult Index() => View(CreerModele());

    [HttpPost("update")]
    [ValidateAntiForgeryToken]
    public IActionResult Update(int produitId, int quantite)
    {
        try
        {
            cart.UpdateQuantity(produitId, quantite);
            TempData["Succes"] = "Panier mis à jour.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Erreur"] = ex.Message;
        }

        return Redirect("/cart");
    }

    [HttpPost("remove")]
    [ValidateAntiForgeryToken]
    public IActionResult Remove(int produitId)
    {
        cart.Remove(produitId);
        TempData["Succes"] = "Produit retiré du panier.";
        return Redirect("/cart");
    }

    [HttpPost("clear")]
    [ValidateAntiForgeryToken]
    public IActionResult Clear()
    {
        cart.Clear();
        TempData["Succes"] = "Panier vidé.";
        return Redirect("/cart");
    }

    private CartViewModel CreerModele() => new(
        cart.GetItems(),
        cart.Count,
        cart.Total,
        cart.RestaurantId,
        cart.RestaurantNom);
}
