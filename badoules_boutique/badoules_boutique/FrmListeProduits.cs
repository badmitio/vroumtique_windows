using GestionBD.MySQL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using System.Windows.Forms;



namespace badoules_boutique
{
    public partial class FrmListeProduits : Form
    {
        private ErrorProvider errorProvider = new ErrorProvider();
        public FrmListeProduits()
        {
            InitializeComponent();
        }

        private void FrmListeProduits_Load(object sender, EventArgs e)
        {
            GestionBoutique.seConnecter();

            GestionInterface.coloriserDataGrid(dgvListeProduits);

            dgvListeProduits.DataSource = GestionProduits.getTuplesProduits();

            GestionInterface.remplirComboBox(cbProduits, GestionProduits.getVisualisation(), "visualisation", "id");

            cbProduits.Text = "";
        }

        private void cbProduits_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cbProduits.SelectedValue == null)
                    return;
                if (!(cbProduits.SelectedValue is int))
                    return;
                int idProduit = (int)cbProduits.SelectedValue;

                DataRow leProduit = GestionProduits.getTupleById(idProduit);

                txtNom.Text = leProduit[1].ToString();
                txtDescription.Text = leProduit[2].ToString();
                txtPrix.Text = leProduit[3].ToString();


                GestionInterface.selectionnerLigneDataGridViewDepuisCombo(cbProduits, dgvListeProduits);
            }
            catch (Exception)
            {

            }
        }

        private void txtRecherche_TextChanged(object sender, EventArgs e)
        {
            string recherche = txtRecherche.Text.Trim().ToLower();
            DataTable tous = GestionProduits.getTuplesProduits();

            if (string.IsNullOrEmpty(recherche))
            {
                dgvListeProduits.DataSource = tous;
                return;
            }

            DataTable filtre = tous.Clone();
            foreach (DataRow row in tous.Rows)
            {
                if (row["nom"].ToString().ToLower().Contains(recherche) ||
                    row["description"].ToString().ToLower().Contains(recherche))
                    filtre.ImportRow(row);
            }
            dgvListeProduits.DataSource = filtre;
        }

        // ── VALIDATION REGEX + ErrorProvider ──────────────────────────
        private bool ValiderSaisie()
        {
            bool valide = true;
            errorProvider.Clear();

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
            if (!new Regex(@"^\d+([,\.]\d{1,2})?$").IsMatch(txtPrix.Text))
            {
                errorProvider.SetError(txtPrix, "Prix invalide (ex: 12,99)");
                valide = false;
            }

            return valide;
        }

        // ── BOUTON AJOUTER ─────────────────────────────────────────────
        private void btnAjouter_Click(object sender, EventArgs e)
        {
            if (btnAjouter.Text == "+")
            {
                txtNom.Text = txtDescription.Text = txtPrix.Text = "";
                btnAjouter.Text = "Valider !";
                return;
            }

            if (!ValiderSaisie()) return;

            try
            {
                string prixMySQL = txtPrix.Text.Replace(",", ".");
                int prix = (int)Math.Round(decimal.Parse(prixMySQL, System.Globalization.CultureInfo.InvariantCulture));
                GestionProduits.ajouter(txtNom.Text, txtDescription.Text, prix, "", 1, 1);
                MessageBox.Show("Produit ajouté !", "Ajout", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dgvListeProduits.DataSource = GestionProduits.getTuplesProduits();
                GestionInterface.remplirComboBox(cbProduits, GestionProduits.getVisualisation(), "visualisation", "id");
                txtNom.Text = txtDescription.Text = txtPrix.Text = "";
                btnAjouter.Text = "+";
                errorProvider.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── BOUTON MODIFIER ────────────────────────────────────────────
        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (cbProduits.SelectedValue == null || !(cbProduits.SelectedValue is int))
            {
                MessageBox.Show("Sélectionnez d'abord un produit.", "Modifier", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (btnModifier.Text == "Modifier")
            {
                btnModifier.Text = "Valider modif";
                return;
            }

            if (!ValiderSaisie()) return;

            try
            {
                int id = (int)cbProduits.SelectedValue;
                txtPrix.Text = txtPrix.Text.Replace(".", ",");
                string prixMySQL = txtPrix.Text.Replace(",", ".");
                int prix = (int)Math.Round(decimal.Parse(prixMySQL, System.Globalization.CultureInfo.InvariantCulture));
                GestionProduits.modifier(id, txtNom.Text, txtDescription.Text, prix, "", 1, 1);
                MessageBox.Show("Produit modifié !", "Modification", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dgvListeProduits.DataSource = GestionProduits.getTuplesProduits();
                GestionInterface.remplirComboBox(cbProduits, GestionProduits.getVisualisation(), "visualisation", "id");
                btnModifier.Text = "Modifier";
                errorProvider.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── BOUTON SUPPRIMER ───────────────────────────────────────────
        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (cbProduits.SelectedValue == null || !(cbProduits.SelectedValue is int))
            {
                MessageBox.Show("Sélectionnez d'abord un produit.", "Supprimer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = (int)cbProduits.SelectedValue;
            DialogResult confirm = MessageBox.Show(
                "Supprimer le produit « " + txtNom.Text + " » ?",
                "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                GestionProduits.supprimer(id);
                MessageBox.Show("Produit supprimé.", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dgvListeProduits.DataSource = GestionProduits.getTuplesProduits();
                GestionInterface.remplirComboBox(cbProduits, GestionProduits.getVisualisation(), "visualisation", "id");
                cbProduits.Text = "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
