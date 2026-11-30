using System.ComponentModel.DataAnnotations;

namespace FoodOrder.Shared;

public sealed record PaiementDto(
    int Id,
    int CommandeId,
    decimal Montant,
    string MethodePaiement,
    StatutPaiement StatutPaiement,
    DateTime DatePaiement,
    string ReferenceTransaction);

public sealed class PaiementCreateDto
{
    [Range(1, int.MaxValue)]
    public int CommandeId { get; set; }

    [Required, MaxLength(50)]
    public string MethodePaiement { get; set; } = "Carte bancaire simulée";
}
