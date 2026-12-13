using System.Security.Claims;
using FoodOrder.Shared;
using FoodOrder.Web.Services;
using FoodOrder.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodOrder.Web.Controllers;

[Authorize(Roles = "RestaurantManager,Admin")]
public sealed class ManagerController(IApiClient api) : Controller
{
    private bool EstAdmin => User.IsInRole("Admin");

    private string? MonId => User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

    [HttpGet("/manager/dashboard")]
    public async Task<IActionResult> Dashboard()
    {
        var modele = new ManagerDashboardViewModel(null, []);
        try
        {
            var statistiques = await api.GetRestaurantStatsAsync();
            var commandes = await api.GetRestaurantCommandesAsync();
            modele = new ManagerDashboardViewModel(statistiques, commandes);
        }
        catch (ApiException ex)
        {
            TempData["Erreur"] = ex.Message;
        }

        return View(modele);
    }

    [HttpGet("/manager/products")]
    public async Task<IActionResult> Products(int? edition, int? filtreRestaurantId)
    {
        return View(await ChargerProduitsAsync(edition, null, filtreRestaurantId));
    }

    [HttpPost("/manager/products")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateProduct(ProduitCreateDto formulaire)
    {
        if (!ModelState.IsValid)
        {
            return View(await ChargerProduitsAsync(null, formulaire));
        }

        try
        {
            await api.CreateProduitAsync(formulaire);
            TempData["Succes"] = "Produit créé.";
            return Redirect("/manager/products");
        }
        catch (ApiException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(await ChargerProduitsAsync(null, formulaire));
        }
    }

    [HttpPost("/manager/products/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateProduct(int id, ProduitCreateDto formulaire)
    {
        if (!ModelState.IsValid)
        {
            return View(await ChargerProduitsAsync(id, formulaire));
        }

        try
        {
            await api.UpdateProduitAsync(id, CopierProduit(formulaire));
            TempData["Succes"] = "Produit mis à jour.";
            return Redirect("/manager/products");
        }
        catch (ApiException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(await ChargerProduitsAsync(id, formulaire));
        }
    }

    [HttpPost("/manager/products/{id:int}/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        try
        {
            await api.DeactivateProduitAsync(id);
            TempData["Succes"] = "Produit retiré.";
        }
        catch (ApiException ex)
        {
            TempData["Erreur"] = ex.Message;
        }

        return Redirect("/manager/products");
    }

    [HttpGet("/manager/restaurants")]
    public async Task<IActionResult> Restaurants(int? edition)
    {
        return View(await ChargerRestaurantsAsync(edition));
    }

    [HttpPost("/manager/restaurants")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateRestaurant(RestaurantCreateDto formulaire)
    {
        var donnees = CopierRestaurant(formulaire, true);
        if (!ModelState.IsValid)
        {
            return View(await ChargerRestaurantsAsync(null, donnees));
        }

        try
        {
            await api.CreateRestaurantAsync(formulaire);
            TempData["Succes"] = "Restaurant créé.";
            return Redirect("/manager/restaurants");
        }
        catch (ApiException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(await ChargerRestaurantsAsync(null, donnees));
        }
    }

    [HttpPost("/manager/restaurants/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateRestaurant(int id, RestaurantUpdateDto formulaire)
    {
        if (!ModelState.IsValid)
        {
            return View(await ChargerRestaurantsAsync(id, formulaire));
        }

        try
        {
            await api.UpdateRestaurantAsync(id, formulaire);
            TempData["Succes"] = "Restaurant mis à jour.";
            return Redirect("/manager/restaurants");
        }
        catch (ApiException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(await ChargerRestaurantsAsync(id, formulaire));
        }
    }

    [HttpPost("/manager/restaurants/{id:int}/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteRestaurant(int id)
    {
        try
        {
            await api.DeactivateRestaurantAsync(id);
            TempData["Succes"] = "Restaurant désactivé.";
        }
        catch (ApiException ex)
        {
            TempData["Erreur"] = ex.Message;
        }

        return Redirect("/manager/restaurants");
    }

    [HttpGet("/manager/orders")]
    public Task<IActionResult> Orders(
        StatutCommande? statut,
        DateTime? dateFrom,
        DateTime? dateTo,
        int page = 1,
        int pageSize = 100) =>
        ChargerCommandesAsync(false, statut, dateFrom, dateTo, page, pageSize);

    [HttpGet("/manager/history")]
    public Task<IActionResult> History(
        StatutCommande? statut,
        DateTime? dateFrom,
        DateTime? dateTo,
        int page = 1,
        int pageSize = 100) =>
        ChargerCommandesAsync(true, statut, dateFrom, dateTo, page, pageSize);

    [HttpPost("/manager/orders/{id:int}/statut")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateOrderStatus(int id, StatutCommande statut)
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

        return Redirect("/manager/orders");
    }

    private async Task<IActionResult> ChargerCommandesAsync(
        bool historique,
        StatutCommande? statut,
        DateTime? dateFrom,
        DateTime? dateTo,
        int page,
        int pageSize)
    {
        var modele = new OrdersManageViewModel
        {
            Statut = statut,
            DateFrom = dateFrom,
            DateTo = dateTo,
            Page = Math.Max(page, 1),
            PageSize = Math.Clamp(pageSize, 1, 100),
            EstHistorique = historique,
            Titre = historique ? "Historique des commandes" : "Commandes à gérer"
        };

        try
        {
            var commandes = (await api.GetRestaurantCommandesAsync()).AsEnumerable();
            commandes = historique
                ? commandes.Where(commande => commande.Statut.EstFinal())
                : commandes.Where(commande => !commande.Statut.EstFinal());
            if (statut is { } valeur)
            {
                commandes = commandes.Where(commande => commande.Statut == valeur);
            }

            if (dateFrom is { } debut)
            {
                commandes = commandes.Where(commande => commande.DateCommande >= debut);
            }

            if (dateTo is { } fin)
            {
                commandes = commandes.Where(commande => commande.DateCommande <= fin);
            }

            var liste = commandes.ToList();
            modele.TotalCount = liste.Count;
            modele.Commandes = liste
                .Skip((modele.Page - 1) * modele.PageSize)
                .Take(modele.PageSize)
                .ToList();
            modele.TotalPages = modele.PageSize == 0 ? 0 : (int)Math.Ceiling(liste.Count / (double)modele.PageSize);
        }
        catch (ApiException ex)
        {
            TempData["Erreur"] = ex.Message;
        }

        return View("~/Views/Orders/Manage.cshtml", modele);
    }

    private async Task<ManagerProductsViewModel> ChargerProduitsAsync(
        int? edition,
        ProduitCreateDto? formulaire,
        int? filtreRestaurantId = null)
    {
        var modele = new ManagerProductsViewModel
        {
            EstAdmin = EstAdmin,
            EditionId = edition,
            FiltreRestaurantId = filtreRestaurantId,
            Formulaire = formulaire ?? new ProduitCreateDto { TempsPreparationMinutes = 15 }
        };

        try
        {
            var restaurants = (await api.GetRestaurantsAsync(new RestaurantQueryDto(null, null, null, 1, 100))).Items;
            if (!EstAdmin)
            {
                restaurants = restaurants.Where(r => r.ManagerId == MonId).ToList();
            }

            var categories = await api.GetCategoriesAsync();
            modele.Restaurants = restaurants;
            modele.Categories = categories;
            if (formulaire is null)
            {
                if (restaurants.Count > 0)
                {
                    modele.Formulaire.RestaurantId = restaurants[0].Id;
                }

                if (categories.Count > 0)
                {
                    modele.Formulaire.CategorieId = categories[0].Id;
                }

                if (edition is { } id)
                {
                    var produit = await api.GetProduitAsync(id);
                    modele.Formulaire = new ProduitCreateDto
                    {
                        Nom = produit.Nom,
                        Description = produit.Description,
                        Prix = produit.Prix,
                        ImageUrl = produit.ImageUrl,
                        IsAvailable = produit.IsAvailable,
                        TempsPreparationMinutes = produit.TempsPreparationMinutes,
                        RestaurantId = produit.RestaurantId,
                        CategorieId = produit.CategorieId
                    };
                }
            }

            var resultat = await api.GetProduitsAsync(
                new ProduitQueryDto(null, null, filtreRestaurantId, null, null, null, null, 1, 100));
            var produits = resultat.Items.AsEnumerable();
            if (!EstAdmin)
            {
                var ids = restaurants.Select(r => r.Id).ToHashSet();
                produits = produits.Where(p => ids.Contains(p.RestaurantId));
            }

            modele.Produits = produits.ToList();
        }
        catch (ApiException ex)
        {
            TempData["Erreur"] = ex.Message;
        }

        return modele;
    }

    private async Task<ManagerRestaurantsViewModel> ChargerRestaurantsAsync(
        int? edition,
        RestaurantUpdateDto? formulaire = null)
    {
        var modele = new ManagerRestaurantsViewModel
        {
            EstAdmin = EstAdmin,
            EditionId = edition,
            Formulaire = formulaire ?? new RestaurantUpdateDto { IsActive = true }
        };

        try
        {
            var restaurants = (await api.GetRestaurantsAsync(new RestaurantQueryDto(null, null, null, 1, 100))).Items;
            if (!EstAdmin)
            {
                restaurants = restaurants.Where(r => r.ManagerId == MonId).ToList();
            }

            modele.Restaurants = restaurants;
            if (edition is { } id && formulaire is null)
            {
                var restaurant = restaurants.FirstOrDefault(r => r.Id == id);
                if (restaurant is not null)
                {
                    modele.Formulaire = new RestaurantUpdateDto
                    {
                        Nom = restaurant.Nom,
                        Description = restaurant.Description,
                        Adresse = restaurant.Adresse,
                        Ville = restaurant.Ville,
                        Telephone = restaurant.Telephone,
                        ImageUrl = restaurant.ImageUrl,
                        IsActive = restaurant.IsActive
                    };
                }
            }
        }
        catch (ApiException ex)
        {
            TempData["Erreur"] = ex.Message;
        }

        return modele;
    }

    private static ProduitUpdateDto CopierProduit(ProduitCreateDto source) => new()
    {
        Nom = source.Nom,
        Description = source.Description,
        Prix = source.Prix,
        ImageUrl = source.ImageUrl,
        IsAvailable = source.IsAvailable,
        TempsPreparationMinutes = source.TempsPreparationMinutes,
        RestaurantId = source.RestaurantId,
        CategorieId = source.CategorieId
    };

    private static RestaurantUpdateDto CopierRestaurant(RestaurantCreateDto source, bool actif) => new()
    {
        Nom = source.Nom,
        Description = source.Description,
        Adresse = source.Adresse,
        Ville = source.Ville,
        Telephone = source.Telephone,
        ImageUrl = source.ImageUrl,
        IsActive = actif
    };
}
