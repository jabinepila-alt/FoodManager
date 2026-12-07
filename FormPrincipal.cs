using System.Reflection;
using FoodManager.Donnees;
using FoodManager.Fenetres;
using FoodManager.Modeles;
using FoodManager.Services;

namespace FoodManager;

public partial class FormPrincipal : Form
{
    // Les trois « vues » du tableau, choisies depuis le menu latéral
    private enum FiltreType { Tous, Frais, Sec }

    private const int LargeurMenu = 290;

    private readonly StockService _service;
    private readonly Utilisateur _utilisateur;
    private FiltreType _filtre = FiltreType.Tous;

    private readonly DataGridView dgvProduits = new();
    private readonly TextBox txtRecherche = new();
    private readonly NumericUpDown numQuantite = new();
    private readonly Label lblVue = new();          // titre de la vue (ex. « Produits frais »)
    private readonly Label lblResume = new();       // « 8 produits · 4 alertes »
    private readonly Label lblUtilisateur = new();  // utilisateur connecté (bas du menu)

    // Bouton du menu pour chaque vue : sert à écrire le compteur et à surligner la vue active
    private readonly Dictionary<FiltreType, Button> _boutonsMenu = new();

    // Polices créées une seule fois (créer une police à chaque affichage gaspille de la mémoire)
    private static readonly Font PoliceMenu = Theme.Police(10f);
    private static readonly Font PoliceMenuActif = Theme.Police(10.5f, FontStyle.Bold);

    // Couleurs d'alerte douces (pastel) et leur version « ligne sélectionnée »
    private static readonly Color FondPerime = Color.FromArgb(248, 205, 200);
    private static readonly Color FondBientot = Color.FromArgb(252, 228, 185);
    private static readonly Color FondStockBas = Color.FromArgb(245, 241, 196);
    private static readonly Color SelPerime = Color.FromArgb(232, 150, 140);
    private static readonly Color SelBientot = Color.FromArgb(243, 190, 110);
    private static readonly Color SelStockBas = Color.FromArgb(228, 220, 130);
    private static readonly Color SelNormal = Color.FromArgb(190, 218, 150);

