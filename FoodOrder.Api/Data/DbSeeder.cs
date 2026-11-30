using FoodOrder.Api.Data.Entities;
using FoodOrder.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FoodOrder.Api.Data;

public static class DbSeeder
{
    private static readonly string[] Roles = ["Client", "RestaurantManager", "Admin"];

    private const string RestaurantImage = "https://images.unsplash.com/photo-1517248135467-4c7edcad34c4?w=900";
    private const string PizzaImage = "https://images.unsplash.com/photo-1513104890138-7c749659a591?w=900";
    private const string BurgerImage = "https://images.unsplash.com/photo-1568909344668-6f14a07b56ae?w=900";
    private const string SaladImage = "https://images.unsplash.com/photo-1546069901-ba9599a7e63c?w=900";
    private const string PastaImage = "https://images.unsplash.com/photo-1551183053-bf91a1d81141?w=900";
    private const string DessertImage = "https://images.unsplash.com/photo-1563805042-7684c019e1cb?w=900";
    private const string DrinkImage = "https://images.unsplash.com/photo-1544145945-f90425340c7e?w=900";
    private const string TunisianImage = "https://images.unsplash.com/photo-1544025162-d76694265947?w=900";

    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var scoped = scope.ServiceProvider;
        var db = scoped.GetRequiredService<FoodOrderDbContext>();

        await db.Database.MigrateAsync();

        var roleManager = scoped.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in Roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        var userManager = scoped.GetRequiredService<UserManager<Utilisateur>>();
        await CreerUtilisateurAsync(userManager, TestAccounts.ClientId, TestAccounts.ClientEmail,
            TestAccounts.ClientPassword, "Ben Ali", "Sofia", "Client");
        await CreerUtilisateurAsync(userManager, TestAccounts.ManagerId, TestAccounts.ManagerEmail,
            TestAccounts.ManagerPassword, "Trabelsi", "Karim", "RestaurantManager");
        await CreerUtilisateurAsync(userManager, TestAccounts.AdminId, TestAccounts.AdminEmail,
            TestAccounts.AdminPassword, "Haddad", "Lina", "Admin");

        if (await db.Restaurants.AnyAsync())
            return;

        var maintenant = DateTime.UtcNow;

        var categories = new[]
        {
            new Categorie { Id = 1, Libelle = "Pizzas", Description = "Pizzas artisanales", ImageUrl = PizzaImage },
            new Categorie { Id = 2, Libelle = "Burgers", Description = "Burgers généreux", ImageUrl = BurgerImage },
            new Categorie { Id = 3, Libelle = "Sandwiches", Description = "Sandwiches et wraps", ImageUrl = SaladImage },
            new Categorie { Id = 4, Libelle = "Pâtes", Description = "Pâtes et risottos", ImageUrl = PastaImage },
            new Categorie { Id = 5, Libelle = "Desserts", Description = "Douceurs orientales et occidentales", ImageUrl = DessertImage },
            new Categorie { Id = 6, Libelle = "Boissons", Description = "Boissons froides et chaudes", ImageUrl = DrinkImage },
            new Categorie { Id = 7, Libelle = "Cuisine tunisienne", Description = "Spécialités tunisiennes", ImageUrl = TunisianImage }
        };
        db.Categories.AddRange(categories);

