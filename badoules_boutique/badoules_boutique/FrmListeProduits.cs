using GestionBD.MySQL;
using System;
using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace badoules_boutique
{
    /// <summary>
    /// Gestion des produits, avec leur catégorie, leur fournisseur et leur écurie
    /// </summary>
    public partial class FrmListeProduits : FrmGestionBase
    {
        public FrmListeProduits()
        {
            InitializeComponent();
            titre = "🛍 Produits";
            nomElement = "produit";
            aideRecherche = "Rechercher (nom, catégorie, écurie...)";
        }

        protected override void preparerListes()
        {
            remplirListe(cbCategorie, ThemePro.avecAucun(GestionCategories.getTuples(), "libelle"), "libelle");
            remplirListe(cbFournisseur, ThemePro.avecAucun(GestionFournisseur.getTuples(), "nom"), "nom");
            remplirListe(cbEcurie, ThemePro.avecAucun(GestionEcuries.getTuples().Copy(), "nom"), "nom");
        }

        private static void remplirListe(ComboBox liste, DataTable table, string colonne)
        {
            liste.DisplayMember = colonne;
            liste.ValueMember = "id";
            liste.DataSource = table;
        }

        protected override DataTable chargerDonnees() => GestionProduits.getTuples();

        protected override void configurerColonnes(DataGridView grille)
        {
            ThemePro.masquerColonnes(grille, "id", "idCategorie", "idFournisseur", "idEcurie");
            ThemePro.configurerColonne(grille, "nom", "Produit", 20);
            ThemePro.configurerColonne(grille, "description", "Description", 28);
            ThemePro.configurerColonne(grille, "prix", "Prix", 9, "0.00 €");
            ThemePro.configurerColonne(grille, "categorie", "Catégorie", 11);
            ThemePro.configurerColonne(grille, "fournisseur", "Fournisseur", 12);
            ThemePro.configurerColonne(grille, "ecurie", "Écurie", 12);
            ThemePro.configurerColonne(grille, "image", "Image", 16);
        }

        protected override string texteRecherche(DataRow ligne)
        {
            return ligne["nom"] + " " + ligne["description"] + " " + ligne["categorie"] + " " +
                   ligne["fournisseur"] + " " + ligne["ecurie"];
        }

        protected override void remplirChamps(DataRow ligne)
        {
            txtNom.Text = ligne["nom"].ToString();
            txtDescription.Text = ligne["description"].ToString();
            txtPrix.Text = ligne["prix"] == DBNull.Value ? "" : Convert.ToDecimal(ligne["prix"]).ToString("0.00");
            choisir(cbCategorie, ligne["idCategorie"]);
            choisir(cbFournisseur, ligne["idFournisseur"]);
            choisir(cbEcurie, ligne["idEcurie"]);
            txtImage.Text = ligne["image"].ToString();
        }

        protected override void viderChamps()
        {
            txtNom.Clear();
            txtDescription.Clear();
            txtPrix.Clear();
            choisir(cbCategorie, DBNull.Value);
            choisir(cbFournisseur, DBNull.Value);
            choisir(cbEcurie, DBNull.Value);
            txtImage.Clear();
        }

        protected override Control premierChamp() => txtNom;

        protected override bool validerSaisie()
        {
            bool valide = true;

            if (!GestionInterface.isChaineValide(txtNom.Text))
            {
                errorProvider.SetError(txtNom, "Nom invalide");
                valide = false;
            }
            if (string.IsNullOrWhiteSpace(txtDescription.Text))
            {
                errorProvider.SetError(txtDescription, "Description obligatoire");
                valide = false;
            }
            if (!Regex.IsMatch(txtPrix.Text, @"^\d{1,4}([,\.]\d{1,2})?$") || lirePrix() <= 0)
            {
                errorProvider.SetError(txtPrix, "Prix invalide (ex : 12,99)");
                valide = false;
            }
            return valide;
        }

        protected override void ajouter()
        {
            GestionProduits.ajouter(txtNom.Text.Trim(), txtDescription.Text.Trim(), lirePrix(),
                txtImage.Text.Trim(), idOuNull(cbCategorie), idOuNull(cbFournisseur), idOuNull(cbEcurie));
        }

        protected override void modifier(int id)
        {
            GestionProduits.modifier(id, txtNom.Text.Trim(), txtDescription.Text.Trim(), lirePrix(),
                txtImage.Text.Trim(), idOuNull(cbCategorie), idOuNull(cbFournisseur), idOuNull(cbEcurie));
        }

        protected override void supprimer(int id) => GestionProduits.supprimer(id);

        // ── Outils ──────────────────────────────────────────────────────

        /// <summary>
        /// Prix saisi avec une virgule ou un point : MySQL attend un nombre décimal, sans arrondi
        /// </summary>
        private decimal lirePrix()
        {
            return decimal.TryParse(txtPrix.Text.Replace(',', '.'), NumberStyles.Number,
                CultureInfo.InvariantCulture, out decimal prix) ? prix : 0;
        }

        private static void choisir(ComboBox liste, object id)
        {
            liste.SelectedValue = id == DBNull.Value ? 0 : Convert.ToInt32(id);
            if (liste.SelectedIndex < 0 && liste.Items.Count > 0)
                liste.SelectedIndex = 0;
        }

        private static int? idOuNull(ComboBox liste)
        {
            int id = liste.SelectedValue == null ? 0 : Convert.ToInt32(liste.SelectedValue);
            return id == 0 ? (int?)null : id;
        }
    }
}
