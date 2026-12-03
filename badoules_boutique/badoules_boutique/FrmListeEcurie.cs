using GestionBD.MySQL;
using System;
using System.Data;
using System.Windows.Forms;

namespace badoules_boutique
{
    /// <summary>
    /// Gestion des écuries (les opérations passent par des procédures stockées)
    /// </summary>
    public partial class FrmListeEcurie : FrmGestionBase
    {
        public FrmListeEcurie()
        {
            InitializeComponent();
            titre = "🐎 Écuries";
            nomElement = "écurie";
            titreNouveau = "Nouvelle écurie";
            aideRecherche = "Rechercher une écurie...";
        }

        // La table renvoyée par la procédure est partagée : on travaille sur une copie
        protected override DataTable chargerDonnees() => GestionEcuries.getTuples().Copy();

        protected override void configurerColonnes(DataGridView grille)
        {
            ThemePro.masquerColonnes(grille, "id");
            ThemePro.configurerColonne(grille, "nom", "Écurie", 35);
            ThemePro.configurerColonne(grille, "logo", "Logo (adresse web)", 65);
        }

        protected override void remplirChamps(DataRow ligne)
        {
            // Relit l'écurie choisie avec la procédure stockée paramétrée de consultation
            DataRow ecurie = GestionEcuries.getTupleById(Convert.ToInt32(ligne["id"]));
            txtNom.Text = ecurie["nom"].ToString();
            txtLogo.Text = ecurie["logo"].ToString();
        }

        protected override void viderChamps()
        {
            txtNom.Clear();
            txtLogo.Clear();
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
            if (string.IsNullOrWhiteSpace(txtLogo.Text))
            {
                errorProvider.SetError(txtLogo, "Adresse du logo obligatoire");
                valide = false;
            }
            return valide;
        }

        protected override void ajouter() => GestionEcuries.ajouter(txtNom.Text.Trim(), txtLogo.Text.Trim());

        protected override void modifier(int id) => GestionEcuries.modifier(id, txtNom.Text.Trim(), txtLogo.Text.Trim());

        protected override void supprimer(int id) => GestionEcuries.supprimer(id);
    }
}