        var restaurants = new[]
        {
            new Restaurant { Id = 1, Nom = "Le Jardin de Tunis", Description = "Cuisine méditerranéenne au cœur de Tunis", Adresse = "12 Avenue Habib Bourguiba", Ville = "Tunis", Telephone = "+216 71 123 456", ImageUrl = RestaurantImage, ManagerId = TestAccounts.ManagerId, DateCreation = maintenant.AddDays(-420) },
            new Restaurant { Id = 2, Nom = "Sfax Grill", Description = "Grillades et spécialités du Sud", Adresse = "8 Rue de la République", Ville = "Sfax", Telephone = "+216 74 222 100", ImageUrl = RestaurantImage, ManagerId = TestAccounts.ManagerId, DateCreation = maintenant.AddDays(-360) },
            new Restaurant { Id = 3, Nom = "Sousse Beach", Description = "Poissons frais et cuisine côtière", Adresse = "25 Boulevard de la Mer", Ville = "Sousse", Telephone = "+216 73 333 220", ImageUrl = RestaurantImage, ManagerId = TestAccounts.ManagerId, DateCreation = maintenant.AddDays(-300) },
            new Restaurant { Id = 4, Nom = "Kairouan Saveurs", Description = "Saveurs traditionnelles tunisiennes", Adresse = "3 Place des Martyrs", Ville = "Kairouan", Telephone = "+216 77 444 180", ImageUrl = RestaurantImage, ManagerId = TestAccounts.AdminId, DateCreation = maintenant.AddDays(-280) },
            new Restaurant { Id = 5, Nom = "Bizerte Ocean", Description = "Fruits de mer et poissons grillés", Adresse = "17 Quai de la Marine", Ville = "Bizerte", Telephone = "+216 72 555 090", ImageUrl = RestaurantImage, ManagerId = TestAccounts.AdminId, DateCreation = maintenant.AddDays(-250) },
            new Restaurant { Id = 6, Nom = "Ariana Pizza", Description = "Pizzas napolitaines et italiennes", Adresse = "9 Rue de l'Indépendance", Ville = "Ariane", Telephone = "+216 71 666 310", ImageUrl = PizzaImage, ManagerId = TestAccounts.AdminId, DateCreation = maintenant.AddDays(-220) },
            new Restaurant { Id = 7, Nom = "Tunis Burger House", Description = "Burgers gourmands et frites maison", Adresse = "4 Avenue de la Liberté", Ville = "Tunis", Telephone = "+216 71 777 420", ImageUrl = BurgerImage, ManagerId = TestAccounts.AdminId, DateCreation = maintenant.AddDays(-190) },
            new Restaurant { Id = 8, Nom = "Monastir Douceurs", Description = "Pâtisseries tunisiennes et cafés", Adresse = "21 Rue Ibn Khaldoun", Ville = "Monastir", Telephone = "+216 73 888 150", ImageUrl = DessertImage, ManagerId = TestAccounts.AdminId, DateCreation = maintenant.AddDays(-160) },
            new Restaurant { Id = 9, Nom = "Gabès Tradition", Description = "Couscous, brik et plats du désert", Adresse = "6 Rue du Marché", Ville = "Gabès", Telephone = "+216 75 999 270", ImageUrl = TunisianImage, ManagerId = TestAccounts.AdminId, DateCreation = maintenant.AddDays(-130) },
            new Restaurant { Id = 10, Nom = "Carthage Café", Description = "Brunch, salades et boissons", Adresse = "2 Rue des Phéniciens", Ville = "Carthage", Telephone = "+216 71 000 330", ImageUrl = RestaurantImage, ManagerId = TestAccounts.AdminId, DateCreation = maintenant.AddDays(-100) }
        };
        db.Restaurants.AddRange(restaurants);

