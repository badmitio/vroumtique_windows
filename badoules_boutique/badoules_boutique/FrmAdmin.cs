using GestionBD.MySQL;
using System;
using System.Data;
using System.Windows.Forms;

namespace badoules_boutique
{
    /// <summary>
    /// Administration : attribuer ou retirer les droits d'administrateur aux utilisateurs
    /// </summary>
    public partial class FrmAdmin : FrmGestionBase
    {
        public FrmAdmin()
        {
            InitializeComponent();
            titre = "⚙ Utilisateurs";
            nomElement = "utilisateur";
            aideRecherche = "Rechercher (login, e-mail...)";

            // On ne crée ni ne supprime d'utilisateur ici : seulement les droits
            ajoutPossible = false;
            btnNouveau.Visible = false;
            btnSupprimer.Visible = false;
        }

        protected override DataTable chargerDonnees()
        {
            DataTable utilisateurs = GestionUtilisateurs.getTuples().Copy();
            utilisateurs.Columns.Add("role", typeof(string));
            foreach (DataRow utilisateur in utilisateurs.Rows)
                utilisateur["role"] = Convert.ToInt32(utilisateur["isAdmin"]) == 1 ? "Administrateur" : "Utilisateur";
            return utilisateurs;
        }

        protected override void configurerColonnes(DataGridView grille)
        {
            ThemePro.masquerColonnes(grille, "id", "isAdmin");
            ThemePro.configurerColonne(grille, "login", "Login", 30);
            ThemePro.configurerColonne(grille, "email", "E-mail", 45);
            ThemePro.configurerColonne(grille, "role", "Rôle", 25);
        }

        protected override string libelleLigne(DataRow ligne) => ligne["login"].ToString();

        protected override void remplirChamps(DataRow ligne)
        {
            lblValLogin.Text = ligne["login"].ToString();
            lblValEmail.Text = ligne["email"].ToString();
            chkAdmin.Checked = Convert.ToInt32(ligne["isAdmin"]) == 1;
        }

        protected override void viderChamps()
        {
            lblValLogin.Text = "—";
            lblValEmail.Text = "—";
            chkAdmin.Checked = false;
        }

        protected override bool confirmerEnregistrement(bool ajout)
        {
            string action = chkAdmin.Checked ? "passer administrateur" : "retirer les droits d'administrateur de";
            return ThemePro.confirmer("Voulez-vous " + action + " « " + lblValLogin.Text + " » ?");
        }

        protected override void modifier(int id) => GestionUtilisateurs.setAdmin(id, chkAdmin.Checked);
    }
}
