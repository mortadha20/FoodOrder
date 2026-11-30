namespace FoodOrder.Api.Data.Entities;

public sealed class Produit
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Prix { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsAvailable { get; set; } = true;
    public TimeSpan TempsPreparation { get; set; } = TimeSpan.FromMinutes(15);
    public int RestaurantId { get; set; }
    public Restaurant Restaurant { get; set; } = null!;
    public int CategorieId { get; set; }
    public Categorie Categorie { get; set; } = null!;
    public ICollection<LigneCommande> Lignes { get; set; } = [];
}
