using System.Security.Claims;
using FoodOrder.Shared;
using FoodOrder.Web.Services;
using FoodOrder.Web.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodOrder.Web.Controllers;

public sealed class AccountController(IApiClient api, ITokenProvider tokens) : Controller
{
    [AllowAnonymous]
    [HttpGet("/login")]
    public IActionResult Login(string? returnUrl) => View(new LoginViewModel { ReturnUrl = returnUrl });

    [AllowAnonymous]
    [HttpPost("/login")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel modele)
    {
        if (!ModelState.IsValid)
        {
            return View(modele);
        }

        try
        {
            var reponse = await api.ConnexionAsync(new ConnexionDto
            {
                Email = modele.Email,
                MotDePasse = modele.MotDePasse
            });
            var utilisateur = await EtablirSessionAsync(reponse);
            return Redirect(CibleApresConnexion(modele.ReturnUrl, utilisateur));
        }
        catch (ApiException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(modele);
        }
    }

    [AllowAnonymous]
    [HttpGet("/register")]
    public IActionResult Register(string? returnUrl) => View(new RegisterViewModel { ReturnUrl = returnUrl });

    [AllowAnonymous]
    [HttpPost("/register")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel modele)
    {
        if (!ModelState.IsValid)
        {
            return View(modele);
        }

        try
        {
            var reponse = await api.InscriptionAsync(new InscriptionDto
            {
                Nom = modele.Nom,
                Prenom = modele.Prenom,
                Email = modele.Email,
                MotDePasse = modele.MotDePasse
            });
            var utilisateur = await EtablirSessionAsync(reponse);
            TempData["Succes"] = "Votre compte a été créé.";
            return Redirect(CibleApresConnexion(modele.ReturnUrl, utilisateur));
        }
        catch (ApiException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(modele);
        }
    }

    [Authorize(Roles = "Client,RestaurantManager,Admin")]
    [HttpPost("/logout")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        var refreshToken = tokens.GetRefreshToken();
        if (!string.IsNullOrWhiteSpace(refreshToken))
        {
            try
            {
                await api.DeconnexionAsync(refreshToken);
            }
            catch (ApiException ex)
            {
                TempData["Erreur"] = ex.Message;
            }
        }

        tokens.Clear();
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        TempData["Succes"] = "Vous êtes déconnecté.";
        return Redirect("/");
    }

    [Authorize(Roles = "Client,RestaurantManager,Admin")]
    [HttpGet("/profile")]
    public async Task<IActionResult> Profile()
    {
        try
        {
            var utilisateur = await api.GetMeAsync();
            return View(new ProfileViewModel
            {
                Nom = utilisateur.Nom,
                Prenom = utilisateur.Prenom,
                Email = utilisateur.Email
            });
        }
        catch (ApiException ex)
        {
            TempData["Erreur"] = ex.Message;
            return View(new ProfileViewModel());
        }
    }

    [Authorize(Roles = "Client,RestaurantManager,Admin")]
    [HttpPost("/profile")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(ProfileViewModel modele)
    {
        if (!ModelState.IsValid)
        {
            return View(modele);
        }

        try
        {
            var utilisateur = await api.UpdateProfileAsync(new ProfilUpdateDto
            {
                Nom = modele.Nom,
                Prenom = modele.Prenom,
                Email = modele.Email
            });
            await ActualiserRevendicationsAsync(utilisateur);
            TempData["Succes"] = "Profil mis à jour.";
            return Redirect("/profile");
        }
        catch (ApiException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(modele);
        }
    }

    private async Task<UtilisateurDto> EtablirSessionAsync(AuthResponseDto reponse)
    {
        tokens.SetTokens(reponse.AccessToken, reponse.RefreshToken);
        UtilisateurDto utilisateur;
        try
        {
            utilisateur = await api.GetMeAsync();
        }
        catch (ApiException)
        {
            utilisateur = reponse.Utilisateur;
        }

        await ActualiserRevendicationsAsync(utilisateur);
        return utilisateur;
    }

    private async Task ActualiserRevendicationsAsync(UtilisateurDto utilisateur)
    {
        var revendications = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, utilisateur.Id),
            new(ClaimTypes.Email, utilisateur.Email),
            new(ClaimTypes.Name, $"{utilisateur.Prenom} {utilisateur.Nom}".Trim())
        };
        revendications.AddRange(utilisateur.Roles.Select(role => new Claim(ClaimTypes.Role, role)));

        var identite = new ClaimsIdentity(revendications, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identite),
            new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8)
            });
    }

    private string CibleApresConnexion(string? returnUrl, UtilisateurDto utilisateur)
    {
        if (Url.IsLocalUrl(returnUrl))
        {
            return returnUrl!;
        }

        if (utilisateur.Roles.Contains("Admin", StringComparer.OrdinalIgnoreCase))
        {
            return "/admin/dashboard";
        }

        if (utilisateur.Roles.Contains("RestaurantManager", StringComparer.OrdinalIgnoreCase))
        {
            return "/manager/dashboard";
        }

        return "/";
    }
}
