# MediBook — Gestion des rendez-vous médicaux

Application web de gestion d'un cabinet médical, développée en **C# / ASP.NET Core MVC** dans le cadre du module **Technologie .NET (4IIR)**.

**Groupe 11** : El Ouardi Salma, El Farissi Amina — Encadrant : Dr. EL GHAZOUANI Mohamed — 2026/2027

## Fonctionnalités

- Connexion sécurisée avec trois rôles : **Admin**, **Secrétaire**, **Médecin**
- Gestion des **patients** (ajout, modification, recherche par nom ou CIN, historique)
- Gestion des **médecins** (compte de connexion créé automatiquement)
- Prise de **rendez-vous** avec vérification automatique :
  - pas de rendez-vous dans le passé
  - cabinet ouvert du lundi au samedi, de 8h à 18h
  - un médecin ne peut pas avoir deux rendez-vous qui se chevauchent
- **Consultations** et **ordonnances** imprimables
- **Tableau de bord** : patients, médecins, RDV du jour, recette du mois
- Chaque médecin ne voit que **ses propres** rendez-vous et consultations

## Technologies

| Technologie | Rôle |
| --- | --- |
| C# / .NET 10 | Langage et plateforme |
| ASP.NET Core MVC + Razor | Application web (Modèle – Vue – Contrôleur) |
| Entity Framework Core | Accès à la base de données |
| SQL Server LocalDB | Base de données `MediBookDb` |
| ASP.NET Core Identity | Comptes, mots de passe chiffrés, rôles |
| Bootstrap 5 + Bootstrap Icons | Interface |

## Lancer le projet

1. Installer **Visual Studio 2026** avec la charge de travail « Développement web et ASP.NET » (inclut .NET 10 et SQL Server LocalDB).
2. Cloner le dépôt puis ouvrir `MediBook.sln`.
3. Appuyer sur **F5**. La base de données est créée automatiquement au premier lancement, avec des données de test.
4. Le site s'ouvre sur `http://localhost:5070`.

## Comptes de démonstration

La page de connexion propose aussi des boutons de **connexion rapide**.

| Rôle | Email | Mot de passe |
| --- | --- | --- |
| Admin | admin@medibook.ma | Admin@123 |
| Secrétaire | secretaire@medibook.ma | Secret@123 |
| Médecin | karim.alaoui@medibook.ma | Medecin@123 |

## Structure

```
MediBook/
├── Models/          Patient, Medecin, RendezVous, Consultation
├── Data/            ApplicationDbContext, SeedData, MedecinHelper
├── Controllers/     Home, Patients, Medecins, RendezVous, Consultations
├── Views/           Pages Razor (.cshtml)
├── Areas/Identity/  Page de connexion personnalisée
├── wwwroot/css/     Feuille de style
└── Program.cs       Démarrage de l'application
```

La règle métier principale (vérification des créneaux) se trouve dans `Controllers/RendezVousController.cs`, méthode `VerifierCreneau`.
