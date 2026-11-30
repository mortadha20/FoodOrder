using FoodOrder.Shared;

namespace FoodOrder.Web.ViewModels;

public sealed record AdminUsersViewModel(
    IReadOnlyList<UtilisateurDto> Utilisateurs,
    string? MonId);
