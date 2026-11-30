using System.ComponentModel.DataAnnotations;

namespace FoodOrder.Shared;

public sealed record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount)
{
    public int TotalPages => PageSize <= 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
}

public sealed class InscriptionDto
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
}

public sealed class ConnexionDto
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string MotDePasse { get; set; } = string.Empty;
}

public sealed class RefreshDto
{
    [Required]
    public string RefreshToken { get; set; } = string.Empty;
}

public sealed class ProfilUpdateDto
{
    [Required, MaxLength(100)]
    public string Nom { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Prenom { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(256)]
    public string Email { get; set; } = string.Empty;
}

public sealed record UtilisateurDto(
    string Id,
    string Email,
    string Nom,
    string Prenom,
    DateTime DateInscription,
    bool IsActive,
    IReadOnlyList<string> Roles);

public sealed record AuthResponseDto(
    string AccessToken,
    string RefreshToken,
    int ExpiresIn,
    UtilisateurDto Utilisateur);

public sealed class ChangerRoleDto
{
    [Required]
    [RegularExpression("^(Client|RestaurantManager|Admin)$",
        ErrorMessage = "Le rôle doit être Client, RestaurantManager ou Admin.")]
    public string Role { get; set; } = string.Empty;
}

public sealed class ActivationDto
{
    public bool IsActive { get; set; }
}
