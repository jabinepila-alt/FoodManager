namespace FoodManager.Modeles;

public class MouvementStock
{
    public int Id { get; }
    public int IdProduit { get; }
    public TypeMouvement Type { get; }
    public int Quantite { get; }
    public DateTime DateMouvement { get; }

    public MouvementStock(int id, int idProduit, TypeMouvement type,
                          int quantite, DateTime dateMouvement)
    {
        Id = id;
        IdProduit = idProduit;
        Type = type;
        Quantite = quantite;
        DateMouvement = dateMouvement;
    }
}