using FoodOrder.Api.Data.Entities;
using FoodOrder.Shared;

namespace FoodOrder.Api.Mapping;

/// <summary>
/// Fournit les méthodes de mapping entre les entités du domaine et les DTOs partagés.
/// </summary>
public static class EntityMapping
{
    public static RestaurantDto ToDto(Restaurant r) => new(
        r.Id, r.Nom, r.Description, r.Adresse, r.Ville, r.Telephone, r.ImageUrl,
        r.IsActive, r.DateCreation, r.ManagerId,
        $"{r.Manager.Prenom} {r.Manager.Nom}".Trim(),
        r.Produits.Count);

    public static CategorieDto ToDto(Categorie c) => new(c.Id, c.Libelle, c.Description, c.ImageUrl);

    public static ProduitDto ToDto(Produit p) => new(
        p.Id, p.Nom, p.Description, p.Prix, p.ImageUrl, p.IsAvailable,
        (int)p.TempsPreparation.TotalMinutes, p.RestaurantId, p.Restaurant.Nom,
        p.CategorieId, p.Categorie.Libelle);

    public static LigneCommandeDto ToDto(LigneCommande l) => new(
        l.Id, l.ProduitId, l.Produit.Nom, l.Quantite, l.PrixUnitaire, l.SousTotal);

    public static PaiementDto? ToDto(Paiement? p) => p is null ? null : new(
        p.Id, p.CommandeId, p.Montant, p.MethodePaiement, p.StatutPaiement,
        p.DatePaiement, p.ReferenceTransaction);

    public static CommandeDto ToDto(Commande c) => new(
        c.Id, c.UtilisateurId, $"{c.Utilisateur.Prenom} {c.Utilisateur.Nom}".Trim(),
        c.RestaurantId, c.Restaurant.Nom, c.DateCommande, c.MontantTotal,
        c.AdresseLivraison, c.TelephoneLivraison, c.Statut, c.Notes,
        c.DateLivraisonEstimee, ToDto(c.Paiement),
        c.Lignes.Select(ToDto).ToArray());
}
