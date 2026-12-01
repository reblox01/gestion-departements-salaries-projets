# Contrôle 4IIR 2026 — Gestion des Départements, Salariés et Projets

Application web de gestion développée avec **ASP.NET Core MVC 9** et **Entity Framework Core 9** selon
l'approche **Code First**, réalisée dans le cadre du contrôle 4IIR 2026.

**Nommage** — l'énoncé impose que le *projet* porte le nom de la machine de l'étudiant :
le dossier, le fichier `DESKTOP-HGMOAAO.csproj` et le namespace `DESKTOP_HGMOAAO` respectent donc
cette contrainte. Le dépôt GitHub, lui, porte un nom descriptif :
`gestion-departements-salaries-projets`.

---

## 1. Fonctionnalités

| Module | Contenu |
|---|---|
| **Départements** | Liste, détail (avec les salariés rattachés), ajout, modification, suppression |
| **Salariés** | Liste, détail (avec les projets pilotés), ajout, modification, suppression |
| **Projets** | Liste avec **recherche avancée sur les 9 attributs** (12 critères), détail, ajout, modification, suppression |

Règles métier appliquées et vérifiées en base :

- un département qui contient des salariés ne peut pas être supprimé (`DeleteBehavior.Restrict`) ;
- les codes département, matricule et code projet sont **uniques** (index SQL uniques) ;
- la suppression d'un salarié détache ses projets sans les supprimer (`DeleteBehavior.SetNull`).

---

## 2. Correspondance avec le cahier des charges

| # | Exigence | Réalisation |
|---|---|---|
| 1 | Projet MVC Core, approche Code First | `dotnet new mvc`, `AppDbContext` enregistré dans `Program.cs` |
| 2 | Template Bootstrap pour tout le site | `Views/Shared/_Layout.cshtml` (navbar, cartes, tableaux, alertes) appliqué à toutes les vues |
| 3 | Deux classes de modèle | `Models/Departement.cs`, `Models/Salarie.cs` (relation 1—N) |
| 4 | Interface graphique : ajout / modification / suppression / détail | 5 actions + 5 vues par entité, formulaires factorisés dans un partial |
| 5 | Troisième classe + mise à jour de la base **avec historique** | `Models/Projet.cs` ajoutée par la migration `AjoutClasseProjet` (2 migrations conservées) |
| 6 | Contrôleur + vues de la 3ᵉ classe, recherche avancée sur **tous** les attributs | `ProjetsController.Index(ProjetSearchViewModel)` — 12 critères couvrant les 9 attributs (dont `Id`) |
| 7 | Gestion des exceptions `try/catch` | `try/catch` sur toutes les actions, `DbUpdateException`, `DbUpdateConcurrencyException`, `ILogger`, gestionnaire global |

---

## 3. Démarrage rapide

### Prérequis

