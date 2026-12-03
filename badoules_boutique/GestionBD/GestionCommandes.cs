using MySqlConnector;
using System;
using System.Data;
using System.Globalization;

namespace GestionBD.MySQL
{
    /// <summary>
    /// Accès aux données des tables "commande" et "lignedecommande"
    /// </summary>
    public class GestionCommandes
    {
        // ── CONSULTATION ────────────────────────────────────────────────

        /// <summary>
        /// Retourne les commandes, de la plus récente à la plus ancienne
        /// </summary>
        /// <param name="idClient">Client dont on veut les commandes, 0 pour toutes les commandes</param>
        /// <returns>id, date, idClient, client, nbArticles, total, produits</returns>
        public static DataTable getCommandes(int idClient)
        {
            return GestionBoutique.getTuplesRequeteParametree(
                "SELECT c.id, CAST(c.date AS CHAR) AS date, c.idClient, " +
                "       COALESCE(CONCAT(UPPER(cl.nom), ' ', cl.prenom), '(sans client)') AS client, " +
                "       COALESCE(SUM(l.quantite), 0) AS nbArticles, " +
                "       COALESCE(SUM(p.prix * l.quantite), 0) AS total, " +
                "       COALESCE(GROUP_CONCAT(p.nom SEPARATOR ', '), '') AS produits " +
                "FROM commande c " +
                "LEFT JOIN client cl ON cl.id = c.idClient " +
                "LEFT JOIN lignedecommande l ON l.idCommande = c.id " +
                "LEFT JOIN produit p ON p.id = l.idProduit " +
                "WHERE @idClient = 0 OR c.idClient = @idClient " +
                "GROUP BY c.id, c.date, c.idClient, cl.nom, cl.prenom " +
                "ORDER BY c.id DESC",
                new MySqlParameter("@idClient", idClient));
        }

        /// <summary>
        /// Retourne toutes les lignes d'une commande avec le détail du produit
        /// </summary>
        public static DataTable getLignesByIdCommande(int idCommande)
        {
            return GestionBoutique.getTuplesRequeteParametree(
                "SELECT l.idProduit, p.nom, p.description, p.prix, l.quantite, (p.prix * l.quantite) AS sousTotal " +
                "FROM lignedecommande l JOIN produit p ON l.idProduit = p.id " +
                "WHERE l.idCommande = @idCommande " +
                "ORDER BY p.nom",
                new MySqlParameter("@idCommande", idCommande));
        }

        /// <summary>
        /// Retourne les clients proposés dans la page des commandes (sans mot de passe)
        /// </summary>
        /// <param name="avecCoordonnees">false : les coordonnées ne sont pas lues dans la base
        /// (colonnes vides), seuls le nom et le prénom nécessaires aux commandes sont renvoyés</param>
        public static DataTable getClients(bool avecCoordonnees)
        {
            string coordonnees = avecCoordonnees
                ? "rue, codePostal, ville, tel, email"
                : "'' AS rue, '' AS codePostal, '' AS ville, '' AS tel, '' AS email";

            return GestionBoutique.getTuplesRequeteParametree(
                "SELECT id, nom, prenom, " + coordonnees + " FROM client ORDER BY nom, prenom");
        }

        /// <summary>
        /// Retourne les produits proposés dans la liste de choix
        /// </summary>
        public static DataTable getProduits()
        {
            return GestionBoutique.getTuplesRequeteParametree(
                "SELECT id, nom, prix FROM produit ORDER BY nom");
        }

        /// <summary>
        /// Calcule le total d'une commande
        /// </summary>
        public static double getTotal(int idCommande)
        {
            // Fonction stockée paramétrée
            return GestionBoutique.getResultatFonction(
                "SELECT fn_commande_total(@idCommande)",
                new MySqlParameter("@idCommande", idCommande));
        }

        // ── COMMANDES : AJOUT, MODIFICATION, SUPPRESSION ────────────────

        /// <summary>
        /// Crée une commande vide datée du jour et retourne son id généré
        /// </summary>
        public static int ajouterCommande(int idClient)
        {
            return (int)GestionBoutique.executerRequeteActionParametree(
                "INSERT INTO commande (date, idClient) VALUES (@date, @idClient)",
                new MySqlParameter("@date", formaterDate(DateTime.Today)),
                new MySqlParameter("@idClient", idClient));
        }

        /// <summary>
        /// Change le client et la date d'une commande
        /// </summary>
        public static void modifierCommande(int idCommande, int idClient, DateTime date)
        {
            GestionBoutique.executerRequeteActionParametree(
                "UPDATE commande SET idClient = @idClient, date = @date WHERE id = @idCommande",
                new MySqlParameter("@idClient", idClient),
                new MySqlParameter("@date", formaterDate(date)),
                new MySqlParameter("@idCommande", idCommande));
        }

        /// <summary>
        /// Supprime les lignes d'une commande puis la commande elle-même
        /// </summary>
        public static void supprimer(int idCommande)
        {
            GestionBoutique.executerTransaction(
                "DELETE FROM lignedecommande WHERE idCommande = @idCommande; " +
                "DELETE FROM commande WHERE id = @idCommande;",
                new MySqlParameter("@idCommande", idCommande));
        }

        // ── LIGNES DE COMMANDE : AJOUT, MODIFICATION, SUPPRESSION ───────

        /// <summary>
        /// Ajoute une ligne à une commande
        /// L'INSERT déclenche automatiquement le trigger trg_lignedecommande_avant_ajout,
        /// qui refuse une quantité inférieure à 1
        /// </summary>
        public static void ajouterLigne(int idCommande, int idProduit, int quantite)
        {
            GestionBoutique.executerRequeteActionParametree(
                "INSERT INTO lignedecommande (idCommande, idProduit, quantite) " +
                "VALUES (@idCommande, @idProduit, @quantite)",
                new MySqlParameter("@idCommande", idCommande),
                new MySqlParameter("@idProduit", idProduit),
                new MySqlParameter("@quantite", quantite));
        }

        /// <summary>
        /// Change le produit et/ou la quantité d'une ligne
        /// L'UPDATE déclenche automatiquement le trigger trg_lignedecommande_avant_modif
        /// </summary>
        /// <param name="idCommande">Commande de la ligne</param>
        /// <param name="ancienIdProduit">Produit actuel de la ligne</param>
        /// <param name="nouvelIdProduit">Nouveau produit (ou le même)</param>
        /// <param name="quantite">Nouvelle quantité</param>
        public static void modifierLigne(int idCommande, int ancienIdProduit, int nouvelIdProduit, int quantite)
        {
            GestionBoutique.executerRequeteActionParametree(
                "UPDATE lignedecommande SET idProduit = @nouveau, quantite = @quantite " +
                "WHERE idCommande = @idCommande AND idProduit = @ancien",
                new MySqlParameter("@nouveau", nouvelIdProduit),
                new MySqlParameter("@quantite", quantite),
                new MySqlParameter("@idCommande", idCommande),
                new MySqlParameter("@ancien", ancienIdProduit));
        }

        /// <summary>
        /// Supprime une seule ligne d'une commande
        /// </summary>
        public static void supprimerLigne(int idCommande, int idProduit)
        {
            GestionBoutique.executerRequeteActionParametree(
                "DELETE FROM lignedecommande WHERE idCommande = @idCommande AND idProduit = @idProduit",
                new MySqlParameter("@idCommande", idCommande),
                new MySqlParameter("@idProduit", idProduit));
        }

        private static string formaterDate(DateTime date)
        {
            return date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }
    }
}
