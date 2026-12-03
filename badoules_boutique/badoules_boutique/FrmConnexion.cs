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
    public partial class FrmConnexion : Form
    {
        public FrmConnexion()
        {
            InitializeComponent();
        }

        private void FrmConnexion_Load(object sender, EventArgs e)
        {
            btnConnexion.Enabled = false;
            txtBoxPasse.UseSystemPasswordChar = true;

            ThemePro.placeholder(txtBoxLogin, "Votre identifiant");
            ThemePro.placeholder(txtBoxPasse, "Votre mot de passe");
            AcceptButton = btnConnexion;   // la touche Entrée valide la connexion
            txtBoxLogin.Focus();
        }
        private void VerifierChamps()
        {
            btnConnexion.Enabled =
                !string.IsNullOrWhiteSpace(txtBoxLogin.Text) &&
                !string.IsNullOrWhiteSpace(txtBoxPasse.Text);
        }

        private void txtBoxLogin_TextChanged(object sender, EventArgs e) => VerifierChamps();

        private void txtBoxPasse_TextChanged(object sender, EventArgs e) => VerifierChamps();


        // =============================
        // Bouton Connexion
        // =============================
        private void btnConnexion_Click(object sender, EventArgs e)
        {
            string login = txtBoxLogin.Text.Trim();
            string motDePasse = txtBoxPasse.Text;

            try
            {
                // Se connecter à la base de données (connexion MySQL avec les paramètres par défaut)
                GestionBoutique.seConnecter();

                // Vérifier les identifiants dans la table utilisateur
                DataRow utilisateur = GestionUtilisateurs.seConnecter(login, motDePasse);

                if (utilisateur == null)
                {
                    MessageBox.Show(
                        "Login ou mot de passe incorrect.",
                        "Connexion refusée",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    txtBoxPasse.Clear();
                    txtBoxPasse.Focus();
                    return;
                }

                // Récupérer le statut admin
                bool estAdmin = Convert.ToInt32(utilisateur["isAdmin"]) == 1;

                // Informer le formulaire parent des droits obtenus
                FrmDemarrage parent = (FrmDemarrage)this.MdiParent;
                parent.EstConnecter(estAdmin);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors de la connexion :\n" + ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnInscrire_Click(object sender, EventArgs e)
        {
            GestionBoutique.seConnecter();
            // La page d'inscription remplace la page de connexion dans la fenêtre principale
            ((FrmDemarrage)this.MdiParent).OuvrirFormulaire(new FrmInscription());
        }
    }
}
