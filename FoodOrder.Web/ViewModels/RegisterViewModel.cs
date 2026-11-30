using System.ComponentModel.DataAnnotations;

namespace FoodOrder.Web.ViewModels;

public sealed class RegisterViewModel
{
    [Required, MaxLength(100)]
    public string Nom { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Prenom { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^(?=.*[A-Z])(?=.*\d).{8,}$",
        ErrorMessage = "Le mot de passe doit contenir au moins 8 caractères, une majuscule et un chiffre.")]
    public string MotDePasse { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }
}
