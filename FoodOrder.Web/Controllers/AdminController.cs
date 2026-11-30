using System.Security.Claims;
using FoodOrder.Shared;
using FoodOrder.Web.Services;
using FoodOrder.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodOrder.Web.Controllers;

[Authorize(Roles = "Admin")]
public sealed class AdminController(IApiClient api) : Controller
{
    [HttpGet("/admin/dashboard")]
    public async Task<IActionResult> Dashboard()
    {
        PlatformStatsDto? statistiques = null;
        try
        {
            statistiques = await api.GetPlatformStatsAsync();
        }
        catch (ApiException ex)
        {
            TempData["Erreur"] = ex.Message;
        }

        return View(new AdminDashboardViewModel(statistiques));
    }

    [HttpGet("/admin/statistics")]
    public async Task<IActionResult> Statistics()
    {
        PlatformStatsDto? statistiques = null;
        try
        {
            statistiques = await api.GetPlatformStatsAsync();
        }
        catch (ApiException ex)
        {
            TempData["Erreur"] = ex.Message;
        }

        return View(new AdminStatisticsViewModel(statistiques));
    }

    [HttpGet("/admin/users")]
    public async Task<IActionResult> Users()
    {
        IReadOnlyList<UtilisateurDto> utilisateurs = [];
        try
        {
            utilisateurs = await api.GetUtilisateursAsync();
        }
        catch (ApiException ex)
        {
            TempData["Erreur"] = ex.Message;
        }

        return View(new AdminUsersViewModel(utilisateurs, User.FindFirst(ClaimTypes.NameIdentifier)?.Value));
    }

