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
    public partial class FrmListeFournisseurs : Form
    {
        private ErrorProvider errorProvider = new ErrorProvider();

        public FrmListeFournisseurs()
        {
            InitializeComponent();
        }

        private void FrmListeFournisseurs_Load(object sender, EventArgs e)
        {
            GestionBoutique.seConnecter();

            GestionInterface.coloriserDataGrid(dgvListeFournisseur);

            dgvListeFournisseur.DataSource = GestionFournisseur.getTuples();

            GestionInterface.remplirComboBox(cbFournisseur, GestionFournisseur.getNoms(), "Vision", "id");

            cbFournisseur.Text = "";
        }

        private void cbFournisseur_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cbFournisseur.SelectedValue == null)
                    return;
                if (!(cbFournisseur.SelectedValue is int))
                    return;
                int idFournisseur = (int)cbFournisseur.SelectedValue;

                DataRow leFournisseur = GestionFournisseur.getTupleById(idFournisseur);

                txtNom.Text = leFournisseur[1].ToString();
                txtRue.Text = leFournisseur[2].ToString();
                txtCP.Text = leFournisseur[3].ToString();
                txtVille.Text = leFournisseur[4].ToString();
                txtTel.Text = leFournisseur[5].ToString();
                txtEmail.Text = leFournisseur[6].ToString();

                GestionInterface.selectionnerLigneDataGridViewDepuisCombo(cbFournisseur, dgvListeFournisseur);
            }
            catch (Exception) { }
        }

        // ── RECHERCHE ──────────────────────────────────────────────────
        private void txtRecherche_TextChanged(object sender, EventArgs e)
        {
            string r = txtRecherche.Text.Trim().ToLower();
            DataTable tous = GestionFournisseur.getTuples();
            if (string.IsNullOrEmpty(r)) { dgvListeFournisseur.DataSource = tous; return; }
            DataTable filtre = tous.Clone();
            foreach (DataRow row in tous.Rows)
                if (row["nom"].ToString().ToLower().Contains(r) ||
                    row["ville"].ToString().ToLower().Contains(r))
                    filtre.ImportRow(row);
            dgvListeFournisseur.DataSource = filtre;
        }

        // ── VALIDATION ─────────────────────────────────────────────────
        private bool ValiderSaisie()
        {
            bool ok = true;
            errorProvider.Clear();
            if (!GestionInterface.isChaineValide(txtNom.Text))
            { errorProvider.SetError(txtNom, "Nom invalide"); ok = false; }
            if (!new Regex(@"^\d{5}$").IsMatch(txtCP.Text))
            { errorProvider.SetError(txtCP, "Code postal : 5 chiffres"); ok = false; }
            if (!new Regex(@"^[\d\s]{10,14}$").IsMatch(txtTel.Text))
            { errorProvider.SetError(txtTel, "Téléphone invalide"); ok = false; }
            if (!new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$").IsMatch(txtEmail.Text))
            { errorProvider.SetError(txtEmail, "Email invalide"); ok = false; }
            return ok;
        }

        private void Recharger()
        {
            dgvListeFournisseur.DataSource = GestionFournisseur.getTuples();
            GestionInterface.remplirComboBox(cbFournisseur, GestionFournisseur.getNoms(), "Nom", "id");
            cbFournisseur.Text = "";
            errorProvider.Clear();
        }

        // ── AJOUTER ────────────────────────────────────────────────────
        private void btnAjouter_Click(object sender, EventArgs e)
        {
            if (btnAjouter.Text == "+")
            {
                txtNom.Text = txtRue.Text = txtCP.Text = txtVille.Text = txtTel.Text = txtEmail.Text = "";
                btnAjouter.Text = "Valider !";
                return;
            }
            if (!ValiderSaisie()) return;
            try
            {
                GestionFournisseur.ajouter(txtNom.Text, txtRue.Text, txtCP.Text, txtVille.Text, txtTel.Text, txtEmail.Text);
                MessageBox.Show("Fournisseur ajouté !", "Ajout", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Recharger();
                btnAjouter.Text = "+";
            }
            catch (Exception ex) { MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        // ── MODIFIER ───────────────────────────────────────────────────
        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (cbFournisseur.SelectedValue == null || !(cbFournisseur.SelectedValue is int))
            { MessageBox.Show("Sélectionnez un fournisseur.", "Modifier", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (btnModifier.Text == "Modifier") { btnModifier.Text = "Valider modif"; return; }
            if (!ValiderSaisie()) return;
            try
            {
                int id = (int)cbFournisseur.SelectedValue;
                GestionFournisseur.modifier(id, txtNom.Text, txtRue.Text, int.Parse(txtCP.Text), txtVille.Text, txtTel.Text, txtEmail.Text);
                MessageBox.Show("Fournisseur modifié !", "Modification", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Recharger();
                btnModifier.Text = "Modifier";
            }
            catch (Exception ex) { MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        // ── SUPPRIMER ──────────────────────────────────────────────────
        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (cbFournisseur.SelectedValue == null || !(cbFournisseur.SelectedValue is int))
            { MessageBox.Show("Sélectionnez un fournisseur.", "Supprimer", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            int id = (int)cbFournisseur.SelectedValue;
            if (MessageBox.Show("Supprimer « " + txtNom.Text + " » ?", "Confirmation",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                GestionFournisseur.supprimer(id);
                MessageBox.Show("Fournisseur supprimé.", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Recharger();
            }
            catch (Exception ex) { MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
