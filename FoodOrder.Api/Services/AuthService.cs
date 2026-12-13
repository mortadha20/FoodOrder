using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using FoodOrder.Api.Data;
using FoodOrder.Api.Data.Entities;
using FoodOrder.Shared;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace FoodOrder.Api.Services;

public sealed class AuthService(
    UserManager<Utilisateur> userManager,
    SignInManager<Utilisateur> signInManager,
    FoodOrderDbContext db,
    ICurrentUser currentUser,
    IOptions<JwtSettings> jwtOptions) : IAuthService
{
    private static readonly string[] RolesAutorises = ["Client", "RestaurantManager", "Admin"];
    private readonly JwtSettings _jwt = jwtOptions.Value;

    public async Task<AuthResponseDto> InscriptionAsync(InscriptionDto dto)
    {
        var email = NormaliserEmail(dto.Email);
        if (await userManager.FindByEmailAsync(email) is not null)
            throw new ConflictException("Un compte avec cet email existe déjà.");

        var utilisateur = new Utilisateur
        {
            UserName = email,
            Email = email,
            Nom = dto.Nom.Trim(),
            Prenom = dto.Prenom.Trim(),
            DateInscription = DateTime.UtcNow,
            EmailConfirmed = true,
            LockoutEnabled = true,
            IsActive = true
        };

        var resultat = await userManager.CreateAsync(utilisateur, dto.MotDePasse);
        if (!resultat.Succeeded)
            throw new ConflictException(string.Join(" ; ", resultat.Errors.Select(e => e.Description)));

        await userManager.AddToRoleAsync(utilisateur, "Client");
        return await EmettreJetonsAsync(utilisateur);
    }

    public async Task<AuthResponseDto> ConnexionAsync(ConnexionDto dto)
    {
        var utilisateur = await userManager.FindByEmailAsync(dto.Email.Trim());
        if (utilisateur is null || !utilisateur.IsActive)
            throw new UnauthorizedException("Email ou mot de passe incorrect, ou compte désactivé.");

        if (utilisateur.LockoutEnd is { } fin && fin > DateTimeOffset.UtcNow)
            throw new UnauthorizedException("Compte verrouillé. Réessayez plus tard.");

        var resultat = await signInManager.CheckPasswordSignInAsync(
            utilisateur, dto.MotDePasse, lockoutOnFailure: true);

        if (resultat.IsLockedOut)
            throw new UnauthorizedException("Compte verrouillé après 5 échecs. Réessayez dans 15 minutes.");
        if (!resultat.Succeeded)
            throw new UnauthorizedException("Email ou mot de passe incorrect.");

        return await EmettreJetonsAsync(utilisateur);
    }

    public async Task<AuthResponseDto> RefreshAsync(string refreshToken)
    {
        var empreinte = Hacher(refreshToken);
        var enregistrement = await db.RefreshTokens
            .Include(r => r.Utilisateur)
            .SingleOrDefaultAsync(r => r.TokenHash == empreinte);

        if (enregistrement is null)
            throw new UnauthorizedException("Refresh token invalide.");
        if (enregistrement.DateRevocation is not null)
            throw new UnauthorizedException("Refresh token révoqué.");
        if (enregistrement.DateExpiration <= DateTime.UtcNow)
            throw new UnauthorizedException("Refresh token expiré.");
        if (!enregistrement.Utilisateur.IsActive)
            throw new UnauthorizedException("Ce compte est désactivé.");

        enregistrement.DateRevocation = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return await EmettreJetonsAsync(enregistrement.Utilisateur);
    }

    public async Task DeconnexionAsync(string refreshToken)
    {
        var empreinte = Hacher(refreshToken);
        var enregistrement = await db.RefreshTokens.SingleOrDefaultAsync(r => r.TokenHash == empreinte);
        if (enregistrement is { DateRevocation: null })
        {
            enregistrement.DateRevocation = DateTime.UtcNow;
            await db.SaveChangesAsync();
        }
    }

    public async Task<UtilisateurDto> GetProfilAsync(string utilisateurId)
    {
        var utilisateur = await userManager.FindByIdAsync(utilisateurId)
            ?? throw new UnauthorizedException("Utilisateur introuvable.");
        return await VersDtoAsync(utilisateur);
    }

    public async Task<UtilisateurDto> UpdateProfilAsync(string utilisateurId, ProfilUpdateDto dto)
    {
        var utilisateur = await userManager.FindByIdAsync(utilisateurId)
            ?? throw new UnauthorizedException("Utilisateur introuvable.");
        var email = NormaliserEmail(dto.Email);
        var autre = await userManager.FindByEmailAsync(email);
        if (autre is not null && autre.Id != utilisateurId)
            throw new ConflictException("Cet email est déjà utilisé.");

        utilisateur.Nom = dto.Nom.Trim();
        utilisateur.Prenom = dto.Prenom.Trim();
        utilisateur.Email = email;
        utilisateur.UserName = email;
        var resultat = await userManager.UpdateAsync(utilisateur);
        if (!resultat.Succeeded)
            throw new ConflictException(string.Join(" ; ", resultat.Errors.Select(e => e.Description)));

        return await VersDtoAsync(utilisateur);
    }

    public async Task<IReadOnlyList<UtilisateurDto>> GetUtilisateursAsync()
    {
        var utilisateurs = await userManager.Users.OrderBy(u => u.DateInscription).ToListAsync();
        var resultat = new List<UtilisateurDto>(utilisateurs.Count);
        foreach (var utilisateur in utilisateurs)
            resultat.Add(await VersDtoAsync(utilisateur));
        return resultat;
    }

    public async Task<UtilisateurDto> ChangerRoleAsync(string utilisateurId, string role)
    {
        if (!RolesAutorises.Contains(role))
            throw new ConflictException("Le rôle doit être Client, RestaurantManager ou Admin.");

        var utilisateur = await userManager.FindByIdAsync(utilisateurId)
            ?? throw new NotFoundException($"Utilisateur {utilisateurId} introuvable.");
        var rolesActuels = await userManager.GetRolesAsync(utilisateur);

        if (utilisateurId == currentUser.UserId && role != "Admin")
            throw new ConflictException("Vous ne pouvez pas retirer votre propre rôle administrateur.");
        if (rolesActuels.Contains("Admin") && role != "Admin" && await EstDernierAdminActifAsync(utilisateurId))
            throw new ConflictException("Impossible de retirer le rôle du dernier administrateur actif.");

        if (rolesActuels.Count > 0)
        {
            var retrait = await userManager.RemoveFromRolesAsync(utilisateur, rolesActuels);
            if (!retrait.Succeeded)
                throw new ConflictException(string.Join(" ; ", retrait.Errors.Select(e => e.Description)));
        }

        var ajout = await userManager.AddToRoleAsync(utilisateur, role);
        if (!ajout.Succeeded)
            throw new ConflictException(string.Join(" ; ", ajout.Errors.Select(e => e.Description)));

        await RevoquerRefreshTokensAsync(utilisateurId);
        return await VersDtoAsync(utilisateur);
    }

    public async Task<UtilisateurDto> SetActivationAsync(string utilisateurId, bool isActive)
    {
        var utilisateur = await userManager.FindByIdAsync(utilisateurId)
            ?? throw new NotFoundException($"Utilisateur {utilisateurId} introuvable.");

        if (!isActive && utilisateurId == currentUser.UserId)
            throw new ConflictException("Vous ne pouvez pas désactiver votre propre compte.");
        if (!isActive
            && await userManager.IsInRoleAsync(utilisateur, "Admin")
            && await EstDernierAdminActifAsync(utilisateurId))
            throw new ConflictException("Impossible de désactiver le dernier administrateur actif.");

        utilisateur.IsActive = isActive;
        var resultat = await userManager.UpdateAsync(utilisateur);
        if (!resultat.Succeeded)
            throw new ConflictException(string.Join(" ; ", resultat.Errors.Select(e => e.Description)));
        if (!isActive)
            await RevoquerRefreshTokensAsync(utilisateurId);
        return await VersDtoAsync(utilisateur);
    }

    public async Task<PlatformStatsDto> GetStatsAsync()
    {
        var restaurants = await db.Restaurants.CountAsync();
        var produits = await db.Produits.CountAsync();
        var commandes = await db.Commandes.CountAsync();
        var utilisateurs = await db.Users.CountAsync();
        // SQLite ne sait pas agréger les decimal : on calcule côté serveur après lecture.
        var montants = await db.Commandes
            .Where(c => c.Statut != StatutCommande.Annulee && c.Statut != StatutCommande.Refusee)
            .Select(c => c.MontantTotal)
            .ToListAsync();
        var chiffre = montants.Sum();

        var parStatut = await db.Commandes
            .GroupBy(c => c.Statut)
            .Select(g => new StatutCommandeCountDto(g.Key, g.Count()))
            .ToListAsync();

        return new PlatformStatsDto(restaurants, produits, commandes, utilisateurs, chiffre, parStatut);
    }

    private async Task RevoquerRefreshTokensAsync(string utilisateurId)
    {
        var maintenant = DateTime.UtcNow;
        var tokens = await db.RefreshTokens
            .Where(r => r.UtilisateurId == utilisateurId && r.DateRevocation == null)
            .ToListAsync();
        foreach (var token in tokens)
            token.DateRevocation = maintenant;
        if (tokens.Count > 0)
            await db.SaveChangesAsync();
    }

    private async Task<AuthResponseDto> EmettreJetonsAsync(Utilisateur utilisateur)
    {
        var roles = await userManager.GetRolesAsync(utilisateur);
        var maintenant = DateTime.UtcNow;
        var refreshToken = Base64UrlEncoder.Encode(RandomNumberGenerator.GetBytes(32));

        db.RefreshTokens.Add(new RefreshToken
        {
            TokenHash = Hacher(refreshToken),
            UtilisateurId = utilisateur.Id,
            DateCreation = maintenant,
            DateExpiration = maintenant.AddDays(_jwt.RefreshTokenDays)
        });
        await db.SaveChangesAsync();

        return new AuthResponseDto(
            GenererAccessToken(utilisateur, roles),
            refreshToken,
            _jwt.AccessTokenMinutes * 60,
            await VersDtoAsync(utilisateur, roles));
    }

    private string GenererAccessToken(Utilisateur utilisateur, IList<string> roles)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, utilisateur.Id),
            new(JwtRegisteredClaimNames.Email, utilisateur.Email ?? string.Empty),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new("nom", utilisateur.Nom),
            new("prenom", utilisateur.Prenom)
        };
        claims.AddRange(roles.Select(r => new Claim("role", r)));

        var identifiant = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
        var token = new JwtSecurityToken(
            issuer: _jwt.Issuer,
            audience: _jwt.Audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: DateTime.UtcNow.AddMinutes(_jwt.AccessTokenMinutes),
            signingCredentials: new SigningCredentials(identifiant, SecurityAlgorithms.HmacSha256));
        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private async Task<UtilisateurDto> VersDtoAsync(Utilisateur utilisateur, IList<string>? roles = null)
    {
        roles ??= await userManager.GetRolesAsync(utilisateur);
        return new UtilisateurDto(
            utilisateur.Id,
            utilisateur.Email ?? string.Empty,
            utilisateur.Nom,
            utilisateur.Prenom,
            utilisateur.DateInscription,
            utilisateur.IsActive,
            roles.Order().ToArray());
    }

    private async Task<bool> EstDernierAdminActifAsync(string utilisateurId)
    {
        var admins = await userManager.GetUsersInRoleAsync("Admin");
        return admins.All(a => a.Id == utilisateurId || !a.IsActive);
    }

    private static string NormaliserEmail(string email) => email.Trim().ToLowerInvariant();

    private static string Hacher(string token) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
}
