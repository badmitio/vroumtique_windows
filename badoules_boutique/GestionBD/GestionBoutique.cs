using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Ajout du namespace nécessaire pour les classes utiles avec la gestion de BD
using MySqlConnector;

namespace GestionBD.MySQL
{
    public static class GestionBoutique
    {
        #region champs statiques

        private static MySqlConnection maConnexion = new MySqlConnection();
        private static MySqlCommand maCommandeSpecialRequete = new MySqlCommand();
        private static MySqlDataAdapter monRemplisseur = new MySqlDataAdapter();
        private static DataSet monJeuDeDonnees = new DataSet();
        private static string maRequete;

        #endregion

        #region Méthodes statiques

        /// <summary>
        /// Permet de se connecter avec les infos de connexions de la classe MysqlConfig
        /// </summary>
        public static void seConnecter()
        {
            if (maConnexion.State == ConnectionState.Closed)
            {
                string maChaine = "Server=" + MysqlConfig.SERVEUR + ";Database=" + MysqlConfig.BASE + "; Uid=" + MysqlConfig.UTILISATEUR + "; Pwd=" + MysqlConfig.MOT_DE_PASSE + ";";
                //Exemple de valeur correspondante pour maChaine : "Server=localhost;Database=votrenom_boutique;Uid=root;Pwd=;";
                //Site de référence pour toutes les chaines de connexion : http://www.connectionstrings.com/

                maConnexion.ConnectionString = maChaine;

                maConnexion.Open();

                monJeuDeDonnees = new DataSet("dsBoutique");//On  nomme le DataSet
                monJeuDeDonnees.Clear();
                maCommandeSpecialRequete.CommandType = CommandType.Text;
                maCommandeSpecialRequete.Connection = maConnexion;

            }
        }

        /// <summary>
        /// Permet de se connecter à partir des infos fournies en paramètres
        /// (provenant d'un formulaire de Connexion par exemple...)
        /// </summary>
        /// <param name="nomServeur">Nom du serveur</param>
        /// <param name="nomBase">Nom de la base de données</param>
        /// <param name="nomUtilisateur">Nom de l'utilisateur</param>
        /// <param name="motDePasse">Mot de passe</param>
        public static void seConnecter(string nomServeur, string nomBase, string nomUtilisateur, string motDePasse)
        {
            if (maConnexion.State == ConnectionState.Closed)
            {
                string maChaine = "Server=" + nomServeur + ";Database=" + nomBase + "; Uid=" + nomUtilisateur + "; Pwd=" + motDePasse + ";";
                //Exemple de valeur correspondante pour maChaine : "Server=localhost;Database=votrenom_boutique;Uid=root;Pwd=;";
                //Site de référence pour toutes les chaines de connexion : http://www.connectionstrings.com/

                maConnexion.ConnectionString = maChaine;

                maConnexion.Open();

                monJeuDeDonnees = new DataSet("dsBoutique");//On  nomme le DataSet
                monJeuDeDonnees.Clear();
                maCommandeSpecialRequete.CommandType = CommandType.Text;
                maCommandeSpecialRequete.Connection = maConnexion;

            }
        }
       

        /// <summary>
        /// Permet de vider le DataSet en mémoire
        /// </summary>
        public static void viderJeuDonnees()
        {
            monJeuDeDonnees.Clear();
        }


        #region FACTORISATION pour les requêtes de CONSULTATION, requêtes SCALAIRES et d'ACTION

        /// <summary>
        /// Récupère le résultat d'une requête SELECT
        /// </summary>
        /// <param name="texteRequete">Texte de la requête SQL</param>
        /// <param name="nomDataTable">Nom de la DataTable contenue dans le DataSet</param>
        /// <returns>DataTable retournée avec les tuples renvoyés par le SELECT</returns>
        public static DataTable getTuplesRequeteSelect(string texteRequete, string nomDataTable)
        {
            GestionBoutique.maRequete = texteRequete;
            GestionBoutique.maCommandeSpecialRequete.CommandText = GestionBoutique.maRequete;
            GestionBoutique.monRemplisseur.SelectCommand = GestionBoutique.maCommandeSpecialRequete;
            if (GestionBoutique.monJeuDeDonnees.Tables.Contains(nomDataTable))
            {
                monJeuDeDonnees.Tables[nomDataTable].Clear();
            }
            GestionBoutique.monRemplisseur.Fill(GestionBoutique.monJeuDeDonnees, nomDataTable);
            return GestionBoutique.monJeuDeDonnees.Tables[nomDataTable];
        }

        /// <summary>
        /// Récupère le résultat d'une requête scalaire
        /// (Contenant un agrégat de type COUNT, SUM, AVG, MIN, MAX...
        /// </summary>
        /// <param name="texteRequete">Texte de la requête SQL</param>
        /// <returns>Résultat retourné de type DOUBLE</returns>
        public static double getResultatRequeteScalaire(string texteRequete)
        {
            GestionBoutique.maRequete = texteRequete;
            GestionBoutique.maCommandeSpecialRequete.CommandText = GestionBoutique.maRequete;
            return Convert.ToDouble(GestionBoutique.maCommandeSpecialRequete.ExecuteScalar());

        }

        /// <summary>
        /// Exécute une requête de type ACTION
        /// (c'est à dire de type INSERT, UPDATE, DELETE)
        /// </summary>
        /// <param name="texteRequete">Texte de la requête SQL</param>
        public static void executerRequeteAction(string texteRequete)
        {
            GestionBoutique.maRequete = texteRequete;
            GestionBoutique.maCommandeSpecialRequete.CommandText = GestionBoutique.maRequete;
            GestionBoutique.maCommandeSpecialRequete.ExecuteNonQuery();
        }

