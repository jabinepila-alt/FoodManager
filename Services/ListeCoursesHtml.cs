using System.Net;
using System.Text;
using FoodManager.Modeles;

namespace FoodManager.Services;

// Génère la liste de courses sous forme de page HTML mise en forme
// (ouvrable dans n'importe quel navigateur, imprimable ou enregistrable en PDF).
public static class ListeCoursesHtml
{
    // « Encoder » = remplacer les caractères spéciaux (<, >, &) pour qu'un nom de produit
    // ne puisse jamais casser la page.
    private static string E(string texte) => WebUtility.HtmlEncode(texte);

    public static string Generer(IEnumerable<Produit> produits,
        Dictionary<int, string> categories, string auteur)
    {
        List<Produit> liste = produits.ToList();
        var sb = new StringBuilder();

        // ----- Début du document et styles -----
        sb.AppendLine("<!DOCTYPE html>");
        sb.AppendLine("<html lang=\"fr\"><head><meta charset=\"utf-8\">");
        sb.AppendLine("<meta name=\"viewport\" content=\"width=device-width, initial-scale=1\">");
        sb.AppendLine("<title>Liste de courses - FoodManager</title>");
        sb.AppendLine("<style>");
        sb.AppendLine(Style);
        sb.AppendLine("</style></head><body><div class=\"page\">");

        // ----- En-tête -----
        sb.AppendLine("<header><div class=\"marque\">FoodManager</div>");
        sb.AppendLine("<h1>Liste de courses</h1>");
        sb.AppendLine($"<p class=\"meta\">Générée le {DateTime.Now:dd/MM/yyyy} à {DateTime.Now:HH:mm} par {E(auteur)}</p></header>");

        // ----- Regroupement par catégorie (LINQ GroupBy) -----
        var groupes = liste
            .GroupBy(p => categories.TryGetValue(p.IdCategorie, out string? libelle) && libelle != null
                ? libelle
                : "Autres")
            .OrderBy(g => g.Key)
            .ToList();

        sb.AppendLine($"<p class=\"resume\"><strong>{liste.Count}</strong> produit(s) à racheter dans <strong>{groupes.Count}</strong> catégorie(s).</p>");

        // ----- Un tableau par catégorie -----
        foreach (var groupe in groupes)
        {
            sb.AppendLine($"<h2>{E(groupe.Key)} <span>{groupe.Count()}</span></h2>");
            sb.AppendLine("<table><thead><tr><th class=\"case\"></th><th>Produit</th><th>Type</th>" +
                          "<th class=\"num\">Stock</th><th class=\"num\">Seuil</th><th>Péremption</th>" +
                          "<th class=\"saisie\">À acheter</th></tr></thead><tbody>");

            foreach (Produit p in groupe.OrderBy(x => x.Nom))
            {
                string classe = p.EstPerime ? " class=\"perime\""
                              : p.BientotPerime ? " class=\"bientot\""
                              : "";
                string mention = p.EstPerime ? " (périmé)"
                               : p.BientotPerime ? " (bientôt)"
                               : "";

                sb.AppendLine($"<tr{classe}><td class=\"case\">&#9744;</td>" +
                              $"<td class=\"nom\">{E(p.Nom)}</td>" +
                              $"<td>{E(p.Type.ToString())}</td>" +
                              $"<td class=\"num\">{p.Quantite}</td>" +
                              $"<td class=\"num\">{p.SeuilAlerte}</td>" +
                              $"<td>{p.DatePeremption:dd/MM/yyyy}{mention}</td>" +
                              "<td class=\"saisie\"></td></tr>");
            }
            sb.AppendLine("</tbody></table>");
        }

        // ----- Pied de page -----
        sb.AppendLine("<footer>FoodManager · Pour imprimer ou enregistrer en PDF : Ctrl + P dans le navigateur</footer>");
        sb.AppendLine("</div></body></html>");
        return sb.ToString();
    }

    // Mise en forme (CSS) : mêmes couleurs que l'application
    private const string Style = """
        * { box-sizing: border-box; }
        body { margin: 0; background: #F5E8D0; font-family: "Segoe UI", Arial, sans-serif; color: #46291E; }
        .page { max-width: 900px; margin: 32px auto; background: #fff; border-radius: 16px;
                padding: 40px 48px; box-shadow: 0 6px 24px rgba(70, 41, 30, .15); }
        header { border-bottom: 4px solid #C47D50; padding-bottom: 16px; margin-bottom: 20px; }
        .marque { color: #C47D50; font-weight: 700; letter-spacing: .12em; text-transform: uppercase; font-size: 13px; }
        h1 { margin: 4px 0 6px; color: #1F4D1A; font-size: 34px; }
        .meta { margin: 0; color: #8a6a55; font-size: 13px; }
        .resume { font-size: 15px; margin: 18px 0 8px; }
        h2 { color: #1F4D1A; font-size: 19px; margin: 28px 0 8px; display: flex; align-items: center; gap: 10px; }
        h2 span { background: #D6F5A0; color: #1F4D1A; border-radius: 999px; font-size: 12px; padding: 2px 10px; }
        table { width: 100%; border-collapse: collapse; font-size: 14px; }
        th { background: #1F4D1A; color: #F5E8D0; text-align: left; padding: 9px 10px; font-weight: 600; }
        th:first-child { border-top-left-radius: 8px; }
        th:last-child { border-top-right-radius: 8px; }
        td { padding: 10px; border-bottom: 1px solid #eadfcb; }
        .case { width: 34px; text-align: center; font-size: 18px; }
        .num { text-align: right; width: 64px; }
        .saisie { width: 110px; border-left: 1px dashed #cdb89a; }
        .nom { font-weight: 600; }
        tr.perime td { background: #F8CDC8; }
        tr.bientot td { background: #FCE4B9; }
        footer { margin-top: 36px; font-size: 12px; color: #8a6a55; text-align: center; }
        @media print {
          body { background: #fff; }
          .page { box-shadow: none; margin: 0; max-width: none; padding: 0; border-radius: 0; }
          * { -webkit-print-color-adjust: exact; print-color-adjust: exact; }
          h2 { break-after: avoid; }
          tr { break-inside: avoid; }
        }
        """;
}