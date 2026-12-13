using System.Text.Json;
using FoodOrder.Shared;
using Microsoft.JSInterop;

namespace FoodOrder.Web.Client.Services;

public sealed record CartItem(ProduitDto Produit, int Quantite)
{
    public decimal SousTotal => Produit.Prix * Quantite;
}

public sealed class CartService(IJSRuntime js)
{
    private const string Key = "foodorder.cart";
    private List<CartItem>? _items;

    public event Action? Changed;

    public int Count => Items.Sum(i => i.Quantite);
    public decimal Total => Items.Sum(i => i.SousTotal);
    public int? RestaurantId => Items.FirstOrDefault()?.Produit.RestaurantId;
    public string RestaurantNom => Items.FirstOrDefault()?.Produit.RestaurantNom ?? string.Empty;

    private List<CartItem> Items => _items ?? [];

    public async Task<IReadOnlyList<CartItem>> GetItemsAsync()
    {
        await EnsureLoadedAsync();
        return Items.AsReadOnly();
    }

    public async Task AddAsync(ProduitDto produit, int quantite = 1)
    {
        if (!produit.IsAvailable)
            throw new InvalidOperationException("Ce produit n'est pas disponible.");
        if (quantite <= 0)
            throw new InvalidOperationException("La quantité doit être positive.");
        if (quantite > 20)
            throw new InvalidOperationException("La quantité maximale par produit est 20.");

        await EnsureLoadedAsync();

        if (RestaurantId is { } id && id != produit.RestaurantId)
            throw new InvalidOperationException("Votre panier contient déjà des produits d'un autre restaurant.");

        var existant = Items.FirstOrDefault(i => i.Produit.Id == produit.Id);
        if (existant is null)
            Items.Add(new CartItem(produit, quantite));
        else
        {
            var nouvelleQuantite = existant.Quantite + quantite;
            if (nouvelleQuantite > 20)
                throw new InvalidOperationException("La quantité maximale par produit est 20.");
            Items[Items.IndexOf(existant)] = existant with { Quantite = nouvelleQuantite };
        }
        await SaveAsync();
    }

    public async Task UpdateQuantityAsync(int produitId, int quantite)
    {
        await EnsureLoadedAsync();
        var existant = Items.FirstOrDefault(i => i.Produit.Id == produitId);
        if (existant is null)
            return;
        if (quantite <= 0)
            Items.Remove(existant);
        else
            Items[Items.IndexOf(existant)] = existant with { Quantite = Math.Min(quantite, 20) };
        await SaveAsync();
    }

    public async Task RemoveAsync(int produitId)
    {
        await EnsureLoadedAsync();
        Items.RemoveAll(i => i.Produit.Id == produitId);
        await SaveAsync();
    }

    public async Task ClearAsync()
    {
        _items = [];
        await js.InvokeVoidAsync("sessionStorage.removeItem", Key);
        Changed?.Invoke();
    }

    private async Task EnsureLoadedAsync()
    {
        if (_items is not null)
            return;
        try
        {
            var json = await js.InvokeAsync<string?>("sessionStorage.getItem", Key);
            _items = string.IsNullOrWhiteSpace(json)
                ? []
                : JsonSerializer.Deserialize<List<CartItem>>(json) ?? [];
        }
        catch (JSException)
        {
            _items = [];
        }
    }

    private async Task SaveAsync()
    {
        await js.InvokeVoidAsync("sessionStorage.setItem", Key, JsonSerializer.Serialize(Items));
        Changed?.Invoke();
    }
}
