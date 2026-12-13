param([switch]$SkipRateLimit)

$ErrorActionPreference = "Stop"
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8
$base = "http://localhost:5047"
$suffix = [guid]::NewGuid().ToString("N").Substring(0, 8)
$autreEmail = "autre-$suffix@foodorder.local"
$verrouEmail = "verrou-$suffix@foodorder.local"
$inexistantEmail = "inexistant-$suffix@foodorder.local"
$intrusEmail = "intrus-$suffix@foodorder.local"
$script:failures = 0
$script:rateWaitDone = $false
$script:rateTestActive = $false

try {
    Invoke-WebRequest -Uri "$base/openapi/v1.json" -UseBasicParsing -TimeoutSec 5 | Out-Null
} catch {
    throw "API non demarree. Lance d'abord: dotnet run --project FoodOrder.Api"
}

function Req {
    param([string]$Method, [string]$Path, [string]$Body, [string]$Token)
    $headers = @{}
    if ($Token) { $headers["Authorization"] = "Bearer $Token" }
    $payload = $null
    if ($Body) {
        $headers["Content-Type"] = "application/json; charset=utf-8"
        $payload = [System.Text.Encoding]::UTF8.GetBytes($Body)
    }
    try {
        $r = Invoke-WebRequest -Method $Method -Uri ($base + $Path) -Headers $headers -Body $payload -UseBasicParsing -TimeoutSec 15
        $status = [int]$r.StatusCode
        $text = $r.Content
    } catch {
        $r = $_.Exception.Response
        if ($null -eq $r -and $_.Exception.InnerException) { $r = $_.Exception.InnerException.Response }
        if ($null -eq $r) { throw }
        $status = [int]$r.StatusCode
        $text = ""
        $stream = $r.GetResponseStream()
        if ($stream) {
            $reader = New-Object System.IO.StreamReader($stream)
            $text = $reader.ReadToEnd()
        }
    }
    $short = $text
    if ($short.Length -gt 200) { $short = $short.Substring(0, 200) }
    [Console]::WriteLine("$Method $Path -> $status $short")
    if ($status -eq 429 -and $Path -like '/api/auth/*' -and -not $script:rateWaitDone -and -not $script:rateTestActive) {
        $script:rateWaitDone = $true
        [Console]::WriteLine("429 recu : attente de 61s pour reinitialiser la fenetre de rate limiting...")
        Start-Sleep -Seconds 61
        return Req -Method $Method -Path $Path -Body $Body -Token $Token
    }
    return @{ Status = $status; Body = $text }
}

function Expect {
    param([string]$Name, $Result, [int[]]$Expected)
    $ok = $Expected -contains [int]$Result.Status
    $label = if ($ok) { "OK" } else { "FAIL" }
    if (-not $ok) { $script:failures++ }
    [Console]::WriteLine("  $label $Name -> $($Result.Status) (attendu $($Expected -join '/'))")
}

$client = (Req POST "/api/auth/connexion" '{"email":"client@foodorder.local","motDePasse":"Client123!"}' $null).Body | ConvertFrom-Json
$manager = (Req POST "/api/auth/connexion" '{"email":"manager@foodorder.local","motDePasse":"Manager123!"}' $null).Body | ConvertFrom-Json
$admin = (Req POST "/api/auth/connexion" '{"email":"admin@foodorder.local","motDePasse":"Admin123!"}' $null).Body | ConvertFrom-Json
$a = $client.accessToken
$m = $manager.accessToken
$d = $admin.accessToken
$oldRefresh = $client.refreshToken

$intrusBody = "{`"nom`":`"Intrus`",`"prenom`":`"Test`",`"email`":`"$intrusEmail`",`"motDePasse`":`"Intrus123!`"}"
$intrusResp = Req POST "/api/auth/inscription" $intrusBody $null
Expect "inscription client intrus" $intrusResp 201
$i = if ($intrusResp.Status -eq 201) { ($intrusResp.Body | ConvertFrom-Json).accessToken } else { $null }

Expect "profil connecte" (Req GET "/api/auth/moi" $null $a) 200
Expect "profil sans jeton" (Req GET "/api/auth/moi" $null $null) 401
Expect "restaurants" (Req GET "/api/restaurants?page=1&pageSize=5" $null $null) 200
Expect "categories" (Req GET "/api/categories" $null $null) 200
Expect "produits disponibles" (Req GET "/api/produits?isAvailable=true&page=1&pageSize=5" $null $null) 200
Expect "creation produit par Client" (Req POST "/api/produits" '{"nom":"Interdit","prix":1,"tempsPreparationMinutes":10,"restaurantId":1,"categorieId":1}' $a) 403
Expect "admin par Client" (Req GET "/api/admin/utilisateurs" $null $a) 403
Expect "admin par Admin" (Req GET "/api/admin/utilisateurs" $null $d) 200
Expect "statistiques globales" (Req GET "/api/admin/statistiques" $null $d) 200

