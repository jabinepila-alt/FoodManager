using FoodManager.Donnees;
using FoodManager.Modeles;

namespace FoodManager.Fenetres;

public class FormConnexion : Form
{
    // Dimensions de la fenêtre. Toutes les positions ci-dessous en dépendent :
    // pour changer la taille, on ne modifie que ces deux nombres.
    private const int LargeurFenetre = 600;
    private const int HauteurFenetre = 600;

    // Taille des champs et du bouton, et position pour les CENTRER horizontalement
    private const int LargeurChamp = 340;
    private const int XChamp = (LargeurFenetre - LargeurChamp) / 2;   // = 130

    private readonly TextBox txtIdentifiant = new();
    private readonly TextBox txtMotDePasse = new();
    private readonly Button btnConnexion = new() { Text = "SE CONNECTER" };
    private readonly UtilisateurRepository _repo = new();
    private int _essais;

    public Utilisateur? Connecte { get; private set; }

    public FormConnexion()
    {
        Text = "FoodManager - Connexion";
        ClientSize = new Size(LargeurFenetre, HauteurFenetre);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Theme.VertFonce;          // le bas de la fenêtre est vert foncé
        AcceptButton = btnConnexion;          // la touche Entrée valide

        // Bandeau du haut (terracotta) : logo, nom, slogan
        var entete = new Panel { Dock = DockStyle.Top, Height = 250, BackColor = Theme.Terracotta };
        entete.Controls.Add(CreerTexte("🥕", 44, 28, 95, FontStyle.Regular, "Segoe UI Emoji"));
        entete.Controls.Add(CreerTexte("FoodManager", 28, 124, 56, FontStyle.Bold));
        entete.Controls.Add(CreerTexte("Vos provisions, toujours à jour", 12, 190, 36, FontStyle.Regular));
        Controls.Add(entete);

        // Champs de saisie : fond blanc arrondi, centrés
        Controls.Add(CreerChamp(txtIdentifiant, 300, "Identifiant", false));
        Controls.Add(CreerChamp(txtMotDePasse, 368, "Mot de passe", true));

        // Bouton principal, centré
        btnConnexion.SetBounds(XChamp, 450, LargeurChamp, 54);
        Theme.Styler(btnConnexion, StyleBouton.Principal);
        btnConnexion.Font = Theme.Police(13, FontStyle.Bold);
        btnConnexion.Click += btnConnexion_Click;
        Controls.Add(btnConnexion);
    }

    // Texte centré sur TOUTE la largeur de la fenêtre (Width = LargeurFenetre,
    // alignement au milieu) : il reste donc centré quelle que soit la taille choisie.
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
            Width = LargeurFenetre,
            Height = hauteur
        };

    // Un champ = un panneau blanc arrondi contenant une TextBox sans bordure
    private static Panel CreerChamp(TextBox zone, int haut, string indication, bool motDePasse)
    {
        const int HauteurChamp = 52;

        zone.BorderStyle = BorderStyle.None;
        zone.BackColor = Color.White;
        zone.Font = Theme.Police(13);
        zone.PlaceholderText = indication;
        zone.UseSystemPasswordChar = motDePasse;
        zone.SetBounds(20, 13, LargeurChamp - 40, 28);

        var panneau = new Panel { BackColor = Color.White };
        panneau.SetBounds(XChamp, haut, LargeurChamp, HauteurChamp);
        panneau.Controls.Add(zone);
        Theme.Arrondir(panneau, 16);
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