# FoodOrder — livraison de repas

Plateforme de commande de repas en .NET 10 : API REST, Blazor WebAssembly, EF Core/SQLite, ASP.NET Core Identity et JWT.

## Structure

- `FoodOrder.Api` : API REST organisée en MVC et couches métier/données :
  - `Controllers` : endpoints HTTP et orchestration des réponses API.
  - `Services` : règles métier et autorisations.
  - `Repositories` : requêtes et écritures EF Core.
  - `Data/Entities` : modèles persistés ; `Shared` fournit les DTO exposés par l'API.
- `FoodOrder.Shared` : DTO, enums et règles partagées entre l'API et le client.
- `FoodOrder.Web` : projet ASP.NET Core avec contrôleurs MVC, ViewModels et services d'accès à l'API.
- `FoodOrder.Web.Client` : interface Blazor WebAssembly interactive ; consomme uniquement l'API via `HttpClient`.

Le client Web n'accède jamais à `FoodOrderDbContext` ni aux entités EF. Les contrôleurs API ne contiennent pas l'accès direct aux données : ils délèguent aux services, qui utilisent les repositories.

## Prérequis

- SDK .NET 10 (`dotnet --version` doit afficher 10.x).
- PowerShell 7 ou Windows PowerShell 5.1 pour le script de test.
- Visual Studio 2026 18.0+ pour le fichier `.http` (Visual Studio 2022 ne cible pas `net10.0`).

## Configuration JWT

La clé de signature ne doit jamais être commitée. Elle est lue depuis `Jwt:Key` (user-secrets en développement).

```powershell
$key = [guid]::NewGuid().ToString("N") + [guid]::NewGuid().ToString("N")
dotnet user-secrets set "Jwt:Key" $key --project FoodOrder.Api
```

`Jwt:Issuer`, `Jwt:Audience`, `Jwt:AccessTokenMinutes` (15) et `Jwt:RefreshTokenDays` (7) sont dans `FoodOrder.Api/appsettings.json`.

## Lancement

Dans le dossier racine de la solution :

```bash
dotnet run --project FoodOrder.Api
dotnet run --project FoodOrder.Web
```

- API : `http://localhost:5047`
- Web : `http://localhost:5117`
- OpenAPI : `http://localhost:5047/openapi/v1.json`
- Scalar : `http://localhost:5047/scalar`

La chaîne de connexion SQLite est définie dans `FoodOrder.Api/appsettings.Development.json` (`Data Source=FoodOrder.db`). La migration et le jeu de données initial sont appliqués au démarrage de l'API.

Pour appliquer les migrations manuellement :

```bash
cd FoodOrder.Api
dotnet ef database update
```

## Données initiales

Le seed crée 10 restaurants, 7 catégories, 30 produits et 5 commandes avec paiements.

| Rôle | Email | Mot de passe | Identifiant |
| --- | --- | --- | --- |
| Client | `client@foodorder.local` | `Client123!` | `11111111-1111-1111-1111-111111111111` |
| RestaurantManager | `manager@foodorder.local` | `Manager123!` | `22222222-2222-2222-2222-222222222222` |
| Admin | `admin@foodorder.local` | `Admin123!` | `33333333-3333-3333-3333-333333333333` |

Un produit indisponible est volontairement conservé (`id=30`, `Jus d'orange`) pour valider le refus de commande.

## Rôles et politiques

- `PeutCommander` : `Client`, `RestaurantManager`, `Admin`.
- `PeutGererRestaurant` : `RestaurantManager`, `Admin` ; gestion des restaurants et produits possédés.
- `PeutGererPlateforme` : `RestaurantManager`, `Admin` ; gestion des catégories.
- `EstAdmin` : `Admin` ; utilisateurs, statistiques globales et suppressions administratives.

La route d'authentification est limitée à 20 requêtes/minute (HTTP 429 au-delà). Les refresh tokens sont hachés en SHA-256, avec expiration, révocation et rotation.

## Parcours de commande

