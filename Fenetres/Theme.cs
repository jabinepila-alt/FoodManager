using System.Drawing.Drawing2D;

namespace FoodManager.Fenetres;

// Les trois styles de boutons possibles dans l'application.
public enum StyleBouton { Principal, Secondaire, Danger }

// Classe statique : une « boîte à outils » unique pour les couleurs, la police
// et le style des contrôles. Toutes les fenêtres l'utilisent, donc le design
// reste cohérent et se change à un seul endroit.
public static class Theme
{
    // ---------- Palette (inspirée de la maquette : tons chauds et verts) ----------
    public static readonly Color Creme = Color.FromArgb(245, 232, 208);
    public static readonly Color Terracotta = Color.FromArgb(196, 125, 80);
    public static readonly Color VertFonce = Color.FromArgb(31, 77, 26);
    public static readonly Color VertOlive = Color.FromArgb(95, 115, 60);
    public static readonly Color VertClair = Color.FromArgb(214, 245, 160);
    public static readonly Color Brun = Color.FromArgb(70, 45, 30);
    public static readonly Color Rouille = Color.FromArgb(165, 70, 50);
    public static readonly Color Desactive = Color.FromArgb(205, 195, 175);

    public static Font Police(float taille, FontStyle style = FontStyle.Regular) =>
        new("Segoe UI", taille, style);

    // ---------- Coins arrondis ----------
    // WinForms ne sait pas arrondir un contrôle : on lui découpe une « région »
    // (une forme) avec des arcs de cercle aux quatre coins.
    public static void Arrondir(Control c, int rayon)
    {
        void Appliquer()
        {
            if (c.Width <= 0 || c.Height <= 0) return;

            int d = Math.Min(rayon * 2, Math.Min(c.Width, c.Height)); // diamètre des arcs
            using var chemin = new GraphicsPath();
            chemin.AddArc(0, 0, d, d, 180, 90);                          // coin haut-gauche
            chemin.AddArc(c.Width - d, 0, d, d, 270, 90);                // coin haut-droit
            chemin.AddArc(c.Width - d, c.Height - d, d, d, 0, 90);       // coin bas-droit
            chemin.AddArc(0, c.Height - d, d, d, 90, 90);                // coin bas-gauche
            chemin.CloseFigure();
            c.Region = new Region(chemin);
        }

        Appliquer();
        c.SizeChanged += (_, _) => Appliquer(); // on recalcule si la taille change
    }

    // ---------- Boutons ----------
    public static void Styler(Button b, StyleBouton style = StyleBouton.Secondaire)
    {
        b.FlatStyle = FlatStyle.Flat;            // supprime l'aspect 3D de Windows
        b.FlatAppearance.BorderSize = 0;
        b.Cursor = Cursors.Hand;
        b.Font = Police(9.5f, FontStyle.Bold);
        b.Padding = new Padding(8, 3, 8, 3);

        switch (style)
        {
            case StyleBouton.Principal:
                b.BackColor = VertClair;
                b.ForeColor = VertFonce;
                break;
            case StyleBouton.Danger:
                b.BackColor = Rouille;
                b.ForeColor = Color.White;
                break;
            default:
                b.BackColor = VertOlive;
                b.ForeColor = Color.White;
                break;
        }
        Arrondir(b, 14);
    }

    // ---------- Style automatique d'une fenêtre existante (ex. FormProduit) ----------
    // Parcourt tous les contrôles de la fenêtre (récursivité) et leur applique le thème.
    public static void Appliquer(Control racine)
    {
        if (racine is Form)
        {
            racine.BackColor = Creme;
            racine.ForeColor = Brun;
        }

        foreach (Control c in racine.Controls)
        {
            switch (c)
            {
                case Button b:
                    Styler(b, b.Text.Contains("Annuler") ? StyleBouton.Secondaire : StyleBouton.Principal);
                    break;
                case Label l:
                    l.ForeColor = Brun;
                    l.BackColor = Color.Transparent;
                    break;
                case TextBox or ComboBox or NumericUpDown or DateTimePicker:
                    c.Font = Police(10);
                    break;
            }
            Appliquer(c); // on descend dans les conteneurs (panneaux, etc.)
        }
    }
}