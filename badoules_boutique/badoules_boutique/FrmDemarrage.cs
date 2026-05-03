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
            Commande.Visible = estAdmin;
            admin.Visible = estAdmin;

        }

        private void client_Click(object sender, EventArgs e)
        {
            Form frmListeClients = new FrmListeClients();
            frmListeClients.Show();
            frmListeClients.MdiParent = this;
        }

        private void Produit_Click(object sender, EventArgs e)
        {
            Form frmListeProduits = new FrmListeProduits();
            frmListeProduits.Show();
            frmListeProduits.MdiParent = this;
        }

        private void Categorie_Click(object sender, EventArgs e)
        {
            Form frmListeCategories = new FrmListeCategories();
            frmListeCategories.Show();
            frmListeCategories.MdiParent = this;
        }

        private void Fournisseur_Click(object sender, EventArgs e)
        {
            Form frmListeFournisseur = new FrmListeFournisseurs();
            frmListeFournisseur.Show();
            frmListeFournisseur.MdiParent = this;
        }

        private void connexion_Click(object sender, EventArgs e)
        {
            Form frmConnexion = new FrmConnexion();
            frmConnexion.Show();
            frmConnexion.MdiParent = this;
        }

        private void Commande_Click(object sender, EventArgs e)
        {
            Form frmCommande = new FrmCommande();
            frmCommande.Show();
            frmCommande.MdiParent = this;
        }

        private void Ecurie_Click(object sender, EventArgs e)
        {
            Form frmEcurie = new FrmListeEcurie();
            frmEcurie.Show();
            frmEcurie.MdiParent = this;
        }
    }
}