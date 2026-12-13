using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using FoodOrder.Shared;

namespace FoodOrder.Api.Data.Entities;

public sealed class Commande
{
    public int Id { get; set; }
    public string UtilisateurId { get; set; } = string.Empty;
    public Utilisateur Utilisateur { get; set; } = null!;
    public int RestaurantId { get; set; }
    public Restaurant Restaurant { get; set; } = null!;
    public DateTime DateCommande { get; set; }
    public decimal MontantTotal { get; set; }
    public string AdresseLivraison { get; set; } = string.Empty;
    public string TelephoneLivraison { get; set; } = string.Empty;
    [ConcurrencyCheck]
    public StatutCommande Statut { get; set; }
    public string? Notes { get; set; }
    public DateTime DateLivraisonEstimee { get; set; }
    public ICollection<LigneCommande> Lignes { get; set; } = [];
    public Paiement? Paiement { get; set; }
}

public sealed class LigneCommande
{
    public int Id { get; set; }
    public int CommandeId { get; set; }
    public Commande Commande { get; set; } = null!;
    public int ProduitId { get; set; }
    public Produit Produit { get; set; } = null!;
    public int Quantite { get; set; }
    public decimal PrixUnitaire { get; set; }

    [NotMapped]
    public decimal SousTotal => Quantite * PrixUnitaire;
}