    [HttpPost("/admin/users/{id}/role")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeUserRole(string id, ChangerRoleDto modele)
    {
        if (!ModelState.IsValid)
        {
            TempData["Erreur"] = "Rôle invalide.";
            return Redirect("/admin/users");
        }

        try
        {
            await api.ChangeRoleAsync(id, modele.Role);
            TempData["Succes"] = "Rôle mis à jour.";
        }
        catch (ApiException ex)
        {
            TempData["Erreur"] = ex.Message;
        }

        return Redirect("/admin/users");
    }

    [HttpPost("/admin/users/{id}/activation")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeUserActivation(string id, ActivationDto modele)
    {
        try
        {
            await api.SetActivationAsync(id, modele.IsActive);
            TempData["Succes"] = "Statut du compte mis à jour.";
        }
        catch (ApiException ex)
        {
            TempData["Erreur"] = ex.Message;
        }

        return Redirect("/admin/users");
    }

    [HttpGet("/admin/categories")]
    public async Task<IActionResult> Categories(int? edition)
    {
        return View(await ChargerCategoriesAsync(edition));
    }

    [HttpPost("/admin/categories")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateCategory(CategorieCreateDto formulaire)
    {
        if (!ModelState.IsValid)
        {
            return View(await ChargerCategoriesAsync(null, formulaire));
        }

        try
        {
            await api.CreateCategorieAsync(formulaire);
            TempData["Succes"] = "Catégorie créée.";
            return Redirect("/admin/categories");
        }
        catch (ApiException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(await ChargerCategoriesAsync(null, formulaire));
        }
    }

    [HttpPost("/admin/categories/{id:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateCategory(int id, CategorieUpdateDto formulaire)
    {
        if (!ModelState.IsValid)
        {
            return View(await ChargerCategoriesAsync(id, formulaire));
        }

        try
        {
            await api.UpdateCategorieAsync(id, formulaire);
            TempData["Succes"] = "Catégorie mise à jour.";
            return Redirect("/admin/categories");
        }
        catch (ApiException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(await ChargerCategoriesAsync(id, formulaire));
        }
    }

    [HttpPost("/admin/categories/{id:int}/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        try
        {
            await api.DeleteCategorieAsync(id);
            TempData["Succes"] = "Catégorie supprimée.";
        }
        catch (ApiException ex)
        {
            TempData["Erreur"] = ex.Message;
        }

        return Redirect("/admin/categories");
    }

    [HttpGet("/admin/products")]
    public async Task<IActionResult> Products(int? edition)
    {
        return View(await ChargerProduitsAsync(edition));
    }

    [HttpPost("/admin/products")]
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
            return Redirect("/admin/products");
        }
        catch (ApiException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(await ChargerProduitsAsync(null, formulaire));
        }
    }

    [HttpPost("/admin/products/{id:int}")]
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
            return Redirect("/admin/products");
        }
        catch (ApiException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(await ChargerProduitsAsync(id, formulaire));
        }
    }

    [HttpPost("/admin/products/{id:int}/delete")]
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

        return Redirect("/admin/products");
    }

    [HttpGet("/admin/restaurants")]
    public async Task<IActionResult> Restaurants(int? edition)
    {
        return View(await ChargerRestaurantsAsync(edition));
    }

    [HttpPost("/admin/restaurants")]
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
            return Redirect("/admin/restaurants");
        }
        catch (ApiException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(await ChargerRestaurantsAsync(null, donnees));
        }
    }

    [HttpPost("/admin/restaurants/{id:int}")]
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
            return Redirect("/admin/restaurants");
        }
        catch (ApiException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(await ChargerRestaurantsAsync(id, formulaire));
        }
    }

    [HttpPost("/admin/restaurants/{id:int}/delete")]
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

        return Redirect("/admin/restaurants");
    }

    [HttpGet("/admin/orders")]
    public async Task<IActionResult> Orders(
        StatutCommande? statut,
        DateTime? dateFrom,
        DateTime? dateTo,
        int page = 1,
        int pageSize = 100)
    {
        var modele = new OrdersManageViewModel
        {
            Statut = statut,
            DateFrom = dateFrom,
            DateTo = dateTo,
            Page = Math.Max(page, 1),
            PageSize = Math.Clamp(pageSize, 1, 100),
            EstAdmin = true,
            Titre = "Toutes les commandes"
        };

        try
        {
            var resultat = await api.GetAllCommandesAsync(new CommandeQueryDto(
                statut, null, dateFrom, dateTo, modele.Page, modele.PageSize));
            modele.Commandes = resultat.Items;
            modele.TotalCount = resultat.TotalCount;
            modele.TotalPages = resultat.TotalPages;
        }
        catch (ApiException ex)
        {
            TempData["Erreur"] = ex.Message;
        }

        return View("~/Views/Orders/Manage.cshtml", modele);
    }

    [HttpPost("/admin/orders/{id:int}/statut")]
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

        return Redirect("/admin/orders");
    }

    private async Task<AdminCategoriesViewModel> ChargerCategoriesAsync(int? edition, CategorieCreateDto? formulaire = null)
    {
        var modele = new AdminCategoriesViewModel
        {
            EditionId = edition,
            Formulaire = formulaire ?? new CategorieCreateDto()
        };

        try
        {
            modele.Categories = await api.GetCategoriesAsync();
            if (edition is { } id && formulaire is null)
            {
                var categorie = modele.Categories.FirstOrDefault(c => c.Id == id);
                if (categorie is not null)
                {
                    modele.Formulaire = new CategorieCreateDto
                    {
                        Libelle = categorie.Libelle,
                        Description = categorie.Description,
                        ImageUrl = categorie.ImageUrl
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

    private async Task<AdminProductsViewModel> ChargerProduitsAsync(int? edition, ProduitCreateDto? formulaire = null)
    {
        var modele = new AdminProductsViewModel
        {
            EditionId = edition,
            Formulaire = formulaire ?? new ProduitCreateDto { TempsPreparationMinutes = 15 }
        };

        try
        {
            var restaurants = await api.GetRestaurantsAsync(new RestaurantQueryDto(null, null, null, 1, 100));
            var categories = await api.GetCategoriesAsync();
            var produits = await api.GetProduitsAsync(new ProduitQueryDto(null, null, null, null, null, null, null, 1, 100));
            modele.Restaurants = restaurants.Items;
            modele.Categories = categories;
            modele.Produits = produits.Items;
            if (formulaire is null)
            {
                if (restaurants.Items.Count > 0)
                {
                    modele.Formulaire.RestaurantId = restaurants.Items[0].Id;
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
        }
        catch (ApiException ex)
        {
            TempData["Erreur"] = ex.Message;
        }

        return modele;
    }

    private async Task<AdminRestaurantsViewModel> ChargerRestaurantsAsync(int? edition, RestaurantUpdateDto? formulaire = null)
    {
        var modele = new AdminRestaurantsViewModel
        {
            EditionId = edition,
            Formulaire = formulaire ?? new RestaurantUpdateDto { IsActive = true }
        };

        try
        {
            var restaurants = (await api.GetRestaurantsAsync(new RestaurantQueryDto(null, null, null, 1, 100))).Items;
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
