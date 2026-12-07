using FoodManager.Donnees;
using FoodManager.Modeles;

namespace FoodManager.Fenetres;

public class FormConnexion : Form
{
    private readonly TextBox txtIdentifiant = new() { Left = 120, Top = 20, Width = 180 };
    private readonly TextBox txtMotDePasse = new() { Left = 120, Top = 60, Width = 180, UseSystemPasswordChar = true };
    private readonly Button btnConnexion = new() { Text = "Se connecter", Left = 120, Top = 100, Width = 180 };
    private readonly UtilisateurRepository _repo = new();
    private int _essais;

    public Utilisateur? Connecte { get; private set; }

    public FormConnexion()
    {
        Text = "FoodManager - Connexion";
        ClientSize = new Size(330, 150);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        AcceptButton = btnConnexion;

        Controls.Add(new Label { Text = "Identifiant", Left = 20, Top = 24, Width = 90 });
        Controls.Add(new Label { Text = "Mot de passe", Left = 20, Top = 64, Width = 90 });
        Controls.AddRange(new Control[] { txtIdentifiant, txtMotDePasse, btnConnexion });

        btnConnexion.Click += btnConnexion_Click;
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
            MessageBox.Show("Erreur : " + ex.Message, "Connexion", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}