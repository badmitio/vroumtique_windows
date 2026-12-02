using MySqlConnector;
using System;
using System.Data;

namespace GestionBD.MySQL
{
    /// <summary>
    /// Accès aux données de la table "fournisseur" (requêtes paramétrées)
    /// </summary>
    public class GestionFournisseur
    {
        /// <summary>
        /// Retourne la liste de tous les fournisseurs
        /// </summary>
        public static DataTable getTuples()
        {
            return GestionBoutique.getTuplesRequeteParametree(
                "SELECT id, nom, rue, codePostal, ville, tel, email FROM fournisseur ORDER BY nom");
        }

        /// <summary>
        /// Retourne le nombre de fournisseurs
        /// </summary>
        public static int getNbTuples()
        {
            return Convert.ToInt32(GestionBoutique.getResultatRequeteScalaire("select count(*) from fournisseur"));
        }

        /// <summary>
        /// Ajoute un fournisseur
        /// </summary>
        public static void ajouter(string nom, string rue, string codePostal, string ville, string tel, string email)
        {
            GestionBoutique.executerRequeteActionParametree(
                "INSERT INTO fournisseur (nom, rue, codePostal, ville, tel, email) " +
                "VALUES (@nom, @rue, @codePostal, @ville, @tel, @email)",
                new MySqlParameter("@nom", nom),
                new MySqlParameter("@rue", rue),
                new MySqlParameter("@codePostal", codePostal),
                new MySqlParameter("@ville", ville),
                new MySqlParameter("@tel", tel),
                new MySqlParameter("@email", email));
        }

        /// <summary>
        /// Modifie un fournisseur
        /// </summary>
        public static void modifier(int id, string nom, string rue, string codePostal, string ville, string tel, string email)
        {
            GestionBoutique.executerRequeteActionParametree(
                "UPDATE fournisseur SET nom = @nom, rue = @rue, codePostal = @codePostal, " +
                "ville = @ville, tel = @tel, email = @email WHERE id = @id",
                new MySqlParameter("@nom", nom),
                new MySqlParameter("@rue", rue),
                new MySqlParameter("@codePostal", codePostal),
                new MySqlParameter("@ville", ville),
                new MySqlParameter("@tel", tel),
                new MySqlParameter("@email", email),
                new MySqlParameter("@id", id));
        }

        /// <summary>
        /// Supprime un fournisseur (la clé étrangère refuse la suppression si des produits l'utilisent)
        /// </summary>
        public static void supprimer(int id)
        {
            GestionBoutique.executerRequeteActionParametree(
                "DELETE FROM fournisseur WHERE id = @id",
                new MySqlParameter("@id", id));
        }
    }
}
