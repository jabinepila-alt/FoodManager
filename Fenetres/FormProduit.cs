using FoodManager.Modeles;

namespace FoodManager.Fenetres;

public class FormProduit : Form
{
    private readonly TextBox txtNom = new();
    private readonly ComboBox cboType = new();
    private readonly ComboBox cboCategorie = new();
    private readonly NumericUpDown numQuantite = new();
    private readonly NumericUpDown numSeuil = new();
    private readonly DateTimePicker dtpPeremption = new();
    private readonly int _id;

    public Produit? Resultat { get; private set; }

    public FormProduit(List<Categorie> categories, Produit? existant = null)
    {
        _id = existant?.Id ?? 0;

        Text = existant == null ? "Nouveau produit" : "Modifier le produit";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(380, 320);

        cboType.DropDownStyle = ComboBoxStyle.DropDownList;
        cboType.Items.AddRange(new object[] { "Frais", "Sec" });
        cboType.SelectedIndex = 0;

        cboCategorie.DropDownStyle = ComboBoxStyle.DropDownList;
        cboCategorie.Items.AddRange (categories.ToArray());
        cboCategorie.SelectedIndex = 0;    

        numQuantite.Minimum = 0;
        numQuantite.Maximum = 100000;
        numSeuil.Minimum = 0;
        numSeuil.Maximum = 100000;
        numSeuil.Value = 1;
        dtpPeremption.Format = DateTimePickerFormat.Short;
        dtpPeremption.Value = DateTime.Today.AddDays(7);

        if (existant != null)
        {
            txtNom.Text = existant.Nom;
            cboType.SelectedItem = existant.Type;
            cboCategorie.SelectedIndex = categories.FindIndex(c => c.Id == existant.IdCategorie);
            numQuantite.Value = existant.Quantite;
            numQuantite.Enabled = false;
            numSeuil.Value = existant.SeuilAlerte;
            dtpPeremption.Value = existant.DatePeremption;
        }

        var btnEnregistrer = new Button { Text = "Enregistrer", AutoSize = true };
        btnEnregistrer.Click += btnEnregistrer_Click;
        var btnAnnuler = new Button
        {
            Text = "Annuler",
            AutoSize = true,
            DialogResult = DialogResult.Cancel
        };
        AcceptButton = btnEnregistrer;
        CancelButton = btnAnnuler;

        var boutons = new FlowLayoutPanel { AutoSize = true };
        boutons.Controls.Add(btnEnregistrer);
        boutons.Controls.Add(btnAnnuler);

        var grille = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            Padding = new Padding(12)
        };
        grille.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
        grille.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));

        AjouterLigne(grille, "Nom", txtNom);
        AjouterLigne(grille, "Type", cboType);
        AjouterLigne(grille, "Catégorie", cboCategorie);
        AjouterLigne(grille, "Quantité", numQuantite);
        AjouterLigne(grille, "Seuil d'alerte", numSeuil);
        AjouterLigne(grille, "Péremption", dtpPeremption);
        grille.Controls.Add(boutons);
        grille.SetColumnSpan(boutons, 2);

        Controls.Add(grille);
    }

    private static void AjouterLigne(TableLayoutPanel grille, string titre, Control champ)
    {
        grille.Controls.Add(new Label
        {
            Text = titre,
            AutoSize = true,
            Margin = new Padding(3, 8, 3, 8)
        });
        champ.Dock = DockStyle.Fill;
        grille.Controls.Add(champ);
    }

    private void btnEnregistrer_Click(object? sender, EventArgs e)
    {
        try
        {
            var categorie = (Categorie)cboCategorie.SelectedItem!;
            string nom = txtNom.Text.Trim();
            int quantite = (int)numQuantite.Value;
            int seuil = (int)numSeuil.Value;
            DateTime date = dtpPeremption.Value.Date;

            Produit produit = cboType.Text == "Frais"
                ? new ProduitFrais(nom, quantite, seuil, date, categorie.Id)
                : new ProduitSec(nom, quantite, seuil, date, categorie.Id);

            produit.Id = _id;
            Resultat = produit;
            DialogResult = DialogResult.OK;
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Saisie invalide",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtNom.Focus();
        }
    }
}