using GestionBD.MySQL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace badoules_boutique
{
    public partial class FrmListeClients : Form
    {
        public FrmListeClients()
        {
            InitializeComponent();
        }

        private void FrmListeClients_Load(object sender, EventArgs e)
        {
            GestionBoutique.seConnecter();

            GestionInterface.coloriserDataGrid(dgvListeClients);

            dgvListeClients.DataSource = GestionClients.getTuples();

          GestionInterface.remplirComboBox(cbClients, GestionClients.getPatronymes(), "Patronyme", "id");

            cbClients.Text = "";
        }

        private void cbClients_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cbClients.SelectedValue == null)
                    return;
                if (!(cbClients.SelectedValue is int))
                    return;
                int idClient = (int)cbClients.SelectedValue;

                DataRow leClient = GestionClients.getTupleById(idClient);

                txtNom.Text = leClient[1].ToString();
                txtPrenom.Text = leClient[2].ToString();

                GestionInterface.selectionnerLigneDataGridViewDepuisCombo(cbClients, dgvListeClients);
            }
            catch (Exception)
            {
                
            }

        }

        
    #region AUTRES REMARQUES - CODE...

    // Problematique des décimaux :
    // Visual Studio a besoin d'une saisie de virgule
    // et MySQL doit stocker un point
    public void ajouterProduit() // Clic sur le bouton d'ajout
        {
            //Déclarations ci-dessous juste pour ne pas voir d'erreurs dans le code ensuite mais
            // les contrôles doivent être créés dans le formulaire associé
            TextBox txtNom = null, txtDescription = null, txtPrix = null;
            Button btnChoixImage = null;
            ComboBox cbCategorie = null, cbFournisseur = null;
        
            string nom = txtNom.Text;
            string description = txtDescription.Text;

            txtPrix.Text = txtPrix.Text.Replace(".", ","); //Pour ne pas faire crash Visual Studio qui a besoin d'une virgule
            string prixMySQL = txtPrix.Text.Replace(",", ".");//Pour ne pas faire crash MySql qui a besoin d'un point 
            // Remarque : prixMySQL est en string mais cela ne pose pas de problème pour l'insert en decimal, les décimaux sont conservés sans arrondi
            string image = btnChoixImage.Text;
            int idCategorie = Convert.ToInt32(cbCategorie.SelectedValue);
            int idFournisseur = Convert.ToInt32(cbFournisseur.SelectedValue);

            // création de la requête sql d'insertion
           // GestionProduits.ajouter(nom, description, prixMySQL, image, idCategorie, idFournisseur);
        }


        #endregion

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            txtCodePostal.Visible = true;
            txtRue.Visible = true;
            txtVille.Visible = true;
            txtTel.Visible = true;
            txtEmail.Visible = true;
            lblCodePostal.Visible = true;
            lblRue.Visible = true;
            lblVille.Visible = true;
            lblTel.Visible = true;
            lblEmail.Visible = true;
            Test.ActiveForm.Size = new Size(1300, 450);
            FrmListeClients.ActiveForm.Size = new Size(1300, 450);
            if (btnAjouter.Text == "+")
            {
                txtNom.Text = "";
                txtPrenom.Text = "";
                txtRue.Text = "";
                txtCodePostal.Text = "";
                txtVille.Text = "";
                txtTel.Text = "";
                txtEmail.Text = "";
                btnAjouter.Text = "Valider ! ";
            }
            else
            {
                if (txtNom.Text != "")
                {
                    string nom = txtNom.Text;
                    string prenom = txtPrenom.Text;
                    string rue = txtRue.Text;
                    string codePostal = txtCodePostal.Text;
                    string ville = txtVille.Text;
                    string tel = txtTel.Text;
                    string email = txtEmail.Text;

                    try
                    {
                        GestionBD.MySQL.GestionClients.ajouter(nom, prenom, rue, codePostal, ville, tel, email);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Erreur lors de l'ajout du client : " + ex.Message);
                    }
                }
            FrmListeClients.ActiveForm.Size = new Size(1000, 450);
            Test.ActiveForm.Size = new Size(1000, 450);
                txtCodePostal.Visible = false;
                txtRue.Visible = false;
                txtVille.Visible = false;
                txtTel.Visible = false;
                txtEmail.Visible = false;
                lblCodePostal.Visible = false;
                lblRue.Visible = false;
                lblVille.Visible = false;
                lblTel.Visible = false;
                lblEmail.Visible = false;
                btnAjouter.Text = "+";
            }
        }
    }
}
