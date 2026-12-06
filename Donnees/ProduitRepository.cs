
using System.Globalization;
using FoodManager.Modeles;
using Microsoft.Data.Sqlite;

namespace FoodManager.Donnees;

public class ProduitRepository
{
    public void Ajouter(Produit p)
    {
        using var connexion = BaseDonnees.Ouvrir();
        using var cmd = connexion.CreateCommand();
        cmd.CommandText =
            "INSERT INTO Produit (Nom, Type, Quantite, SeuilAlerte, DatePeremption, IdCategorie) " +
            "VALUES ($nom, $type, $qte, $seuil, $date, $cat); " +
            "SELECT last_insert_rowid();";
        Remplir(cmd, p);
        p.Id = Convert.ToInt32(cmd.ExecuteScalar());
    }

    public List<Produit> ListerTous()
    {
        var liste = new List<Produit>();

        using var connexion = BaseDonnees.Ouvrir();
        using var cmd = connexion.CreateCommand();
        cmd.CommandText =
            "SELECT Id, Nom, Type, Quantite, SeuilAlerte, DatePeremption, IdCategorie " +
            "FROM Produit ORDER BY DatePeremption";

        using var lecteur = cmd.ExecuteReader();
        while (lecteur.Read())
            liste.Add(Construire(lecteur));

        return liste;
    }

    public void Modifier(Produit p)
    {
        using var connexion = BaseDonnees.Ouvrir();
        using var cmd = connexion.CreateCommand();
        cmd.CommandText =
            "UPDATE Produit SET Nom = $nom, Type = $type, Quantite = $qte, " +
            "SeuilAlerte = $seuil, DatePeremption = $date, IdCategorie = $cat " +
            "WHERE Id = $id";
        Remplir(cmd, p);
        cmd.Parameters.AddWithValue("$id", p.Id);
        cmd.ExecuteNonQuery();
    }

    public void Supprimer(int id)
    {
        using var connexion = BaseDonnees.Ouvrir();
        using var cmd = connexion.CreateCommand();
        cmd.CommandText = "DELETE FROM Produit WHERE Id = $id";
        cmd.Parameters.AddWithValue("$id", id);
        cmd.ExecuteNonQuery();
    }

    private static void Remplir(SqliteCommand cmd, Produit p)
    {
        cmd.Parameters.AddWithValue("$nom", p.Nom);
        cmd.Parameters.AddWithValue("$type", p.Type);
        cmd.Parameters.AddWithValue("$qte", p.Quantite);
        cmd.Parameters.AddWithValue("$seuil", p.SeuilAlerte);
        cmd.Parameters.AddWithValue("$date",
            p.DatePeremption.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        cmd.Parameters.AddWithValue("$cat", p.IdCategorie);
    }

    private static Produit Construire(SqliteDataReader r)
    {
        string nom = r.GetString(1);
        string type = r.GetString(2);
        int quantite = r.GetInt32(3);
        int seuil = r.GetInt32(4);
        DateTime date = DateTime.ParseExact(
            r.GetString(5), "yyyy-MM-dd", CultureInfo.InvariantCulture);
        int idCategorie = r.GetInt32(6);

        Produit p = type == "Frais"
            ? new ProduitFrais(nom, quantite, seuil, date, idCategorie)
            : new ProduitSec(nom, quantite, seuil, date, idCategorie);

        p.Id = r.GetInt32(0);
        return p;
    }
}