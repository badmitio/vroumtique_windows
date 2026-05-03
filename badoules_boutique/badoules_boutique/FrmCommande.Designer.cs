namespace badoules_boutique
{
    partial class FrmCommande
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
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
            // dgvCommandes
            // 
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.dgvCommandes.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvCommandes.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(45)))));
            this.dgvCommandes.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(45)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Firebrick;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvCommandes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvCommandes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(38)))), ((int)(((byte)(58)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvCommandes.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvCommandes.EnableHeadersVisualStyles = false;
            this.dgvCommandes.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(85)))));
            this.dgvCommandes.Location = new System.Drawing.Point(8, 28);
            this.dgvCommandes.Name = "dgvCommandes";
            this.dgvCommandes.RowHeadersWidth = 40;
            this.dgvCommandes.RowTemplate.Height = 24;
            this.dgvCommandes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCommandes.Size = new System.Drawing.Size(400, 180);
            this.dgvCommandes.TabIndex = 0;
            this.dgvCommandes.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCommandes_CellClick);
            // 
            // dgvLignes
            // 
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.dgvLignes.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvLignes.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(45)))));
            this.dgvLignes.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(45)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.Firebrick;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvLignes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvLignes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(38)))), ((int)(((byte)(58)))));
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.Firebrick;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvLignes.DefaultCellStyle = dataGridViewCellStyle6;
            this.dgvLignes.EnableHeadersVisualStyles = false;
            this.dgvLignes.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(85)))));
            this.dgvLignes.Location = new System.Drawing.Point(420, 28);
            this.dgvLignes.Name = "dgvLignes";
            this.dgvLignes.RowHeadersWidth = 40;
            this.dgvLignes.RowTemplate.Height = 24;
            this.dgvLignes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvLignes.Size = new System.Drawing.Size(540, 180);
            this.dgvLignes.TabIndex = 1;
            // 
            // cbClients
            // 
            this.cbClients.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(78)))));
            this.cbClients.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbClients.ForeColor = System.Drawing.Color.White;
            this.cbClients.FormattingEnabled = true;
            this.cbClients.Location = new System.Drawing.Point(65, 221);
            this.cbClients.Name = "cbClients";
            this.cbClients.Size = new System.Drawing.Size(200, 21);
            this.cbClients.TabIndex = 2;
            // 
            // cbProduits
            // 
            this.cbProduits.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(78)))));
            this.cbProduits.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbProduits.ForeColor = System.Drawing.Color.White;
            this.cbProduits.FormattingEnabled = true;
            this.cbProduits.Location = new System.Drawing.Point(65, 256);
            this.cbProduits.Name = "cbProduits";
            this.cbProduits.Size = new System.Drawing.Size(280, 21);
            this.cbProduits.TabIndex = 3;
            // 
            // nudQuantite
            // 
            this.nudQuantite.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(78)))));
            this.nudQuantite.ForeColor = System.Drawing.Color.White;
            this.nudQuantite.Location = new System.Drawing.Point(395, 256);
            this.nudQuantite.Maximum = new decimal(new int[] {
            999,
            0,
            0,
            0});
            this.nudQuantite.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudQuantite.Name = "nudQuantite";
            this.nudQuantite.Size = new System.Drawing.Size(60, 20);
            this.nudQuantite.TabIndex = 4;
            this.nudQuantite.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnAjouterLigne
            // 
            this.btnAjouterLigne.BackColor = System.Drawing.Color.Firebrick;
            this.btnAjouterLigne.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAjouterLigne.ForeColor = System.Drawing.Color.White;
            this.btnAjouterLigne.Location = new System.Drawing.Point(470, 254);
            this.btnAjouterLigne.Name = "btnAjouterLigne";
            this.btnAjouterLigne.Size = new System.Drawing.Size(120, 26);
            this.btnAjouterLigne.TabIndex = 5;
            this.btnAjouterLigne.Text = "+ Ajouter produit";
            this.btnAjouterLigne.UseVisualStyleBackColor = false;
            this.btnAjouterLigne.Click += new System.EventHandler(this.btnAjouterLigne_Click);
            // 
            // btnValiderCommande
            // 
            this.btnValiderCommande.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnValiderCommande.Enabled = false;
            this.btnValiderCommande.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnValiderCommande.ForeColor = System.Drawing.Color.White;
            this.btnValiderCommande.Location = new System.Drawing.Point(8, 335);
            this.btnValiderCommande.Name = "btnValiderCommande";
            this.btnValiderCommande.Size = new System.Drawing.Size(140, 30);
            this.btnValiderCommande.TabIndex = 6;
            this.btnValiderCommande.Text = "✔ Valider commande";
            this.btnValiderCommande.UseVisualStyleBackColor = false;
            this.btnValiderCommande.Click += new System.EventHandler(this.btnValiderCommande_Click);
            // 
            // btnAnnuler
            // 
            this.btnAnnuler.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnAnnuler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnnuler.ForeColor = System.Drawing.Color.White;
            this.btnAnnuler.Location = new System.Drawing.Point(160, 335);
            this.btnAnnuler.Name = "btnAnnuler";
            this.btnAnnuler.Size = new System.Drawing.Size(120, 30);
            this.btnAnnuler.TabIndex = 7;
            this.btnAnnuler.Text = "✖ Annuler";
            this.btnAnnuler.UseVisualStyleBackColor = false;
            this.btnAnnuler.Click += new System.EventHandler(this.btnAnnuler_Click);
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.Red;
            this.lblTotal.Location = new System.Drawing.Point(8, 300);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(104, 21);
            this.lblTotal.TabIndex = 6;
            this.lblTotal.Text = "Total : 0,00 €";
            // 
            // lblClients
            // 
            this.lblClients.AutoSize = true;
            this.lblClients.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblClients.ForeColor = System.Drawing.Color.Firebrick;
            this.lblClients.Location = new System.Drawing.Point(8, 225);
            this.lblClients.Name = "lblClients";
            this.lblClients.Size = new System.Drawing.Size(45, 15);
            this.lblClients.TabIndex = 2;
            this.lblClients.Text = "Client :";
            // 
            // lblProduits
            // 
            this.lblProduits.AutoSize = true;
            this.lblProduits.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblProduits.ForeColor = System.Drawing.Color.Firebrick;
            this.lblProduits.Location = new System.Drawing.Point(8, 260);
            this.lblProduits.Name = "lblProduits";
            this.lblProduits.Size = new System.Drawing.Size(54, 15);
            this.lblProduits.TabIndex = 3;
            this.lblProduits.Text = "Produit :";
            // 
            // lblQuantite
            // 
            this.lblQuantite.AutoSize = true;
            this.lblQuantite.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblQuantite.ForeColor = System.Drawing.Color.Firebrick;
            this.lblQuantite.Location = new System.Drawing.Point(360, 260);
            this.lblQuantite.Name = "lblQuantite";
            this.lblQuantite.Size = new System.Drawing.Size(34, 15);
            this.lblQuantite.TabIndex = 4;
            this.lblQuantite.Text = "Qté :";
            // 
            // lblHistorique
            // 
            this.lblHistorique.AutoSize = true;
            this.lblHistorique.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblHistorique.ForeColor = System.Drawing.Color.Firebrick;
            this.lblHistorique.Location = new System.Drawing.Point(8, 8);
            this.lblHistorique.Name = "lblHistorique";
            this.lblHistorique.Size = new System.Drawing.Size(163, 15);
            this.lblHistorique.TabIndex = 0;
            this.lblHistorique.Text = "Historique des commandes :";
            // 
            // lblLignes
            // 
            this.lblLignes.AutoSize = true;
            this.lblLignes.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLignes.ForeColor = System.Drawing.Color.Firebrick;
            this.lblLignes.Location = new System.Drawing.Point(420, 8);
            this.lblLignes.Name = "lblLignes";
            this.lblLignes.Size = new System.Drawing.Size(142, 15);
            this.lblLignes.TabIndex = 1;
            this.lblLignes.Text = "Lignes de la commande :";
            // 
            // FrmCommande
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(22)))), ((int)(((byte)(35)))));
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
            this.Text = "🧾 Gestion des commandes";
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