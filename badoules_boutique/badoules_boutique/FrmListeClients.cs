using GestionBD.MySQL;
using System.Data;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace badoules_boutique
{
    /// <summary>
    /// Gestion des clients
    /// </summary>
    public partial class FrmListeClients : FrmGestionBase
    {
        // Lettres (accentuées), espaces, apostrophes et tirets
        private const string MODELE_NOM = @"^[\p{L}][\p{L}\p{M}' \-]*$";

        public FrmListeClients()
        {
            InitializeComponent();
            titre = "👤 Clients";
            nomElement = "client";
            aideRecherche = "Rechercher (nom, ville, e-mail...)";
        }

        protected override DataTable chargerDonnees() => GestionClients.getTuples();

        protected override void configurerColonnes(DataGridView grille)
        {
            ThemePro.masquerColonnes(grille, "id");
            ThemePro.configurerColonne(grille, "nom", "Nom", 15);
            ThemePro.configurerColonne(grille, "prenom", "Prénom", 15);
            ThemePro.configurerColonne(grille, "rue", "Rue", 20);
            ThemePro.configurerColonne(grille, "codePostal", "CP", 8);
            ThemePro.configurerColonne(grille, "ville", "Ville", 14);
            ThemePro.configurerColonne(grille, "tel", "Téléphone", 12);
            ThemePro.configurerColonne(grille, "email", "E-mail", 22);
        }

        protected override string libelleLigne(DataRow ligne)
        {
            return ligne["nom"].ToString().ToUpper() + " " + ligne["prenom"];
        }

        protected override void remplirChamps(DataRow ligne)
        {
            txtNom.Text = ligne["nom"].ToString();
            txtPrenom.Text = ligne["prenom"].ToString();
            txtRue.Text = ligne["rue"].ToString();
            txtCodePostal.Text = ligne["codePostal"].ToString().PadLeft(5, '0');
            txtVille.Text = ligne["ville"].ToString();
            txtTel.Text = ligne["tel"].ToString();
            txtEmail.Text = ligne["email"].ToString();
        }

        protected override void viderChamps()
        {
            txtNom.Clear();
            txtPrenom.Clear();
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

            if (!Regex.IsMatch(txtNom.Text.Trim(), MODELE_NOM))
            {
                errorProvider.SetError(txtNom, "Nom invalide (lettres uniquement)");
                valide = false;
            }
            if (!Regex.IsMatch(txtPrenom.Text.Trim(), MODELE_NOM))
            {
                errorProvider.SetError(txtPrenom, "Prénom invalide (lettres uniquement)");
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
            GestionClients.ajouter(txtNom.Text.Trim(), txtPrenom.Text.Trim(), txtRue.Text.Trim(),
                txtCodePostal.Text, txtVille.Text.Trim(), txtTel.Text, txtEmail.Text.Trim());
        }

        protected override void modifier(int id)
        {
            GestionClients.modifier(id, txtNom.Text.Trim(), txtPrenom.Text.Trim(), txtRue.Text.Trim(),
                txtCodePostal.Text, txtVille.Text.Trim(), txtTel.Text, txtEmail.Text.Trim());
        }

        protected override void supprimer(int id) => GestionClients.supprimer(id);
    }
}
