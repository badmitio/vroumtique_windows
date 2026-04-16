using GestionBD.MySQL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionBD.MySQL
{
        public class GestionFournisseur
        {
            /// <summary>
            /// Retourne la liste de tous les fournisseurs
            /// </summary>
            public static DataTable getTuples()
            {
                return GestionBoutique.getTuplesRequeteSelect(
                    "select * from fournisseur",
                    "getFournisseur"
                );
            }

            /// <summary>
            /// Retourne le fournisseur correspondant à l'id fourni
            /// </summary>
            public static DataRow getTupleById(int idFournisseur)
            {
                return GestionBoutique.getTuplesRequeteSelect(
                    "select * from fournisseur where id = " + idFournisseur,
                    "getFournisseurById"
                ).Rows[0];
            }

            /// <summary>
            /// Retourne la liste des noms de fournisseurs
            /// </summary>
            public static DataTable getNoms()
            {
                return GestionBoutique.getTuplesRequeteSelect(
                    "SELECT id, UPPER(nom) AS Nom FROM fournisseur","TousLesNomsFournisseurs");
            }

            /// <summary>
            /// Retourne le nombre de fournisseurs
            /// </summary>
            public static int getNbTuples()
            {
                return Convert.ToInt32(
                    GestionBoutique.getResultatRequeteScalaire(
                        "select count(*) from fournisseur"
                    )
                );
            }

            /// <summary>
            /// Ajoute un fournisseur
            /// </summary>
            public static void ajouter(string nom, string rue, string codePostal, string ville, string tel, string email)
            {
                GestionBoutique.executerRequeteAction(
                    "INSERT INTO fournisseur (nom, rue, codePostal, ville, tel, email) VALUES ('"
                    + nom + "','" + rue + "','" + codePostal + "','" + ville + "','" + tel + "','" + email + "')"
                );
            }

            /// <summary>
            /// Modifie un fournisseur
            /// </summary>
            public static void modifier(int id, string nom, string rue, int codePostal, string ville, string tel, string email)
            {
                GestionBoutique.executerRequeteAction(
                    "UPDATE fournisseur SET nom = '" + nom +
                    "', rue = '" + rue +
                    "', codePostal = " + codePostal +
                    ", ville = '" + ville +
                    "', tel = '" + tel +
                    "', email = '" + email +
                    "' WHERE id = " + id
                );
            }

            /// <summary>
            /// Supprime un fournisseur
            /// </summary>
            public static void supprimer(int id)
            {
                GestionBoutique.executerRequeteAction(
                    "DELETE FROM fournisseur WHERE id = " + id
                );
            }
        }
}
