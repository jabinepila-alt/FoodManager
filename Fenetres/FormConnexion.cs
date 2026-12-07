using System.Drawing.Drawing2D;
using FoodManager.Donnees;
using FoodManager.Modeles;

namespace FoodManager.Fenetres;

public class FormConnexion : Form
{
    private readonly TextBox txtIdentifiant = new();
    private readonly TextBox txtMotDePasse = new();
    private readonly Button btnConnexion = new();
    private readonly UtilisateurRepository _repo = new();
    private int _essais;

    public Utilisateur? Connecte { get; private set; }

    public FormConnexion()
    {
        Text = "FoodManager - Connexion";
        ClientSize = new Size(380, 460);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        DoubleBuffered = true;
        AcceptButton = btnConnexion;

        Controls.Add(CreerTexte("🥗", 40, 40, 70, FontStyle.Regular, "Segoe UI Emoji"));
        Controls.Add(CreerTexte("FoodManager", 22, 115, 50, FontStyle.Bold));
        Controls.Add(CreerTexte("Connexion", 12, 165, 30, FontStyle.Regular));

        Controls.Add(CreerChamp(txtIdentifiant, 225, "Identifiant", false));
        Controls.Add(CreerChamp(txtMotDePasse, 280, "Mot de passe", true));

        btnConnexion.Text = "SE CONNECTER";
        btnConnexion.SetBounds(50, 345, 280, 44);
        btnConnexion.FlatStyle = FlatStyle.Flat;
        btnConnexion.FlatAppearance.BorderSize = 0;
        btnConnexion.BackColor = Color.FromArgb(150, 200, 20);
        btnConnexion.ForeColor = Color.White;
        btnConnexion.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        btnConnexion.Cursor = Cursors.Hand;
        btnConnexion.Click += btnConnexion_Click;
        Controls.Add(btnConnexion);
    }

    // Dégradé vert dessiné en code (aucune image nécessaire)
    protected override void OnPaintBackground(PaintEventArgs e)
    {
        using var pinceau = new LinearGradientBrush(
            ClientRectangle, Color.FromArgb(150, 200, 90), Color.FromArgb(10, 45, 25), 90f);
        e.Graphics.FillRectangle(pinceau, ClientRectangle);
    }

    private static Label CreerTexte(string texte, float taille, int haut, int hauteur,
        FontStyle style, string police = "Segoe UI") => new()
        {
            Text = texte,
            Font = new Font(police, taille, style),
            ForeColor = Color.White,
            BackColor = Color.Transparent,
            TextAlign = ContentAlignment.MiddleCenter,
            AutoSize = false,
            Left = 0,
            Top = haut,
            Width = 380,
            Height = hauteur
        };

    // Un champ = un panneau blanc contenant une TextBox sans bordure
    private static Panel CreerChamp(TextBox zone, int haut, string indication, bool motDePasse)
    {
        zone.BorderStyle = BorderStyle.None;
        zone.Font = new Font("Segoe UI", 12);
        zone.PlaceholderText = indication;
        zone.UseSystemPasswordChar = motDePasse;
        zone.SetBounds(12, 10, 256, 24);

        var panneau = new Panel { BackColor = Color.White };
        panneau.SetBounds(50, haut, 280, 44);
        panneau.Controls.Add(zone);
        return panneau;
    }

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