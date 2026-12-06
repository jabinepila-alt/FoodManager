using FoodManager.Modeles;

namespace FoodManager.Donnees;

public class CategorieRepository
{
    public List<Categorie> ListerToutes()
    {
        var liste = new List<Categorie>();

        using var connexion = BaseDonnees.Ouvrir();
        using var cmd = connexion.CreateCommand();
        cmd.CommandText = "SELECT Id, Libelle FROM Categorie ORDER BY Libelle";

        using var lecteur = cmd.ExecuteReader();
        while (lecteur.Read())
            liste.Add(new Categorie(lecteur.GetInt32(0), lecteur.GetString(1)));

        return liste;
    }
}