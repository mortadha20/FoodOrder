using FoodOrder.Api.Data.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FoodOrder.Api.Data;

public sealed class FoodOrderDbContext(DbContextOptions<FoodOrderDbContext> options)
    : IdentityDbContext<Utilisateur>(options)
{
    public DbSet<Restaurant> Restaurants => Set<Restaurant>();
    public DbSet<Categorie> Categories => Set<Categorie>();
    public DbSet<Produit> Produits => Set<Produit>();
    public DbSet<Commande> Commandes => Set<Commande>();
    public DbSet<LigneCommande> LignesCommande => Set<LigneCommande>();
    public DbSet<Paiement> Paiements => Set<Paiement>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Utilisateur>(entity =>
        {
            entity.Property(u => u.IsActive).HasDefaultValue(true);
            entity.Property(u => u.Nom).HasMaxLength(100);
            entity.Property(u => u.Prenom).HasMaxLength(100);
        });

        modelBuilder.Entity<Restaurant>(entity =>
        {
            entity.HasKey(r => r.Id);
            entity.Property(r => r.Nom).IsRequired().HasMaxLength(120);
            entity.Property(r => r.Adresse).IsRequired().HasMaxLength(250);
            entity.Property(r => r.Ville).IsRequired().HasMaxLength(100);
            entity.Property(r => r.Telephone).HasMaxLength(30);
            entity.Property(r => r.ImageUrl).HasMaxLength(500);
            entity.HasIndex(r => new { r.Nom, r.Ville });
            entity.HasIndex(r => r.Ville);
            entity.HasOne(r => r.Manager)
                .WithMany(u => u.Restaurants)
                .HasForeignKey(r => r.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Categorie>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Libelle).IsRequired().HasMaxLength(80);
            entity.HasIndex(c => c.Libelle).IsUnique();
        });

        modelBuilder.Entity<Produit>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Nom).IsRequired().HasMaxLength(120);
            entity.Property(p => p.Description).HasMaxLength(800);
            entity.Property(p => p.Prix).HasPrecision(18, 2);
            entity.HasIndex(p => new { p.RestaurantId, p.Nom }).IsUnique();
            entity.HasIndex(p => p.CategorieId);
            entity.HasOne(p => p.Restaurant)
                .WithMany(r => r.Produits)
                .HasForeignKey(p => p.RestaurantId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(p => p.Categorie)
                .WithMany(c => c.Produits)
                .HasForeignKey(p => p.CategorieId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Commande>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.MontantTotal).HasPrecision(18, 2);
            entity.Property(c => c.AdresseLivraison).IsRequired().HasMaxLength(250);
            entity.Property(c => c.TelephoneLivraison).IsRequired().HasMaxLength(30);
            entity.Property(c => c.Statut).HasConversion<string>().HasMaxLength(20);
            entity.HasIndex(c => c.UtilisateurId);
            entity.HasIndex(c => c.RestaurantId);
            entity.HasIndex(c => c.Statut);
            entity.HasOne(c => c.Utilisateur)
                .WithMany(u => u.Commandes)
                .HasForeignKey(c => c.UtilisateurId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(c => c.Restaurant)
                .WithMany(r => r.Commandes)
                .HasForeignKey(c => c.RestaurantId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<LigneCommande>(entity =>
        {
            entity.HasKey(l => l.Id);
            entity.Property(l => l.PrixUnitaire).HasPrecision(18, 2);
            entity.HasOne(l => l.Commande)
                .WithMany(c => c.Lignes)
                .HasForeignKey(l => l.CommandeId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(l => l.Produit)
                .WithMany(p => p.Lignes)
                .HasForeignKey(l => l.ProduitId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Paiement>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Montant).HasPrecision(18, 2);
            entity.Property(p => p.MethodePaiement).IsRequired().HasMaxLength(50);
            entity.Property(p => p.ReferenceTransaction).IsRequired().HasMaxLength(80);
            entity.Property(p => p.StatutPaiement).HasConversion<string>().HasMaxLength(20);
            entity.HasIndex(p => p.CommandeId).IsUnique();
            entity.HasOne(p => p.Commande)
                .WithOne(c => c.Paiement)
                .HasForeignKey<Paiement>(p => p.CommandeId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.HasKey(r => r.Id);
            entity.Property(r => r.TokenHash).IsRequired().HasMaxLength(64);
            entity.HasIndex(r => r.TokenHash).IsUnique();
            entity.HasIndex(r => r.UtilisateurId);
            entity.HasOne(r => r.Utilisateur)
                .WithMany(u => u.RefreshTokens)
                .HasForeignKey(r => r.UtilisateurId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
