namespace FoodManager.Modeles;

public class ProduitSec : Produit
{
    public ProduitSec(string nom, int quantite, int seuilAlerte,
                      DateTime datePeremption, int idCategorie)
        : base(nom, quantite, seuilAlerte, datePeremption, idCategorie) { }

    public override string Type => "Sec";
    public override int DelaiAlerteJours => 14;
}