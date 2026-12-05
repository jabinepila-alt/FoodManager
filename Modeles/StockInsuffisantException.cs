namespace FoodManager.Modeles;

public class StockInsuffisantException : Exception
{
    public int Manque { get; }

    public StockInsuffisantException(int manque)
        : base("Sortie refusée : stock insuffisant.")
    {
        Manque = manque;
    }
}