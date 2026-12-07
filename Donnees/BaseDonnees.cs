using Microsoft.Data.Sqlite;

namespace FoodManager.Donnees;

public static class BaseDonnees
{
    private const string ChaineConnexion = "Data Source=foodmanager.db";

    public static SqliteConnection Ouvrir()
    {
        var connexion = new SqliteConnection(ChaineConnexion);
        connexion.Open();

        using var cmd = connexion.CreateCommand();
        cmd.CommandText = "PRAGMA foreign_keys = ON;";
        cmd.ExecuteNonQuery();

        return connexion;
    }

    public static void Initialiser()
    {
        using var connexion = Ouvrir();
        using var cmd = connexion.CreateCommand();
        cmd.CommandText = """
            CREATE TABLE IF NOT EXISTS Categorie (
                Id      INTEGER PRIMARY KEY AUTOINCREMENT,
                Libelle TEXT NOT NULL UNIQUE
            );
            CREATE TABLE IF NOT EXISTS Produit (
                Id             INTEGER PRIMARY KEY AUTOINCREMENT,
                Nom            TEXT NOT NULL,
                Type           TEXT NOT NULL CHECK (Type IN ('Frais', 'Sec')),
                Quantite       INTEGER NOT NULL DEFAULT 0 CHECK (Quantite >= 0),
                SeuilAlerte    INTEGER NOT NULL DEFAULT 1,
                DatePeremption TEXT NOT NULL,
                IdCategorie    INTEGER NOT NULL REFERENCES Categorie(Id)
            );

                CREATE TABLE IF NOT EXISTS Utilisateur (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Identifiant TEXT NOT NULL UNIQUE,
                MotDePasseHash TEXT NOT NULL,
                Role TEXT NOT NULL CHECK (Role IN ('Administrateur','Utilisateur'))
            );
            CREATE TABLE IF NOT EXISTS MouvementStock (
                Id            INTEGER PRIMARY KEY AUTOINCREMENT,
                IdProduit     INTEGER NOT NULL REFERENCES Produit(Id) ON DELETE CASCADE,
                TypeMouvement TEXT NOT NULL CHECK (TypeMouvement IN ('Entree', 'Sortie')),
                Quantite      INTEGER NOT NULL CHECK (Quantite > 0),
                DateMouvement TEXT NOT NULL
            );
            INSERT OR IGNORE INTO Categorie (Libelle) VALUES
                ('Légumes'), ('Fruits'), ('Viandes et poissons'),
                ('Produits laitiers'), ('Céréales et féculents'),
                ('Boissons'), ('Autres');
            """;
        cmd.ExecuteNonQuery();
    }
}