$categorieName = "Categorie-$suffix"
$categorieBody = @{ libelle = $categorieName; description = "Cree par le script"; imageUrl = "" } | ConvertTo-Json -Compress
$categorieResp = Req POST "/api/categories" $categorieBody $m
Expect "creation categorie" $categorieResp 201
if ($categorieResp.Status -eq 201) {
    $categorieId = ($categorieResp.Body | ConvertFrom-Json).id
    $updateCategorie = @{ libelle = "$categorieName-mod"; description = "Modifie par le script"; imageUrl = "" } | ConvertTo-Json -Compress
    Expect "modification categorie" (Req PUT "/api/categories/$categorieId" $updateCategorie $m) 200
}

$produitName = "Produit-$suffix"
$produitBody = @{
    nom = $produitName
    description = "Cree par le script"
    prix = 12.50
    imageUrl = ""
    isAvailable = $true
    tempsPreparationMinutes = 15
    restaurantId = 1
    categorieId = 1
} | ConvertTo-Json -Compress
$produitResp = Req POST "/api/produits" $produitBody $m
Expect "creation produit" $produitResp 201
if ($produitResp.Status -eq 201) {
    $produitId = ($produitResp.Body | ConvertFrom-Json).id
    $updateProduit = @{
        nom = "$produitName-mod"
        description = "Modifie par le script"
        prix = 13.50
        imageUrl = ""
        isAvailable = $true
        tempsPreparationMinutes = 18
        restaurantId = 1
        categorieId = 1
    } | ConvertTo-Json -Compress
    Expect "modification produit" (Req PUT "/api/produits/$produitId" $updateProduit $m) 200
    Expect "suppression produit" (Req DELETE "/api/produits/$produitId" $null $m) 204
}
if ($categorieResp.Status -eq 201) {
    Expect "suppression categorie" (Req DELETE "/api/categories/$categorieId" $null $d) 204
}

$cmd = Req POST "/api/commandes" '{"restaurantId":1,"adresseLivraison":"12 rue de la Medina, Tunis","telephoneLivraison":"0021612345678","notes":"Test integration","lignes":[{"produitId":1,"quantite":2}]}' $a
Expect "creation commande" $cmd 201
$cmdId = 0
if ($cmd.Status -eq 201) {
    $cmdId = ($cmd.Body | ConvertFrom-Json).id
    $payBody = @{ commandeId = $cmdId; methodePaiement = "Carte bancaire simulee" } | ConvertTo-Json -Compress
    $pay = Req POST "/api/paiements" $payBody $a
    Expect "paiement" $pay 201
    Expect "paiement en double" (Req POST "/api/paiements" $payBody $a) 409
    Expect "paiement commande d'autrui" (Req POST "/api/paiements" $payBody $i) 403
    Expect "detail commande" (Req GET "/api/commandes/$cmdId" $null $a) 200
    Expect "commande d'autrui (IDOR)" (Req GET "/api/commandes/$cmdId" $null $i) 403
    Expect "mes commandes" (Req GET "/api/commandes/moi" $null $a) 200
    Expect "commandes restaurant" (Req GET "/api/commandes/restaurant" $null $m) 200
    Expect "statistiques restaurant" (Req GET "/api/commandes/statistiques" $null $m) 200
    Expect "toutes commandes Admin" (Req GET "/api/commandes?page=1&pageSize=10" $null $d) 200
    Expect "pagination invalide" (Req GET "/api/restaurants?page=0" $null $null) 400
    Expect "acceptation commande" (Req PUT "/api/commandes/$cmdId/statut" '{"statut":1}' $m) 200
    Expect "annulation apres acceptation" (Req POST "/api/commandes/$cmdId/annuler" $null $a) 409
    Expect "produit d'un autre restaurant" (Req POST "/api/produits" '{"nom":"Interdit","prix":1,"tempsPreparationMinutes":10,"restaurantId":4,"categorieId":1}' $m) 403
    Expect "admin auto-demotion" (Req PUT "/api/admin/utilisateurs/$($admin.utilisateur.id)/role" '{"role":"Client"}' $d) 409
    Expect "admin auto-desactivation" (Req PUT "/api/admin/utilisateurs/$($admin.utilisateur.id)/activation" '{"isActive":false}' $d) 409
}