- [.NET SDK 9.0](https://dotnet.microsoft.com/download) (testé avec 9.0.306)
- SQL Server (testé avec **SQL Server 2022 Express**, instance `.\SQLEXPRESS`) ou LocalDB

### Lancer l'application

```bash
git clone https://github.com/reblox01/gestion-departements-salaries-projets.git
cd gestion-departements-salaries-projets

dotnet restore
dotnet run
```

Puis ouvrir <http://localhost:5249>.

> Au démarrage, `Program.cs` applique automatiquement les migrations en attente
> (`Database.MigrateAsync()`) puis insère un jeu de données de démonstration si la base est vide.
> Aucune commande `dotnet ef` n'est nécessaire pour une première utilisation.

### Chaîne de connexion

`appsettings.json` :

```json
"DefaultConnection": "Server=.\\SQLEXPRESS;Database=Controle4IIR2026;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
```

Variante LocalDB si l'instance `SQLEXPRESS` n'est pas disponible :

```
Server=(localdb)\MSSQLLocalDB;Database=Controle4IIR2026;Trusted_Connection=True
```

---

## 4. Recherche avancée (classe `Projet`)

Tous les attributs sont interrogeables, seuls les critères renseignés restreignent le résultat :

| Critère | Type de filtre |
|---|---|
| `Id` | égalité |
| `Code` | contient (`LIKE`) |
| `Nom` | contient (`LIKE`) |
| `DateDebutDu` / `DateDebutAu` | intervalle sur la date de début |
| `DateFinDu` / `DateFinAu` | intervalle sur la date de fin |
| `BudgetMin` / `BudgetMax` | intervalle sur le budget |
| `Statut` | égalité (liste déroulante) |
| `Description` | contient (`LIKE`) |
| `ResponsableId` | égalité (liste déroulante) |

La requête est composée dynamiquement sur un `IQueryable` puis exécutée **une seule fois** par SQL Server :

```csharp
IQueryable<Projet> query = _context.Projets.Include(p => p.Responsable).AsNoTracking();

if (vm.Id.HasValue)
    query = query.Where(p => p.Id == vm.Id.Value);

if (!string.IsNullOrWhiteSpace(vm.Nom))
    query = query.Where(p => p.Nom.Contains(vm.Nom.Trim()));

if (vm.BudgetMin.HasValue)
    query = query.Where(p => p.Budget >= vm.BudgetMin.Value);

if (!string.IsNullOrWhiteSpace(vm.Statut))
    query = query.Where(p => p.Statut == vm.Statut);

vm.Resultats = await query.OrderBy(p => p.Code).ToListAsync();
```

Résultats mesurés sur le jeu de démonstration (6 projets) :

| Critères | Résultats |
|---|---|
| *(aucun)* | 6 |
| Statut = En cours | 3 |
| Budget ≥ 20 000 | 3 |
| Statut = En cours **et** Budget ≥ 20 000 | 2 |
| Intitulé contient « portail » | 1 |
| Date de début ≥ 01/02/2026 | 3 |
| Responsable = salarié n°3 | 1 |
| Description contient « ERP » | 1 |
| Identifiant égal à celui d'un projet créé | 1 |

---

## 5. Base de données et migrations

Deux migrations successives, historique conservé dans `__EFMigrationsHistory` :

| Migration | Contenu |
|---|---|
| `20261130223030_InitialCreate` | tables `Departements` et `Salaries`, index uniques, contrainte `Restrict` |
| `20261130223207_AjoutClasseProjet` | table `Projets`, clé étrangère vers `Salaries`, `SetNull`, index unique sur `Code` |

```bash
dotnet ef migrations list        # état des migrations
dotnet ef migrations script      # script SQL complet
dotnet ef database drop --force  # remise à zéro (démonstration)
```

---

## 6. Structure du projet

```
DESKTOP-HGMOAAO/                     nom du projet (racine du dépôt)
├── Controllers/
│   ├── HomeController.cs            tableau de bord + page d'erreur
│   ├── DepartementsController.cs    CRUD Département
│   ├── SalariesController.cs        CRUD Salarié
│   └── ProjetsController.cs         CRUD + recherche avancée
├── Data/
│   ├── AppDbContext.cs              DbContext + Fluent API
│   └── DbSeeder.cs                  jeu de données de démonstration
├── Migrations/                      2 migrations + snapshot
├── Models/
│   ├── Departement.cs
│   ├── Salarie.cs
│   ├── Projet.cs
│   └── ViewModels/ProjetSearchViewModel.cs
├── Views/
│   ├── Departements/  Salaries/  Projets/
│   ├── Home/Index.cshtml
│   └── Shared/_Layout.cshtml
├── docs/
│   ├── Documentation-Complete.docx   documentation technique complète (17 pages)
│   ├── Documentation-Complete.pdf
│   └── archive/                      version 1 conservée (20 pages)
├── wwwroot/                         Bootstrap 5, jQuery, validation, css/site.css
├── appsettings.json                 chaîne de connexion
└── Program.cs                       configuration et démarrage
```

---

## 7. Documentation

Le document **`docs/Documentation-Complete.pdf`** (17 pages) détaille :

1. la synthèse de l'audit et les indicateurs de l'état final ;
2. le cadrage et la correspondance avec les sept exigences ;
3. l'architecture de la solution ;
4. l'approche Code First et le versionnement du schéma ;
5. les classes de modèle et les relations ;
6. le `DbContext` et la configuration Fluent API ;
7. les migrations et l'historique de la base ;
8. le démarrage et le pipeline ASP.NET Core ;
9. les contrôleurs et les vues CRUD ;
10. le template Bootstrap ;
11. la recherche avancée (composition `IQueryable` et traduction SQL réelle) ;
12. la stratégie de gestion des exceptions ;
13. la sécurité ;
14. la recette fonctionnelle (37/37) et les résultats mesurés ;
15. les sept corrections appliquées lors de l'audit ;
16. des annexes : schéma SQL, commandes, questions de soutenance, limites et pistes d'évolution.

La version précédente (20 pages, antérieure à l'audit) est conservée dans
`docs/archive/Documentation-Complete-v1.docx` et `.pdf` pour traçabilité.

### Corrections issues de l'audit

| # | Défaut | Correction |
|---|---|---|
| 1 | Une base injoignable faisait échouer le démarrage | Amorçage (`MigrateAsync` + seed) entouré d'un `try/catch` journalisé |
| 2 | La recherche ignorait l'attribut `Id` | Critère `Id` ajouté au ViewModel, au contrôleur et à la vue |
| 3 | `ex.Message` renvoyé à l'utilisateur | Message générique, détail conservé dans les journaux |
| 4 | Message de suppression de salarié trompeur | Message corrigé, cohérent avec `SetNull` |
| 5 | Page d'erreur en anglais | Réécrite en français avec retour à l'accueil |
| 6 | Effet de la suppression d'un salarié non expliqué | Note explicite dans la vue `Delete` |
| 7 | Ressources statiques en 404 lors d'un lancement direct depuis `bin` en Production | `builder.WebHost.UseStaticWebAssets();` ajouté dans `Program.cs` ; vérifié dans Chrome : Bootstrap, jQuery, `site.css` et favicon en 200 |

La vérification navigateur a aussi couvert les pages `Projets`, `Départements`, `Salaries`, les formulaires de création, un détail et une confirmation de suppression : aucune requête en erreur, aucune nouvelle erreur console, et recherche opérationnelle par `Code` et par `Id`.

---

## 8. Environnement de référence

| Composant | Version |
|---|---|
| Système | Windows 10 Pro (10.0.26100) |
| Machine / projet | `DESKTOP-HGMOAAO` |
| SDK .NET | 9.0.306 |
| ASP.NET Core MVC | net9.0 |
| Entity Framework Core | 9.0.23 (`SqlServer`, `Tools`, `Design`) |
| `dotnet-ef` | 9.0.23 |
| SGBD | SQL Server 2022 Express 16.0.1000.6 (`.\SQLEXPRESS`) |
| Base | `Controle4IIR2026` |
| Interface | Bootstrap 5 (servi en local depuis `wwwroot/lib`) |
