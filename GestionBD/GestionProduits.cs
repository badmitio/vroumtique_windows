using GestionBD.MySQL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionBD.MySQL
{
    public class GestionProduits
    {
        /// <summary>
        /// Retourne la liste de tous les clients
        /// </summary>
        /// <returns></returns>
        public static DataTable getTuplesProduits()
        {
            return GestionBoutique.getTuplesRequeteSelect("select * from produit", "getProduit");
        }

        /// <summary>
        /// Retourne le client correspondant à l'id fourni
        /// </summary>
        /// <returns></returns>
        public static DataRow getTupleById(int idProduit)
        {
            return GestionBoutique.getTuplesRequeteSelect("select * from produit where id = " + idProduit, "getProduitById").Rows[0];
        }
        /// <summary>
        /// Retourne la liste des Patronymes de Clients : id et NOM prenom)
        /// </summary>
        /// <returns></returns>
        public static DataTable getVisualisation()
        {
            return GestionBoutique.getTuplesRequeteSelect("SELECT id, CONCAT(UPPER(nom),' ',description) AS visualisation FROM produit", "TousLesVisualisations");
        }

        /// <summary>
        /// Retourne le nombre de clients
        /// </summary>
        /// <returns></returns>
        public static int getNbTuples()
        {
            return Convert.ToInt16(GestionBoutique.getResultatRequeteScalaire("select count(*) from produit"));
        }

        /// <summary>
        /// Ajoute un client
        /// </summary>
        /// <param name="nom">Nom du client</param>
        /// <param name="description">Prénom du client</param>
        /// <param name="prix">Rue du client</param>
        /// <param name="image">Code postal du client</param>
        /// <param name="idCategorie">Ville du client</param>
        /// <param name="idFournisseur">Téléphone du client</param>
        public static void ajouter(string nom, string description, int prix, string image, int idCategorie, int idFournisseur)
        {
            GestionBoutique.executerRequeteAction("INSERT INTO produit (nom, description, prix, image, idCategorie, idFournisseur) VALUES ('" + nom + "','" + description + "', '" + prix + "', '" + image + "' , '" + idCategorie + "', '" + idFournisseur + "')");
        }

        /// <summary>
        /// Modifie les informations d'un client
        /// </summary>
        /// <param name="nom">Nom du client</param>
        /// <param name="description">Prénom du client</param>
        /// <param name="prix">Rue du client</param>
        /// <param name="image">Code postal du client</param>
        /// <param name="idCategorie">Ville du client</param>
        /// <param name="idFournisseur">Téléphone du client</param>
        public static void modifier(int id, string nom, string description, int prix, string image, int idCategorie, int idFournisseur)
        {
            GestionBoutique.executerRequeteAction("UPDATE produit SET nom = '" + nom + "',description = '" + description + "',prix = '" + prix + "',image =" + image + ",idCategorie='" + idCategorie + "', idFournisseur = '" + idFournisseur + "' WHERE id = " + id);
        }

        /// <summary>
        /// Supprime un client
        /// </summary>
        /// <param name="id">Identifiant du client à supprimer</param>
        public static void supprimer(int id)
        {
            // Remarque : Si l'on veut que la suppression supprime aussi les commandes et lignesCommandes associées
            // Il faut alors ajouter sur les clés étrangères "ON DELETE CASCADE"

            GestionBoutique.executerRequeteAction("DELETE FROM produit WHERE id = " + id);
        }
    }
}
