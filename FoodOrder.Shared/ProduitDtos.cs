using System.ComponentModel.DataAnnotations;

namespace FoodOrder.Shared;

public sealed record ProduitDto(
    int Id,
    string Nom,
    string? Description,
    decimal Prix,
    string? ImageUrl,
    bool IsAvailable,
    int TempsPreparationMinutes,
    int RestaurantId,
    string RestaurantNom,
    int CategorieId,
    string CategorieLibelle);

public class ProduitCreateDto
{
    [Required, MaxLength(120)]
    public string Nom { get; set; } = string.Empty;

    [MaxLength(800)]
    public string? Description { get; set; }

    [PrixPositif]
    public decimal Prix { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }

    public bool IsAvailable { get; set; } = true;

    [Range(1, 480)]
    public int TempsPreparationMinutes { get; set; } = 15;

    [Range(1, int.MaxValue)]
    public int RestaurantId { get; set; }

    [Range(1, int.MaxValue)]
    public int CategorieId { get; set; }
}

public sealed class ProduitUpdateDto : ProduitCreateDto;

public readonly record struct ProduitQueryDto(
    string? Search,
    int? CategorieId,
    int? RestaurantId,
    decimal? PrixMin,
    decimal? PrixMax,
    bool? IsAvailable,
    string? Sort,
    [property: Range(1, 100)] int Page = 1,
    [property: Range(1, 100)] int PageSize = 12);
