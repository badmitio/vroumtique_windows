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
    public partial class FrmListeCategories : Form
    {
        private ErrorProvider errorProvider = new ErrorProvider();

        public FrmListeCategories()
        {
            InitializeComponent();
        }

        private void FrmListeCategories_Load(object sender, EventArgs e)
        {
            GestionBoutique.seConnecter();

            GestionInterface.coloriserDataGrid(dgvListeCategories);

            dgvListeCategories.DataSource = GestionCategories.getTuples();

            GestionInterface.remplirComboBox(cbCategories, GestionCategories.getvision(), "Vision", "id");

            cbCategories.Text = "";
        }

        private void cbLibelle_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cbCategories.SelectedValue == null)
                    return;
                if (!(cbCategories.SelectedValue is int))
                    return;
                int idCategorie = (int)cbCategories.SelectedValue;

                DataRow leCategorie = GestionCategories.getTupleById(idCategorie);

                txtLibelle.Text = leCategorie[1].ToString();

                GestionInterface.selectionnerLigneDataGridViewDepuisCombo(cbCategories, dgvListeCategories);
            }
            catch (Exception) { }
        }

        // ── RECHERCHE ──────────────────────────────────────────────────
        private void txtRecherche_TextChanged(object sender, EventArgs e)
        {
            string r = txtRecherche.Text.Trim().ToLower();
            DataTable tous = GestionCategories.getTuples();
            if (string.IsNullOrEmpty(r)) { dgvListeCategories.DataSource = tous; return; }
            DataTable filtre = tous.Clone();
            foreach (DataRow row in tous.Rows)
                if (row["libelle"].ToString().ToLower().Contains(r))
                    filtre.ImportRow(row);
            dgvListeCategories.DataSource = filtre;
        }

        private void Recharger()
        {
            dgvListeCategories.DataSource = GestionCategories.getTuples();
            GestionInterface.remplirComboBox(cbCategories, GestionCategories.getvision(), "Vision", "id");
            cbCategories.Text = "";
            errorProvider.Clear();
        }

        // ── AJOUTER ────────────────────────────────────────────────────
        private void btnAjouter_Click(object sender, EventArgs e)
        {
            if (btnAjouter.Text == "+")
            {
                txtLibelle.Text = "";
                btnAjouter.Text = "Valider !";
                return;
            }
            errorProvider.Clear();
            if (!GestionInterface.isChaineValide(txtLibelle.Text))
            { errorProvider.SetError(txtLibelle, "Libellé invalide"); return; }
            try
            {
                GestionCategories.ajouter(txtLibelle.Text);
                MessageBox.Show("Catégorie ajoutée !", "Ajout", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Recharger();
                btnAjouter.Text = "+";
            }
            catch (Exception ex) { MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        // ── MODIFIER ───────────────────────────────────────────────────
        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (cbCategories.SelectedValue == null || !(cbCategories.SelectedValue is int))
            { MessageBox.Show("Sélectionnez une catégorie.", "Modifier", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (btnModifier.Text == "Modifier") { btnModifier.Text = "Valider modif"; return; }
            errorProvider.Clear();
            if (!GestionInterface.isChaineValide(txtLibelle.Text))
            { errorProvider.SetError(txtLibelle, "Libellé invalide"); return; }
            try
            {
                int id = (int)cbCategories.SelectedValue;
                GestionCategories.modifier(id, txtLibelle.Text);
                MessageBox.Show("Catégorie modifiée !", "Modification", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Recharger();
                btnModifier.Text = "Modifier";
            }
            catch (Exception ex) { MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        // ── SUPPRIMER ──────────────────────────────────────────────────
        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (cbCategories.SelectedValue == null || !(cbCategories.SelectedValue is int))
            { MessageBox.Show("Sélectionnez une catégorie.", "Supprimer", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            int id = (int)cbCategories.SelectedValue;
            if (MessageBox.Show("Supprimer « " + txtLibelle.Text + " » ?", "Confirmation",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                GestionCategories.supprimer(id);
                MessageBox.Show("Catégorie supprimée.", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Recharger();
            }
            catch (Exception ex) { MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
