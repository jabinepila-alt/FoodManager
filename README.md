# FoodManager

Application de bureau Windows pour suivre les provisions alimentaires d'un foyer : ce qu'il y a en stock, ce qui va périmer et ce qu'il faut racheter.

Projet réalisé en C# dans le cadre du cours de programmation (Bachelor 2 IT).

## Fonctionnalités

- Ajouter, modifier, supprimer et rechercher un produit
- Produits **frais** et **secs**, classés par catégorie
- Entrées et sorties de stock, avec historique des mouvements
- Alertes visuelles dans le tableau :
  - rouge : produit périmé
  - orange : bientôt périmé (3 jours pour un produit frais, 14 jours pour un produit sec)
  - jaune : stock sous le seuil d'alerte
- Liste de courses (produits en stock bas) exportée en fichier CSV
- Statistiques : nombre de produits par catégorie
- Refus d'une sortie supérieure au stock disponible

## Technologies

- C# et .NET (Windows Forms)
- SQLite, via le paquet NuGet `Microsoft.Data.Sqlite`
- LINQ pour les filtres, les tris et les regroupements

## Architecture

Le code est organisé en couches. Chaque couche n'appelle que celle du dessous.

| Dossier | Rôle |
| --- | --- |
| `Fenetres/` et `FormPrincipal.cs` | Interface Windows Forms. Aucun SQL, aucun calcul métier. |
| `Services/` | Règles métier : mouvements de stock, alertes, liste de courses, statistiques, export CSV. |
| `Donnees/` | Accès à la base SQLite : un repository par table, requêtes paramétrées. |
| `Modeles/` | Classes métier : `Produit` (abstraite), `ProduitFrais`, `ProduitSec`, `Categorie`, `MouvementStock`, interface `IExportable`, exception `StockInsuffisantException`. |

Notions de programmation orientée objet utilisées : encapsulation (validation dans les propriétés), héritage et polymorphisme (`ProduitFrais` et `ProduitSec` redéfinissent le délai d'alerte), interface (`IExportable`), exception personnalisée.

## Base de données

La base `foodmanager.db` est créée automatiquement au premier lancement, à côté de l'exécutable. Elle contient trois tables :

- `Categorie` : les catégories d'aliments (insérées au démarrage)
- `Produit` : les produits en stock
- `MouvementStock` : l'historique des entrées et des sorties

Les mouvements de stock sont enregistrés dans une transaction : la quantité et l'historique sont modifiés ensemble, ou pas du tout.

## Lancer le projet

Prérequis : Windows et Visual Studio avec la charge de travail « Développement Desktop .NET ».

1. Cloner le dépôt
2. Ouvrir `FoodManager.sln` dans Visual Studio
3. Appuyer sur F5

Le fichier de base de données n'est pas versionné : il est créé vide au premier lancement.
