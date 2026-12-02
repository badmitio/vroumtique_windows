namespace badoules_boutique
{
    partial class FrmGestionBase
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
            this.lblTitre = new System.Windows.Forms.Label();
            this.txtRecherche = new System.Windows.Forms.TextBox();
            this.dgvListe = new System.Windows.Forms.DataGridView();
            this.pnlEdition = new System.Windows.Forms.Panel();
            this.lblFiche = new System.Windows.Forms.Label();
            this.lblEtat = new System.Windows.Forms.Label();
            this.btnEnregistrer = new System.Windows.Forms.Button();
            this.btnNouveau = new System.Windows.Forms.Button();
            this.btnSupprimer = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListe)).BeginInit();
            this.pnlEdition.SuspendLayout();
            this.SuspendLayout();
            //
            // lblTitre
            //
            this.lblTitre.AutoSize = true;
            this.lblTitre.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitre.ForeColor = System.Drawing.Color.White;
            this.lblTitre.Location = new System.Drawing.Point(10, 10);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.TabIndex = 0;
            this.lblTitre.Text = "Gestion";
            this.lblTitre.UseMnemonic = false;
            //
            // txtRecherche
            //
            this.txtRecherche.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(78)))));
            this.txtRecherche.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRecherche.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtRecherche.ForeColor = System.Drawing.Color.White;
            this.txtRecherche.Location = new System.Drawing.Point(540, 14);
            this.txtRecherche.Name = "txtRecherche";
            this.txtRecherche.Size = new System.Drawing.Size(240, 25);
            this.txtRecherche.TabIndex = 1;
            this.txtRecherche.TextChanged += new System.EventHandler(this.txtRecherche_TextChanged);
            //
            // dgvListe
            //
            this.dgvListe.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvListe.Location = new System.Drawing.Point(10, 52);
            this.dgvListe.Name = "dgvListe";
            this.dgvListe.Size = new System.Drawing.Size(770, 548);
            this.dgvListe.TabIndex = 2;
            this.dgvListe.SelectionChanged += new System.EventHandler(this.dgvListe_SelectionChanged);
            //
            // pnlEdition
            //
            this.pnlEdition.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlEdition.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(45)))));
            this.pnlEdition.Controls.Add(this.lblFiche);
            this.pnlEdition.Controls.Add(this.lblEtat);
            this.pnlEdition.Controls.Add(this.btnEnregistrer);
            this.pnlEdition.Controls.Add(this.btnNouveau);
            this.pnlEdition.Controls.Add(this.btnSupprimer);
            this.pnlEdition.Location = new System.Drawing.Point(795, 52);
            this.pnlEdition.Name = "pnlEdition";
            this.pnlEdition.Size = new System.Drawing.Size(335, 548);
            this.pnlEdition.TabIndex = 3;
            //
            // lblFiche
            //
            this.lblFiche.AutoEllipsis = true;
            this.lblFiche.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblFiche.ForeColor = System.Drawing.Color.White;
            this.lblFiche.Location = new System.Drawing.Point(14, 12);
            this.lblFiche.Name = "lblFiche";
            this.lblFiche.Size = new System.Drawing.Size(307, 24);
            this.lblFiche.TabIndex = 0;
            this.lblFiche.UseMnemonic = false;
            //
            // lblEtat
            //
            this.lblEtat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblEtat.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblEtat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(220)))), ((int)(((byte)(180)))));
            this.lblEtat.Location = new System.Drawing.Point(14, 396);
            this.lblEtat.Name = "lblEtat";
            this.lblEtat.Size = new System.Drawing.Size(307, 44);
            this.lblEtat.TabIndex = 1;
            this.lblEtat.UseMnemonic = false;
            //
            // btnEnregistrer
            //
            this.btnEnregistrer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnEnregistrer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnEnregistrer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEnregistrer.FlatAppearance.BorderSize = 0;
            this.btnEnregistrer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnregistrer.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnEnregistrer.ForeColor = System.Drawing.Color.White;
            this.btnEnregistrer.Location = new System.Drawing.Point(14, 448);
            this.btnEnregistrer.Name = "btnEnregistrer";
            this.btnEnregistrer.Size = new System.Drawing.Size(307, 36);
            this.btnEnregistrer.TabIndex = 2;
            this.btnEnregistrer.Text = "💾 Enregistrer";
            this.btnEnregistrer.UseVisualStyleBackColor = false;
            this.btnEnregistrer.Click += new System.EventHandler(this.btnEnregistrer_Click);
            //
            // btnNouveau
            //
            this.btnNouveau.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnNouveau.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(105)))), ((int)(((byte)(99)))), ((int)(((byte)(255)))));
            this.btnNouveau.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNouveau.FlatAppearance.BorderSize = 0;
            this.btnNouveau.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNouveau.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnNouveau.ForeColor = System.Drawing.Color.White;
            this.btnNouveau.Location = new System.Drawing.Point(14, 492);
            this.btnNouveau.Name = "btnNouveau";
            this.btnNouveau.Size = new System.Drawing.Size(148, 36);
            this.btnNouveau.TabIndex = 3;
            this.btnNouveau.Text = "+ Nouveau";
            this.btnNouveau.UseVisualStyleBackColor = false;
            this.btnNouveau.Click += new System.EventHandler(this.btnNouveau_Click);
            //
            // btnSupprimer
            //
            this.btnSupprimer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSupprimer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnSupprimer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSupprimer.FlatAppearance.BorderSize = 0;
            this.btnSupprimer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSupprimer.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSupprimer.ForeColor = System.Drawing.Color.White;
            this.btnSupprimer.Location = new System.Drawing.Point(173, 492);
            this.btnSupprimer.Name = "btnSupprimer";
            this.btnSupprimer.Size = new System.Drawing.Size(148, 36);
            this.btnSupprimer.TabIndex = 4;
            this.btnSupprimer.Text = "🗑 Supprimer";
            this.btnSupprimer.UseVisualStyleBackColor = false;
            this.btnSupprimer.Click += new System.EventHandler(this.btnSupprimer_Click);
            //
            // FrmGestionBase
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(22)))), ((int)(((byte)(35)))));
            this.ClientSize = new System.Drawing.Size(1140, 610);
            this.Controls.Add(this.lblTitre);
            this.Controls.Add(this.txtRecherche);
            this.Controls.Add(this.dgvListe);
            this.Controls.Add(this.pnlEdition);
            this.Name = "FrmGestionBase";
            this.Text = "Gestion";
            this.Load += new System.EventHandler(this.FrmGestionBase_Load);
            this.Shown += new System.EventHandler(this.FrmGestionBase_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.dgvListe)).EndInit();
            this.pnlEdition.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        protected System.Windows.Forms.Label lblTitre;
        protected System.Windows.Forms.TextBox txtRecherche;
        protected System.Windows.Forms.DataGridView dgvListe;
        protected System.Windows.Forms.Panel pnlEdition;
        protected System.Windows.Forms.Label lblFiche;
        protected System.Windows.Forms.Label lblEtat;
        protected System.Windows.Forms.Button btnEnregistrer;
        protected System.Windows.Forms.Button btnNouveau;
        protected System.Windows.Forms.Button btnSupprimer;
    }
}
