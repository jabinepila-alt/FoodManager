using FoodManager.Donnees;
using FoodManager.Fenetres;
using FoodManager.Modeles;
using FoodManager.Services;

namespace FoodManager;

public partial class FormPrincipal : Form
{
    private readonly StockService _service;
    private readonly Utilisateur _utilisateur;

    private readonly DataGridView dgvProduits = new();
    private readonly TextBox txtRecherche = new();
    private readonly NumericUpDown numQuantite = new();
    private readonly Label lblInfo = new();

    public FormPrincipal(Utilisateur utilisateur)
    {
        _utilisateur = utilisateur;
        InitializeComponent();
        _service = new StockService(
            new ProduitRepository(),
            new MouvementRepository(),
            new CategorieRepository());
        CreerInterface();
        Text += $" - {_utilisateur.Identifiant} ({_utilisateur.Role})";
        AppliquerDroits();
        ChargerProduits();
    }

    // ---------- Droits selon le rôle ----------

    // Un compte « Utilisateur » ne peut ni modifier ni supprimer un produit.
    private void AppliquerDroits()
    {
        if (_utilisateur.EstAdmin) return;

        foreach (Button bouton in Tous(this).OfType<Button>()
                     .Where(b => b.Text == "Modifier" || b.Text == "Supprimer"))
        {
            bouton.Enabled = false;
        }
    }

    // Parcourt récursivement tous les contrôles (y compris ceux du FlowLayoutPanel).
    private static IEnumerable<Control> Tous(Control parent)
    {
        foreach (Control c in parent.Controls)
        {
            yield return c;
            foreach (Control enfant in Tous(c))
                yield return enfant;
        }
    }

    // ---------- Construction de l'interface ----------

    private void CreerInterface()
    {
        Text = "FoodManager - Gestion des provisions";
        Size = new Size(1200, 650);
        StartPosition = FormStartPosition.CenterScreen;

        dgvProduits.Dock = DockStyle.Fill;
        dgvProduits.ReadOnly = true;
        dgvProduits.AllowUserToAddRows = false;
        dgvProduits.RowHeadersVisible = false;
        dgvProduits.MultiSelect = false;
        dgvProduits.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvProduits.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvProduits.Columns.Add("colNom", "Nom");
        dgvProduits.Columns.Add("colType", "Type");
        dgvProduits.Columns.Add("colCategorie", "Catégorie");
        dgvProduits.Columns.Add("colQuantite", "Quantité");
        dgvProduits.Columns.Add("colSeuil", "Seuil d'alerte");
        dgvProduits.Columns.Add("colDate", "Péremption");
        dgvProduits.Columns.Add("colEtat", "État");

        txtRecherche.Width = 180;
        txtRecherche.PlaceholderText = "Nom du produit...";
        txtRecherche.TextChanged += txtRecherche_TextChanged;

        numQuantite.Minimum = 1;
        numQuantite.Maximum = 10000;
        numQuantite.Value = 1;
        numQuantite.Width = 70;

        var barre = new FlowLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 85,
            Padding = new Padding(6)
        };
        barre.Controls.Add(CreerEtiquette("Rechercher :"));
        barre.Controls.Add(txtRecherche);
        barre.Controls.Add(CreerBouton("Ajouter", btnAjouter_Click));
        barre.Controls.Add(CreerBouton("Modifier", btnModifier_Click));
        barre.Controls.Add(CreerBouton("Supprimer", btnSupprimer_Click));
        barre.Controls.Add(CreerEtiquette("Quantité :"));
        barre.Controls.Add(numQuantite);
        barre.Controls.Add(CreerBouton("Entrée de stock", btnEntree_Click));
        barre.Controls.Add(CreerBouton("Sortie de stock", btnSortie_Click));
        barre.Controls.Add(CreerBouton("Historique", btnHistorique_Click));
        barre.Controls.Add(CreerBouton("Liste de courses (CSV)", btnCourses_Click));
        barre.Controls.Add(CreerBouton("Statistiques", btnStats_Click));