$cmd2 = Req POST "/api/commandes" '{"restaurantId":1,"adresseLivraison":"8 avenue Habib Bourguiba, Tunis","telephoneLivraison":"0021698765432","lignes":[{"produitId":2,"quantite":1}]}' $a
Expect "seconde commande" $cmd2 201
if ($cmd2.Status -eq 201) {
    $cmd2Id = ($cmd2.Body | ConvertFrom-Json).id
    Expect "annulation commande EnAttente" (Req POST "/api/commandes/$cmd2Id/annuler" $null $a) 200
}

Expect "produit indisponible" (Req POST "/api/commandes" '{"restaurantId":10,"adresseLivraison":"12 rue de la Medina, Tunis","telephoneLivraison":"0021612345678","lignes":[{"produitId":30,"quantite":1}]}' $a) 409
Expect "deux restaurants" (Req POST "/api/commandes" '{"restaurantId":1,"adresseLivraison":"12 rue de la Medina, Tunis","telephoneLivraison":"0021612345678","lignes":[{"produitId":1,"quantite":1},{"produitId":4,"quantite":1}]}' $a) 409
Expect "quantite hors limite" (Req POST "/api/commandes" '{"restaurantId":1,"adresseLivraison":"12 rue de la Medina, Tunis","telephoneLivraison":"0021612345678","lignes":[{"produitId":1,"quantite":21}]}' $a) 400

$autreBody = "{`"nom`":`"Autre`",`"prenom`":`"Client`",`"email`":`"$autreEmail`",`"motDePasse`":`"Autre123!`"}"
$autreResp = Req POST "/api/auth/inscription" $autreBody $null
Expect "inscription autre client" $autreResp 201
if ($autreResp.Status -eq 201) {
    $autre = $autreResp.Body | ConvertFrom-Json
    Expect "changement de role" (Req PUT "/api/admin/utilisateurs/$($autre.utilisateur.id)/role" '{"role":"RestaurantManager"}' $d) 200
    Expect "desactivation" (Req PUT "/api/admin/utilisateurs/$($autre.utilisateur.id)/activation" '{"isActive":false}' $d) 200
    Expect "connexion compte desactive" (Req POST "/api/auth/connexion" "{`"email`":`"$autreEmail`",`"motDePasse`":`"Autre123!`"}" $null) 401
}

$refreshBody = @{ refreshToken = $oldRefresh } | ConvertTo-Json -Compress
$refResp = Req POST "/api/auth/refresh" $refreshBody $null
Expect "refresh" $refResp 200
if ($refResp.Status -eq 200) {
    $ref = $refResp.Body | ConvertFrom-Json
    Expect "reutilisation ancien refresh" (Req POST "/api/auth/refresh" $refreshBody $null) 401
    $logoutBody = @{ refreshToken = $ref.refreshToken } | ConvertTo-Json -Compress
    Expect "deconnexion" (Req POST "/api/auth/deconnexion" $logoutBody $null) 204
    Expect "refresh apres deconnexion" (Req POST "/api/auth/refresh" $logoutBody $null) 401
}

$verrouInscription = "{`"nom`":`"Verrou`",`"prenom`":`"Test`",`"email`":`"$verrouEmail`",`"motDePasse`":`"Verrou123!`"}"
Req POST "/api/auth/inscription" $verrouInscription $null | Out-Null
$mauvais = "{`"email`":`"$verrouEmail`",`"motDePasse`":`"Mauvais123!`"}"
for ($i = 1; $i -le 5; $i++) { Req POST "/api/auth/connexion" $mauvais $null | Out-Null }
$bonVerrou = "{`"email`":`"$verrouEmail`",`"motDePasse`":`"Verrou123!`"}"
Expect "compte verrouille apres 5 echecs" (Req POST "/api/auth/connexion" $bonVerrou $null) 401

$inexistant = "{`"email`":`"$inexistantEmail`",`"motDePasse`":`"Inexistant123!`"}"
if ($SkipRateLimit) {
    [Console]::WriteLine("Rate-limit test skipped.")
} else {
    [Console]::WriteLine("Waiting 61s to reset rate-limit window...")
    Start-Sleep -Seconds 61
    $script:rateTestActive = $true
    $limitHit = 0
    for ($i = 1; $i -le 21; $i++) {
        $r = Req POST "/api/auth/connexion" $inexistant $null
        if ($r.Status -eq 429) { $limitHit = $i }
    }
    $script:rateTestActive = $false
    [Console]::WriteLine("RATE_LIMIT_HIT_AT=$limitHit")
    if ($limitHit -ne 21) { $script:failures++ }
    [Console]::WriteLine("Waiting 61s before exit to reset rate-limit window...")
    Start-Sleep -Seconds 61
}

[Console]::WriteLine("FAILURES=$script:failures")
if ($script:failures -gt 0) { exit 1 }
