using MySqlConnector;
using System;
using System.Data;

namespace GestionBD.MySQL
{
    /// <summary>
    /// Accès aux données de la table "categorie" (requêtes paramétrées)
    /// </summary>
    public class GestionCategories
    {
        /// <summary>
        /// Retourne la liste de toutes les catégories
        /// </summary>
        public static DataTable getTuples()
        {
            return GestionBoutique.getTuplesRequeteParametree(
                "SELECT id, libelle FROM categorie ORDER BY libelle");
        }

        /// <summary>
        /// Retourne le nombre de catégories
        /// </summary>
        public static int getNbTuples()
        {
            return Convert.ToInt32(GestionBoutique.getResultatRequeteScalaire("select count(*) from categorie"));
        }

        /// <summary>
        /// Ajoute une catégorie
        /// </summary>
        public static void ajouter(string libelle)
        {
            GestionBoutique.executerRequeteActionParametree(
                "INSERT INTO categorie (libelle) VALUES (@libelle)",
                new MySqlParameter("@libelle", libelle));
        }

        /// <summary>
        /// Modifie le libellé d'une catégorie
        /// </summary>
        public static void modifier(int id, string libelle)
        {
            GestionBoutique.executerRequeteActionParametree(
                "UPDATE categorie SET libelle = @libelle WHERE id = @id",
                new MySqlParameter("@libelle", libelle),
                new MySqlParameter("@id", id));
        }

        /// <summary>
        /// Supprime une catégorie (la clé étrangère refuse la suppression si des produits l'utilisent)
        /// </summary>
        public static void supprimer(int id)
        {
            GestionBoutique.executerRequeteActionParametree(
                "DELETE FROM categorie WHERE id = @id",
                new MySqlParameter("@id", id));
        }
    }
}
