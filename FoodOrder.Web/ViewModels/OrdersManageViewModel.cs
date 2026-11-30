using System.ComponentModel.DataAnnotations;
using FoodOrder.Shared;

namespace FoodOrder.Web.ViewModels;

public sealed class OrdersManageViewModel
{
    public StatutCommande? Statut { get; set; }

    public DateTime? DateFrom { get; set; }

    public DateTime? DateTo { get; set; }

    [Range(1, 100)]
    public int Page { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 100;

    public bool EstHistorique { get; set; }

    public bool EstAdmin { get; set; }

    public string Titre { get; set; } = "Commandes à gérer";

    public IReadOnlyList<CommandeDto> Commandes { get; set; } = [];

    public int TotalPages { get; set; }

    public int TotalCount { get; set; }
}
