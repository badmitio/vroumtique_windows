using MySqlConnector;
using System;
using System.Data;

namespace GestionBD.MySQL
{
    /// <summary>
    /// Accès aux données de la table "produit" (requêtes paramétrées)
    /// </summary>
    public class GestionProduits
    {
        /// <summary>
        /// Retourne la liste des produits avec le nom de leur catégorie, fournisseur et écurie
        /// </summary>
        public static DataTable getTuples()
        {
            return GestionBoutique.getTuplesRequeteParametree(
                "SELECT p.id, p.nom, p.description, p.prix, p.image, " +
                "       p.idCategorie, p.idFournisseur, p.idEcurie, " +
                "       COALESCE(c.libelle, '') AS categorie, " +
                "       COALESCE(f.nom, '') AS fournisseur, " +
                "       COALESCE(e.nom, '') AS ecurie " +
                "FROM produit p " +
                "LEFT JOIN categorie c ON c.id = p.idCategorie " +
                "LEFT JOIN fournisseur f ON f.id = p.idFournisseur " +
                "LEFT JOIN ecurie e ON e.id = p.idEcurie " +
                "ORDER BY p.nom");
        }

        /// <summary>
        /// Retourne le nombre de produits
        /// </summary>
        public static int getNbTuples()
        {
            return Convert.ToInt32(GestionBoutique.getResultatRequeteScalaire("select count(*) from produit"));
        }

        /// <summary>
        /// Ajoute un produit
        /// </summary>
        /// <param name="prix">Prix avec ses centimes (décimal, sans arrondi)</param>
        /// <param name="idCategorie">Catégorie, null si aucune</param>
        /// <param name="idFournisseur">Fournisseur, null si aucun</param>
        /// <param name="idEcurie">Écurie, null si aucune</param>
        public static void ajouter(string nom, string description, decimal prix, string image,
                                   int? idCategorie, int? idFournisseur, int? idEcurie)
        {
            GestionBoutique.executerRequeteActionParametree(
                "INSERT INTO produit (nom, description, prix, image, idCategorie, idFournisseur, idEcurie) " +
                "VALUES (@nom, @description, @prix, @image, @idCategorie, @idFournisseur, @idEcurie)",
                parametres(nom, description, prix, image, idCategorie, idFournisseur, idEcurie));
        }

        /// <summary>
        /// Modifie un produit
        /// </summary>
        public static void modifier(int id, string nom, string description, decimal prix, string image,
                                    int? idCategorie, int? idFournisseur, int? idEcurie)
        {
            MySqlParameter[] valeurs = parametres(nom, description, prix, image, idCategorie, idFournisseur, idEcurie);
            Array.Resize(ref valeurs, valeurs.Length + 1);
            valeurs[valeurs.Length - 1] = new MySqlParameter("@id", id);

            GestionBoutique.executerRequeteActionParametree(
                "UPDATE produit SET nom = @nom, description = @description, prix = @prix, image = @image, " +
                "idCategorie = @idCategorie, idFournisseur = @idFournisseur, idEcurie = @idEcurie " +
                "WHERE id = @id",
                valeurs);
        }

        /// <summary>
        /// Supprime un produit (la clé étrangère refuse la suppression s'il figure dans une commande)
        /// </summary>
        public static void supprimer(int id)
        {
            GestionBoutique.executerRequeteActionParametree(
                "DELETE FROM produit WHERE id = @id",
                new MySqlParameter("@id", id));
        }

        private static MySqlParameter[] parametres(string nom, string description, decimal prix, string image,
                                                   int? idCategorie, int? idFournisseur, int? idEcurie)
        {
            return new[]
            {
                new MySqlParameter("@nom", nom),
                new MySqlParameter("@description", description),
                new MySqlParameter("@prix", prix),
                new MySqlParameter("@image", image),
                new MySqlParameter("@idCategorie", (object)idCategorie ?? DBNull.Value),
                new MySqlParameter("@idFournisseur", (object)idFournisseur ?? DBNull.Value),
                new MySqlParameter("@idEcurie", (object)idEcurie ?? DBNull.Value)
            };
        }
    }
}
