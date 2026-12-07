using FoodManager.Modeles;
using FoodManager.Donnees;

namespace FoodManager
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            BaseDonnees.Initialiser();
            Application.Run(new FormPrincipal());
        }
    }
}