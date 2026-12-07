using System.Security.Cryptography;
using System.Text;
using FoodManager.Modeles;

namespace FoodManager.Donnees;

public class UtilisateurRepository
{
    public static string Hacher(string mdp) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(mdp)));

    public void CreerSiAbsent(string identifiant, string mdp, string role)
    {
        using var cn = BaseDonnees.Ouvrir();
        using var cmd = cn.CreateCommand();
        cmd.CommandText = "INSERT OR IGNORE INTO Utilisateur (Identifiant, MotDePasseHash, Role) VALUES (@i, @h, @r)";
        cmd.Parameters.AddWithValue("@i", identifiant);
        cmd.Parameters.AddWithValue("@h", Hacher(mdp));
        cmd.Parameters.AddWithValue("@r", role);
        cmd.ExecuteNonQuery();
    }

    public Utilisateur? Authentifier(string identifiant, string mdp)
    {
        using var cn = BaseDonnees.Ouvrir();
        using var cmd = cn.CreateCommand();
        cmd.CommandText = "SELECT Id, Identifiant, Role FROM Utilisateur WHERE Identifiant = @i AND MotDePasseHash = @h";
        cmd.Parameters.AddWithValue("@i", identifiant);
        cmd.Parameters.AddWithValue("@h", Hacher(mdp));
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;
        return new Utilisateur { Id = r.GetInt32(0), Identifiant = r.GetString(1), Role = r.GetString(2) };
    }
}