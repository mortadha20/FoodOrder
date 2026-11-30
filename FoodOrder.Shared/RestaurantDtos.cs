using System.ComponentModel.DataAnnotations;

namespace FoodOrder.Shared;

public sealed record RestaurantDto(
    int Id,
    string Nom,
    string? Description,
    string Adresse,
    string Ville,
    string? Telephone,
    string? ImageUrl,
    bool IsActive,
    DateTime DateCreation,
    string ManagerId,
    string ManagerNom,
    int NombreProduits);

public class RestaurantCreateDto
{
    [Required, MaxLength(120)]
    public string Nom { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Description { get; set; }

    [Required, MaxLength(250)]
    public string Adresse { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string Ville { get; set; } = string.Empty;

    [Phone, MaxLength(30)]
    public string? Telephone { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }
}

public sealed class RestaurantUpdateDto : RestaurantCreateDto
{
    public bool IsActive { get; set; } = true;
}

public readonly record struct RestaurantQueryDto(
    string? Search,
    string? Ville,
    string? Sort,
    [property: Range(1, 100)] int Page = 1,
    [property: Range(1, 100)] int PageSize = 12);
