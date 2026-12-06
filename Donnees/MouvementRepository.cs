using System.Globalization;
using FoodManager.Modeles;

namespace FoodManager.Donnees;

public class MouvementRepository
{
    public void Enregistrer(int idProduit, TypeMouvement type, int quantite)
    {
        int variation = type == TypeMouvement.Entree ? quantite : -quantite;

        using var connexion = BaseDonnees.Ouvrir();
        using var transaction = connexion.BeginTransaction();

        using (var maj = connexion.CreateCommand())
        {
            maj.Transaction = transaction;
            maj.CommandText = "UPDATE Produit SET Quantite = Quantite + $variation WHERE Id = $id";
            maj.Parameters.AddWithValue("$variation", variation);
            maj.Parameters.AddWithValue("$id", idProduit);
            maj.ExecuteNonQuery();
        }

        using (var ajout = connexion.CreateCommand())
        {
            ajout.Transaction = transaction;
            ajout.CommandText =
                "INSERT INTO MouvementStock (IdProduit, TypeMouvement, Quantite, DateMouvement) " +
                "VALUES ($id, $type, $qte, $date)";
            ajout.Parameters.AddWithValue("$id", idProduit);
            ajout.Parameters.AddWithValue("$type", type.ToString());
            ajout.Parameters.AddWithValue("$qte", quantite);
            ajout.Parameters.AddWithValue("$date",
                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture));
            ajout.ExecuteNonQuery();
        }

        transaction.Commit();
    }

    public List<MouvementStock> ListerParProduit(int idProduit)
    {
        var liste = new List<MouvementStock>();

        using var connexion = BaseDonnees.Ouvrir();
        using var cmd = connexion.CreateCommand();
        cmd.CommandText =
            "SELECT Id, IdProduit, TypeMouvement, Quantite, DateMouvement " +
            "FROM MouvementStock WHERE IdProduit = $id ORDER BY DateMouvement DESC";
        cmd.Parameters.AddWithValue("$id", idProduit);

        using var lecteur = cmd.ExecuteReader();
        while (lecteur.Read())
        {
            liste.Add(new MouvementStock(
                lecteur.GetInt32(0),
                lecteur.GetInt32(1),
                Enum.Parse<TypeMouvement>(lecteur.GetString(2)),
                lecteur.GetInt32(3),
                DateTime.ParseExact(lecteur.GetString(4), "yyyy-MM-dd HH:mm:ss",
                    CultureInfo.InvariantCulture)));
        }

        return liste;
    }
}