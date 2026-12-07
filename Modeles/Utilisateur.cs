namespace FoodManager.Modeles;

public class Utilisateur
{
    public int Id { get; set; }
    public string Identifiant { get; set; } = "";
    public string Role { get; set; } = "";
    public bool EstAdmin => Role == "Administrateur";
}