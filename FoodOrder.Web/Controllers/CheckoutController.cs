using FoodOrder.Shared;
using FoodOrder.Web.Services;
using FoodOrder.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodOrder.Web.Controllers;

[Authorize(Roles = "Client,RestaurantManager,Admin")]
[Route("checkout")]
public sealed class CheckoutController(IApiClient api, ISessionCart cart) : Controller
{
    [HttpGet("")]
    public IActionResult Index() => View(ConstruireModele());

    [HttpPost("")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(CheckoutViewModel modele)
    {
        if (!ModelState.IsValid)
        {
            return View(ConstruireModele(modele));
        }

        var articles = cart.GetItems();
        if (articles.Count == 0 || cart.RestaurantId is null)
        {
            ModelState.AddModelError(string.Empty, "Votre panier est vide.");
            return View(ConstruireModele(modele));
        }

        var commande = new CommandeCreateDto
        {
            RestaurantId = cart.RestaurantId.Value,
            AdresseLivraison = modele.AdresseLivraison,
            TelephoneLivraison = modele.TelephoneLivraison,
            Notes = modele.Notes,
            Lignes = articles.Select(article => new LigneCommandeCreateDto
            {
                ProduitId = article.Produit.Id,
                Quantite = article.Quantite
            }).ToList()
        };

        try
        {
            var resultat = await api.CreateCommandeAsync(commande);
            await api.CreatePaiementAsync(new PaiementCreateDto
            {
                CommandeId = resultat.Id,
                MethodePaiement = modele.MethodePaiement
            });
            cart.Clear();
            TempData["Succes"] = "Commande confirmée.";
            return Redirect($"/commande/{resultat.Id}");
        }
        catch (ApiException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(ConstruireModele(modele));
        }
    }

    private CheckoutViewModel ConstruireModele(CheckoutViewModel? source = null)
    {
        var articles = cart.GetItems();
        return new CheckoutViewModel
        {
            RestaurantId = cart.RestaurantId ?? source?.RestaurantId ?? 0,
            AdresseLivraison = source?.AdresseLivraison ?? string.Empty,
            TelephoneLivraison = source?.TelephoneLivraison ?? string.Empty,
            Notes = source?.Notes,
            MethodePaiement = source?.MethodePaiement ?? "Carte bancaire simulée",
            Articles = articles,
            Lignes = articles.Select(article => new LigneCommandeCreateDto
            {
                ProduitId = article.Produit.Id,
                Quantite = article.Quantite
            }).ToList(),
            Total = cart.Total,
            RestaurantNom = cart.RestaurantNom
        };
    }
}
