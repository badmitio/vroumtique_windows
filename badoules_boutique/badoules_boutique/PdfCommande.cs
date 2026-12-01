using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;

namespace badoules_boutique
{
    /// <summary>
    /// Génère le récapitulatif PDF d'une commande avec l'imprimante
    /// "Microsoft Print to PDF" fournie par Windows (aucune bibliothèque à ajouter)
    /// </summary>
    internal static class PdfCommande
    {
        private const string IMPRIMANTE_PDF = "Microsoft Print to PDF";

        /// <summary>
        /// Crée le fichier PDF récapitulant une commande
        /// </summary>
        /// <param name="chemin">Chemin complet du fichier PDF à créer</param>
        /// <param name="idCommande">Numéro de la commande</param>
        /// <param name="date">Date de la commande</param>
        /// <param name="client">Nom et prénom du client</param>
        /// <param name="lignes">Lignes de la commande (nom, prix, quantite, sousTotal)</param>
        /// <param name="total">Montant total de la commande</param>
        public static void generer(string chemin, int idCommande, string date, string client, DataTable lignes, double total)
        {
            using (PrintDocument document = new PrintDocument())
            using (Font policeTitre = new Font("Segoe UI", 18, FontStyle.Bold))
            using (Font policeGras = new Font("Segoe UI", 10, FontStyle.Bold))
            using (Font police = new Font("Segoe UI", 10))
            using (StringFormat aDroite = new StringFormat { Alignment = StringAlignment.Far })
            using (StringFormat uneLigne = new StringFormat(StringFormatFlags.NoWrap) { Trimming = StringTrimming.EllipsisCharacter })
            {
                document.DocumentName = "Commande n°" + idCommande;
                document.PrinterSettings.PrinterName = IMPRIMANTE_PDF;
                if (!document.PrinterSettings.IsValid)
                    throw new InvalidOperationException("L'imprimante \"" + IMPRIMANTE_PDF + "\" n'est pas installée.");

                document.PrinterSettings.PrintToFile = true;
                document.PrinterSettings.PrintFileName = chemin;
                document.PrintController = new StandardPrintController(); // pas de fenêtre d'impression

                int prochaineLigne = 0;

                document.PrintPage += (sender, e) =>
                {
                    Graphics g = e.Graphics;
                    float gauche = e.MarginBounds.Left;
                    float droite = e.MarginBounds.Right;
                    float largeur = e.MarginBounds.Width;
                    float y = e.MarginBounds.Top;

                    // ── En-tête ─────────────────────────────────────────
                    g.DrawString("Badoules Boutique", policeTitre, Brushes.Firebrick, gauche, y);
                    y += 40;
                    g.DrawString("Récapitulatif de la commande n°" + idCommande, policeGras, Brushes.Black, gauche, y);
                    y += 22;
                    g.DrawString("Date : " + date, police, Brushes.Black, gauche, y);
                    y += 20;
                    g.DrawString("Client : " + client, police, Brushes.Black, gauche, y);
                    y += 36;

                    // ── Colonnes ────────────────────────────────────────
                    float colPrix = gauche + largeur * 0.52f;
                    float colQuantite = gauche + largeur * 0.69f;
                    float colSousTotal = gauche + largeur * 0.80f;

                    g.DrawString("Produit", policeGras, Brushes.Black, gauche, y);
                    g.DrawString("Prix", policeGras, Brushes.Black, new RectangleF(colPrix, y, largeur * 0.15f, 20), aDroite);
                    g.DrawString("Qté", policeGras, Brushes.Black, new RectangleF(colQuantite, y, largeur * 0.08f, 20), aDroite);
                    g.DrawString("Sous-total", policeGras, Brushes.Black, new RectangleF(colSousTotal, y, droite - colSousTotal, 20), aDroite);
                    y += 22;
                    g.DrawLine(Pens.Firebrick, gauche, y, droite, y);
                    y += 8;

                    // ── Lignes (sur plusieurs pages si nécessaire) ──────
                    while (prochaineLigne < lignes.Rows.Count)
                    {
                        if (y > e.MarginBounds.Bottom - 70)
                        {
                            e.HasMorePages = true;
                            return;
                        }

                        DataRow ligne = lignes.Rows[prochaineLigne];
                        g.DrawString(ligne["nom"].ToString(), police, Brushes.Black, new RectangleF(gauche, y, largeur * 0.50f, 20), uneLigne);
                        g.DrawString(euros(ligne["prix"]), police, Brushes.Black, new RectangleF(colPrix, y, largeur * 0.15f, 20), aDroite);
                        g.DrawString(ligne["quantite"].ToString(), police, Brushes.Black, new RectangleF(colQuantite, y, largeur * 0.08f, 20), aDroite);
                        g.DrawString(euros(ligne["sousTotal"]), police, Brushes.Black, new RectangleF(colSousTotal, y, droite - colSousTotal, 20), aDroite);
                        y += 22;
                        prochaineLigne++;
                    }

                    // ── Total ───────────────────────────────────────────
                    y += 6;
                    g.DrawLine(Pens.Firebrick, gauche, y, droite, y);
                    y += 12;
                    g.DrawString("Total : " + euros(total), policeGras, Brushes.Black, new RectangleF(gauche, y, largeur, 22), aDroite);
                    e.HasMorePages = false;
                };

                document.Print();
            }
        }

        private static string euros(object montant)
        {
            return Convert.ToDouble(montant).ToString("0.00") + " €";
        }
    }
}
