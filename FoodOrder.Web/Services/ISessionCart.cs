using FoodOrder.Shared;

namespace FoodOrder.Web.Services;

public sealed record CartItem(ProduitDto Produit, int Quantite)
{
    public decimal SousTotal => Produit.Prix * Quantite;
}

public interface ISessionCart
{
    IReadOnlyList<CartItem> GetItems();

    void Add(ProduitDto produit, int quantite = 1);

    void UpdateQuantity(int produitId, int quantite);

    void Remove(int produitId);

    void Clear();

    int Count { get; }

    decimal Total { get; }

    int? RestaurantId { get; }

    string RestaurantNom { get; }
}
