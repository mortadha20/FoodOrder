using System.Text.Json;
using FoodOrder.Shared;
using Microsoft.AspNetCore.Http;

namespace FoodOrder.Web.Services;

public sealed class CartService(IHttpContextAccessor accessor) : ISessionCart
{
    private const string Cle = "foodorder.cart";
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private ISession Session => accessor.HttpContext?.Session
        ?? throw new InvalidOperationException("La session n'est pas disponible.");

    public int Count => GetItems().Sum(item => item.Quantite);

    public decimal Total => GetItems().Sum(item => item.SousTotal);

    public int? RestaurantId => GetItems().FirstOrDefault()?.Produit.RestaurantId;

    public string RestaurantNom => GetItems().FirstOrDefault()?.Produit.RestaurantNom ?? string.Empty;

    public IReadOnlyList<CartItem> GetItems()
    {
        if (!Session.TryGetValue(Cle, out var donnees) || donnees.Length == 0)
        {
            return [];
        }

        try
        {
            return JsonSerializer.Deserialize<List<CartItem>>(donnees, Options) ?? [];
        }
        catch (JsonException)
        {
            return [];
        }
    }

    public void Add(ProduitDto produit, int quantite = 1)
    {
        if (!produit.IsAvailable)
        {
            throw new InvalidOperationException("Ce produit n'est pas disponible.");
        }

        if (quantite <= 0)
        {
            throw new InvalidOperationException("La quantité doit être positive.");
        }

        if (quantite > 20)
        {
            throw new InvalidOperationException("La quantité maximale par produit est 20.");
        }

        if (RestaurantId is { } id && id != produit.RestaurantId)
        {
            throw new InvalidOperationException("Votre panier contient déjà des produits d'un autre restaurant.");
        }

        var items = GetItems().ToList();
        var existant = items.FirstOrDefault(item => item.Produit.Id == produit.Id);
        if (existant is null)
        {
            items.Add(new CartItem(produit, quantite));
        }
        else
        {
            var nouvelleQuantite = existant.Quantite + quantite;
            if (nouvelleQuantite > 20)
            {
                throw new InvalidOperationException("La quantité maximale par produit est 20.");
            }

            items[items.IndexOf(existant)] = existant with { Quantite = nouvelleQuantite };
        }

        Enregistrer(items);
    }

    public void UpdateQuantity(int produitId, int quantite)
    {
        if (quantite <= 0)
        {
            throw new InvalidOperationException("La quantité doit être positive.");
        }

        if (quantite > 20)
        {
            throw new InvalidOperationException("La quantité maximale par produit est 20.");
        }

        var items = GetItems().ToList();
        var existant = items.FirstOrDefault(item => item.Produit.Id == produitId);
        if (existant is null)
        {
            return;
        }

        items[items.IndexOf(existant)] = existant with { Quantite = quantite };
        Enregistrer(items);
    }

    public void Remove(int produitId)
    {
        var items = GetItems().Where(item => item.Produit.Id != produitId).ToList();
        Enregistrer(items);
    }

    public void Clear() => Enregistrer([]);

    private void Enregistrer(IReadOnlyList<CartItem> items) =>
        Session.Set(Cle, JsonSerializer.SerializeToUtf8Bytes(items));
}
