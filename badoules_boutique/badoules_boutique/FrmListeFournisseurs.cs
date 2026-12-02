using GestionBD.MySQL;
using System.Data;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace badoules_boutique
{
    /// <summary>
    /// Gestion des fournisseurs
    /// </summary>
    public partial class FrmListeFournisseurs : FrmGestionBase
    {
        public FrmListeFournisseurs()
        {
            InitializeComponent();
            titre = "🏭 Fournisseurs";
            nomElement = "fournisseur";
            aideRecherche = "Rechercher (nom, ville, e-mail...)";
        }

        protected override DataTable chargerDonnees() => GestionFournisseur.getTuples();

        protected override void configurerColonnes(DataGridView grille)
        {
            ThemePro.masquerColonnes(grille, "id");
            ThemePro.configurerColonne(grille, "nom", "Nom", 22);
            ThemePro.configurerColonne(grille, "rue", "Rue", 26);
            ThemePro.configurerColonne(grille, "codePostal", "CP", 10);
            ThemePro.configurerColonne(grille, "ville", "Ville", 18);
            ThemePro.configurerColonne(grille, "tel", "Téléphone", 16);
            ThemePro.configurerColonne(grille, "email", "E-mail", 28);
        }

        protected override void remplirChamps(DataRow ligne)
        {
            txtNom.Text = ligne["nom"].ToString();
            txtRue.Text = ligne["rue"].ToString();
            txtCodePostal.Text = ligne["codePostal"].ToString().PadLeft(5, '0');
            txtVille.Text = ligne["ville"].ToString();
            txtTel.Text = ligne["tel"].ToString();
            txtEmail.Text = ligne["email"].ToString();
        }

        protected override void viderChamps()
        {
            txtNom.Clear();
            txtRue.Clear();
            txtCodePostal.Clear();
            txtVille.Clear();
            txtTel.Clear();
            txtEmail.Clear();
        }

        protected override Control premierChamp() => txtNom;

        protected override bool validerSaisie()
        {
            bool valide = true;

            if (!GestionInterface.isChaineValide(txtNom.Text))
            {
                errorProvider.SetError(txtNom, "Nom invalide");
                valide = false;
            }
            if (string.IsNullOrWhiteSpace(txtRue.Text))
            {
                errorProvider.SetError(txtRue, "Rue obligatoire");
                valide = false;
            }
            if (!Regex.IsMatch(txtCodePostal.Text, @"^\d{5}$"))
            {
                errorProvider.SetError(txtCodePostal, "Code postal : 5 chiffres");
                valide = false;
            }
            if (string.IsNullOrWhiteSpace(txtVille.Text))
            {
                errorProvider.SetError(txtVille, "Ville obligatoire");
                valide = false;
            }
            if (!Regex.IsMatch(txtTel.Text, @"^\d{10}$"))
            {
                errorProvider.SetError(txtTel, "Téléphone : 10 chiffres");
                valide = false;
            }
            if (!Regex.IsMatch(txtEmail.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                errorProvider.SetError(txtEmail, "E-mail invalide");
                valide = false;
            }
            return valide;
        }

        protected override void ajouter()
        {
            GestionFournisseur.ajouter(txtNom.Text.Trim(), txtRue.Text.Trim(), txtCodePostal.Text,
                txtVille.Text.Trim(), txtTel.Text, txtEmail.Text.Trim());
        }

        protected override void modifier(int id)
        {
            GestionFournisseur.modifier(id, txtNom.Text.Trim(), txtRue.Text.Trim(), txtCodePostal.Text,
                txtVille.Text.Trim(), txtTel.Text, txtEmail.Text.Trim());
        }

        protected override void supprimer(int id) => GestionFournisseur.supprimer(id);
    }
}
