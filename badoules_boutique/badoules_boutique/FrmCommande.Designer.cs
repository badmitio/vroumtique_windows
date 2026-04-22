namespace badoules_boutique
{
    partial class FrmCommande
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dgvCommandes = new System.Windows.Forms.DataGridView();
            this.dgvLignes = new System.Windows.Forms.DataGridView();
            this.cbClients = new System.Windows.Forms.ComboBox();
            this.cbProduits = new System.Windows.Forms.ComboBox();
            this.nudQuantite = new System.Windows.Forms.NumericUpDown();
            this.btnAjouterLigne = new System.Windows.Forms.Button();
            this.btnValiderCommande = new System.Windows.Forms.Button();
            this.btnAnnuler = new System.Windows.Forms.Button();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblClients = new System.Windows.Forms.Label();
            this.lblProduits = new System.Windows.Forms.Label();
            this.lblQuantite = new System.Windows.Forms.Label();
            this.lblHistorique = new System.Windows.Forms.Label();
            this.lblLignes = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCommandes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLignes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantite)).BeginInit();
            this.SuspendLayout();
            // 
            // FrmCommande
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Name = "FrmCommande";
            this.Text = "FrmCommande";
            this.Load += new System.EventHandler(this.FrmCommande_Load);
            this.ResumeLayout(false);

            // ── lblHistorique ──────────────────────────────────────────
            this.lblHistorique.AutoSize = true;
            this.lblHistorique.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            this.lblHistorique.Location = new System.Drawing.Point(8, 8);
            this.lblHistorique.Text = "Historique des commandes :";

            // ── dgvCommandes ───────────────────────────────────────────
            this.dgvCommandes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCommandes.Location = new System.Drawing.Point(8, 28);
            this.dgvCommandes.Name = "dgvCommandes";
            this.dgvCommandes.RowHeadersWidth = 40;
            this.dgvCommandes.RowTemplate.Height = 24;
            this.dgvCommandes.Size = new System.Drawing.Size(400, 180);
            this.dgvCommandes.TabIndex = 0;
            this.dgvCommandes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCommandes.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCommandes_CellClick);

            // ── lblLignes ──────────────────────────────────────────────
            this.lblLignes.AutoSize = true;
            this.lblLignes.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            this.lblLignes.Location = new System.Drawing.Point(420, 8);
            this.lblLignes.Text = "Lignes de la commande :";

            // ── dgvLignes ──────────────────────────────────────────────
            this.dgvLignes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLignes.Location = new System.Drawing.Point(420, 28);
            this.dgvLignes.Name = "dgvLignes";
            this.dgvLignes.RowHeadersWidth = 40;
            this.dgvLignes.RowTemplate.Height = 24;
            this.dgvLignes.Size = new System.Drawing.Size(540, 180);
            this.dgvLignes.TabIndex = 1;
            this.dgvLignes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            // ── lblClients ─────────────────────────────────────────────
            this.lblClients.AutoSize = true;
            this.lblClients.Location = new System.Drawing.Point(8, 225);
            this.lblClients.Text = "Client :";
            this.lblClients.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);

            // ── cbClients ──────────────────────────────────────────────
            this.cbClients.FormattingEnabled = true;
            this.cbClients.Location = new System.Drawing.Point(65, 221);
            this.cbClients.Name = "cbClients";
            this.cbClients.Size = new System.Drawing.Size(200, 21);
            this.cbClients.TabIndex = 2;

            // ── lblProduits ────────────────────────────────────────────
            this.lblProduits.AutoSize = true;
            this.lblProduits.Location = new System.Drawing.Point(8, 260);
            this.lblProduits.Text = "Produit :";
            this.lblProduits.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);

            // ── cbProduits ─────────────────────────────────────────────
            this.cbProduits.FormattingEnabled = true;
            this.cbProduits.Location = new System.Drawing.Point(65, 256);
            this.cbProduits.Name = "cbProduits";
            this.cbProduits.Size = new System.Drawing.Size(280, 21);
            this.cbProduits.TabIndex = 3;

            // ── lblQuantite ────────────────────────────────────────────
            this.lblQuantite.AutoSize = true;
            this.lblQuantite.Location = new System.Drawing.Point(360, 260);
            this.lblQuantite.Text = "Qté :";
            this.lblQuantite.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);

            // ── nudQuantite ────────────────────────────────────────────
            this.nudQuantite.Location = new System.Drawing.Point(395, 256);
            this.nudQuantite.Minimum = 1;
            this.nudQuantite.Maximum = 999;
            this.nudQuantite.Value = 1;
            this.nudQuantite.Name = "nudQuantite";
            this.nudQuantite.Size = new System.Drawing.Size(60, 22);
            this.nudQuantite.TabIndex = 4;

            // ── btnAjouterLigne ────────────────────────────────────────
            this.btnAjouterLigne.Location = new System.Drawing.Point(470, 254);
            this.btnAjouterLigne.Name = "btnAjouterLigne";
            this.btnAjouterLigne.Size = new System.Drawing.Size(120, 26);
            this.btnAjouterLigne.Text = "+ Ajouter produit";
            this.btnAjouterLigne.BackColor = System.Drawing.Color.FromArgb(108, 99, 255);
            this.btnAjouterLigne.ForeColor = System.Drawing.Color.White;
            this.btnAjouterLigne.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAjouterLigne.TabIndex = 5;
            this.btnAjouterLigne.Click += new System.EventHandler(this.btnAjouterLigne_Click);

            // ── lblTotal ───────────────────────────────────────────────
            this.lblTotal.AutoSize = true;
            this.lblTotal.Location = new System.Drawing.Point(8, 300);
            this.lblTotal.Text = "Total : 0,00 €";
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(108, 99, 255);

            // ── btnValiderCommande ─────────────────────────────────────
            this.btnValiderCommande.Location = new System.Drawing.Point(8, 335);
            this.btnValiderCommande.Name = "btnValiderCommande";
            this.btnValiderCommande.Size = new System.Drawing.Size(140, 30);
            this.btnValiderCommande.Text = "✔ Valider commande";
            this.btnValiderCommande.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            this.btnValiderCommande.ForeColor = System.Drawing.Color.White;
            this.btnValiderCommande.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnValiderCommande.TabIndex = 6;
            this.btnValiderCommande.Enabled = false;
            this.btnValiderCommande.Click += new System.EventHandler(this.btnValiderCommande_Click);

            // ── btnAnnuler ─────────────────────────────────────────────
            this.btnAnnuler.Location = new System.Drawing.Point(160, 335);
            this.btnAnnuler.Name = "btnAnnuler";
            this.btnAnnuler.Size = new System.Drawing.Size(120, 30);
            this.btnAnnuler.Text = "✖ Annuler";
            this.btnAnnuler.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnAnnuler.ForeColor = System.Drawing.Color.White;
            this.btnAnnuler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnnuler.TabIndex = 7;
            this.btnAnnuler.Click += new System.EventHandler(this.btnAnnuler_Click);

            // ── FrmCommande ────────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 385);
            this.Controls.Add(this.lblHistorique);
            this.Controls.Add(this.dgvCommandes);
            this.Controls.Add(this.lblLignes);
            this.Controls.Add(this.dgvLignes);
            this.Controls.Add(this.lblClients);
            this.Controls.Add(this.cbClients);
            this.Controls.Add(this.lblProduits);
            this.Controls.Add(this.cbProduits);
            this.Controls.Add(this.lblQuantite);
            this.Controls.Add(this.nudQuantite);
            this.Controls.Add(this.btnAjouterLigne);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.btnValiderCommande);
            this.Controls.Add(this.btnAnnuler);
            this.Name = "FrmCommande";
            this.Text = "Gestion des commandes";
            this.Load += new System.EventHandler(this.FrmCommande_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCommandes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLignes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantite)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvCommandes;
        private System.Windows.Forms.DataGridView dgvLignes;
        private System.Windows.Forms.ComboBox cbClients;
        private System.Windows.Forms.ComboBox cbProduits;
        private System.Windows.Forms.NumericUpDown nudQuantite;
        private System.Windows.Forms.Button btnAjouterLigne;
        private System.Windows.Forms.Button btnValiderCommande;
        private System.Windows.Forms.Button btnAnnuler;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblClients;
        private System.Windows.Forms.Label lblProduits;
        private System.Windows.Forms.Label lblQuantite;
        private System.Windows.Forms.Label lblHistorique;
        private System.Windows.Forms.Label lblLignes;
    }
}