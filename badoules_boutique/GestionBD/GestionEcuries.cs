using GestionBD.MySQL;
using Microsoft.Extensions.Logging;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionBD.MySQL
{
    public class GestionEcuries
    {
        public static DataTable getTuples()
        {
            // Procédure stockée de consultation
            return GestionBoutique.getTuplesProcedure("sp_ecurie_lister", "getEcurie");
        }

        /// <summary>
        /// Retourne le client correspondant à l'id fourni
        /// </summary>
        /// <returns></returns>
        public static DataRow getTupleById(int idEcurie)
        {
            // Procédure stockée paramétrée de consultation
            return GestionBoutique.getTuplesProcedure("sp_ecurie_trouver", "getEcurieById",
                new MySqlParameter("p_id", idEcurie)).Rows[0];
        }
        /// <summary>
        /// Retourne la liste des Patronymes de Clients : id et NOM prenom)
        /// </summary>
        /// <returns></returns>
        public static DataTable getvision()
        {
            return GestionBoutique.getTuplesRequeteSelect("SELECT id, CONCAT(UPPER(id),' ',nom) AS Vision FROM ecurie", "TousLesVisionEcurie");
        }

        /// <summary>
        /// Retourne le nombre de clients
        /// </summary>
        /// <returns></returns>
        public static int getNbTuples()
        {
            return Convert.ToInt16(GestionBoutique.getResultatRequeteScalaire("select count(*) from ecurie"));
        }

        /// <summary>
        /// Ajoute un client
        /// </summary>
        /// <param name="nom">Nom du client</param>
        /// <param name="logo">Prénom du client</param>
        /// <param name="rue">Rue du client</param>
        /// <param name="codePostal">Code postal du client</param>
        /// <param name="ville">Ville du client</param>
        /// <param name="tel">Téléphone du client</param>
        /// <param name="email">Email du client</param>
        public static void ajouter(string nom, string logo)
        {
            // Procédure stockée paramétrée d'action
            GestionBoutique.executerProcedureAction("sp_ecurie_ajouter",
                new MySqlParameter("p_nom", nom),
                new MySqlParameter("p_logo", logo));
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
        public static void modifier(int id, string nom, string logo)
        {
            GestionBoutique.executerProcedureAction("sp_ecurie_modifier",
                new MySqlParameter("p_id", id),
                new MySqlParameter("p_nom", nom),
                new MySqlParameter("p_logo", logo));
        }

        /// <summary>
        /// Supprime un client
        /// </summary>
        /// <param name="id">Identifiant du client à supprimer</param>
        public static void supprimer(int id)
        {
            // Remarque : Si l'on veut que la suppression supprime aussi les commandes et lignesCommandes associées
            // Il faut alors ajouter sur les clés étrangères "ON DELETE CASCADE"

            GestionBoutique.executerProcedureAction("sp_ecurie_supprimer",
                new MySqlParameter("p_id", id));
        }
    }
}
