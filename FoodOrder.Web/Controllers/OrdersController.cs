using FoodOrder.Shared;
using FoodOrder.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodOrder.Web.Controllers;

[Authorize(Roles = "Client,RestaurantManager,Admin")]
public sealed class OrdersController(IApiClient api) : Controller
{
    [HttpGet("/my-orders")]
    public async Task<IActionResult> Mine()
    {
        try
        {
            return View(await api.GetMyCommandesAsync());
        }
        catch (ApiException ex)
        {
            TempData["Erreur"] = ex.Message;
            return View(Array.Empty<CommandeDto>());
        }
    }

    [HttpGet("/commande/{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        try
        {
            return View(await api.GetCommandeAsync(id));
        }
        catch (ApiException ex) when (ex.StatusCode == 404)
        {
            return NotFound();
        }
        catch (ApiException ex)
        {
            TempData["Erreur"] = ex.Message;
            return Redirect("/my-orders");
        }
    }

    [HttpPost("/commande/{id:int}/annuler")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Annuler(int id)
    {
        try
        {
            await api.CancelCommandeAsync(id);
            TempData["Succes"] = "Commande annulée.";
        }
        catch (ApiException ex)
        {
            TempData["Erreur"] = ex.Message;
        }

        return Redirect($"/commande/{id}");
    }

    [HttpPost("/commande/{id:int}/statut")]
    [Authorize(Roles = "RestaurantManager,Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Statut(int id, StatutCommande statut)
    {
        try
        {
            await api.UpdateStatutAsync(id, statut);
            TempData["Succes"] = "Statut de la commande mis à jour.";
        }
        catch (ApiException ex)
        {
            TempData["Erreur"] = ex.Message;
        }

        return Redirect($"/commande/{id}");
    }
}