    public FormPrincipal(Utilisateur utilisateur)
    {
        _utilisateur = utilisateur;
        InitializeComponent();
        _service = new StockService(
            new ProduitRepository(),
            new MouvementRepository(),
            new CategorieRepository());
        CreerInterface();
        lblUtilisateur.Text = $"{_utilisateur.Identifiant}{Environment.NewLine}{_utilisateur.Role}";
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
            bouton.ForeColor = Color.FromArgb(120, 150, 110);   // texte atténué
        }
    }

    // Parcourt récursivement tous les contrôles (y compris ceux des panneaux).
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
        Size = new Size(1300, 760);
        MinimumSize = new Size(1250, 760);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Theme.Creme;

        ConfigurerTableau();

        // Zone de droite : titre + recherche en haut, tableau au milieu, légende en bas
        var contenu = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Theme.Creme,
            Padding = new Padding(26, 18, 26, 10)
        };
        // ORDRE : le contrôle Fill d'abord, puis ceux qui se collent aux bords
        // (le dernier ajouté se place le plus près du bord).
        contenu.Controls.Add(dgvProduits);
        contenu.Controls.Add(CreerLegende());
        contenu.Controls.Add(CreerEnteteContenu());

        Controls.Add(contenu);              // Fill : prend la place restante
        Controls.Add(CreerMenuLateral());   // Left : collé à gauche
    }

    // ----- Tableau : style épuré -----
    private void ConfigurerTableau()
    {
        dgvProduits.Dock = DockStyle.Fill;
        dgvProduits.ReadOnly = true;
        dgvProduits.AllowUserToAddRows = false;
        dgvProduits.AllowUserToResizeRows = false;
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

        // Aspect général : fond crème, seulement des lignes horizontales fines
        dgvProduits.BorderStyle = BorderStyle.None;
        dgvProduits.BackgroundColor = Theme.Creme;
        dgvProduits.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        dgvProduits.GridColor = Color.FromArgb(228, 214, 190);
        dgvProduits.RowTemplate.Height = 36;
        dgvProduits.DefaultCellStyle.Font = Theme.Police(10.5f);
        dgvProduits.DefaultCellStyle.ForeColor = Theme.Brun;
        dgvProduits.DefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
        dgvProduits.DefaultCellStyle.SelectionForeColor = Theme.Brun;

        // En-tête : « EnableHeadersVisualStyles = false » est obligatoire,
        // sinon Windows ignore nos couleurs (c'est ce qui rendait « Nom » bleu).
        dgvProduits.EnableHeadersVisualStyles = false;
        dgvProduits.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        dgvProduits.ColumnHeadersHeight = 40;
        DataGridViewCellStyle styleEntete = dgvProduits.ColumnHeadersDefaultCellStyle;
        styleEntete.BackColor = Theme.VertFonce;
        styleEntete.ForeColor = Theme.Creme;
        styleEntete.SelectionBackColor = Theme.VertFonce;   // plus de bleu au clic
        styleEntete.SelectionForeColor = Theme.Creme;
        styleEntete.Font = Theme.Police(10, FontStyle.Bold);
        styleEntete.Padding = new Padding(8, 0, 0, 0);

        // Double buffering : le tableau se dessine en mémoire avant l'écran, d'où moins de scintillement.
        // La propriété est protégée, on y accède par réflexion.
        typeof(DataGridView)
            .GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
            ?.SetValue(dgvProduits, true);
    }

    // ----- En-tête de la zone de droite : titre de la vue + recherche + quantité -----
    private Panel CreerEnteteContenu()
    {
        var entete = new Panel { Dock = DockStyle.Top, Height = 92, BackColor = Theme.Creme };

        lblVue.AutoSize = true;
        lblVue.Left = 0;
        lblVue.Top = 4;
        lblVue.Font = Theme.Police(24, FontStyle.Bold);
        lblVue.ForeColor = Theme.Brun;

        lblResume.AutoSize = true;
        lblResume.Left = 3;
        lblResume.Top = 56;
        lblResume.Font = Theme.Police(10.5f);
        lblResume.ForeColor = Color.FromArgb(150, 90, 55);

        // Bloc de droite : uniquement le champ de recherche (la quantité est dans le menu)
        var droite = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            Width = 290,
            WrapContents = false,
            BackColor = Theme.Creme,
            Padding = new Padding(0, 14, 0, 0)
        };
        droite.Controls.Add(CreerChampRecherche());

        entete.Controls.Add(droite);
        entete.Controls.Add(lblVue);
        entete.Controls.Add(lblResume);
        return entete;     // obligatoire : la méthode doit renvoyer le panneau construit
    }

    // Champ de recherche : panneau blanc arrondi contenant une TextBox sans bordure
    private Panel CreerChampRecherche()
    {
        txtRecherche.BorderStyle = BorderStyle.None;
        txtRecherche.BackColor = Color.White;
        txtRecherche.Font = Theme.Police(10.5f);
        txtRecherche.PlaceholderText = "Rechercher un produit...";
        txtRecherche.SetBounds(16, 9, 228, 24);
        txtRecherche.TextChanged += txtRecherche_TextChanged;

        var panneau = new Panel { Width = 262, Height = 40, BackColor = Color.White, Margin = new Padding(0, 0, 18, 0) };
        panneau.Controls.Add(txtRecherche);
        Theme.Arrondir(panneau, 14);
        return panneau;
    }

    // ----- Légende : trois pastilles de couleur -----
    private static FlowLayoutPanel CreerLegende()
    {
        var legende = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 42,
            BackColor = Theme.Creme,
            Padding = new Padding(0, 10, 0, 0)
        };
        legende.Controls.Add(CreerPuce("Périmé", FondPerime));
        legende.Controls.Add(CreerPuce("Bientôt périmé", FondBientot));
        legende.Controls.Add(CreerPuce("Stock bas", FondStockBas));
        return legende;
    }

    private static Label CreerPuce(string texte, Color couleur)
    {
        var puce = new Label
        {
            Text = texte,
            AutoSize = true,
            BackColor = couleur,
            ForeColor = Theme.Brun,
            Font = Theme.Police(9),
            Padding = new Padding(10, 4, 10, 4),
            Margin = new Padding(0, 0, 10, 0)
        };
        Theme.Arrondir(puce, 10);
        return puce;
    }

    // ----- Menu latéral (sidebar) -----
    private Panel CreerMenuLateral()
    {
        var menu = new Panel { Dock = DockStyle.Left, Width = LargeurMenu, BackColor = Theme.VertFonce };

        // FlowLayoutPanel en colonne : les éléments s'empilent dans l'ordre où on les ajoute
        var liste = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            BackColor = Theme.VertFonce
        };

        liste.Controls.Add(new Label
        {
            Text = "FoodManager",
            Font = Theme.Police(17, FontStyle.Bold),
            ForeColor = Theme.Creme,
            AutoSize = false,
            Width = LargeurMenu,
            Height = 64,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(22, 0, 0, 0),
            Margin = Padding.Empty
        });

        // Gros bouton d'action principal
        var ajouter = new Button
        {
            Text = "+   Ajouter un produit",
            Width = LargeurMenu - 36,
            Height = 42,
            Margin = new Padding(18, 2, 18, 12)
        };
        Theme.Styler(ajouter, StyleBouton.Principal);
        ajouter.Font = Theme.Police(10.5f, FontStyle.Bold);
        ajouter.Click += btnAjouter_Click;
        liste.Controls.Add(ajouter);

        liste.Controls.Add(CreerSection("CATALOGUE"));
        liste.Controls.Add(CreerMenuFiltre(FiltreType.Tous, "Tous les produits"));
        liste.Controls.Add(CreerMenuFiltre(FiltreType.Frais, "Produits frais"));
        liste.Controls.Add(CreerMenuFiltre(FiltreType.Sec, "Produits secs"));

        liste.Controls.Add(CreerSection("PRODUITS"));
        liste.Controls.Add(CreerItemMenu("Modifier", btnModifier_Click));
        liste.Controls.Add(CreerItemMenu("Supprimer", btnSupprimer_Click));

        liste.Controls.Add(CreerSection("STOCK"));
        liste.Controls.Add(CreerItemMenu("Entrée de stock", btnEntree_Click));
        liste.Controls.Add(CreerItemMenu("Sortie de stock", btnSortie_Click));
        liste.Controls.Add(CreerItemMenu("Historique", btnHistorique_Click));

        liste.Controls.Add(CreerSection("STOCK"));
        liste.Controls.Add(CreerChampQuantite());      // <- nouvelle ligne
        liste.Controls.Add(CreerItemMenu("Entrée de stock", btnEntree_Click));

        liste.Controls.Add(CreerSection("RAPPORTS"));
        liste.Controls.Add(CreerItemMenu("Liste de courses (CSV)", btnCourses_Click));
        liste.Controls.Add(CreerItemMenu("Statistiques", btnStats_Click));

        // Bas du menu : utilisateur connecté
        var pied = new Panel { Dock = DockStyle.Bottom, Height = 64, BackColor = Color.FromArgb(24, 62, 20) };
        lblUtilisateur.Dock = DockStyle.Fill;
        lblUtilisateur.Font = Theme.Police(10);
        lblUtilisateur.ForeColor = Theme.VertClair;
        lblUtilisateur.TextAlign = ContentAlignment.MiddleLeft;
        lblUtilisateur.Padding = new Padding(22, 0, 0, 0);
        pied.Controls.Add(lblUtilisateur);

        menu.Controls.Add(liste);   // Fill d'abord
        menu.Controls.Add(pied);    // puis Bottom
        return menu;
    }

    // Champ « Quantité » placé dans le menu, juste au-dessus des boutons Entrée / Sortie
    private Panel CreerChampQuantite()
    {
        numQuantite.Minimum = 1;
        numQuantite.Maximum = 10000;
        numQuantite.Value = 1;
        numQuantite.Width = 80;
        numQuantite.Font = Theme.Police(11);
        numQuantite.Location = new Point(150, 6);

        var etiquette = new Label
        {
            Text = "Quantité :",
            AutoSize = true,
            ForeColor = Theme.Creme,
            Font = PoliceMenu,
            Location = new Point(22, 10)
        };

        var panneau = new Panel
        {
            Width = LargeurMenu,
            Height = 44,
            Margin = Padding.Empty,
            BackColor = Theme.VertFonce
        };
        panneau.Controls.Add(etiquette);
        panneau.Controls.Add(numQuantite);
        return panneau;
    }

    // Petit titre de section dans le menu
    private static Label CreerSection(string texte) => new()
    {
        Text = texte,
        AutoSize = false,
        Width = LargeurMenu,
        Height = 32,
        Font = Theme.Police(8.5f, FontStyle.Bold),
        ForeColor = Color.FromArgb(150, 190, 120),
        TextAlign = ContentAlignment.BottomLeft,
        Padding = new Padding(22, 0, 0, 4),
        Margin = Padding.Empty
    };

    // Un élément du menu : bouton plat pleine largeur, qui s'éclaircit au survol
    private static Button CreerItemMenu(string texte, EventHandler action)
    {
        var bouton = new Button
        {
            Text = texte,
            Width = LargeurMenu,
            Height = 34,
            FlatStyle = FlatStyle.Flat,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(22, 0, 0, 0),
            Margin = Padding.Empty,
            BackColor = Theme.VertFonce,
            ForeColor = Theme.Creme,
            Font = PoliceMenu,
            Cursor = Cursors.Hand
        };
        bouton.FlatAppearance.BorderSize = 0;
        bouton.FlatAppearance.MouseOverBackColor = Color.FromArgb(46, 105, 40);   // survol
        bouton.FlatAppearance.MouseDownBackColor = Color.FromArgb(60, 125, 50);   // clic
        bouton.Click += action;
        return bouton;
    }

    // Élément de menu qui change la vue (Tous / Frais / Secs)
    private Button CreerMenuFiltre(FiltreType filtre, string texte)
    {
        Button bouton = CreerItemMenu(texte, (_, _) =>
        {
            _filtre = filtre;
            ChargerProduits();
        });
        bouton.Tag = texte;              // on garde le nom de base, car on y ajoute un compteur
        _boutonsMenu[filtre] = bouton;
        return bouton;
    }

    private static Label CreerEtiquette(string texte) =>
        new()
        {
            Text = texte,
            AutoSize = true,
            Margin = new Padding(0, 14, 6, 0),
            Font = Theme.Police(10, FontStyle.Bold),
            ForeColor = Theme.Brun
        };

    // ---------- Affichage ----------

    // Vrai si le produit appartient à la vue choisie.
    // « p is ProduitFrais » teste le type réel de l'objet (polymorphisme).
    private static bool Correspond(Produit p, FiltreType filtre) => filtre switch
    {
        FiltreType.Frais => p is ProduitFrais,
        FiltreType.Sec => p is ProduitSec,
        _ => true
    };

    private static string TitreVue(FiltreType filtre) => filtre switch
    {
        FiltreType.Frais => "Produits frais",
        FiltreType.Sec => "Produits secs",
        _ => "Tous les produits"
    };

    private void ChargerProduits()
    {
        var libelles = _service.Categories().ToDictionary(c => c.Id, c => c.Libelle);

        // 1) tous les produits qui correspondent à la recherche
        List<Produit> tousLesProduits = _service.Rechercher(txtRecherche.Text);
        // 2) parmi eux, seulement ceux de la vue choisie (LINQ)
        List<Produit> produits = tousLesProduits.Where(p => Correspond(p, _filtre)).ToList();

        MettreAJourMenu(tousLesProduits);

        dgvProduits.SuspendLayout();   // on évite de redessiner à chaque ligne ajoutée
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
            // La ligne sélectionnée garde sa teinte d'alerte (plus foncée) au lieu d'une couleur unique
            ligne.DefaultCellStyle.SelectionBackColor = CouleurSelection(produit);
        }
        dgvProduits.ResumeLayout();

        int alertes = produits.Count(p => p.EstPerime || p.BientotPerime || p.StockBas);
        lblVue.Text = TitreVue(_filtre);
        lblResume.Text = $"{produits.Count} produit(s) affiché(s)   ·   {alertes} en alerte";
    }

    // Écrit le compteur dans chaque élément du menu et surligne la vue active
    private void MettreAJourMenu(List<Produit> produits)
    {
        foreach (var (filtre, bouton) in _boutonsMenu)
        {
            int nombre = produits.Count(p => Correspond(p, filtre));
            bouton.Text = $"{bouton.Tag}   ({nombre})";

            bool actif = filtre == _filtre;
            bouton.BackColor = actif ? Theme.VertOlive : Theme.VertFonce;
            bouton.ForeColor = actif ? Theme.VertClair : Theme.Creme;
            bouton.Font = actif ? PoliceMenuActif : PoliceMenu;
        }
    }

    private static string Etat(Produit p) =>
        p.EstPerime ? "Périmé"
        : p.BientotPerime ? "Bientôt périmé"
        : p.StockBas ? "Stock bas"
        : "OK";

    private static Color CouleurPour(Produit p) =>
        p.EstPerime ? FondPerime
        : p.BientotPerime ? FondBientot
        : p.StockBas ? FondStockBas
        : Color.White;

    private static Color CouleurSelection(Produit p) =>
        p.EstPerime ? SelPerime
        : p.BientotPerime ? SelBientot
        : p.StockBas ? SelStockBas
        : SelNormal;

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
        try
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
                Filter = "Document HTML (*.html)|*.html|Fichier CSV (*.csv)|*.csv",
                FileName = $"liste_de_courses_{DateTime.Now:yyyy-MM-dd}",
                DefaultExt = "html",
                AddExtension = true
            };
            if (dialogue.ShowDialog(this) != DialogResult.OK) return;

            string chemin = dialogue.FileName;
            bool estCsv = Path.GetExtension(chemin).Equals(".csv", StringComparison.OrdinalIgnoreCase);

            if (estCsv)
            {
                if (!Executer(() => _service.Exporter(courses, chemin))) return;
            }
            else
            {
                var libelles = _service.Categories().ToDictionary(c => c.Id, c => c.Libelle);
                string html = ListeCoursesHtml.Generer(courses, libelles, _utilisateur.Identifiant);
                File.WriteAllText(chemin, html, new System.Text.UTF8Encoding(true));
            }

            DialogResult ouvrir = MessageBox.Show(
                $"{courses.Count} produit(s) exporté(s).{Environment.NewLine}Ouvrir le fichier maintenant ?",
                "Liste de courses", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (ouvrir == DialogResult.Yes)
            {
                System.Diagnostics.Process.Start(
                    new System.Diagnostics.ProcessStartInfo(chemin) { UseShellExecute = true });
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Export impossible ({ex.GetType().Name}) :{Environment.NewLine}{ex.Message}",
                "Liste de courses", MessageBoxButtons.OK, MessageBoxIcon.Error);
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