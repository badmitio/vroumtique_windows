using GestionBD.MySQL;
using System.Data;
using System.Windows.Forms;

namespace badoules_boutique
{
    /// <summary>
    /// Gestion des catégories de produits
    /// </summary>
    public partial class FrmListeCategories : FrmGestionBase
    {
        public FrmListeCategories()
        {
            InitializeComponent();
            titre = "📂 Catégories";
            nomElement = "catégorie";
            titreNouveau = "Nouvelle catégorie";
            aideRecherche = "Rechercher une catégorie...";
        }

        protected override DataTable chargerDonnees() => GestionCategories.getTuples();

        protected override void configurerColonnes(DataGridView grille)
        {
            ThemePro.masquerColonnes(grille, "id");
            ThemePro.configurerColonne(grille, "libelle", "Libellé", 100);
        }

        protected override string libelleLigne(DataRow ligne) => ligne["libelle"].ToString();

        protected override void remplirChamps(DataRow ligne)
        {
            txtLibelle.Text = ligne["libelle"].ToString();
        }

        protected override void viderChamps() => txtLibelle.Clear();

        protected override Control premierChamp() => txtLibelle;

        protected override bool validerSaisie()
        {
            if (GestionInterface.isChaineValide(txtLibelle.Text))
                return true;

            errorProvider.SetError(txtLibelle, "Libellé invalide (au moins une lettre)");
            return false;
        }

        protected override void ajouter() => GestionCategories.ajouter(txtLibelle.Text.Trim());

        protected override void modifier(int id) => GestionCategories.modifier(id, txtLibelle.Text.Trim());

        protected override void supprimer(int id) => GestionCategories.supprimer(id);
    }
}
