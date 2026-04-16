using GestionBD.MySQL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace badoules_boutique
{
    public partial class FrmListeFournisseurs : Form
    {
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
                txtTel.Text = leFournisseur[5].ToString();

                GestionInterface.selectionnerLigneDataGridViewDepuisCombo(cbFournisseur, dgvListeFournisseur);
            }
            catch (Exception)
            {

            }
        }
    }
}