        var produits = new[]
        {
            new Produit { Id = 1, Nom = "Pizza Margherita", Description = "Tomate, mozzarella fraîche et basilic", Prix = 15.00m, ImageUrl = PizzaImage, RestaurantId = 1, CategorieId = 1, TempsPreparation = TimeSpan.FromMinutes(18) },
            new Produit { Id = 2, Nom = "Brik à l'œuf", Description = "Feuille de brick croustillante, œuf et harissa", Prix = 8.50m, ImageUrl = TunisianImage, RestaurantId = 1, CategorieId = 7, TempsPreparation = TimeSpan.FromMinutes(12) },
            new Produit { Id = 3, Nom = "Couscous royal", Description = "Couscous, légumes, poulet et merguez", Prix = 24.00m, ImageUrl = TunisianImage, RestaurantId = 1, CategorieId = 7, TempsPreparation = TimeSpan.FromMinutes(30) },
            new Produit { Id = 4, Nom = "Steak grillé Sfax", Description = "Steak de bœuf, harissa et frites", Prix = 27.00m, ImageUrl = TunisianImage, RestaurantId = 2, CategorieId = 7, TempsPreparation = TimeSpan.FromMinutes(25) },
            new Produit { Id = 5, Nom = "Chicken Burger", Description = "Poulet croustillant, salade et sauce maison", Prix = 17.50m, ImageUrl = BurgerImage, RestaurantId = 2, CategorieId = 2, TempsPreparation = TimeSpan.FromMinutes(15) },
            new Produit { Id = 6, Nom = "Harissa Chips", Description = "Frites assaisonnées à la harissa", Prix = 7.00m, ImageUrl = SaladImage, RestaurantId = 2, CategorieId = 3, TempsPreparation = TimeSpan.FromMinutes(10) },
            new Produit { Id = 7, Nom = "Poisson grillé", Description = "Dorade grillée, citron et légumes", Prix = 32.00m, ImageUrl = TunisianImage, RestaurantId = 3, CategorieId = 7, TempsPreparation = TimeSpan.FromMinutes(28) },
            new Produit { Id = 8, Nom = "Salade de cheva", Description = "Salade tunisienne aux légumes grillés", Prix = 12.00m, ImageUrl = SaladImage, RestaurantId = 3, CategorieId = 3, TempsPreparation = TimeSpan.FromMinutes(12) },
            new Produit { Id = 9, Nom = "Crevettes safari", Description = "Crevettes, sauce tomate épicée et riz", Prix = 29.00m, ImageUrl = TunisianImage, RestaurantId = 3, CategorieId = 7, TempsPreparation = TimeSpan.FromMinutes(24) },
            new Produit { Id = 10, Nom = "Ojja merguez", Description = "Ojja aux merguez et œufs", Prix = 21.00m, ImageUrl = TunisianImage, RestaurantId = 4, CategorieId = 7, TempsPreparation = TimeSpan.FromMinutes(22) },
            new Produit { Id = 11, Nom = "Lablabi", Description = "Soupe de pois chiches, huile d'olive et harissa", Prix = 10.00m, ImageUrl = TunisianImage, RestaurantId = 4, CategorieId = 7, TempsPreparation = TimeSpan.FromMinutes(15) },
            new Produit { Id = 12, Nom = "Makroud", Description = "Pâtisserie tunisienne aux dattes", Prix = 6.50m, ImageUrl = DessertImage, RestaurantId = 4, CategorieId = 5, TempsPreparation = TimeSpan.FromMinutes(5) },
            new Produit { Id = 13, Nom = "Calamar frit", Description = "Calamars frits, citron et sauce tartare", Prix = 26.00m, ImageUrl = TunisianImage, RestaurantId = 5, CategorieId = 7, TempsPreparation = TimeSpan.FromMinutes(20) },
            new Produit { Id = 14, Nom = "Pizza fruits de mer", Description = "Tomate, moules, crevettes et mozzarella", Prix = 22.00m, ImageUrl = PizzaImage, RestaurantId = 5, CategorieId = 1, TempsPreparation = TimeSpan.FromMinutes(22) },
            new Produit { Id = 15, Nom = "Eau minérale", Description = "Bouteille 50 cl", Prix = 2.50m, ImageUrl = DrinkImage, RestaurantId = 5, CategorieId = 6, TempsPreparation = TimeSpan.FromMinutes(1) },
            new Produit { Id = 16, Nom = "Pizza Reine", Description = "Jambon, champignons et mozzarella", Prix = 18.00m, ImageUrl = PizzaImage, RestaurantId = 6, CategorieId = 1, TempsPreparation = TimeSpan.FromMinutes(18) },
            new Produit { Id = 17, Nom = "Pizza Pepperoni", Description = "Pepperoni, tomate et mozzarella", Prix = 19.50m, ImageUrl = PizzaImage, RestaurantId = 6, CategorieId = 1, TempsPreparation = TimeSpan.FromMinutes(18) },
            new Produit { Id = 18, Nom = "Tiramisu", Description = "Tiramisu maison au café", Prix = 9.00m, ImageUrl = DessertImage, RestaurantId = 6, CategorieId = 5, TempsPreparation = TimeSpan.FromMinutes(5) },
            new Produit { Id = 19, Nom = "Classic Burger", Description = "Bœuf, cheddar, tomate et sauce", Prix = 18.50m, ImageUrl = BurgerImage, RestaurantId = 7, CategorieId = 2, TempsPreparation = TimeSpan.FromMinutes(16) },
            new Produit { Id = 20, Nom = "Double Burger", Description = "Double steak, cheddar et bacon", Prix = 23.00m, ImageUrl = BurgerImage, RestaurantId = 7, CategorieId = 2, TempsPreparation = TimeSpan.FromMinutes(20) },
            new Produit { Id = 21, Nom = "Frites maison", Description = "Frites croustillantes et sauce", Prix = 6.00m, ImageUrl = SaladImage, RestaurantId = 7, CategorieId = 3, TempsPreparation = TimeSpan.FromMinutes(10) },
            new Produit { Id = 22, Nom = "Baklava", Description = "Baklava tunisienne aux amandes", Prix = 7.50m, ImageUrl = DessertImage, RestaurantId = 8, CategorieId = 5, TempsPreparation = TimeSpan.FromMinutes(5) },
            new Produit { Id = 23, Nom = "Thé à la menthe", Description = "Thé vert, menthe fraîche et sucre", Prix = 4.00m, ImageUrl = DrinkImage, RestaurantId = 8, CategorieId = 6, TempsPreparation = TimeSpan.FromMinutes(4) },
            new Produit { Id = 24, Nom = "Pâtisserie orientale", Description = "Assortiment de pâtisseries tunisiennes", Prix = 12.00m, ImageUrl = DessertImage, RestaurantId = 8, CategorieId = 5, TempsPreparation = TimeSpan.FromMinutes(6) },
            new Produit { Id = 25, Nom = "Couscous végétarien", Description = "Couscous et légumes de saison", Prix = 20.00m, ImageUrl = TunisianImage, RestaurantId = 9, CategorieId = 7, TempsPreparation = TimeSpan.FromMinutes(25) },
            new Produit { Id = 26, Nom = "Brik au thon", Description = "Brik thon, œuf et persil", Prix = 9.00m, ImageUrl = TunisianImage, RestaurantId = 9, CategorieId = 7, TempsPreparation = TimeSpan.FromMinutes(12) },
            new Produit { Id = 27, Nom = "Ojja poulet", Description = "Ojja au poulet et tomates", Prix = 19.00m, ImageUrl = TunisianImage, RestaurantId = 9, CategorieId = 7, TempsPreparation = TimeSpan.FromMinutes(20) },
            new Produit { Id = 28, Nom = "Salade César", Description = "Salade, poulet, parmesan et croûtons", Prix = 14.00m, ImageUrl = SaladImage, RestaurantId = 10, CategorieId = 3, TempsPreparation = TimeSpan.FromMinutes(12) },
            new Produit { Id = 29, Nom = "Pâtes au pesto", Description = "Pâtes fraîches, pesto et parmesan", Prix = 16.00m, ImageUrl = PastaImage, RestaurantId = 10, CategorieId = 4, TempsPreparation = TimeSpan.FromMinutes(18) },
            new Produit { Id = 30, Nom = "Jus d'orange", Description = "Jus d'orange fraîchement pressé", Prix = 5.00m, ImageUrl = DrinkImage, RestaurantId = 10, CategorieId = 6, TempsPreparation = TimeSpan.FromMinutes(3), IsAvailable = false }
        };
        db.Produits.AddRange(produits);

