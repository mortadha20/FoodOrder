namespace FoodOrder.Shared;

public enum StatutCommande
{
    EnAttente,
    Acceptee,
    Refusee,
    EnPreparation,
    Prete,
    EnLivraison,
    Livree,
    Annulee
}

public enum StatutPaiement
{
    EnAttente,
    Reussi,
    Echoue,
    Rembourse
}

public static class StatutCommandeRules
{
    private static readonly Dictionary<StatutCommande, StatutCommande[]> Transitions = new()
    {
        [StatutCommande.EnAttente] = [StatutCommande.Acceptee, StatutCommande.Refusee, StatutCommande.Annulee],
        [StatutCommande.Acceptee] = [StatutCommande.EnPreparation, StatutCommande.Annulee],
        [StatutCommande.EnPreparation] = [StatutCommande.Prete, StatutCommande.Annulee],
        [StatutCommande.Prete] = [StatutCommande.EnLivraison],
        [StatutCommande.EnLivraison] = [StatutCommande.Livree],
        [StatutCommande.Livree] = [],
        [StatutCommande.Refusee] = [],
        [StatutCommande.Annulee] = []
    };

    public static bool EstFinal(this StatutCommande statut) =>
        statut is StatutCommande.Livree or StatutCommande.Annulee or StatutCommande.Refusee;

    public static bool PeutPasserA(this StatutCommande actuel, StatutCommande nouveau) =>
        Transitions.TryGetValue(actuel, out var suivants) && suivants.Contains(nouveau);

    public static IReadOnlyList<StatutCommande> Suivants(this StatutCommande actuel) =>
        Transitions.TryGetValue(actuel, out var suivants) ? suivants : [];

    public static bool PeutEtreAnnuleeParClient(this StatutCommande statut) => statut == StatutCommande.EnAttente;
}
