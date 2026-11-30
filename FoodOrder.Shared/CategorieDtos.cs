using System.ComponentModel.DataAnnotations;

namespace FoodOrder.Shared;

public sealed record CategorieDto(int Id, string Libelle, string? Description, string? ImageUrl);

public class CategorieCreateDto
{
    [Required, MaxLength(80)]
    public string Libelle { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    [MaxLength(500)]
    public string? ImageUrl { get; set; }
}

public sealed class CategorieUpdateDto : CategorieCreateDto;
