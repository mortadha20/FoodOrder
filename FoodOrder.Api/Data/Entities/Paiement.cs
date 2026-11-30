using FoodOrder.Shared;

namespace FoodOrder.Api.Data.Entities;

public sealed class Paiement
{
    public int Id { get; set; }
    public int CommandeId { get; set; }
    public Commande Commande { get; set; } = null!;
    public decimal Montant { get; set; }
    public string MethodePaiement { get; set; } = string.Empty;
    public StatutPaiement StatutPaiement { get; set; }
    public DateTime DatePaiement { get; set; }
    public string ReferenceTransaction { get; set; } = string.Empty;
}
