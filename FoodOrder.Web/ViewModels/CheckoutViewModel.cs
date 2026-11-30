using System.ComponentModel.DataAnnotations;
using FoodOrder.Shared;
using FoodOrder.Web.Services;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FoodOrder.Web.ViewModels;

public sealed class CheckoutViewModel
{
    [Range(1, int.MaxValue)]
    public int RestaurantId { get; set; }

    [Required, MinLength(5), MaxLength(250)]
    public string AdresseLivraison { get; set; } = string.Empty;

    [Required, Phone, MaxLength(30)]
    public string TelephoneLivraison { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Notes { get; set; }

    [Required(ErrorMessage = "Choisissez un mode de paiement.")]
    [RegularExpression("^(Carte bancaire simulée|Mobile money simulé|Espèces à la livraison)$")]
    public string MethodePaiement { get; set; } = "Carte bancaire simulée";

    [MinLength(1, ErrorMessage = "Ajoutez au moins un plat au panier.")]
    [MaxLength(30)]
    public List<LigneCommandeCreateDto> Lignes { get; set; } = [];

    [BindNever]
    public IReadOnlyList<CartItem> Articles { get; set; } = [];

    [BindNever]
    public decimal Total { get; set; }

    [BindNever]
    public string RestaurantNom { get; set; } = string.Empty;
}
