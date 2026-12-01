using GestionBD.MySQL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace badoules_boutique
{
    public partial class FrmListeEcurie : Form
    {
        private ErrorProvider errorProvider = new ErrorProvider();

        public FrmListeEcurie()
        {
            InitializeComponent();
        }

        private void FrmListeEcurie_Load(object sender, EventArgs e)
        {
            GestionBoutique.seConnecter();

            GestionInterface.coloriserDataGrid(dgvListeEcuries);

            dgvListeEcuries.DataSource = GestionEcuries.getTuples();

            GestionInterface.remplirComboBox(cbEcuries, GestionEcuries.getvision(), "Vision", "id");

            cbEcuries.Text = "";
        }

        private void cbNom_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cbEcuries.SelectedValue == null)
                    return;
                if (!(cbEcuries.SelectedValue is int))
                    return;
                int idEcurie = (int)cbEcuries.SelectedValue;

                DataRow leEcurie = GestionEcuries.getTupleById(idEcurie);

                txtNom.Text = leEcurie[1].ToString();
                txtLogo.Text = leEcurie[2].ToString();

                GestionInterface.selectionnerLigneDataGridViewDepuisCombo(cbEcuries, dgvListeEcuries);
            }
            catch (Exception) { }
        }

        private void txtRecherche_TextChanged(object sender, EventArgs e)
        {
            string r = txtRecherche.Text.Trim().ToLower();
            DataTable tous = GestionEcuries.getTuples();
            if (string.IsNullOrEmpty(r)) { dgvListeEcuries.DataSource = tous; return; }
            DataTable filtre = tous.Clone();
            foreach (DataRow row in tous.Rows)
                if (row["nom"].ToString().ToLower().Contains(r) ||
                    row["logo"].ToString().ToLower().Contains(r))
                    filtre.ImportRow(row);
            dgvListeEcuries.DataSource = filtre;
        }

        private bool ValiderSaisie()
        {
            bool ok = true;
            errorProvider.Clear();
            if (!GestionInterface.isChaineValide(txtNom.Text))
            { errorProvider.SetError(txtNom, "Nom invalide"); ok = false; }
            if (!GestionInterface.isChaineValide(txtLogo.Text))
            { errorProvider.SetError(txtLogo, "Lien logo invalide"); ok = false; }
            return ok;
        }

        private void Recharger()
        {
            dgvListeEcuries.DataSource = GestionEcuries.getTuples();
            GestionInterface.remplirComboBox(cbEcuries, GestionEcuries.getvision(), "Vision", "id");
            cbEcuries.Text = "";
            errorProvider.Clear();
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            if (btnAjouter.Text == "+  Ajouter")
            {
                txtNom.Text = txtLogo.Text = "";
                btnAjouter.Text = "Valider !";
                return;
            }
            if (!ValiderSaisie()) return;
            try
            {
                GestionEcuries.ajouter(txtNom.Text, txtLogo.Text);
                MessageBox.Show("Ecurie ajouté !", "Ajout", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Recharger();
                btnAjouter.Text = "+  Ajouter";
            }
            catch (Exception ex) { MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnModifier_Click(object sender, EventArgs e)
        {
            if (cbEcuries.SelectedValue == null || !(cbEcuries.SelectedValue is int))
            { MessageBox.Show("Sélectionnez une Ecurie.", "Modifier", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (btnModifier.Text == "Modifier") { btnModifier.Text = "Valider modif"; return; }
            if (!ValiderSaisie()) return;
            try
            {
                int id = (int)cbEcuries.SelectedValue;
                GestionEcuries.modifier(id, txtNom.Text, txtLogo.Text);
                MessageBox.Show("Ecurie modifié !", "Modification", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Recharger();
                btnModifier.Text = "Modifier";
            }
            catch (Exception ex) { MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (cbEcuries.SelectedValue == null || !(cbEcuries.SelectedValue is int))
            { MessageBox.Show("Sélectionnez une Ecurie.", "Supprimer", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            int id = (int)cbEcuries.SelectedValue;
            if (MessageBox.Show("Supprimer « " + txtNom.Text + " » ?", "Confirmation",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                GestionEcuries.supprimer(id);
                MessageBox.Show("Ecurie supprimé.", "Suppression", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Recharger();
            }
            catch (Exception ex) { MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
