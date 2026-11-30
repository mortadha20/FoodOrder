using Microsoft.AspNetCore.Identity;

namespace FoodOrder.Api.Data.Entities;

public sealed class Utilisateur : IdentityUser
{
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public DateTime DateInscription { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<Restaurant> Restaurants { get; set; } = [];
    public ICollection<Commande> Commandes { get; set; } = [];
    public ICollection<RefreshToken> RefreshTokens { get; set; } = [];
}
