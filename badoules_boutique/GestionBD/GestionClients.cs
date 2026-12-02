using MySqlConnector;
using System;
using System.Data;

namespace GestionBD.MySQL
{
    /// <summary>
    /// Accès aux données de la table "client" (requêtes paramétrées, sans le mot de passe du site web)
    /// </summary>
    public class GestionClients
    {
        /// <summary>
        /// Retourne la liste de tous les clients
        /// </summary>
        public static DataTable getTuples()
        {
            return GestionBoutique.getTuplesRequeteParametree(
                "SELECT id, nom, prenom, rue, codePostal, ville, tel, email FROM client ORDER BY nom, prenom");
        }

        /// <summary>
        /// Retourne le nombre de clients
        /// </summary>
        public static int getNbTuples()
        {
            return Convert.ToInt32(GestionBoutique.getResultatRequeteScalaire("select count(*) from client"));
        }

        /// <summary>
        /// Ajoute un client
        /// </summary>
        public static void ajouter(string nom, string prenom, string rue, string codePostal, string ville, string tel, string email)
        {
            GestionBoutique.executerRequeteActionParametree(
                "INSERT INTO client (nom, prenom, rue, codePostal, ville, tel, email) " +
                "VALUES (@nom, @prenom, @rue, @codePostal, @ville, @tel, @email)",
                new MySqlParameter("@nom", nom),
                new MySqlParameter("@prenom", prenom),
                new MySqlParameter("@rue", rue),
                new MySqlParameter("@codePostal", codePostal),
                new MySqlParameter("@ville", ville),
                new MySqlParameter("@tel", tel),
                new MySqlParameter("@email", email));
        }

        /// <summary>
        /// Modifie les informations d'un client
        /// </summary>
        public static void modifier(int id, string nom, string prenom, string rue, string codePostal, string ville, string tel, string email)
        {
            GestionBoutique.executerRequeteActionParametree(
                "UPDATE client SET nom = @nom, prenom = @prenom, rue = @rue, codePostal = @codePostal, " +
                "ville = @ville, tel = @tel, email = @email WHERE id = @id",
                new MySqlParameter("@nom", nom),
                new MySqlParameter("@prenom", prenom),
                new MySqlParameter("@rue", rue),
                new MySqlParameter("@codePostal", codePostal),
                new MySqlParameter("@ville", ville),
                new MySqlParameter("@tel", tel),
                new MySqlParameter("@email", email),
                new MySqlParameter("@id", id));
        }

        /// <summary>
        /// Supprime un client (la clé étrangère refuse la suppression s'il a des commandes)
        /// </summary>
        public static void supprimer(int id)
        {
            GestionBoutique.executerRequeteActionParametree(
                "DELETE FROM client WHERE id = @id",
                new MySqlParameter("@id", id));
        }
    }
}
