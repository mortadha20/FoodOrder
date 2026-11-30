namespace FoodOrder.Api.Data.Entities;

public sealed class RefreshToken
{
    public int Id { get; set; }
    public string TokenHash { get; set; } = string.Empty;
    public string UtilisateurId { get; set; } = string.Empty;
    public DateTime DateExpiration { get; set; }
    public DateTime? DateRevocation { get; set; }
    public DateTime DateCreation { get; set; }
    public Utilisateur Utilisateur { get; set; } = null!;
}
