using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace badoules_boutique
{
    /// <summary>
    /// Couleurs, styles et petits outils communs à toutes les fenêtres de l'application
    /// </summary>
    public static class ThemePro
    {
        public static readonly Color Fond = Color.FromArgb(22, 22, 35);
        public static readonly Color Panneau = Color.FromArgb(30, 30, 45);
        public static readonly Color Champ = Color.FromArgb(55, 55, 78);
        public static readonly Color Texte = Color.White;
        public static readonly Color Etiquette = Color.FromArgb(255, 110, 110);
        public static readonly Color Selection = Color.FromArgb(178, 34, 34);
        public static readonly Color Vert = Color.FromArgb(40, 167, 69);
        public static readonly Color Rouge = Color.FromArgb(220, 53, 69);
        public static readonly Color Indigo = Color.FromArgb(105, 99, 255);

        // ── Grilles ─────────────────────────────────────────────────────

        /// <summary>
        /// Donne à une grille le style commun : lecture seule, lignes alternées lisibles, sélection rouge
        /// </summary>
        public static void styliserGrille(DataGridView grille)
        {
            grille.ReadOnly = true;
            grille.AllowUserToAddRows = false;
            grille.AllowUserToDeleteRows = false;
            grille.AllowUserToResizeRows = false;
            grille.MultiSelect = false;
            grille.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grille.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grille.RowHeadersVisible = false;
            grille.BackgroundColor = Panneau;
            grille.BorderStyle = BorderStyle.None;
            grille.GridColor = Color.FromArgb(60, 60, 85);
            grille.EnableHeadersVisualStyles = false;
            grille.RowTemplate.Height = 24;

            grille.ColumnHeadersDefaultCellStyle.BackColor = Champ;
            grille.ColumnHeadersDefaultCellStyle.ForeColor = Texte;
            grille.ColumnHeadersDefaultCellStyle.SelectionBackColor = Champ;
            grille.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);

            grille.DefaultCellStyle.BackColor = Color.FromArgb(38, 38, 58);
            grille.DefaultCellStyle.ForeColor = Texte;
            grille.DefaultCellStyle.SelectionBackColor = Selection;
            grille.DefaultCellStyle.SelectionForeColor = Texte;
            grille.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            grille.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(48, 48, 72);
        }

        public static void masquerColonnes(DataGridView grille, params string[] colonnes)
        {
            foreach (string colonne in colonnes)
                grille.Columns[colonne].Visible = false;
        }

        public static void configurerColonne(DataGridView grille, string nom, string titre, int poids, string format = null)
        {
            DataGridViewColumn colonne = grille.Columns[nom];
            colonne.HeaderText = titre;
            colonne.FillWeight = poids;
            if (format != null)
                colonne.DefaultCellStyle.Format = format;
        }

        // ── Saisie ──────────────────────────────────────────────────────

        private const int EM_SETCUEBANNER = 0x1501;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SendMessage(IntPtr fenetre, int message, IntPtr parametre, string texte);

        /// <summary>
        /// Affiche un texte d'aide grisé qui disparaît dès qu'on tape (ce n'est pas du vrai texte)
        /// </summary>
        public static void placeholder(TextBox champ, string aide)
        {
            if (champ.IsHandleCreated)
                SendMessage(champ.Handle, EM_SETCUEBANNER, (IntPtr)1, aide);
            else
                champ.HandleCreated += (s, e) => SendMessage(champ.Handle, EM_SETCUEBANNER, (IntPtr)1, aide);
        }

        /// <summary>
        /// Copie d'une table avec une première ligne « (aucun) » d'identifiant 0, pour les listes facultatives
        /// </summary>
        public static DataTable avecAucun(DataTable table, string colonneLibelle)
        {
            DataTable copie = table.Copy();
            DataRow aucun = copie.NewRow();
            aucun["id"] = 0;
            aucun[colonneLibelle] = "(aucun)";
            copie.Rows.InsertAt(aucun, 0);
            return copie;
        }

        // ── Messages ────────────────────────────────────────────────────

        public static void avertir(string message)
        {
            MessageBox.Show(message, "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static bool confirmer(string question)
        {
            return MessageBox.Show(question, "Confirmation", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes;
        }

        public static bool confirmerSuppression(string question)
        {
            // "Non" est le bouton par défaut pour éviter une suppression par erreur
            return MessageBox.Show(question, "Suppression", MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        public static void afficherErreur(Exception ex)
        {
            MessageBox.Show(messageErreur(ex), "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        /// <summary>
        /// Traduit les erreurs courantes de la base en message compréhensible
        /// </summary>
        public static string messageErreur(Exception ex)
        {
            string technique = ex.Message;

            if (technique.IndexOf("foreign key constraint", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Opération impossible : cet élément est utilisé ailleurs (commandes, produits, etc.).";
            if (technique.IndexOf("Duplicate entry", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Cette valeur existe déjà dans la base.";
            if (technique.IndexOf("Data too long", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Une des valeurs saisies est trop longue pour la base.";
            if (technique.IndexOf("does not exist", StringComparison.OrdinalIgnoreCase) >= 0 &&
                (technique.IndexOf("PROCEDURE", StringComparison.OrdinalIgnoreCase) >= 0 ||
                 technique.IndexOf("FUNCTION", StringComparison.OrdinalIgnoreCase) >= 0))
                return "La base ne contient pas la procédure ou la fonction demandée. Importez le script SQL du projet.\n\n" + technique;

            return technique;
        }

        // ── Divers ──────────────────────────────────────────────────────

        /// <summary>
        /// Recherche sans tenir compte des majuscules ni des accents
        /// </summary>
        public static bool contient(string texte, string recherche)
        {
            return CultureInfo.CurrentCulture.CompareInfo.IndexOf(texte, recherche,
                CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0;
        }

        public static string euros(object montant)
        {
            return Convert.ToDouble(montant).ToString("0.00") + " €";
        }
    }
}
