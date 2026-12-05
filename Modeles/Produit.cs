namespace FoodManager.Modeles;

public abstract class Produit : IExportable
{
    private string _nom = "";
    private int _quantite;

    public int Id { get; set; }
    public int SeuilAlerte { get; set; }
    public DateTime DatePeremption { get; set; }
    public int IdCategorie { get; set; }

    public string Nom
    {
        get => _nom;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Le nom est obligatoire.");
            _nom = value.Trim();
        }
    }

    public int Quantite
    {
        get => _quantite;
        set
        {
            if (value < 0)
                throw new ArgumentOutOfRangeException(nameof(value), "La quantité ne peut pas être négative.");
            _quantite = value;
        }
    }

    protected Produit(string nom, int quantite, int seuilAlerte,
                      DateTime datePeremption, int idCategorie)
    {
        Nom = nom;
        Quantite = quantite;
        SeuilAlerte = seuilAlerte;
        DatePeremption = datePeremption;
        IdCategorie = idCategorie;
    }

    public abstract string Type { get; }
    public abstract int DelaiAlerteJours { get; }

    public bool EstPerime => DatePeremption.Date < DateTime.Today;

    public bool BientotPerime =>
        !EstPerime && DatePeremption.Date <= DateTime.Today.AddDays(DelaiAlerteJours);

    public bool StockBas => Quantite <= SeuilAlerte;

    public string VersCsv() =>
        $"{Nom};{Quantite};{SeuilAlerte};{DatePeremption:yyyy-MM-dd}";
}