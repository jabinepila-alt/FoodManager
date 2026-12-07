using FoodManager.Donnees;
using FoodManager.Fenetres;

namespace FoodManager;

internal static class Program
{
    [STAThread]   // Single Thread Apartment : obligatoire pour les boîtes de dialogue Windows
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        BaseDonnees.Initialiser();

        var repo = new UtilisateurRepository();
        repo.CreerSiAbsent("admin", "admin123", "Administrateur");
        repo.CreerSiAbsent("employe", "employe123", "Utilisateur");

        using var connexion = new FormConnexion();
        if (connexion.ShowDialog() != DialogResult.OK) return;

        Application.Run(new FormPrincipal(connexion.Connecte!));
    }
}