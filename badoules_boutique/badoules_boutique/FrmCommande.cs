using GestionBD.MySQL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace badoules_boutique
{
    /// <summary>
    /// Gestion des commandes : consultation par client, modification et suppression
    /// des commandes et de leurs lignes. Chaque action est enregistrée immédiatement.
    /// </summary>
    public partial class FrmCommande : Form
    {
        private const int TOUS_LES_CLIENTS = 0;
        private const int AUCUNE = -1;

        private DataTable clients;                      // tous les clients
        private DataTable commandes;                    // commandes du client filtré (ou toutes)
        private int idClientFiltre = TOUS_LES_CLIENTS;
        private int idCommandeSelectionnee = AUCUNE;
        private bool chargementEnCours;                 // ignore les évènements pendant un remplissage

        /// <summary>
        /// Élément de la liste des clients
        /// </summary>
        private class ElementClient
        {
            public int Id { get; }
            private readonly string libelle;

            public ElementClient(int id, string libelle)
            {
                Id = id;
                this.libelle = libelle;
            }

            public override string ToString() => libelle;
        }

        public FrmCommande()
        {
            InitializeComponent();
        }

        private void FrmCommande_Load(object sender, EventArgs e)
        {
            MinimumSize = Size;
            styliserGrille(dgvCommandes);
            styliserGrille(dgvLignes);

            executer(() =>
            {
                GestionBoutique.seConnecter();
                chargerClients();
                chargerProduits();
                remplirListeClients();
                actualiser(AUCUNE);
            });
        }

        private void FrmCommande_Shown(object sender, EventArgs e)
        {
            // La grille resélectionne la première ligne à son premier affichage
            viderSaisieLigne();
        }

        // ══════════════════════════════════════════════════════════════
        // CHARGEMENT ET AFFICHAGE
        // ══════════════════════════════════════════════════════════════
        private void chargerClients()
        {
            clients = GestionCommandes.getClients();

            DataTable choix = clients.Copy();
            choix.Columns.Add("libelle", typeof(string));
            foreach (DataRow client in choix.Rows)
                client["libelle"] = nomComplet(client) + " — " + client["ville"] + " (n°" + client["id"] + ")";

            cbClientCommande.DisplayMember = "libelle";
            cbClientCommande.ValueMember = "id";
            cbClientCommande.DataSource = choix;
            cbClientCommande.SelectedIndex = -1;
        }

        private void chargerProduits()
        {
            DataTable produits = GestionCommandes.getProduits();
            produits.Columns.Add("libelle", typeof(string));
            foreach (DataRow produit in produits.Rows)
                produit["libelle"] = produit["nom"] + " — " + euros(produit["prix"]) + " (n°" + produit["id"] + ")";

            cbProduit.DisplayMember = "libelle";
            cbProduit.ValueMember = "id";
            cbProduit.DataSource = produits;
            cbProduit.SelectedIndex = -1;
        }

        /// <summary>
        /// Remplit la liste de gauche selon le texte recherché (nom, prénom, ville, téléphone ou email)
        /// </summary>
        private void remplirListeClients()
        {
            if (clients == null) return;
            string recherche = txtRechercheClient.Text.Trim();

            chargementEnCours = true;
            lstClients.BeginUpdate();
            lstClients.Items.Clear();
            lstClients.Items.Add(new ElementClient(TOUS_LES_CLIENTS, "★ Tous les clients"));

            foreach (DataRow client in clients.Rows)
            {
                string texte = nomComplet(client) + " " + client["prenom"] + " " + client["nom"] + " " +
                               client["ville"] + " " + client["tel"] + " " + client["email"];
                if (contient(texte, recherche))
                    lstClients.Items.Add(new ElementClient(Convert.ToInt32(client["id"]),
                        nomComplet(client) + " — " + client["ville"]));
            }

            selectionnerDansListeClients(idClientFiltre);
            lstClients.EndUpdate();
            chargementEnCours = false;
        }

        private void selectionnerDansListeClients(int idClient)
        {
            lstClients.SelectedItem = lstClients.Items.Cast<ElementClient>().FirstOrDefault(c => c.Id == idClient);
        }

        /// <summary>
        /// Relit les commandes dans la base puis réaffiche tout
        /// </summary>
        private void actualiser(int idCommandeASelectionner)
        {
            commandes = GestionCommandes.getCommandes(idClientFiltre);
            afficherCommandes(idCommandeASelectionner);
            afficherInfoClient();
        }

        /// <summary>
        /// Affiche les commandes qui correspondent à la recherche et sélectionne l'une d'elles
        /// </summary>
        private void afficherCommandes(int idCommandeASelectionner)
        {
            if (commandes == null) return;
            string recherche = txtRechercheCommande.Text.Trim();

            DataTable visibles = commandes.Clone();
            foreach (DataRow commande in commandes.Rows)
            {
                string texte = "n°" + commande["id"] + " " + commande["date"] + " " +
                               commande["client"] + " " + commande["produits"];
                if (contient(texte, recherche))
                    visibles.ImportRow(commande);
            }

            chargementEnCours = true;
            dgvCommandes.DataSource = visibles;
            masquerColonnes(dgvCommandes, "idClient", "produits");
            configurerColonne(dgvCommandes, "id", "N°", 40);
            configurerColonne(dgvCommandes, "date", "Date", 70);
            configurerColonne(dgvCommandes, "client", "Client", 180);
            configurerColonne(dgvCommandes, "nbArticles", "Articles", 55, "0");
            configurerColonne(dgvCommandes, "total", "Total", 80, "0.00 €");

            DataGridViewRow aSelectionner =
                dgvCommandes.Rows.Cast<DataGridViewRow>()
                    .FirstOrDefault(l => Convert.ToInt32(l.Cells["id"].Value) == idCommandeASelectionner)
                ?? dgvCommandes.Rows.Cast<DataGridViewRow>().FirstOrDefault();

            dgvCommandes.ClearSelection();
            if (aSelectionner != null)
            {
                dgvCommandes.CurrentCell = aSelectionner.Cells["id"];
                aSelectionner.Selected = true;
            }
            chargementEnCours = false;

            lblHistorique.Text = (idClientFiltre == TOUS_LES_CLIENTS
                    ? "Toutes les commandes"
                    : "Commandes de " + nomDuClient(idClientFiltre))
                + " (" + visibles.Rows.Count + ")";

            afficherDetail(aSelectionner == null ? AUCUNE : Convert.ToInt32(aSelectionner.Cells["id"].Value));
        }

        /// <summary>
        /// Affiche l'en-tête, les lignes et le total d'une commande
        /// </summary>
        private void afficherDetail(int idCommande)
        {
            idCommandeSelectionnee = idCommande;
            lblEtat.Text = "";

            chargementEnCours = true;
            if (idCommande == AUCUNE)
            {
                lblTitreCommande.Text = "Aucune commande sélectionnée";
                choisir(cbClientCommande, AUCUNE);
                dtpDateCommande.Value = DateTime.Today;
                dgvLignes.DataSource = null;
                lblTotal.Text = "Total : " + euros(0);
            }
            else
            {
                DataRow commande = ligneCommande(idCommande);
                lblTitreCommande.Text = "Commande n°" + idCommande + " — " + commande["client"];
                choisir(cbClientCommande,
                    commande["idClient"] == DBNull.Value ? AUCUNE : Convert.ToInt32(commande["idClient"]));
                dtpDateCommande.Value = lireDate(commande["date"].ToString());

                DataTable lignes = GestionCommandes.getLignesByIdCommande(idCommande);
                dgvLignes.DataSource = lignes;
                masquerColonnes(dgvLignes, "idProduit");
                configurerColonne(dgvLignes, "nom", "Produit", 160);
                configurerColonne(dgvLignes, "description", "Description", 230);
                configurerColonne(dgvLignes, "prix", "Prix unitaire", 70, "0.00 €");
                configurerColonne(dgvLignes, "quantite", "Quantité", 55);
                configurerColonne(dgvLignes, "sousTotal", "Sous-total", 70, "0.00 €");

                lblTotal.Text = "Total : " + euros(calculerTotal(idCommande, lignes));
            }
            chargementEnCours = false;

            viderSaisieLigne();
        }

        /// <summary>
        /// Total donné par la fonction stockée. Si elle n'est pas encore installée dans la base,
        /// le total est calculé à partir des lignes et un message l'indique.
        /// </summary>
        private double calculerTotal(int idCommande, DataTable lignes)
        {
            try
            {
                return GestionCommandes.getTotal(idCommande);
            }
            catch (Exception ex)
            {
                lblEtat.Text = "⚠ Total calculé par l'application : la fonction fn_commande_total n'a pas répondu. " +
                               "Importez SQL\\procedures_fonction_triggers.sql.\n" + ex.Message;
                return lignes.Rows.Cast<DataRow>()
                    .Sum(l => l["sousTotal"] == DBNull.Value ? 0 : Convert.ToDouble(l["sousTotal"]));
            }
        }

        private void afficherInfoClient()
        {
            double montant = commandes.Rows.Cast<DataRow>().Sum(c => Convert.ToDouble(c["total"]));
            string bilan = commandes.Rows.Count + " commande(s)\nMontant cumulé : " + euros(montant);

            if (idClientFiltre == TOUS_LES_CLIENTS)
            {
                lblInfoClient.Text = "Tous les clients\n\n" + bilan;
                return;
            }

            DataRow client = clients.Select("id = " + idClientFiltre)[0];
            lblInfoClient.Text = nomComplet(client) + "\n" +
                                 client["rue"] + "\n" +
                                 client["codePostal"] + " " + client["ville"] + "\n" +
                                 "Tél : " + client["tel"] + "\n" +
                                 client["email"] + "\n\n" + bilan;
        }

        // ══════════════════════════════════════════════════════════════
        // SÉLECTION ET RECHERCHE
        // ══════════════════════════════════════════════════════════════
        private void txtRechercheClient_TextChanged(object sender, EventArgs e) => remplirListeClients();

        private void txtRechercheCommande_TextChanged(object sender, EventArgs e)
        {
            if (!chargementEnCours)
                executer(() => afficherCommandes(idCommandeSelectionnee));
        }

        private void lstClients_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (chargementEnCours || !(lstClients.SelectedItem is ElementClient choix)) return;
            idClientFiltre = choix.Id;
            executer(() => actualiser(AUCUNE));
        }

        private void dgvCommandes_SelectionChanged(object sender, EventArgs e)
        {
            if (chargementEnCours || dgvCommandes.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dgvCommandes.SelectedRows[0].Cells["id"].Value);
            if (id != idCommandeSelectionnee)
                executer(() => afficherDetail(id));
        }

        private void dgvLignes_SelectionChanged(object sender, EventArgs e)
        {
            if (chargementEnCours) return;

            if (dgvLignes.SelectedRows.Count == 1)
            {
                DataGridViewRow ligne = dgvLignes.SelectedRows[0];
                choisir(cbProduit, Convert.ToInt32(ligne.Cells["idProduit"].Value));
                int quantite = ligne.Cells["quantite"].Value == DBNull.Value
                    ? 1 : Convert.ToInt32(ligne.Cells["quantite"].Value);
                nudQuantite.Value = Math.Max(nudQuantite.Minimum, Math.Min(nudQuantite.Maximum, quantite));
            }
            majBoutons();
        }

        private void viderSaisieLigne()
        {
            chargementEnCours = true;
            dgvLignes.ClearSelection();
            choisir(cbProduit, AUCUNE);
            nudQuantite.Value = 1;
            chargementEnCours = false;
            majBoutons();
        }

        private void majBoutons()
        {
            bool commandeChoisie = idCommandeSelectionnee != AUCUNE;
            bool ligneChoisie = commandeChoisie && dgvLignes.SelectedRows.Count == 1;

            cbClientCommande.Enabled = commandeChoisie;
            dtpDateCommande.Enabled = commandeChoisie;
            btnEnregistrerCommande.Enabled = commandeChoisie;
            btnSupprimerCommande.Enabled = commandeChoisie;
            btnPdf.Enabled = commandeChoisie;
            cbProduit.Enabled = commandeChoisie;
            nudQuantite.Enabled = commandeChoisie;
            btnAjouterLigne.Enabled = commandeChoisie;
            btnModifierLigne.Enabled = ligneChoisie;
            btnSupprimerLigne.Enabled = ligneChoisie;
        }

        // ══════════════════════════════════════════════════════════════
        // COMMANDES : AJOUTER, MODIFIER, SUPPRIMER
        // ══════════════════════════════════════════════════════════════
        private void btnNouvelleCommande_Click(object sender, EventArgs e)
        {
            if (idClientFiltre == TOUS_LES_CLIENTS)
            {
                avertir("Choisissez d'abord un client dans la liste de gauche.");
                return;
            }
            if (!confirmer("Créer une nouvelle commande pour " + nomDuClient(idClientFiltre) + " ?")) return;

            executer(() =>
            {
                int id = GestionCommandes.ajouterCommande(idClientFiltre);

                // La nouvelle commande ne doit pas être masquée par la recherche
                chargementEnCours = true;
                txtRechercheCommande.Clear();
                chargementEnCours = false;

                actualiser(id);
                cbProduit.Focus();
            });
        }

        private void btnEnregistrerCommande_Click(object sender, EventArgs e)
        {
            if (idCommandeSelectionnee == AUCUNE) return;

            int idClient = idChoisi(cbClientCommande);
            if (idClient == AUCUNE)
            {
                avertir("Choisissez un client dans la liste (tapez le début de son nom).");
                return;
            }

            int id = idCommandeSelectionnee;
            DataRow commande = ligneCommande(id);
            bool changeDeClient = commande["idClient"] == DBNull.Value || Convert.ToInt32(commande["idClient"]) != idClient;
            string question = changeDeClient
                ? "Attribuer la commande n°" + id + " à " + nomDuClient(idClient) + " (au lieu de " + commande["client"] + ") ?"
                : "Enregistrer la date " + dtpDateCommande.Value.ToShortDateString() + " pour la commande n°" + id + " ?";
            if (!confirmer(question)) return;

            executer(() =>
            {
                GestionCommandes.modifierCommande(id, idClient, dtpDateCommande.Value.Date);

                // Si la commande quitte le client affiché, on suit la commande
                if (idClientFiltre != TOUS_LES_CLIENTS && idClientFiltre != idClient)
                {
                    idClientFiltre = idClient;
                    chargementEnCours = true;
                    txtRechercheClient.Clear();
                    chargementEnCours = false;
                    remplirListeClients();
                }
                actualiser(id);
            });
        }

        private void btnSupprimerCommande_Click(object sender, EventArgs e)
        {
            if (idCommandeSelectionnee == AUCUNE) return;

            int id = idCommandeSelectionnee;
            if (!confirmerSuppression("Supprimer définitivement la commande n°" + id + " de " +
                    ligneCommande(id)["client"] + " et ses " + dgvLignes.Rows.Count + " ligne(s) ?"))
                return;

            executer(() =>
            {
                GestionCommandes.supprimer(id);
                actualiser(AUCUNE);
            });
        }

        // ══════════════════════════════════════════════════════════════
        // LIGNES DE COMMANDE : AJOUTER, MODIFIER, SUPPRIMER
        // ══════════════════════════════════════════════════════════════
        private void btnAjouterLigne_Click(object sender, EventArgs e)
        {
            if (idCommandeSelectionnee == AUCUNE) return;

            int idProduit = idChoisi(cbProduit);
            if (idProduit == AUCUNE)
            {
                avertir("Choisissez un produit dans la liste (tapez le début de son nom).");
                return;
            }

            int id = idCommandeSelectionnee;
            int quantite = (int)nudQuantite.Value;
            DataGridViewRow existante = ligneProduit(idProduit);
            int total = quantite;

            if (existante != null)
            {
                total += Convert.ToInt32(existante.Cells["quantite"].Value);
                if (total > nudQuantite.Maximum)
                {
                    avertir("La quantité d'une ligne ne peut pas dépasser " + nudQuantite.Maximum + ".");
                    return;
                }
                if (!confirmer("Ce produit est déjà dans la commande. Passer sa quantité à " + total + " ?")) return;
            }

            executer(() =>
            {
                if (existante == null)
                    GestionCommandes.ajouterLigne(id, idProduit, quantite);
                else
                    GestionCommandes.modifierLigne(id, idProduit, idProduit, total);
                actualiser(id);
            });
        }

        private void btnModifierLigne_Click(object sender, EventArgs e)
        {
            if (idCommandeSelectionnee == AUCUNE || dgvLignes.SelectedRows.Count != 1) return;

            int nouveauProduit = idChoisi(cbProduit);
            if (nouveauProduit == AUCUNE)
            {
                avertir("Choisissez un produit dans la liste (tapez le début de son nom).");
                return;
            }

            int id = idCommandeSelectionnee;
            int ancienProduit = Convert.ToInt32(dgvLignes.SelectedRows[0].Cells["idProduit"].Value);
            int quantite = (int)nudQuantite.Value;

            if (nouveauProduit != ancienProduit && ligneProduit(nouveauProduit) != null)
            {
                avertir("Ce produit figure déjà sur une autre ligne de la commande.");
                return;
            }

            executer(() =>
            {
                GestionCommandes.modifierLigne(id, ancienProduit, nouveauProduit, quantite);
                actualiser(id);
            });
        }

        private void btnSupprimerLigne_Click(object sender, EventArgs e)
        {
            if (idCommandeSelectionnee == AUCUNE || dgvLignes.SelectedRows.Count != 1) return;

            int id = idCommandeSelectionnee;
            DataGridViewRow ligne = dgvLignes.SelectedRows[0];
            int idProduit = Convert.ToInt32(ligne.Cells["idProduit"].Value);

            if (!confirmerSuppression("Supprimer « " + ligne.Cells["nom"].Value + " » de la commande n°" + id + " ?"))
                return;

            executer(() =>
            {
                GestionCommandes.supprimerLigne(id, idProduit);
                actualiser(id);
            });
        }

        // ══════════════════════════════════════════════════════════════
        // RÉCAPITULATIF PDF DE LA COMMANDE SÉLECTIONNÉE
        // ══════════════════════════════════════════════════════════════
        private void btnPdf_Click(object sender, EventArgs e)
        {
            if (idCommandeSelectionnee == AUCUNE) return;

            int id = idCommandeSelectionnee;
            using (SaveFileDialog dialogue = new SaveFileDialog())
            {
                dialogue.Filter = "Fichier PDF (*.pdf)|*.pdf";
                dialogue.FileName = "commande_" + id + ".pdf";
                if (dialogue.ShowDialog(this) != DialogResult.OK) return;

                executer(() =>
                {
                    DataRow commande = ligneCommande(id);
                    DataTable lignes = GestionCommandes.getLignesByIdCommande(id);

                    PdfCommande.generer(dialogue.FileName, id,
                        commande["date"].ToString(), commande["client"].ToString(),
                        lignes, calculerTotal(id, lignes));

                    MessageBox.Show("Récapitulatif enregistré :\n" + dialogue.FileName, "PDF",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                });
            }
        }

        // ══════════════════════════════════════════════════════════════
        // OUTILS
        // ══════════════════════════════════════════════════════════════

        /// <summary>
        /// Exécute une action et affiche l'erreur éventuelle (dont celles des triggers)
        /// </summary>
        private void executer(Action action)
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                chargementEnCours = false;
                MessageBox.Show("Erreur : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void avertir(string message)
        {
            MessageBox.Show(message, "Commandes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private static bool confirmer(string question)
        {
            return MessageBox.Show(question, "Confirmation", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes;
        }

        private static bool confirmerSuppression(string question)
        {
            // "Non" est le bouton par défaut pour éviter une suppression par erreur
            return MessageBox.Show(question, "Suppression", MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        private DataRow ligneCommande(int idCommande) => commandes.Select("id = " + idCommande)[0];

        private DataGridViewRow ligneProduit(int idProduit)
        {
            return dgvLignes.Rows.Cast<DataGridViewRow>()
                .FirstOrDefault(l => Convert.ToInt32(l.Cells["idProduit"].Value) == idProduit);
        }

        private string nomDuClient(int idClient)
        {
            DataRow[] trouve = clients.Select("id = " + idClient);
            return trouve.Length == 0 ? "client n°" + idClient : nomComplet(trouve[0]);
        }

        private static string nomComplet(DataRow client)
        {
            return client["nom"].ToString().ToUpper() + " " + client["prenom"];
        }

        /// <summary>
        /// Sélectionne dans une liste déroulante l'élément dont l'id est donné (AUCUNE pour la vider)
        /// </summary>
        private static void choisir(ComboBox liste, int id)
        {
            if (id == AUCUNE)
            {
                liste.SelectedIndex = -1;
                liste.Text = "";
            }
            else
            {
                liste.SelectedValue = id;
            }
        }

        /// <summary>
        /// Id de l'élément choisi ou saisi en entier dans une liste déroulante, AUCUNE sinon
        /// </summary>
        private static int idChoisi(ComboBox liste)
        {
            int index = liste.SelectedIndex;
            if (index < 0 || liste.GetItemText(liste.Items[index]) != liste.Text)
                index = liste.FindStringExact(liste.Text);

            return index < 0 ? AUCUNE : Convert.ToInt32(((DataRowView)liste.Items[index])["id"]);
        }

        private static bool contient(string texte, string recherche)
        {
            // Recherche sans tenir compte des majuscules ni des accents
            return CultureInfo.CurrentCulture.CompareInfo.IndexOf(texte, recherche,
                CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace) >= 0;
        }

        private static DateTime lireDate(string texte)
        {
            return DateTime.TryParse(texte, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date)
                ? date : DateTime.Today;
        }

        private static string euros(object montant)
        {
            return Convert.ToDouble(montant).ToString("0.00") + " €";
        }

        private static void masquerColonnes(DataGridView grille, params string[] colonnes)
        {
            foreach (string colonne in colonnes)
                grille.Columns[colonne].Visible = false;
        }

        private static void configurerColonne(DataGridView grille, string nom, string titre, int poids, string format = null)
        {
            DataGridViewColumn colonne = grille.Columns[nom];
            colonne.HeaderText = titre;
            colonne.FillWeight = poids;
            if (format != null)
                colonne.DefaultCellStyle.Format = format;
        }

        private static void styliserGrille(DataGridView grille)
        {
            Color fond = Color.FromArgb(30, 30, 45);

            grille.ReadOnly = true;
            grille.AllowUserToAddRows = false;
            grille.AllowUserToDeleteRows = false;
            grille.AllowUserToResizeRows = false;
            grille.MultiSelect = false;
            grille.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grille.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grille.RowHeadersVisible = false;
            grille.BackgroundColor = fond;
            grille.BorderStyle = BorderStyle.None;
            grille.GridColor = Color.FromArgb(60, 60, 85);
            grille.EnableHeadersVisualStyles = false;

            grille.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(55, 55, 78);
            grille.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grille.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(55, 55, 78);
            grille.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);

            grille.DefaultCellStyle.BackColor = Color.FromArgb(38, 38, 58);
            grille.DefaultCellStyle.ForeColor = Color.White;
            grille.DefaultCellStyle.SelectionBackColor = Color.FromArgb(178, 34, 34);
            grille.DefaultCellStyle.SelectionForeColor = Color.White;
            grille.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            grille.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(48, 48, 72);
        }
    }
}