1. Consulter `GET /api/restaurants` puis `GET /api/produits?restaurantId=...&isAvailable=true`.
2. Passer commande avec `POST /api/commandes` ; le serveur calcule le total et vérifie le restaurant unique, la disponibilité et les quantités.
3. Effectuer le paiement simulé avec `POST /api/paiements` ; le montant est repris de la commande.
4. Suivre la commande via `GET /api/commandes/moi`, ou `GET /api/commandes/restaurant` pour le gérant.

Transitions autorisées : `EnAttente` → `Acceptee` → `EnPreparation` → `Prete` → `EnLivraison` → `Livree`.
Depuis `EnAttente`, `Acceptee` ou `EnPreparation`, la commande peut aussi être `Annulee` ; `Refusee` est possible depuis `EnAttente`. Les états `Livree`, `Refusee` et `Annulee` sont finaux. Un paiement `Reussi` devient `Rembourse` lors d'une annulation ou d'un refus.

Les enums sont sérialisés en valeurs numériques par défaut dans l'API : `EnAttente=0`, `Acceptee=1`, `Refusee=2`, `EnPreparation=3`, `Prete=4`, `EnLivraison=5`, `Livree=6`, `Annulee=7`.

## Endpoints principaux

| Méthode | Route | Accès |
| --- | --- | --- |
| POST | `/api/auth/inscription` | Anonyme |
| POST | `/api/auth/connexion` | Anonyme |
| POST | `/api/auth/refresh` | Anonyme |
| POST | `/api/auth/deconnexion` | Anonyme |
| GET / PUT | `/api/auth/moi` | `PeutCommander` |
| GET | `/api/admin/utilisateurs` | `EstAdmin` |
| PUT | `/api/admin/utilisateurs/{id}/role` | `EstAdmin` |
| PUT | `/api/admin/utilisateurs/{id}/activation` | `EstAdmin` |
| GET | `/api/admin/statistiques` | `EstAdmin` |
| GET | `/api/restaurants` | Anonyme |
| POST / PUT | `/api/restaurants` | `PeutGererRestaurant` |
| DELETE | `/api/restaurants/{id}` | `EstAdmin` |
| GET | `/api/categories` | Anonyme |
| POST / PUT | `/api/categories` | `PeutGererPlateforme` |
| DELETE | `/api/categories/{id}` | `EstAdmin` |
| GET | `/api/produits` | Anonyme |
| POST / PUT / DELETE | `/api/produits` | `PeutGererRestaurant` |
| POST | `/api/commandes` | `PeutCommander` |
| GET | `/api/commandes/moi` | `PeutCommander` |
| GET | `/api/commandes/restaurant` | `PeutGererRestaurant` |
| GET | `/api/commandes/statistiques` | `PeutGererRestaurant` |
| GET | `/api/commandes` | `EstAdmin` |
| PUT | `/api/commandes/{id}/statut` | `PeutGererRestaurant` |
| POST | `/api/commandes/{id}/annuler` | `PeutCommander` |
| POST | `/api/paiements` | `PeutCommander` |
| GET | `/api/paiements/{commandeId}` | `PeutCommander` |

Les listes paginées acceptent `page` et `pageSize` (1 à 100). Les produits acceptent notamment `search`, `categorieId`, `restaurantId`, `prixMin`, `prixMax`, `isAvailable` et `sort` (`prix-asc`, `prix-desc`, `nom`). Les restaurants acceptent `search`, `ville` et `sort` (`ville`, `date`).

## Tests

```bash
dotnet build FoodOrder.sln
```

Requêtes manuelles : `FoodOrder.http`, à ouvrir dans l'éditeur HTTP de Visual Studio 2026. Les `# @name` réutilisent les jetons et identifiants des réponses précédentes.

Test automatisé complet :

```powershell
.\scripts\test-part2.ps1
```

Le script génère des comptes uniques, crée des données temporaires et vérifie les cas d'erreur. Il est relançable. Pour ignorer l'attente de réinitialisation du rate limiting (61 secondes) :

```powershell
.\scripts\test-part2.ps1 -SkipRateLimit
```
