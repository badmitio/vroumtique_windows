using GestionBD.MySQL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionBD.MySQL
{
    public class GestionCategories
    {
        public static DataTable getTuples()
        {
            return GestionBoutique.getTuplesRequeteSelect("select * from categorie", "getCategorie");
        }

        /// <summary>
        /// Retourne le client correspondant à l'id fourni
        /// </summary>
        /// <returns></returns>
        public static DataRow getTupleById(int idCategorie)
        {
            return GestionBoutique.getTuplesRequeteSelect("select * from categorie where id = " + idCategorie, "getCategorieById").Rows[0];
        }
        /// <summary>
        /// Retourne la liste des Patronymes de Clients : id et NOM prenom)
        /// </summary>
        /// <returns></returns>
        public static DataTable getvision()
        {
            return GestionBoutique.getTuplesRequeteSelect("SELECT id, CONCAT(UPPER(id),' ',libelle) AS Vision FROM categorie", "TousLesVisionCategorie");
        }

        /// <summary>
        /// Retourne le nombre de clients
        /// </summary>
        /// <returns></returns>
        public static int getNbTuples()
        {
            return Convert.ToInt16(GestionBoutique.getResultatRequeteScalaire("select count(*) from categorie"));
        }

        /// <summary>
        /// Ajoute un client
        /// </summary>
        /// <param name="nom">Nom du client</param>
        /// <param name="prenom">Prénom du client</param>
        /// <param name="rue">Rue du client</param>
        /// <param name="codePostal">Code postal du client</param>
        /// <param name="ville">Ville du client</param>
        /// <param name="tel">Téléphone du client</param>
        /// <param name="email">Email du client</param>
        public static void ajouter(string libelle)
        {
            GestionBoutique.executerRequeteAction("INSERT INTO categorie (string) VALUES ('" + libelle + "')");
        }

        /// <summary>
        /// Modifie les informations d'un client
        /// </summary>
        /// <param name="id">Identifiant du client à modifier</param>
        /// <param name="nom">Nom du client à modifier</param>
        /// <param name="prenom">Prénom du client à modifier</param>
        /// <param name="rue">Rue du client à modifier</param>
        /// <param name="codePostal">Code postal du client à modifier</param>
        /// <param name="ville">Ville du client à modifier</param>
        /// <param name="tel">Téléphone du client à modifier</param>
        /// <param name="email">Email du client à modifier</param>
        public static void modifier(int id, string libelle)
        {
            GestionBoutique.executerRequeteAction("UPDATE categorie SET nom = '" + libelle + "' WHERE id = " + id);
        }

        /// <summary>
        /// Supprime un client
        /// </summary>
        /// <param name="id">Identifiant du client à supprimer</param>
        public static void supprimer(int id)
        {
            // Remarque : Si l'on veut que la suppression supprime aussi les commandes et lignesCommandes associées
            // Il faut alors ajouter sur les clés étrangères "ON DELETE CASCADE"

            GestionBoutique.executerRequeteAction("DELETE FROM categorie WHERE id = " + id);
        }
    }
}
