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
    public partial class FrmListeProduits : Form
    {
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

        private void lblPrix_Click(object sender, EventArgs e)
        {

        }

        private void dgvListeProduits_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