        var prix = produits.ToDictionary(p => p.Id, p => p.Prix);
        var commandes = new[]
        {
            new Commande { Id = 1, UtilisateurId = TestAccounts.ClientId, RestaurantId = 1, DateCommande = maintenant.AddDays(-12), AdresseLivraison = "18 Rue de la Marine, Tunis", TelephoneLivraison = "+216 20 111 222", Statut = StatutCommande.Livree, Notes = "Livrer au bureau", DateLivraisonEstimee = maintenant.AddDays(-12).AddMinutes(45), Lignes = [Ligne(1, 1, 1), Ligne(2, 2, 2)] },
            new Commande { Id = 2, UtilisateurId = TestAccounts.ClientId, RestaurantId = 1, DateCommande = maintenant.AddDays(-8), AdresseLivraison = "18 Rue de la Marine, Tunis", TelephoneLivraison = "+216 20 111 222", Statut = StatutCommande.Livree, DateLivraisonEstimee = maintenant.AddDays(-8).AddMinutes(45), Lignes = [Ligne(3, 3, 1), Ligne(4, 15, 2)] },
            new Commande { Id = 3, UtilisateurId = TestAccounts.ClientId, RestaurantId = 7, DateCommande = maintenant.AddDays(-3), AdresseLivraison = "18 Rue de la Marine, Tunis", TelephoneLivraison = "+216 20 111 222", Statut = StatutCommande.Livree, DateLivraisonEstimee = maintenant.AddDays(-3).AddMinutes(40), Lignes = [Ligne(5, 19, 1), Ligne(6, 21, 2)] },
            new Commande { Id = 4, UtilisateurId = TestAccounts.ClientId, RestaurantId = 2, DateCommande = maintenant.AddHours(-2), AdresseLivraison = "18 Rue de la Marine, Tunis", TelephoneLivraison = "+216 20 111 222", Statut = StatutCommande.EnPreparation, DateLivraisonEstimee = maintenant.AddHours(-1), Lignes = [Ligne(7, 4, 1)] },
            new Commande { Id = 5, UtilisateurId = TestAccounts.ClientId, RestaurantId = 1, DateCommande = maintenant.AddMinutes(-20), AdresseLivraison = "18 Rue de la Marine, Tunis", TelephoneLivraison = "+216 20 111 222", Statut = StatutCommande.EnAttente, DateLivraisonEstimee = maintenant.AddMinutes(25), Lignes = [Ligne(8, 1, 2), Ligne(9, 2, 1)] }
        };

