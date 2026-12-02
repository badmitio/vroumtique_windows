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
    public partial class FrmInscription : Form
    {
        public FrmInscription()
        {
            InitializeComponent();
        }

        private void Inscription_Load(object sender, EventArgs e)
        {
            btnInscrire.Enabled = false;
            txtPasse.UseSystemPasswordChar = true;

            ThemePro.placeholder(txtLogin, "Choisissez un identifiant");
            ThemePro.placeholder(txtPasse, "Choisissez un mot de passe");
            ThemePro.placeholder(txtEmail, "votre.adresse@exemple.fr");
            AcceptButton = btnInscrire;   // la touche Entrée valide l'inscription
        }

        // ── Vérification des champs ──────────────────────────
        private void VerifierChamps()
        {
            btnInscrire.Enabled =
                !string.IsNullOrWhiteSpace(txtLogin.Text) &&
                !string.IsNullOrWhiteSpace(txtPasse.Text) &&
                !string.IsNullOrWhiteSpace(txtEmail.Text);
        }

        private void txtLogin_TextChanged(object sender, EventArgs e) => VerifierChamps();
        private void txtPasse_TextChanged(object sender, EventArgs e) => VerifierChamps();
        private void txtEmail_TextChanged(object sender, EventArgs e) => VerifierChamps();

        // ── Bouton Inscription ───────────────────────────────
        private void btnInscrire_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string motDePasse = txtPasse.Text;
            string email = txtEmail.Text.Trim();

            try
            {
                GestionUtilisateurs.inscrire(login, motDePasse, email);
                GestionBoutique.seConnecter();
                MessageBox.Show(
                    "Compte créé avec succès !\nVous pouvez maintenant vous connecter.",
                    "Inscription réussie",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erreur lors de l'inscription :\n" + ex.Message,
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // ── Bouton Annuler ───────────────────────────────────
        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
