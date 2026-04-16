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
    public partial class FrmListeCategories : Form
    {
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
            catch (Exception)
            {

            }
        }
    }
}
