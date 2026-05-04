using GestionBD.MySQL;
using System;
using System.Data;
using System.Windows.Forms;

namespace badoules_boutique
{
    public partial class FrmAdmin : Form
    {
        public FrmAdmin()
        {
            InitializeComponent();
        }

        private void FrmAdmin_Load(object sender, EventArgs e)
        {
            GestionInterface.coloriserDataGrid(dgvUtilisateurs);
            ChargerComboBox();
            ChargerGrille();
        }

        // ── Recharge uniquement le DataGridView (sans toucher à la ComboBox) ──
        private void ChargerGrille()
        {
            dgvUtilisateurs.DataSource = GestionUtilisateurs.getTuples();
        }

        // ── Recharge la ComboBox SANS DataSource pour éviter le binding ──
        private void ChargerComboBox()
        {
            cbUtilisateurs.DataSource = null;
            cbUtilisateurs.Items.Clear();
            cbUtilisateurs.DisplayMember = "";
            cbUtilisateurs.ValueMember = "";

            DataTable dt = GestionUtilisateurs.getTuples();
            foreach (DataRow row in dt.Rows)
            {
                cbUtilisateurs.Items.Add(new UserItem(
                    Convert.ToInt32(row["id"]),
                    row["login"].ToString(),
                    row["email"].ToString(),
                    Convert.ToInt32(row["isAdmin"]) == 1
                ));
            }
            cbUtilisateurs.DisplayMember = "Login";
            cbUtilisateurs.Text = "";
        }

        // ── Classe interne pour les items de la ComboBox ───────────────
        private class UserItem
        {
            public int Id { get; }
            public string Login { get; }
            public string Email { get; }
            public bool IsAdmin { get; }

            public UserItem(int id, string login, string email, bool isAdmin)
            {
                Id = id; Login = login; Email = email; IsAdmin = isAdmin;
            }

            public override string ToString() => Login;
        }

        // ── Sélection dans la ComboBox ─────────────────────────────────
        private void cbUtilisateurs_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbUtilisateurs.SelectedItem == null) return;
            if (!(cbUtilisateurs.SelectedItem is UserItem user)) return;

            lblLoginValeur.Text = user.Login;
            lblEmailValeur.Text = user.Email;
            chkAdmin.Checked = user.IsAdmin;
            lblStatut.Text = user.IsAdmin ? "⚙ Administrateur" : "👤 Utilisateur";
            lblStatut.ForeColor = user.IsAdmin
                ? System.Drawing.Color.FromArgb(255, 160, 80)
                : System.Drawing.Color.FromArgb(130, 220, 180);
        }

        // ── Bouton Appliquer ───────────────────────────────────────────
        private void btnAppliquer_Click(object sender, EventArgs e)
        {
            if (!(cbUtilisateurs.SelectedItem is UserItem user))
            {
                MessageBox.Show("Sélectionnez d'abord un utilisateur.", "Admin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool nouvelEtat = chkAdmin.Checked;
            string action = nouvelEtat ? "passer administrateur" : "retirer les droits admin de";

            DialogResult confirm = MessageBox.Show(
                $"Voulez-vous {action} « {user.Login} » ?",
                "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                GestionUtilisateurs.setAdmin(user.Id, nouvelEtat);
                MessageBox.Show(
                    nouvelEtat ? $"✔ « {user.Login} » est maintenant administrateur."
                               : $"✔ Les droits admin de « {user.Login} » ont été retirés.",
                    "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Recharger uniquement la grille — la ComboBox garde sa sélection
                ChargerGrille();

                // Mettre à jour le statut affiché
                lblStatut.Text = nouvelEtat ? "⚙ Administrateur" : "👤 Utilisateur";
                lblStatut.ForeColor = nouvelEtat
                    ? System.Drawing.Color.FromArgb(255, 160, 80)
                    : System.Drawing.Color.FromArgb(130, 220, 180);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message, "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}