        #endregion


        #region FACTORISATION pour les PROCEDURES STOCKEES et FONCTIONS STOCKEES

        /// <summary>
        /// Exécute une procédure stockée de CONSULTATION
        /// </summary>
        /// <param name="nomProcedure">Nom de la procédure stockée</param>
        /// <param name="nomDataTable">Nom de la DataTable contenue dans le DataSet</param>
        /// <param name="parametres">Paramètres de la procédure (aucun si elle n'en a pas)</param>
        /// <returns>DataTable contenant les tuples renvoyés par la procédure</returns>
        public static DataTable getTuplesProcedure(string nomProcedure, string nomDataTable, params MySqlParameter[] parametres)
        {
            using (MySqlCommand commande = new MySqlCommand(nomProcedure, maConnexion))
            using (MySqlDataAdapter remplisseur = new MySqlDataAdapter(commande))
            {
                commande.CommandType = CommandType.StoredProcedure;
                commande.Parameters.AddRange(parametres);

                if (monJeuDeDonnees.Tables.Contains(nomDataTable))
                    monJeuDeDonnees.Tables[nomDataTable].Clear();

                remplisseur.Fill(monJeuDeDonnees, nomDataTable);
                return monJeuDeDonnees.Tables[nomDataTable];
            }
        }

        /// <summary>
        /// Exécute une procédure stockée d'ACTION (INSERT, UPDATE, DELETE)
        /// </summary>
        /// <param name="nomProcedure">Nom de la procédure stockée</param>
        /// <param name="parametres">Paramètres de la procédure</param>
        public static void executerProcedureAction(string nomProcedure, params MySqlParameter[] parametres)
        {
            using (MySqlCommand commande = new MySqlCommand(nomProcedure, maConnexion))
            {
                commande.CommandType = CommandType.StoredProcedure;
                commande.Parameters.AddRange(parametres);
                commande.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Appelle une FONCTION STOCKEE qui renvoie un nombre
        /// </summary>
        /// <param name="appel">Requête d'appel, par exemple "SELECT maFonction(@id)"</param>
        /// <param name="parametres">Paramètres de la fonction</param>
        /// <returns>Valeur renvoyée par la fonction</returns>
        public static double getResultatFonction(string appel, params MySqlParameter[] parametres)
        {
            using (MySqlCommand commande = new MySqlCommand(appel, maConnexion))
            {
                commande.Parameters.AddRange(parametres);
                return Convert.ToDouble(commande.ExecuteScalar());
            }
        }

        #endregion



        #region FACTORISATION pour les REQUETES PARAMETREES

        /// <summary>
        /// Exécute un SELECT paramétré. Chaque appel renvoie une nouvelle DataTable :
        /// deux listes du formulaire ne partagent ainsi jamais la même sélection.
        /// </summary>
        /// <param name="texteRequete">Texte de la requête SQL avec ses paramètres @nom</param>
        /// <param name="parametres">Valeurs des paramètres</param>
        public static DataTable getTuplesRequeteParametree(string texteRequete, params MySqlParameter[] parametres)
        {
            using (MySqlCommand commande = new MySqlCommand(texteRequete, maConnexion))
            using (MySqlDataAdapter remplisseur = new MySqlDataAdapter(commande))
            {
                commande.Parameters.AddRange(parametres);
                DataTable resultat = new DataTable();
                remplisseur.Fill(resultat);
                return resultat;
            }
        }

        /// <summary>
        /// Exécute une requête d'ACTION paramétrée
        /// </summary>
        /// <returns>Clé primaire générée par un INSERT (AUTO_INCREMENT)</returns>
        public static long executerRequeteActionParametree(string texteRequete, params MySqlParameter[] parametres)
        {
            using (MySqlCommand commande = new MySqlCommand(texteRequete, maConnexion))
            {
                commande.Parameters.AddRange(parametres);
                commande.ExecuteNonQuery();
                return commande.LastInsertedId;
            }
        }

        /// <summary>
        /// Exécute une ou plusieurs requêtes d'action dans une TRANSACTION :
        /// si l'une échoue, aucune n'est enregistrée
        /// </summary>
        public static void executerTransaction(string textesRequetes, params MySqlParameter[] parametres)
        {
            using (MySqlTransaction transaction = maConnexion.BeginTransaction())
            using (MySqlCommand commande = new MySqlCommand(textesRequetes, maConnexion, transaction))
            {
                commande.Parameters.AddRange(parametres);
                commande.ExecuteNonQuery();
                transaction.Commit();
            }
        }

        #endregion



        #region Autres méthodes utiles
        /// <summary>
        /// Permet de générer une valeur de clé primaire pour une table donnée en paramètre
        /// (sorte d'AUTO-INCREMENT pour une table créé sans) 
        /// La clé primaire est nommée id dans toutes les tables
        /// (sinon ajouter un paramètre contenant le nom de la clé)
        /// </summary>
        /// <param name="nomtable">Nom de la table</param>
        /// <returns>Valeur de clé primaire généré</returns>
        public static int getNouvelleClePrimaire(string nomTable)
        {
            int Cle = Convert.ToInt32(GestionBoutique.getResultatRequeteScalaire("SELECT Max(id) FROM " + nomTable));
            return (Cle + 1);
        }

        #endregion

        #endregion

    }
}
