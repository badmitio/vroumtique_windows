using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace badoules_boutique
{
    public partial class FrmDemarrage : Form
    {
        public FrmDemarrage()
        {
            InitializeComponent();
        }

        public void EstConnecter(bool estAdmin)
        {
            // Toujours visibles après connexion (admin ou non)

            // Réservé à l'admin uniquement
            Client.Visible = estAdmin;
            admin.Visible = estAdmin;

        }

        private void OuvrirFormulaire(Form frm)
        {
            frm.MdiParent = this;
            frm.Show();
            // Forcer la position après Show() car MDI la réinitialise
            frm.Location = new Point(0, 0);
        }

        private void client_Click(object sender, EventArgs e)
        {
            Form frmListeClients = new FrmListeClients();
            OuvrirFormulaire(frmListeClients);
        }

        private void Produit_Click(object sender, EventArgs e)
        {
            Form frmListeProduits = new FrmListeProduits();
            OuvrirFormulaire(frmListeProduits);
        }

        private void Categorie_Click(object sender, EventArgs e)
        {
            Form frmListeCategories = new FrmListeCategories();
            OuvrirFormulaire(frmListeCategories);
        }

        private void Fournisseur_Click(object sender, EventArgs e)
        {
            Form frmListeFournisseur = new FrmListeFournisseurs();
            OuvrirFormulaire(frmListeFournisseur);
        }

        private void connexion_Click(object sender, EventArgs e)
        {
            Form frmConnexion = new FrmConnexion();
            OuvrirFormulaire(frmConnexion);
        }

        private void Commande_Click(object sender, EventArgs e)
        {
            Form frmCommande = new FrmCommande();
            OuvrirFormulaire(frmCommande);
        }

        private void Ecurie_Click(object sender, EventArgs e)
        {
            Form frmEcurie = new FrmListeEcurie();
            OuvrirFormulaire(frmEcurie);
        }

        private void admin_Click(object sender, EventArgs e)
        {
            Form frmAdmin = new FrmAdmin();
            OuvrirFormulaire(frmAdmin);
        }
    }
}