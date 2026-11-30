using System.ComponentModel.DataAnnotations;

namespace FoodOrder.Shared;

public sealed record LigneCommandeDto(
    int Id,
    int ProduitId,
    string ProduitNom,
    int Quantite,
    decimal PrixUnitaire,
    decimal SousTotal);

public sealed record CommandeDto(
    int Id,
    string UtilisateurId,
    string ClientNom,
    int RestaurantId,
    string RestaurantNom,
    DateTime DateCommande,
    decimal MontantTotal,
    string AdresseLivraison,
    string TelephoneLivraison,
    StatutCommande Statut,
    string? Notes,
    DateTime DateLivraisonEstimee,
    PaiementDto? Paiement,
    IReadOnlyList<LigneCommandeDto> Lignes);

public sealed class LigneCommandeCreateDto
{
    [Range(1, int.MaxValue)]
    public int ProduitId { get; set; }

    [Range(1, 20)]
    public int Quantite { get; set; }
}

public sealed class CommandeCreateDto
{
    [Range(1, int.MaxValue)]
    public int RestaurantId { get; set; }

    [Required, MinLength(5), MaxLength(250)]
    public string AdresseLivraison { get; set; } = string.Empty;

    [Required, Phone, MaxLength(30)]
    public string TelephoneLivraison { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string? Notes { get; set; }

    [MinLength(1), MaxLength(30)]
    public List<LigneCommandeCreateDto> Lignes { get; set; } = [];
}

public sealed class CommandeStatutUpdateDto
{
    [Required, EnumDataType(typeof(StatutCommande))]
    public StatutCommande Statut { get; set; }
}

public readonly record struct CommandeQueryDto(
    StatutCommande? Statut,
    int? RestaurantId,
    DateTime? DateFrom,
    DateTime? DateTo,
    [property: Range(1, 100)] int Page = 1,
    [property: Range(1, 100)] int PageSize = 20);
