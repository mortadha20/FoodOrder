using System.Globalization;
using FoodOrder.Shared;

namespace FoodOrder.Web.ViewModels;

public static class Affichage
{
    private static readonly CultureInfo Culture = CultureInfo.GetCultureInfo("fr-TN");

    public static string Prix(decimal valeur) => valeur.ToString("0.00", Culture) + " DT";

    public static string Date(DateTime valeur) => valeur.ToString("dd/MM/yyyy HH:mm", Culture);

    public static string DateCourte(DateTime valeur) => valeur.ToString("dd/MM/yyyy", Culture);

    public static string Statut(StatutCommande statut) => statut switch
    {
        StatutCommande.EnAttente => "En attente",
        StatutCommande.Acceptee => "Acceptée",
        StatutCommande.Refusee => "Refusée",
        StatutCommande.EnPreparation => "En préparation",
        StatutCommande.Prete => "Prête",
        StatutCommande.EnLivraison => "En livraison",
        StatutCommande.Livree => "Livrée",
        StatutCommande.Annulee => "Annulée",
        _ => statut.ToString()
    };

    public static string StatutClasse(StatutCommande statut) =>
        "status-" + statut.ToString().ToLowerInvariant();

    public static string StatutPaiement(StatutPaiement statut) => statut switch
    {
        FoodOrder.Shared.StatutPaiement.EnAttente => "En attente",
        FoodOrder.Shared.StatutPaiement.Reussi => "Réussi",
        FoodOrder.Shared.StatutPaiement.Echoue => "Échoué",
        FoodOrder.Shared.StatutPaiement.Rembourse => "Remboursé",
        _ => statut.ToString()
    };
}