        lblInfo.Dock = DockStyle.Bottom;
        lblInfo.Height = 28;
        lblInfo.TextAlign = ContentAlignment.MiddleLeft;

        AppliquerTheme(barre);

        Controls.Add(dgvProduits);
        Controls.Add(barre);
        Controls.Add(lblInfo);
        Controls.Add(dgvProduits);
        Controls.Add(barre);
        Controls.Add(lblInfo);


    }

    private static Button CreerBouton(string texte, EventHandler action)
    {
        var bouton = new Button { Text = texte, AutoSize = true };
        bouton.Click += action;
        return bouton;
    }

    private static Label CreerEtiquette(string texte) =>
        new() { Text = texte, AutoSize = true, Margin = new Padding(8, 8, 3, 0) };

    // ---------- Thème (mêmes couleurs que la fenêtre de connexion) ----------

    private static readonly Color VertFonce = Color.FromArgb(20, 70, 40);
    private static readonly Color VertClair = Color.FromArgb(150, 200, 20);

    private void AppliquerTheme(Control barre)
    {
        barre.BackColor = VertFonce;
        foreach (Control c in barre.Controls)
        {
            if (c is Button b)
            {
                b.FlatStyle = FlatStyle.Flat;
                b.FlatAppearance.BorderSize = 0;
                b.BackColor = VertClair;
                b.ForeColor = Color.White;
                b.Font = new Font("Segoe UI", 9, FontStyle.Bold);
                b.Cursor = Cursors.Hand;
            }
            else if (c is Label l)
            {
                l.ForeColor = Color.White;
            }
        }

        lblInfo.BackColor = VertFonce;
        lblInfo.ForeColor = Color.White;

        dgvProduits.EnableHeadersVisualStyles = false;
        dgvProduits.ColumnHeadersDefaultCellStyle.BackColor = VertFonce;
        dgvProduits.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dgvProduits.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
        dgvProduits.DefaultCellStyle.SelectionBackColor = Color.FromArgb(60, 120, 70);
        dgvProduits.DefaultCellStyle.SelectionForeColor = Color.White;
        dgvProduits.BackgroundColor = Color.White;
    }

    // ---------- Affichage ----------

    private void ChargerProduits()
    {
        var libelles = _service.Categories().ToDictionary(c => c.Id, c => c.Libelle);
        List<Produit> produits = _service.Rechercher(txtRecherche.Text);

        dgvProduits.Rows.Clear();
        foreach (Produit produit in produits)
        {
            int index = dgvProduits.Rows.Add(
                produit.Nom,
                produit.Type,
                libelles[produit.IdCategorie],
                produit.Quantite,
                produit.SeuilAlerte,
                produit.DatePeremption.ToString("dd/MM/yyyy"),
                Etat(produit));

            DataGridViewRow ligne = dgvProduits.Rows[index];
            ligne.Tag = produit;
            ligne.DefaultCellStyle.BackColor = CouleurPour(produit);
        }

        int alertes = produits.Count(p => p.EstPerime || p.BientotPerime || p.StockBas);
        lblInfo.Text = $"  {produits.Count} produit(s), {alertes} en alerte.    " +
                       "Rouge : périmé    Orange : bientôt périmé    Jaune : stock bas";
    }

    private static string Etat(Produit p) =>
        p.EstPerime ? "Périmé"
        : p.BientotPerime ? "Bientôt périmé"
        : p.StockBas ? "Stock bas"
        : "OK";

    private static Color CouleurPour(Produit p) =>
        p.EstPerime ? Color.LightCoral
        : p.BientotPerime ? Color.Orange
        : p.StockBas ? Color.Khaki
        : Color.White;

    // ---------- Aides ----------

    private Produit? ProduitSelectionne()
    {
        if (dgvProduits.CurrentRow?.Tag is Produit produit)
            return produit;

        MessageBox.Show("Sélectionnez d'abord un produit dans le tableau.",
            "Aucune sélection", MessageBoxButtons.OK, MessageBoxIcon.Information);
        return null;
    }

    private bool Executer(Action action)
    {
        try
        {
            action();
            ChargerProduits();
            return true;
        }
        catch (StockInsuffisantException ex)
        {
            MessageBox.Show($"{ex.Message} Il manque {ex.Manque} unité(s).",
                "Stock insuffisant", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Saisie invalide",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Erreur : " + ex.Message, "Erreur",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        return false;
    }

    // ---------- Gestionnaires d'événements ----------

    private void txtRecherche_TextChanged(object? sender, EventArgs e) => ChargerProduits();

    private void btnAjouter_Click(object? sender, EventArgs e)
    {
        using var fenetre = new FormProduit(_service.Categories());
        if (fenetre.ShowDialog(this) != DialogResult.OK) return;
        Executer(() => _service.AjouterProduit(fenetre.Resultat!));
    }

    private void btnModifier_Click(object? sender, EventArgs e)
    {
        Produit? produit = ProduitSelectionne();
        if (produit == null) return;

        using var fenetre = new FormProduit(_service.Categories(), produit);
        if (fenetre.ShowDialog(this) != DialogResult.OK) return;
        Executer(() => _service.ModifierProduit(fenetre.Resultat!));
    }

    private void btnSupprimer_Click(object? sender, EventArgs e)
    {
        Produit? produit = ProduitSelectionne();
        if (produit == null) return;

        DialogResult choix = MessageBox.Show(
            $"Supprimer « {produit.Nom} » et tout son historique ?", "Confirmation",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (choix != DialogResult.Yes) return;

        Executer(() => _service.SupprimerProduit(produit.Id));
    }

    private void btnEntree_Click(object? sender, EventArgs e)
    {
        Produit? produit = ProduitSelectionne();
        if (produit == null) return;

        int quantite = (int)numQuantite.Value;
        Executer(() => _service.Entrer(produit, quantite));
    }

    private void btnSortie_Click(object? sender, EventArgs e)
    {
        Produit? produit = ProduitSelectionne();
        if (produit == null) return;

        int quantite = (int)numQuantite.Value;
        Executer(() => _service.Sortir(produit, quantite));
    }

    private void btnHistorique_Click(object? sender, EventArgs e)
    {
        Produit? produit = ProduitSelectionne();
        if (produit == null) return;

        List<string> lignes = _service.Historique(produit.Id)
            .Select(m => $"{m.DateMouvement:dd/MM/yyyy HH:mm}    {m.Type}    {m.Quantite}")
            .ToList();

        string texte = lignes.Count == 0
            ? "Aucun mouvement enregistré."
            : string.Join(Environment.NewLine, lignes);
        MessageBox.Show(texte, $"Historique de {produit.Nom}",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void btnCourses_Click(object? sender, EventArgs e)
    {
        List<Produit> courses = _service.ListeCourses();
        if (courses.Count == 0)
        {
            MessageBox.Show("Aucun produit en stock bas.", "Liste de courses",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialogue = new SaveFileDialog
        {
            Filter = "Fichier CSV (*.csv)|*.csv",
            FileName = "liste_de_courses.csv"
        };
        if (dialogue.ShowDialog(this) != DialogResult.OK) return;

        if (Executer(() => _service.Exporter(courses, dialogue.FileName)))
        {
            MessageBox.Show($"{courses.Count} produit(s) exporté(s).", "Liste de courses",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void btnStats_Click(object? sender, EventArgs e)
    {
        Dictionary<string, int> stats = _service.ProduitsParCategorie();
        string texte = stats.Count == 0
            ? "Aucun produit."
            : string.Join(Environment.NewLine,
                stats.OrderBy(s => s.Key).Select(s => $"{s.Key} : {s.Value}"));
        MessageBox.Show(texte, "Produits par catégorie",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}