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
            Session.ouvrir(estAdmin);
            appliquerDroits();
        }

        /// <summary>
        /// Affiche les menus selon la session : les employés ont accès à tout,
        /// sauf aux clients (données personnelles) et aux droits, réservés à l'administrateur
        /// </summary>
        private void appliquerDroits()
        {
            Client.Visible = Session.EstAdmin;
            admin.Visible = Session.EstAdmin;
            connexion.Visible = !Session.EstConnecte;
            deconnexion.Visible = Session.EstConnecte;
        }

        private void deconnexion_Click(object sender, EventArgs e)
        {
            if (!ThemePro.confirmer("Voulez-vous vous déconnecter ?")) return;

            // Aucune page ne doit rester ouverte avec les droits de la personne précédente
            fermerPages();
            Session.fermer();
            appliquerDroits();
        }

        private void fermerPages()
        {
            foreach (Form page in MdiChildren)
                page.Close();
        }

        /// <summary>
        /// Ouvre une page après avoir fermé la précédente : une seule page à la fois
        /// </summary>
        public void OuvrirFormulaire(Form frm)
        {
            fermerPages();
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