namespace FoodOrder.Shared;

public sealed record PlatformStatsDto(
    int Restaurants,
    int Produits,
    int Commandes,
    int Utilisateurs,
    decimal ChiffreAffaires,
    IReadOnlyList<StatutCommandeCountDto> CommandesParStatut);

public sealed record StatutCommandeCountDto(StatutCommande Statut, int Nombre);

public sealed record RestaurantStatsDto(
    int RestaurantId,
    string RestaurantNom,
    int Produits,
    int Commandes,
    decimal ChiffreAffaires,
    int CommandesEnAttente);
