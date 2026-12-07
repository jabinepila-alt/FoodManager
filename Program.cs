using FoodManager;
using FoodManager.Donnees;
using FoodManager.Fenetres;

ApplicationConfiguration.Initialize();
BaseDonnees.Initialiser();

var repo = new UtilisateurRepository();
repo.CreerSiAbsent("admin", "admin123", "Administrateur");
repo.CreerSiAbsent("employe", "employe123", "Utilisateur");

using (var connexion = new FormConnexion())
{
    if (connexion.ShowDialog() != DialogResult.OK) return;
    Application.Run(new FormPrincipal(connexion.Connecte!));
}