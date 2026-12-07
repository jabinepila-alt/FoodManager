using System.Text;
using FoodManager.Donnees;
using FoodManager.Modeles;

namespace FoodManager.Services;

public class StockService
{
    private readonly ProduitRepository _produits;
    private readonly MouvementRepository _mouvements;
    private readonly CategorieRepository _categories;

    public StockService(ProduitRepository produits,
                        MouvementRepository mouvements,
                        CategorieRepository categories)
    {
        _produits = produits;
        _mouvements = mouvements;
        _categories = categories;
    }

    public void Entrer(Produit produit, int quantite)
    {
        if (quantite <= 0)
            throw new ArgumentException("La quantité doit être supérieure à zéro.");

        _mouvements.Enregistrer(produit.Id, TypeMouvement.Entree, quantite);
        produit.Quantite += quantite;
    }

    public void Sortir(Produit produit, int quantite)
    {
        if (quantite <= 0)
            throw new ArgumentException("La quantité doit être supérieure à zéro.");
        if (quantite > produit.Quantite)
            throw new StockInsuffisantException(quantite - produit.Quantite);

        _mouvements.Enregistrer(produit.Id, TypeMouvement.Sortie, quantite);
        produit.Quantite -= quantite;
    }

    public List<Produit> Rechercher(string texte) =>
        _produits.ListerTous()
                 .Where(p => p.Nom.Contains(texte, StringComparison.OrdinalIgnoreCase))
                 .ToList();

    public List<Produit> Alertes() =>
        _produits.ListerTous()
                 .Where(p => p.EstPerime || p.BientotPerime || p.StockBas)
                 .OrderBy(p => p.DatePeremption)
                 .ToList();

    public List<Produit> ListeCourses() =>
        _produits.ListerTous()
                 .Where(p => p.StockBas)
                 .OrderBy(p => p.Nom)
                 .ToList();

    public Dictionary<string, int> ProduitsParCategorie()
    {
        var libelles = _categories.ListerToutes()
                                  .ToDictionary(c => c.Id, c => c.Libelle);

        return _produits.ListerTous()
                        .GroupBy(p => libelles[p.IdCategorie])
                        .ToDictionary(g => g.Key, g => g.Count());
    }

    public void Exporter(IEnumerable<IExportable> elements, string chemin)
    {
        var lignes = new List<string> { "Nom;Quantite;Seuil;DatePeremption" };
        lignes.AddRange(elements.Select(e => e.VersCsv()));
        File.WriteAllLines(chemin, lignes, Encoding.UTF8);
    }

    public List<Categorie> Categories() => _categories.ListerToutes();

    public void AjouterProduit(Produit produit) => _produits.Ajouter(produit);

    public void ModifierProduit(Produit produit) => _produits.Modifier(produit);

    public void SupprimerProduit(int id) => _produits.Supprimer(id);

    public List<MouvementStock> Historique(int idProduit) =>
        _mouvements.ListerParProduit(idProduit);
}
   