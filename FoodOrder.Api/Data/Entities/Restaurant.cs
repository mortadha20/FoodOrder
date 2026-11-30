namespace FoodOrder.Api.Data.Entities;

public sealed class Restaurant
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Adresse { get; set; } = string.Empty;
    public string Ville { get; set; } = string.Empty;
    public string? Telephone { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime DateCreation { get; set; }
    public string ManagerId { get; set; } = string.Empty;
    public Utilisateur Manager { get; set; } = null!;
    public ICollection<Produit> Produits { get; set; } = [];
    public ICollection<Commande> Commandes { get; set; } = [];
}
