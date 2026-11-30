namespace FoodOrder.Api.Data.Entities;

public sealed class Categorie
{
    public int Id { get; set; }
    public string Libelle { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public ICollection<Produit> Produits { get; set; } = [];
}
