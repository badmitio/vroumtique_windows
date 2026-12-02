using MySqlConnector;
using System;
using System.Data;
using System.Security.Cryptography;
using System.Text;

namespace GestionBD.MySQL
{
    /// <summary>
    /// Accès aux données de la table "utilisateur" (requêtes paramétrées)
    /// </summary>
    public class GestionUtilisateurs
    {
        /// <summary>
        /// Convertit un mot de passe en clair en hash SHA1 (format utilisé dans la BDD)
        /// </summary>
        /// <param name="motDePasse">Mot de passe en clair</param>
        /// <returns>Hash SHA1 en minuscules</returns>
        public static string hashSHA1(string motDePasse)
        {
            using (SHA1 sha1 = SHA1.Create())
            {
                byte[] bytes = sha1.ComputeHash(Encoding.UTF8.GetBytes(motDePasse));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        /// <summary>
        /// Vérifie les identifiants de l'utilisateur dans la base de données.
        /// Retourne null si login/mot de passe incorrects,
        /// sinon retourne la ligne de l'utilisateur (avec le champ isAdmin).
        /// </summary>
        /// <param name="login">Login saisi par l'utilisateur</param>
        /// <param name="motDePasse">Mot de passe en clair saisi par l'utilisateur</param>
        /// <returns>DataRow de l'utilisateur ou null</returns>
        public static DataRow seConnecter(string login, string motDePasse)
        {
            DataTable dt = GestionBoutique.getTuplesRequeteParametree(
                "SELECT id, login, email, isAdmin FROM utilisateur WHERE login = @login AND passe = @passe",
                new MySqlParameter("@login", login),
                new MySqlParameter("@passe", hashSHA1(motDePasse)));

            return dt.Rows.Count == 1 ? dt.Rows[0] : null;
        }

        /// <summary>
        /// Inscrit un nouvel utilisateur (compte normal, isAdmin = 0).
        /// Lève une exception si le login ou l'email est déjà utilisé.
        /// </summary>
        public static void inscrire(string login, string motDePasse, string email)
        {
            GestionBoutique.executerRequeteActionParametree(
                "INSERT INTO utilisateur (login, passe, email, isAdmin) VALUES (@login, @passe, @email, 0)",
                new MySqlParameter("@login", login),
                new MySqlParameter("@passe", hashSHA1(motDePasse)),
                new MySqlParameter("@email", email));
        }

        /// <summary>
        /// Retourne la liste de tous les utilisateurs (sans le mot de passe)
        /// </summary>
        public static DataTable getTuples()
        {
            return GestionBoutique.getTuplesRequeteParametree(
                "SELECT id, login, email, isAdmin FROM utilisateur ORDER BY login");
        }

        /// <summary>
        /// Passe un utilisateur admin (isAdmin = 1) ou retire ses droits (isAdmin = 0)
        /// </summary>
        public static void setAdmin(int id, bool isAdmin)
        {
            GestionBoutique.executerRequeteActionParametree(
                "UPDATE utilisateur SET isAdmin = @isAdmin WHERE id = @id",
                new MySqlParameter("@isAdmin", isAdmin ? 1 : 0),
                new MySqlParameter("@id", id));
        }
    }
}
