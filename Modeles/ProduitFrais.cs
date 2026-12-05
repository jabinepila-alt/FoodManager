namespace FoodManager.Modeles;

public class ProduitFrais : Produit
{
    public ProduitFrais(string nom, int quantite, int seuilAlerte,
                        DateTime datePeremption, int idCategorie)
        : base(nom, quantite, seuilAlerte, datePeremption, idCategorie) { }

    public override string Type => "Frais";
    public override int DelaiAlerteJours => 3;
}