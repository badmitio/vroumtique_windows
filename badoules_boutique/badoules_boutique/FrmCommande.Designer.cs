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
            this.lblRechercheClient = new System.Windows.Forms.Label();
            this.txtRechercheClient = new System.Windows.Forms.TextBox();
            this.lstClients = new System.Windows.Forms.ListBox();
            this.lblInfoClient = new System.Windows.Forms.Label();
            this.lblHistorique = new System.Windows.Forms.Label();
            this.lblRechercheCommande = new System.Windows.Forms.Label();
            this.txtRechercheCommande = new System.Windows.Forms.TextBox();
            this.btnNouvelleCommande = new System.Windows.Forms.Button();
            this.dgvCommandes = new System.Windows.Forms.DataGridView();
            this.lblTitreCommande = new System.Windows.Forms.Label();
            this.lblClientCommande = new System.Windows.Forms.Label();
            this.cbClientCommande = new System.Windows.Forms.ComboBox();
            this.lblDateCommande = new System.Windows.Forms.Label();
            this.dtpDateCommande = new System.Windows.Forms.DateTimePicker();
            this.btnEnregistrerCommande = new System.Windows.Forms.Button();
            this.btnSupprimerCommande = new System.Windows.Forms.Button();
            this.btnPdf = new System.Windows.Forms.Button();
            this.lblLignes = new System.Windows.Forms.Label();
            this.dgvLignes = new System.Windows.Forms.DataGridView();
            this.lblProduit = new System.Windows.Forms.Label();
            this.cbProduit = new System.Windows.Forms.ComboBox();
            this.lblQuantite = new System.Windows.Forms.Label();
            this.nudQuantite = new System.Windows.Forms.NumericUpDown();
            this.btnAjouterLigne = new System.Windows.Forms.Button();
            this.btnModifierLigne = new System.Windows.Forms.Button();
            this.btnSupprimerLigne = new System.Windows.Forms.Button();
            this.lblEtat = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCommandes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLignes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantite)).BeginInit();
            this.SuspendLayout();
            //
            // lblRechercheClient
            //
            this.lblRechercheClient.AutoSize = true;
            this.lblRechercheClient.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRechercheClient.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(110)))), ((int)(((byte)(110)))));
            this.lblRechercheClient.Location = new System.Drawing.Point(10, 10);
            this.lblRechercheClient.Name = "lblRechercheClient";
            this.lblRechercheClient.TabIndex = 0;
            this.lblRechercheClient.Text = "🔍 Rechercher un client :";
            //
            // txtRechercheClient
            //
            this.txtRechercheClient.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(78)))));
            this.txtRechercheClient.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRechercheClient.ForeColor = System.Drawing.Color.White;
            this.txtRechercheClient.Location = new System.Drawing.Point(10, 32);
            this.txtRechercheClient.Name = "txtRechercheClient";
            this.txtRechercheClient.Size = new System.Drawing.Size(250, 20);
            this.txtRechercheClient.TabIndex = 1;
            this.txtRechercheClient.TextChanged += new System.EventHandler(this.txtRechercheClient_TextChanged);
            //
            // lstClients
            //
            this.lstClients.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.lstClients.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(45)))));
            this.lstClients.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstClients.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lstClients.ForeColor = System.Drawing.Color.White;
            this.lstClients.IntegralHeight = false;
            this.lstClients.ItemHeight = 17;
            this.lstClients.Location = new System.Drawing.Point(10, 60);
            this.lstClients.Name = "lstClients";
            this.lstClients.Size = new System.Drawing.Size(250, 380);
            this.lstClients.TabIndex = 2;
            this.lstClients.SelectedIndexChanged += new System.EventHandler(this.lstClients_SelectedIndexChanged);
            //
            // lblInfoClient
            //
            this.lblInfoClient.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblInfoClient.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(45)))));
            this.lblInfoClient.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblInfoClient.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblInfoClient.ForeColor = System.Drawing.Color.White;
            this.lblInfoClient.Location = new System.Drawing.Point(10, 450);
            this.lblInfoClient.Name = "lblInfoClient";
            this.lblInfoClient.Padding = new System.Windows.Forms.Padding(6);
            this.lblInfoClient.Size = new System.Drawing.Size(250, 140);
            this.lblInfoClient.TabIndex = 3;
            this.lblInfoClient.UseMnemonic = false;
            //
            // lblHistorique
            //
            this.lblHistorique.AutoEllipsis = true;
            this.lblHistorique.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblHistorique.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(110)))), ((int)(((byte)(110)))));
            this.lblHistorique.Location = new System.Drawing.Point(275, 10);
            this.lblHistorique.Name = "lblHistorique";
            this.lblHistorique.Size = new System.Drawing.Size(290, 22);
            this.lblHistorique.TabIndex = 4;
            this.lblHistorique.Text = "Toutes les commandes";
            this.lblHistorique.UseMnemonic = false;
            //
            // lblRechercheCommande
            //
            this.lblRechercheCommande.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblRechercheCommande.AutoSize = true;
            this.lblRechercheCommande.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRechercheCommande.ForeColor = System.Drawing.Color.White;
            this.lblRechercheCommande.Location = new System.Drawing.Point(570, 12);
            this.lblRechercheCommande.Name = "lblRechercheCommande";
            this.lblRechercheCommande.TabIndex = 5;
            this.lblRechercheCommande.Text = "🔍 N°, date, client ou produit :";
            //
            // txtRechercheCommande
            //
            this.txtRechercheCommande.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.txtRechercheCommande.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(78)))));
            this.txtRechercheCommande.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRechercheCommande.ForeColor = System.Drawing.Color.White;
            this.txtRechercheCommande.Location = new System.Drawing.Point(760, 11);
            this.txtRechercheCommande.Name = "txtRechercheCommande";
            this.txtRechercheCommande.Size = new System.Drawing.Size(200, 20);
            this.txtRechercheCommande.TabIndex = 6;
            this.txtRechercheCommande.TextChanged += new System.EventHandler(this.txtRechercheCommande_TextChanged);
            //
            // btnNouvelleCommande
            //
            this.btnNouvelleCommande.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNouvelleCommande.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnNouvelleCommande.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNouvelleCommande.ForeColor = System.Drawing.Color.White;
            this.btnNouvelleCommande.Location = new System.Drawing.Point(975, 7);
            this.btnNouvelleCommande.Name = "btnNouvelleCommande";
            this.btnNouvelleCommande.Size = new System.Drawing.Size(155, 28);
            this.btnNouvelleCommande.TabIndex = 7;
            this.btnNouvelleCommande.Text = "+ Nouvelle commande";
            this.btnNouvelleCommande.UseVisualStyleBackColor = false;
            this.btnNouvelleCommande.Click += new System.EventHandler(this.btnNouvelleCommande_Click);
            //
            // dgvCommandes
            //
            this.dgvCommandes.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCommandes.Location = new System.Drawing.Point(275, 40);
            this.dgvCommandes.Name = "dgvCommandes";
            this.dgvCommandes.Size = new System.Drawing.Size(855, 185);
            this.dgvCommandes.TabIndex = 8;
            this.dgvCommandes.SelectionChanged += new System.EventHandler(this.dgvCommandes_SelectionChanged);
            //
            // lblTitreCommande
            //
            this.lblTitreCommande.AutoSize = true;
            this.lblTitreCommande.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTitreCommande.ForeColor = System.Drawing.Color.White;
            this.lblTitreCommande.Location = new System.Drawing.Point(275, 234);
            this.lblTitreCommande.Name = "lblTitreCommande";
            this.lblTitreCommande.TabIndex = 9;
            this.lblTitreCommande.Text = "Aucune commande sélectionnée";
            this.lblTitreCommande.UseMnemonic = false;
            //
            // lblClientCommande
            //
            this.lblClientCommande.AutoSize = true;
            this.lblClientCommande.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblClientCommande.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(110)))), ((int)(((byte)(110)))));
            this.lblClientCommande.Location = new System.Drawing.Point(275, 268);
            this.lblClientCommande.Name = "lblClientCommande";
            this.lblClientCommande.TabIndex = 10;
            this.lblClientCommande.Text = "Client :";
            //
            // cbClientCommande
            //
            this.cbClientCommande.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cbClientCommande.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cbClientCommande.FormattingEnabled = true;
            this.cbClientCommande.Location = new System.Drawing.Point(328, 265);
            this.cbClientCommande.Name = "cbClientCommande";
            this.cbClientCommande.Size = new System.Drawing.Size(255, 21);
            this.cbClientCommande.TabIndex = 11;
            //
            // lblDateCommande
            //
            this.lblDateCommande.AutoSize = true;
            this.lblDateCommande.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDateCommande.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(110)))), ((int)(((byte)(110)))));
            this.lblDateCommande.Location = new System.Drawing.Point(593, 268);
            this.lblDateCommande.Name = "lblDateCommande";
            this.lblDateCommande.TabIndex = 12;
            this.lblDateCommande.Text = "Date :";
            //
            // dtpDateCommande
            //
            this.dtpDateCommande.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDateCommande.Location = new System.Drawing.Point(640, 265);
            this.dtpDateCommande.Name = "dtpDateCommande";
            this.dtpDateCommande.Size = new System.Drawing.Size(110, 20);
            this.dtpDateCommande.TabIndex = 13;
            //
            // btnEnregistrerCommande
            //
            this.btnEnregistrerCommande.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnEnregistrerCommande.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnregistrerCommande.ForeColor = System.Drawing.Color.White;
            this.btnEnregistrerCommande.Location = new System.Drawing.Point(760, 261);
            this.btnEnregistrerCommande.Name = "btnEnregistrerCommande";
            this.btnEnregistrerCommande.Size = new System.Drawing.Size(145, 28);
            this.btnEnregistrerCommande.TabIndex = 14;
            this.btnEnregistrerCommande.Text = "💾 Modifier commande";
            this.btnEnregistrerCommande.UseVisualStyleBackColor = false;
            this.btnEnregistrerCommande.Click += new System.EventHandler(this.btnEnregistrerCommande_Click);
            //
            // btnSupprimerCommande
            //
            this.btnSupprimerCommande.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnSupprimerCommande.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSupprimerCommande.ForeColor = System.Drawing.Color.White;
            this.btnSupprimerCommande.Location = new System.Drawing.Point(911, 261);
            this.btnSupprimerCommande.Name = "btnSupprimerCommande";
            this.btnSupprimerCommande.Size = new System.Drawing.Size(145, 28);
            this.btnSupprimerCommande.TabIndex = 15;
            this.btnSupprimerCommande.Text = "🗑 Supprimer commande";
            this.btnSupprimerCommande.UseVisualStyleBackColor = false;
            this.btnSupprimerCommande.Click += new System.EventHandler(this.btnSupprimerCommande_Click);
            //
            // btnPdf
            //
            this.btnPdf.BackColor = System.Drawing.Color.Firebrick;
            this.btnPdf.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPdf.ForeColor = System.Drawing.Color.White;
            this.btnPdf.Location = new System.Drawing.Point(1062, 261);
            this.btnPdf.Name = "btnPdf";
            this.btnPdf.Size = new System.Drawing.Size(68, 28);
            this.btnPdf.TabIndex = 16;
            this.btnPdf.Text = "📄 PDF";
            this.btnPdf.UseVisualStyleBackColor = false;
            this.btnPdf.Click += new System.EventHandler(this.btnPdf_Click);
            //
            // lblLignes
            //
            this.lblLignes.AutoSize = true;
            this.lblLignes.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLignes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(110)))), ((int)(((byte)(110)))));
            this.lblLignes.Location = new System.Drawing.Point(275, 300);
            this.lblLignes.Name = "lblLignes";
            this.lblLignes.TabIndex = 17;
            this.lblLignes.Text = "Détail de la commande (cliquez sur une ligne pour la modifier ou la supprimer) :";
            //
            // dgvLignes
            //
            this.dgvLignes.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvLignes.Location = new System.Drawing.Point(275, 322);
            this.dgvLignes.Name = "dgvLignes";
            this.dgvLignes.Size = new System.Drawing.Size(855, 185);
            this.dgvLignes.TabIndex = 18;
            this.dgvLignes.SelectionChanged += new System.EventHandler(this.dgvLignes_SelectionChanged);
            //
            // lblProduit
            //
            this.lblProduit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblProduit.AutoSize = true;
            this.lblProduit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblProduit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(110)))), ((int)(((byte)(110)))));
            this.lblProduit.Location = new System.Drawing.Point(275, 522);
            this.lblProduit.Name = "lblProduit";
            this.lblProduit.TabIndex = 19;
            this.lblProduit.Text = "Produit :";
            //
            // cbProduit
            //
            this.cbProduit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.cbProduit.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cbProduit.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cbProduit.FormattingEnabled = true;
            this.cbProduit.Location = new System.Drawing.Point(335, 519);
            this.cbProduit.Name = "cbProduit";
            this.cbProduit.Size = new System.Drawing.Size(300, 21);
            this.cbProduit.TabIndex = 20;
            //
            // lblQuantite
            //
            this.lblQuantite.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblQuantite.AutoSize = true;
            this.lblQuantite.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblQuantite.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(110)))), ((int)(((byte)(110)))));
            this.lblQuantite.Location = new System.Drawing.Point(645, 522);
            this.lblQuantite.Name = "lblQuantite";
            this.lblQuantite.TabIndex = 21;
            this.lblQuantite.Text = "Qté :";
            //
            // nudQuantite
            //
            this.nudQuantite.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.nudQuantite.Location = new System.Drawing.Point(685, 520);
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
            this.nudQuantite.TabIndex = 22;
            this.nudQuantite.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            //
            // btnAjouterLigne
            //
            this.btnAjouterLigne.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnAjouterLigne.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnAjouterLigne.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAjouterLigne.ForeColor = System.Drawing.Color.White;
            this.btnAjouterLigne.Location = new System.Drawing.Point(757, 516);
            this.btnAjouterLigne.Name = "btnAjouterLigne";
            this.btnAjouterLigne.Size = new System.Drawing.Size(115, 28);
            this.btnAjouterLigne.TabIndex = 23;
            this.btnAjouterLigne.Text = "+ Ajouter ligne";
            this.btnAjouterLigne.UseVisualStyleBackColor = false;
            this.btnAjouterLigne.Click += new System.EventHandler(this.btnAjouterLigne_Click);
            //
            // btnModifierLigne
            //
            this.btnModifierLigne.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnModifierLigne.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(105)))), ((int)(((byte)(99)))), ((int)(((byte)(255)))));
            this.btnModifierLigne.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModifierLigne.ForeColor = System.Drawing.Color.White;
            this.btnModifierLigne.Location = new System.Drawing.Point(879, 516);
            this.btnModifierLigne.Name = "btnModifierLigne";
            this.btnModifierLigne.Size = new System.Drawing.Size(115, 28);
            this.btnModifierLigne.TabIndex = 24;
            this.btnModifierLigne.Text = "✏ Modifier ligne";
            this.btnModifierLigne.UseVisualStyleBackColor = false;
            this.btnModifierLigne.Click += new System.EventHandler(this.btnModifierLigne_Click);
            //
            // btnSupprimerLigne
            //
            this.btnSupprimerLigne.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSupprimerLigne.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnSupprimerLigne.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSupprimerLigne.ForeColor = System.Drawing.Color.White;
            this.btnSupprimerLigne.Location = new System.Drawing.Point(1001, 516);
            this.btnSupprimerLigne.Name = "btnSupprimerLigne";
            this.btnSupprimerLigne.Size = new System.Drawing.Size(129, 28);
            this.btnSupprimerLigne.TabIndex = 25;
            this.btnSupprimerLigne.Text = "🗑 Supprimer ligne";
            this.btnSupprimerLigne.UseVisualStyleBackColor = false;
            this.btnSupprimerLigne.Click += new System.EventHandler(this.btnSupprimerLigne_Click);
            //
            // lblEtat
            //
            this.lblEtat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblEtat.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.lblEtat.ForeColor = System.Drawing.Color.Orange;
            this.lblEtat.Location = new System.Drawing.Point(275, 553);
            this.lblEtat.Name = "lblEtat";
            this.lblEtat.Size = new System.Drawing.Size(590, 37);
            this.lblEtat.TabIndex = 26;
            this.lblEtat.UseMnemonic = false;
            //
            // lblTotal
            //
            this.lblTotal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblTotal.Location = new System.Drawing.Point(870, 556);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(260, 30);
            this.lblTotal.TabIndex = 27;
            this.lblTotal.Text = "Total : 0,00 €";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // FrmCommande
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(22)))), ((int)(((byte)(35)))));
            this.ClientSize = new System.Drawing.Size(1140, 600);
            this.Controls.Add(this.lblRechercheClient);
            this.Controls.Add(this.txtRechercheClient);
            this.Controls.Add(this.lstClients);
            this.Controls.Add(this.lblInfoClient);
            this.Controls.Add(this.lblHistorique);
            this.Controls.Add(this.lblRechercheCommande);
            this.Controls.Add(this.txtRechercheCommande);
            this.Controls.Add(this.btnNouvelleCommande);
            this.Controls.Add(this.dgvCommandes);
            this.Controls.Add(this.lblTitreCommande);
            this.Controls.Add(this.lblClientCommande);
            this.Controls.Add(this.cbClientCommande);
            this.Controls.Add(this.lblDateCommande);
            this.Controls.Add(this.dtpDateCommande);
            this.Controls.Add(this.btnEnregistrerCommande);
            this.Controls.Add(this.btnSupprimerCommande);
            this.Controls.Add(this.btnPdf);
            this.Controls.Add(this.lblLignes);
            this.Controls.Add(this.dgvLignes);
            this.Controls.Add(this.lblProduit);
            this.Controls.Add(this.cbProduit);
            this.Controls.Add(this.lblQuantite);
            this.Controls.Add(this.nudQuantite);
            this.Controls.Add(this.btnAjouterLigne);
            this.Controls.Add(this.btnModifierLigne);
            this.Controls.Add(this.btnSupprimerLigne);
            this.Controls.Add(this.lblEtat);
            this.Controls.Add(this.lblTotal);
            this.Name = "FrmCommande";
            this.Text = "🧾 Gestion des commandes";
            this.Load += new System.EventHandler(this.FrmCommande_Load);
            this.Shown += new System.EventHandler(this.FrmCommande_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCommandes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLignes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQuantite)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblRechercheClient;
        private System.Windows.Forms.TextBox txtRechercheClient;
        private System.Windows.Forms.ListBox lstClients;
        private System.Windows.Forms.Label lblInfoClient;
        private System.Windows.Forms.Label lblHistorique;
        private System.Windows.Forms.Label lblRechercheCommande;
        private System.Windows.Forms.TextBox txtRechercheCommande;
        private System.Windows.Forms.Button btnNouvelleCommande;
        private System.Windows.Forms.DataGridView dgvCommandes;
        private System.Windows.Forms.Label lblTitreCommande;
        private System.Windows.Forms.Label lblClientCommande;
        private System.Windows.Forms.ComboBox cbClientCommande;
        private System.Windows.Forms.Label lblDateCommande;
        private System.Windows.Forms.DateTimePicker dtpDateCommande;
        private System.Windows.Forms.Button btnEnregistrerCommande;
        private System.Windows.Forms.Button btnSupprimerCommande;
        private System.Windows.Forms.Button btnPdf;
        private System.Windows.Forms.Label lblLignes;
        private System.Windows.Forms.DataGridView dgvLignes;
        private System.Windows.Forms.Label lblProduit;
        private System.Windows.Forms.ComboBox cbProduit;
        private System.Windows.Forms.Label lblQuantite;
        private System.Windows.Forms.NumericUpDown nudQuantite;
        private System.Windows.Forms.Button btnAjouterLigne;
        private System.Windows.Forms.Button btnModifierLigne;
        private System.Windows.Forms.Button btnSupprimerLigne;
        private System.Windows.Forms.Label lblEtat;
        private System.Windows.Forms.Label lblTotal;
    }
}
