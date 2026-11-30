using System.ComponentModel.DataAnnotations;

namespace FoodOrder.Web.ViewModels;

public sealed class LoginViewModel
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string MotDePasse { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }
}
