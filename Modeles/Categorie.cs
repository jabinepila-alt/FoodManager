namespace FoodManager.Modeles;

public class Categorie
{
    public int Id { get; }
    public string Libelle { get; }

    public Categorie(int id, string libelle)
    {
        Id = id;
        Libelle = libelle;
    }
}