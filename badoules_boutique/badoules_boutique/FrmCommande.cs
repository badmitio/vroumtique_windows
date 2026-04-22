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
    public partial class FrmCommande : Form
    {
        private int idCommandeEnCours = -1;
        public FrmCommande()
        {
            InitializeComponent();
        }

        private void FrmCommande_Load(object sender, EventArgs e)
        {
            GestionBoutique.seConnecter();
            GestionInterface.coloriserDataGrid(dgvLignes);
            GestionInterface.coloriserDataGrid(dgvCommandes);

            // Remplir ComboBox clients
            GestionInterface.remplirComboBox(cbClients, GestionClients.getPatronymes(), "Patronyme", "id");
            cbClients.Text = "";

            // Remplir ComboBox produits
            GestionInterface.remplirComboBox(cbProduits, GestionProduits.getVisualisation(), "visualisation", "id");
            cbProduits.Text = "";

            // Charger l'historique des commandes
            ChargerCommandes();

            // Quantité par défaut
            nudQuantite.Value = 1;

            // Bouton valider désactivé jusqu'à ce qu'une ligne soit ajoutée
            btnValiderCommande.Enabled = false;
        }

        private void ChargerCommandes()
        {
            dgvCommandes.DataSource = GestionCommandes.getTuples();
        }

        // ──────────────────────────────────────────────────────────────
        // BOUTON : AJOUTER UN PRODUIT À LA COMMANDE EN COURS
        // ──────────────────────────────────────────────────────────────
        private void btnAjouterLigne_Click(object sender, EventArgs e)
        {
            // Vérifications
            if (cbClients.SelectedValue == null || !(cbClients.SelectedValue is int))
            {
                MessageBox.Show("Sélectionnez d'abord un client.", "Commande",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cbProduits.SelectedValue == null || !(cbProduits.SelectedValue is int))
            {
                MessageBox.Show("Sélectionnez un produit.", "Commande",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idClient = (int)cbClients.SelectedValue;
            int idProduit = (int)cbProduits.SelectedValue;
            int quantite = (int)nudQuantite.Value;

            try
            {
                // Créer la commande en BDD si c'est la première ligne
                if (idCommandeEnCours == -1)
                    idCommandeEnCours = GestionCommandes.ajouterCommande(idClient);

                // Ajouter la ligne en BDD
                GestionCommandes.ajouterLigne(idCommandeEnCours, idProduit, quantite);

                // Rafraîchir le DataGridView des lignes
                dgvLignes.DataSource = GestionCommandes.getLignesByIdCommande(idCommandeEnCours);

                // Mettre à jour le total
                double total = GestionCommandes.getTotal(idCommandeEnCours);
                lblTotal.Text = "Total : " + total.ToString("0.00") + " €";

                // Activer le bouton valider
                btnValiderCommande.Enabled = true;

                // Griser le client (on ne peut plus changer de client en cours de commande)
                cbClients.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ──────────────────────────────────────────────────────────────
        // BOUTON : VALIDER / TERMINER LA COMMANDE
        // ──────────────────────────────────────────────────────────────
        private void btnValiderCommande_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Commande n°" + idCommandeEnCours + " validée !\n" + lblTotal.Text,
                "Commande validée", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Réinitialiser pour une nouvelle commande
            idCommandeEnCours = -1;
            dgvLignes.DataSource = null;
            lblTotal.Text = "Total : 0,00 €";
            cbClients.Enabled = true;
            cbClients.Text = "";
            btnValiderCommande.Enabled = false;

            // Rafraîchir l'historique
            ChargerCommandes();
        }

        // ──────────────────────────────────────────────────────────────
        // BOUTON : ANNULER LA COMMANDE EN COURS
        // ──────────────────────────────────────────────────────────────
        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            if (idCommandeEnCours == -1) return;

            DialogResult confirm = MessageBox.Show(
                "Annuler la commande en cours et supprimer ses lignes ?",
                "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                GestionCommandes.supprimer(idCommandeEnCours);
                idCommandeEnCours = -1;
                dgvLignes.DataSource = null;
                lblTotal.Text = "Total : 0,00 €";
                cbClients.Enabled = true;
                cbClients.Text = "";
                btnValiderCommande.Enabled = false;
                ChargerCommandes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ──────────────────────────────────────────────────────────────
        // SÉLECTION DANS L'HISTORIQUE → afficher les lignes
        // ──────────────────────────────────────────────────────────────
        private void dgvCommandes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            try
            {
                int id = Convert.ToInt32(dgvCommandes.Rows[e.RowIndex].Cells["id"].Value);
                dgvLignes.DataSource = GestionCommandes.getLignesByIdCommande(id);
                double total = GestionCommandes.getTotal(id);
                lblTotal.Text = "Total : " + total.ToString("0.00") + " €";
            }
            catch { }
        }
    }
}
