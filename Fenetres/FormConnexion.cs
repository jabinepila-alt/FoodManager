using FoodManager.Donnees;
using FoodManager.Modeles;

namespace FoodManager.Fenetres;

public class FormConnexion : Form
{
    private readonly TextBox txtIdentifiant = new();
    private readonly TextBox txtMotDePasse = new();
    private readonly Button btnConnexion = new() { Text = "SE CONNECTER" };
    private readonly UtilisateurRepository _repo = new();
    private int _essais;

    public Utilisateur? Connecte { get; private set; }

    public FormConnexion()
    {
        Text = "FoodManager - Connexion";
        ClientSize = new Size(600, 600);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Theme.VertFonce;          // le bas de la fenêtre est vert foncé
        AcceptButton = btnConnexion;          // la touche Entrée valide

        // Bandeau du haut (terracotta) avec logo, nom et slogan
        var entete = new Panel { Dock = DockStyle.Top, Height = 200, BackColor = Theme.Terracotta };
        entete.Controls.Add(CreerTexte("🥕", 40, 22, 80, FontStyle.Regular, "Segoe UI Emoji"));
        entete.Controls.Add(CreerTexte("FoodManager", 24, 105, 45, FontStyle.Bold));
        entete.Controls.Add(CreerTexte("Vos provisions, toujours à jour", 11, 152, 30, FontStyle.Regular));
        Controls.Add(entete);

        // Champs de saisie sur fond blanc arrondi
        Controls.Add(CreerChamp(txtIdentifiant, 250, "Identifiant", false));
        Controls.Add(CreerChamp(txtMotDePasse, 312, "Mot de passe", true));

        // Bouton principal
        btnConnexion.SetBounds(50, 392, 300, 48);
        Theme.Styler(btnConnexion, StyleBouton.Principal);
        btnConnexion.Font = Theme.Police(12, FontStyle.Bold);
        btnConnexion.Click += btnConnexion_Click;
        Controls.Add(btnConnexion);
    }

    // Crée un texte centré sur toute la largeur du bandeau
    private static Label CreerTexte(string texte, float taille, int haut, int hauteur,
        FontStyle style, string police = "Segoe UI") => new()
        {
            Text = texte,
            Font = new Font(police, taille, style),
            ForeColor = Theme.Creme,
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleCenter,
            AutoSize = false,
            Left = 0,
            Top = haut,
            Width = 400,
            Height = hauteur
        };

    // Un champ = un panneau blanc arrondi contenant une TextBox sans bordure
    private static Panel CreerChamp(TextBox zone, int haut, string indication, bool motDePasse)
    {
        zone.BorderStyle = BorderStyle.None;
        zone.BackColor = Color.White;
        zone.Font = Theme.Police(12);
        zone.PlaceholderText = indication;
        zone.UseSystemPasswordChar = motDePasse;
        zone.SetBounds(16, 11, 268, 24);

        var panneau = new Panel { BackColor = Color.White };
        panneau.SetBounds(50, haut, 300, 46);
        panneau.Controls.Add(zone);
        Theme.Arrondir(panneau, 14);
        return panneau;
    }

    // La logique de connexion est identique à la version précédente
    private void btnConnexion_Click(object? sender, EventArgs e)
    {
        try
        {
            var utilisateur = _repo.Authentifier(txtIdentifiant.Text.Trim(), txtMotDePasse.Text);
            if (utilisateur != null)
            {
                Connecte = utilisateur;
                DialogResult = DialogResult.OK;
                return;
            }

            _essais++;
            if (_essais >= 3)
            {
                MessageBox.Show("Trois échecs : fermeture de l'application.", "Connexion",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.Cancel;
                return;
            }
            MessageBox.Show($"Identifiant ou mot de passe incorrect ({_essais}/3).", "Connexion",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtMotDePasse.Clear();
            txtMotDePasse.Focus();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Erreur : " + ex.Message, "Connexion",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}