        foreach (var commande in commandes)
        {
            foreach (var ligne in commande.Lignes)
                ligne.PrixUnitaire = prix[ligne.ProduitId];
            commande.MontantTotal = commande.Lignes.Sum(l => l.Quantite * prix[l.ProduitId]);
        }

        db.Commandes.AddRange(commandes);

        db.Paiements.AddRange(
            new Paiement { Id = 1, CommandeId = 1, Montant = commandes[0].MontantTotal, MethodePaiement = "Carte bancaire simulée", StatutPaiement = StatutPaiement.Reussi, DatePaiement = commandes[0].DateCommande, ReferenceTransaction = "SIM-000001" },
            new Paiement { Id = 2, CommandeId = 2, Montant = commandes[1].MontantTotal, MethodePaiement = "Espèces à la livraison", StatutPaiement = StatutPaiement.Reussi, DatePaiement = commandes[1].DateCommande, ReferenceTransaction = "SIM-000002" },
            new Paiement { Id = 3, CommandeId = 3, Montant = commandes[2].MontantTotal, MethodePaiement = "Carte bancaire simulée", StatutPaiement = StatutPaiement.Reussi, DatePaiement = commandes[2].DateCommande, ReferenceTransaction = "SIM-000003" });

        await db.SaveChangesAsync();

        static LigneCommande Ligne(int commandeId, int produitId, int quantite) =>
            new() { CommandeId = commandeId, ProduitId = produitId, Quantite = quantite };
    }

    private static async Task CreerUtilisateurAsync(
        UserManager<Utilisateur> userManager,
        string id,
        string email,
        string password,
        string nom,
        string prenom,
        string role)
    {
        var utilisateur = await userManager.FindByIdAsync(id);
        if (utilisateur is null)
        {
            utilisateur = new Utilisateur
            {
                Id = id,
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                LockoutEnabled = true,
                IsActive = true,
                Nom = nom,
                Prenom = prenom,
                DateInscription = DateTime.UtcNow
            };

            var resultat = await userManager.CreateAsync(utilisateur, password);
            if (!resultat.Succeeded)
                throw new InvalidOperationException(
                    $"Impossible de créer {email} : {string.Join("; ", resultat.Errors.Select(e => e.Description))}");
        }

        if (!await userManager.IsInRoleAsync(utilisateur, role))
            await userManager.AddToRoleAsync(utilisateur, role);
    }
}
