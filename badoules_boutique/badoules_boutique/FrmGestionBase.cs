using GestionBD.MySQL;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace badoules_boutique
{
    /// <summary>
    /// Page de gestion commune (clients, produits, catégories, fournisseurs, écuries, utilisateurs) :
    /// liste à gauche avec recherche, fiche à droite, boutons Nouveau / Enregistrer / Supprimer.
    /// Chaque formulaire hérite de cette classe et ne définit que ses champs et ses opérations.
    /// </summary>
    public partial class FrmGestionBase : Form
    {
        protected const int AUCUN = -1;

        protected readonly ErrorProvider errorProvider = new ErrorProvider();

        // À renseigner par le formulaire qui hérite (dans son constructeur)
        protected string titre = "Gestion";
        protected string nomElement = "élément";
        protected string titreNouveau;              // ex. « Nouvelle catégorie » (par défaut : « Nouveau » + nomElement)
        protected string aideRecherche = "Rechercher...";
        protected bool ajoutPossible = true;

        private DataTable donnees;
        private int idSelection = AUCUN;
        private bool chargement;      // ignore les évènements pendant un remplissage

        public FrmGestionBase()
        {
            InitializeComponent();
        }

        // ══════════════════════════════════════════════════════════════
        // À REDÉFINIR DANS LES FORMULAIRES QUI HÉRITENT
        // ══════════════════════════════════════════════════════════════

        /// <summary>Lit les lignes à afficher (une copie, jamais une table partagée)</summary>
        protected virtual DataTable chargerDonnees() { return new DataTable(); }

        /// <summary>Remplit les listes déroulantes, une fois la connexion établie</summary>
        protected virtual void preparerListes() { }

        /// <summary>Titres, masquage et largeur des colonnes ("id" doit rester présente)</summary>
        protected virtual void configurerColonnes(DataGridView grille) { }

        /// <summary>Texte dans lequel porte la recherche (par défaut : toutes les colonnes)</summary>
        protected virtual string texteRecherche(DataRow ligne)
        {
            return string.Join(" ", ligne.ItemArray.Select(v => Convert.ToString(v)));
        }

        /// <summary>Nom affiché pour la ligne (titre de la fiche, confirmations)</summary>
        protected virtual string libelleLigne(DataRow ligne)
        {
            return ligne.Table.Columns.Contains("nom") ? Convert.ToString(ligne["nom"]) : "n°" + ligne["id"];
        }

        protected virtual void remplirChamps(DataRow ligne) { }
        protected virtual void viderChamps() { }
        protected virtual Control premierChamp() { return null; }

        /// <summary>Contrôle la saisie et signale les erreurs avec errorProvider</summary>
        protected virtual bool validerSaisie() { return true; }

        protected virtual bool confirmerEnregistrement(bool ajout) { return true; }
        protected virtual void ajouter() { }
        protected virtual void modifier(int id) { }
        protected virtual void supprimer(int id) { }

        // ══════════════════════════════════════════════════════════════
        // OUTILS À DISPOSITION DES FORMULAIRES QUI HÉRITENT
        // ══════════════════════════════════════════════════════════════

        /// <summary>Id de la ligne sélectionnée, AUCUN si on est en train de créer</summary>
        protected int idSelectionne => idSelection;

        protected void recharger()
        {
            donnees = chargerDonnees();
            afficher();
        }

        protected void afficherEtat(string message, bool reussi)
        {
            lblEtat.ForeColor = reussi ? Color.FromArgb(130, 220, 180) : Color.Orange;
            lblEtat.Text = message;
        }

        // ══════════════════════════════════════════════════════════════
        // FONCTIONNEMENT COMMUN
        // ══════════════════════════════════════════════════════════════

        private void FrmGestionBase_Load(object sender, EventArgs e)
        {
            MinimumSize = Size;
            ThemePro.styliserGrille(dgvListe);
            ThemePro.placeholder(txtRecherche, aideRecherche);
            lblTitre.Text = titre;

            // L'icône d'erreur d'un champ disparaît dès qu'on le modifie
            foreach (Control champ in pnlEdition.Controls)
                if (champ is TextBox || champ is ComboBox)
                    champ.TextChanged += (s, args) =>
                    {
                        errorProvider.SetError((Control)s, "");
                        if (lblEtat.ForeColor == Color.Orange)
                            lblEtat.Text = "";   // le message « Corrigez les champs » n'a plus lieu d'être
                    };

            executer(() =>
            {
                GestionBoutique.seConnecter();
                preparerListes();
                recharger();
            });
            passerEnAjout();
        }

        private void FrmGestionBase_Shown(object sender, EventArgs e)
        {
            // La grille resélectionne sa première ligne au premier affichage : on repart d'une fiche vide
            passerEnAjout();
        }

        private void afficher()
        {
            if (donnees == null) return;
            string recherche = txtRecherche.Text.Trim();

            DataTable visibles = donnees.Clone();
            foreach (DataRow ligne in donnees.Rows)
                if (ThemePro.contient(texteRecherche(ligne), recherche))
                    visibles.ImportRow(ligne);

            chargement = true;
            dgvListe.DataSource = visibles;
            configurerColonnes(dgvListe);

            dgvListe.ClearSelection();
            bool selectionVisible = false;
            foreach (DataGridViewRow ligne in dgvListe.Rows)
            {
                if (Convert.ToInt32(ligne.Cells["id"].Value) == idSelection)
                {
                    dgvListe.CurrentCell = ligne.Cells["id"].Visible ? ligne.Cells["id"] : ligne.Cells.Cast<DataGridViewCell>().First(c => c.Visible);
                    ligne.Selected = true;
                    selectionVisible = true;
                    break;
                }
            }
            chargement = false;

            // La fiche ne doit jamais porter sur une ligne masquée par la recherche
            if (idSelection != AUCUN && !selectionVisible)
                passerEnAjout(false);

            lblTitre.Text = titre + " (" + (visibles.Rows.Count == donnees.Rows.Count
                ? donnees.Rows.Count.ToString()
                : visibles.Rows.Count + " sur " + donnees.Rows.Count) + ")";
        }

        private void txtRecherche_TextChanged(object sender, EventArgs e)
        {
            if (!chargement)
                executer(afficher);
        }

        private void dgvListe_SelectionChanged(object sender, EventArgs e)
        {
            if (chargement || dgvListe.SelectedRows.Count != 1) return;

            DataRow ligne = ((DataRowView)dgvListe.SelectedRows[0].DataBoundItem).Row;
            idSelection = Convert.ToInt32(ligne["id"]);

            errorProvider.Clear();
            executer(() => remplirChamps(ligne));   // peut interroger la base (écuries)
            lblFiche.Text = "Modifier : " + libelleLigne(ligne);
            btnEnregistrer.Text = "💾 Enregistrer les modifications";
            btnEnregistrer.Enabled = true;
            btnSupprimer.Enabled = true;
            lblEtat.Text = "";
        }

        /// <summary>
        /// Prépare une fiche vide pour une nouvelle saisie
        /// </summary>
        /// <param name="donnerFocus">false pour laisser le curseur où il est (recherche en cours)</param>
        private void passerEnAjout(bool donnerFocus = true)
        {
            idSelection = AUCUN;

            chargement = true;
            dgvListe.ClearSelection();
            chargement = false;

            errorProvider.Clear();
            viderChamps();
            lblFiche.Text = ajoutPossible ? (titreNouveau ?? "Nouveau " + nomElement) : "Sélectionnez un " + nomElement;
            btnEnregistrer.Text = ajoutPossible ? "💾 Ajouter" : "💾 Enregistrer les modifications";
            btnEnregistrer.Enabled = ajoutPossible;
            btnSupprimer.Enabled = false;
            if (donnerFocus)
                premierChamp()?.Focus();
        }

        private void btnNouveau_Click(object sender, EventArgs e)
        {
            passerEnAjout();
            lblEtat.Text = "";
        }

        private void btnEnregistrer_Click(object sender, EventArgs e)
        {
            errorProvider.Clear();
            if (!validerSaisie())
            {
                afficherEtat("Corrigez les champs signalés.", false);
                return;
            }

            bool ajout = idSelection == AUCUN;
            if (!confirmerEnregistrement(ajout)) return;

            executer(() =>
            {
                if (ajout)
                {
                    ajouter();
                    recharger();
                    passerEnAjout();
                    afficherEtat("✔ Ajout enregistré.", true);
                }
                else
                {
                    modifier(idSelection);
                    recharger();
                    afficherEtat("✔ Modifications enregistrées.", true);
                }
            });
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (idSelection == AUCUN) return;

            int id = idSelection;
            DataRow ligne = donnees.Select("id = " + id)[0];
            if (!ThemePro.confirmerSuppression("Supprimer définitivement « " + libelleLigne(ligne) + " » ?")) return;

            executer(() =>
            {
                supprimer(id);
                recharger();
                passerEnAjout();
                afficherEtat("✔ Suppression effectuée.", true);
            });
        }

        /// <summary>
        /// Exécute une action et affiche l'erreur éventuelle de façon compréhensible
        /// </summary>
        private void executer(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                chargement = false;
                ThemePro.afficherErreur(ex);
            }
        }
    }
}
