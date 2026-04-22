using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionBD.MySQL
{
    public class GestionCommandes
    {
        /// <summary>
        /// Retourne toutes les commandes
        /// </summary>
        public static DataTable getTuples()
        {
            return GestionBoutique.getTuplesRequeteSelect(
                "SELECT c.id, c.date, CONCAT(UPPER(cl.nom), ' ', cl.prenom) AS client " +
                "FROM commande c JOIN client cl ON c.idClient = cl.id",
                "getCommandes");
        }

        /// <summary>
        /// Retourne toutes les lignes d'une commande avec le nom du produit et le prix
        /// </summary>
        public static DataTable getLignesByIdCommande(int idCommande)
        {
            return GestionBoutique.getTuplesRequeteSelect(
                "SELECT l.idProduit, p.nom, p.prix, l.quantite, (p.prix * l.quantite) AS sousTotal " +
                "FROM lignedecommande l JOIN produit p ON l.idProduit = p.id " +
                "WHERE l.idCommande = " + idCommande,
                "getLignesCommande");
        }

        /// <summary>
        /// Crée une nouvelle commande et retourne son id généré
        /// </summary>
        public static int ajouterCommande(int idClient)
        {
            string date = DateTime.Now.ToString("yyyy-MM-dd");
            GestionBoutique.executerRequeteAction(
                "INSERT INTO commande (date, idClient) VALUES ('" + date + "', " + idClient + ")");
            // Récupérer l'id de la commande qui vient d'être insérée
            return Convert.ToInt32(
                GestionBoutique.getResultatRequeteScalaire("SELECT MAX(id) FROM commande"));
        }

        /// <summary>
        /// Ajoute une ligne à une commande
        /// </summary>
        public static void ajouterLigne(int idCommande, int idProduit, int quantite)
        {
            GestionBoutique.executerRequeteAction(
                "INSERT INTO lignedecommande (idCommande, idProduit, quantite) VALUES (" +
                idCommande + ", " + idProduit + ", " + quantite + ")");
        }

        /// <summary>
        /// Supprime toutes les lignes d'une commande puis la commande elle-même
        /// </summary>
        public static void supprimer(int idCommande)
        {
            GestionBoutique.executerRequeteAction(
                "DELETE FROM lignedecommande WHERE idCommande = " + idCommande);
            GestionBoutique.executerRequeteAction(
                "DELETE FROM commande WHERE id = " + idCommande);
        }

        /// <summary>
        /// Calcule le total d'une commande
        /// </summary>
        public static double getTotal(int idCommande)
        {
            return GestionBoutique.getResultatRequeteScalaire(
                "SELECT SUM(p.prix * l.quantite) FROM lignedecommande l " +
                "JOIN produit p ON l.idProduit = p.id WHERE l.idCommande = " + idCommande);
        }
    }
}
