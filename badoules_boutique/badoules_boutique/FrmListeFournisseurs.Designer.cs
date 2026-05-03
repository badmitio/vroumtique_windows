namespace badoules_boutique
{
    partial class FrmListeFournisseurs
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvListeFournisseur = new System.Windows.Forms.DataGridView();
            this.pnlRecherche = new System.Windows.Forms.Panel();
            this.lblRecherche = new System.Windows.Forms.Label();
            this.txtRecherche = new System.Windows.Forms.TextBox();
            this.pnlSaisie = new System.Windows.Forms.Panel();
            this.Fournisseur = new System.Windows.Forms.Label();
            this.cbFournisseur = new System.Windows.Forms.ComboBox();
            this.lblNom = new System.Windows.Forms.Label();
            this.txtNom = new System.Windows.Forms.TextBox();
            this.lblRue = new System.Windows.Forms.Label();
            this.txtRue = new System.Windows.Forms.TextBox();
            this.lblCP = new System.Windows.Forms.Label();
            this.txtCP = new System.Windows.Forms.TextBox();
            this.lblVille = new System.Windows.Forms.Label();
            this.txtVille = new System.Windows.Forms.TextBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtTel = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.pnlBoutons = new System.Windows.Forms.Panel();
            this.btnAjouter = new System.Windows.Forms.Button();
            this.btnModifier = new System.Windows.Forms.Button();
            this.btnSupprimer = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListeFournisseur)).BeginInit();
            this.pnlRecherche.SuspendLayout();
            this.pnlSaisie.SuspendLayout();
            this.pnlBoutons.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvListeFournisseur
            // 
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.dgvListeFournisseur.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvListeFournisseur.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(45)))));
            this.dgvListeFournisseur.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(45)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.Firebrick;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvListeFournisseur.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvListeFournisseur.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(38)))), ((int)(((byte)(58)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(99)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvListeFournisseur.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvListeFournisseur.EnableHeadersVisualStyles = false;
            this.dgvListeFournisseur.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(85)))));
            this.dgvListeFournisseur.Location = new System.Drawing.Point(8, 46);
            this.dgvListeFournisseur.Name = "dgvListeFournisseur";
            this.dgvListeFournisseur.RowHeadersWidth = 40;
            this.dgvListeFournisseur.RowTemplate.Height = 26;
            this.dgvListeFournisseur.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvListeFournisseur.Size = new System.Drawing.Size(968, 220);
            this.dgvListeFournisseur.TabIndex = 0;
            // 
            // pnlRecherche
            // 
            this.pnlRecherche.BackColor = System.Drawing.Color.Firebrick;
            this.pnlRecherche.Controls.Add(this.lblRecherche);
            this.pnlRecherche.Controls.Add(this.txtRecherche);
            this.pnlRecherche.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlRecherche.Location = new System.Drawing.Point(0, 0);
            this.pnlRecherche.Name = "pnlRecherche";
            this.pnlRecherche.Size = new System.Drawing.Size(1057, 38);
            this.pnlRecherche.TabIndex = 0;
            // 
            // lblRecherche
            // 
            this.lblRecherche.AutoSize = true;
            this.lblRecherche.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRecherche.ForeColor = System.Drawing.Color.White;
            this.lblRecherche.Location = new System.Drawing.Point(10, 10);
            this.lblRecherche.Name = "lblRecherche";
            this.lblRecherche.Size = new System.Drawing.Size(89, 15);
            this.lblRecherche.TabIndex = 0;
            this.lblRecherche.Text = "🔍 Recherche :";
            // 
            // txtRecherche
            // 
            this.txtRecherche.Location = new System.Drawing.Point(105, 7);
            this.txtRecherche.Name = "txtRecherche";
            this.txtRecherche.Size = new System.Drawing.Size(220, 20);
            this.txtRecherche.TabIndex = 1;
            this.txtRecherche.Text = "Nom ou ville...";
            this.txtRecherche.TextChanged += new System.EventHandler(this.txtRecherche_TextChanged);
            // 
            // pnlSaisie
            // 
            this.pnlSaisie.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(38)))), ((int)(((byte)(58)))));
            this.pnlSaisie.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSaisie.Controls.Add(this.Fournisseur);
            this.pnlSaisie.Controls.Add(this.cbFournisseur);
            this.pnlSaisie.Controls.Add(this.lblNom);
            this.pnlSaisie.Controls.Add(this.txtNom);
            this.pnlSaisie.Controls.Add(this.lblRue);
            this.pnlSaisie.Controls.Add(this.txtRue);
            this.pnlSaisie.Controls.Add(this.lblCP);
            this.pnlSaisie.Controls.Add(this.txtCP);
            this.pnlSaisie.Controls.Add(this.lblVille);
            this.pnlSaisie.Controls.Add(this.txtVille);
            this.pnlSaisie.Controls.Add(this.lblDescription);
            this.pnlSaisie.Controls.Add(this.txtTel);
            this.pnlSaisie.Controls.Add(this.lblEmail);
            this.pnlSaisie.Controls.Add(this.txtEmail);
            this.pnlSaisie.Location = new System.Drawing.Point(8, 274);
            this.pnlSaisie.Name = "pnlSaisie";
            this.pnlSaisie.Size = new System.Drawing.Size(968, 75);
            this.pnlSaisie.TabIndex = 1;
            // 
            // Fournisseur
            // 
            this.Fournisseur.AutoSize = true;
            this.Fournisseur.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.Fournisseur.ForeColor = System.Drawing.Color.Firebrick;
            this.Fournisseur.Location = new System.Drawing.Point(5, 20);
            this.Fournisseur.Name = "Fournisseur";
            this.Fournisseur.Size = new System.Drawing.Size(77, 15);
            this.Fournisseur.TabIndex = 0;
            this.Fournisseur.Text = "Fournisseur :";
            // 
            // cbFournisseur
            // 
            this.cbFournisseur.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(78)))));
            this.cbFournisseur.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbFournisseur.ForeColor = System.Drawing.Color.White;
            this.cbFournisseur.FormattingEnabled = true;
            this.cbFournisseur.Location = new System.Drawing.Point(90, 16);
            this.cbFournisseur.Name = "cbFournisseur";
            this.cbFournisseur.Size = new System.Drawing.Size(130, 21);
            this.cbFournisseur.TabIndex = 1;
            this.cbFournisseur.SelectedIndexChanged += new System.EventHandler(this.cbFournisseur_SelectedIndexChanged);
            // 
            // lblNom
            // 
            this.lblNom.AutoSize = true;
            this.lblNom.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNom.ForeColor = System.Drawing.Color.Firebrick;
            this.lblNom.Location = new System.Drawing.Point(230, 20);
            this.lblNom.Name = "lblNom";
            this.lblNom.Size = new System.Drawing.Size(40, 15);
            this.lblNom.TabIndex = 2;
            this.lblNom.Text = "Nom :";
            // 
            // txtNom
            // 
            this.txtNom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(78)))));
            this.txtNom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNom.ForeColor = System.Drawing.Color.White;
            this.txtNom.Location = new System.Drawing.Point(276, 16);
            this.txtNom.Name = "txtNom";
            this.txtNom.Size = new System.Drawing.Size(110, 20);
            this.txtNom.TabIndex = 3;
            // 
            // lblRue
            // 
            this.lblRue.AutoSize = true;
            this.lblRue.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRue.ForeColor = System.Drawing.Color.Firebrick;
            this.lblRue.Location = new System.Drawing.Point(392, 18);
            this.lblRue.Name = "lblRue";
            this.lblRue.Size = new System.Drawing.Size(35, 15);
            this.lblRue.TabIndex = 4;
            this.lblRue.Text = "Rue :";
            // 
            // txtRue
            // 
            this.txtRue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(78)))));
            this.txtRue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRue.ForeColor = System.Drawing.Color.White;
            this.txtRue.Location = new System.Drawing.Point(433, 16);
            this.txtRue.Name = "txtRue";
            this.txtRue.Size = new System.Drawing.Size(211, 20);
            this.txtRue.TabIndex = 5;
            // 
            // lblCP
            // 
            this.lblCP.AutoSize = true;
            this.lblCP.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCP.ForeColor = System.Drawing.Color.Firebrick;
            this.lblCP.Location = new System.Drawing.Point(650, 19);
            this.lblCP.Name = "lblCP";
            this.lblCP.Size = new System.Drawing.Size(27, 15);
            this.lblCP.TabIndex = 6;
            this.lblCP.Text = "CP :";
            // 
            // txtCP
            // 
            this.txtCP.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(78)))));
            this.txtCP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCP.ForeColor = System.Drawing.Color.White;
            this.txtCP.Location = new System.Drawing.Point(683, 15);
            this.txtCP.Name = "txtCP";
            this.txtCP.Size = new System.Drawing.Size(60, 20);
            this.txtCP.TabIndex = 7;
            // 
            // lblVille
            // 
            this.lblVille.AutoSize = true;
            this.lblVille.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblVille.ForeColor = System.Drawing.Color.Firebrick;
            this.lblVille.Location = new System.Drawing.Point(749, 18);
            this.lblVille.Name = "lblVille";
            this.lblVille.Size = new System.Drawing.Size(37, 15);
            this.lblVille.TabIndex = 8;
            this.lblVille.Text = "Ville :";
            // 
            // txtVille
            // 
            this.txtVille.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(78)))));
            this.txtVille.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVille.ForeColor = System.Drawing.Color.White;
            this.txtVille.Location = new System.Drawing.Point(792, 15);
            this.txtVille.Name = "txtVille";
            this.txtVille.Size = new System.Drawing.Size(151, 20);
            this.txtVille.TabIndex = 9;
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDescription.ForeColor = System.Drawing.Color.Firebrick;
            this.lblDescription.Location = new System.Drawing.Point(5, 50);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(29, 15);
            this.lblDescription.TabIndex = 10;
            this.lblDescription.Text = "Tél :";
            // 
            // txtTel
            // 
            this.txtTel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(78)))));
            this.txtTel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTel.ForeColor = System.Drawing.Color.White;
            this.txtTel.Location = new System.Drawing.Point(40, 50);
            this.txtTel.Name = "txtTel";
            this.txtTel.Size = new System.Drawing.Size(110, 20);
            this.txtTel.TabIndex = 11;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEmail.ForeColor = System.Drawing.Color.Firebrick;
            this.lblEmail.Location = new System.Drawing.Point(170, 51);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(42, 15);
            this.lblEmail.TabIndex = 12;
            this.lblEmail.Text = "Email :";
            // 
            // txtEmail
            // 
            this.txtEmail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(78)))));
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.ForeColor = System.Drawing.Color.White;
            this.txtEmail.Location = new System.Drawing.Point(218, 50);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(245, 20);
            this.txtEmail.TabIndex = 13;
            // 
            // pnlBoutons
            // 
            this.pnlBoutons.Controls.Add(this.btnAjouter);
            this.pnlBoutons.Controls.Add(this.btnModifier);
            this.pnlBoutons.Controls.Add(this.btnSupprimer);
            this.pnlBoutons.Location = new System.Drawing.Point(13, 373);
            this.pnlBoutons.Name = "pnlBoutons";
            this.pnlBoutons.Size = new System.Drawing.Size(300, 35);
            this.pnlBoutons.TabIndex = 2;
            // 
            // btnAjouter
            // 
            this.btnAjouter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(99)))), ((int)(((byte)(255)))));
            this.btnAjouter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAjouter.ForeColor = System.Drawing.Color.White;
            this.btnAjouter.Location = new System.Drawing.Point(0, 4);
            this.btnAjouter.Name = "btnAjouter";
            this.btnAjouter.Size = new System.Drawing.Size(85, 26);
            this.btnAjouter.TabIndex = 0;
            this.btnAjouter.Text = "+  Ajouter";
            this.btnAjouter.UseVisualStyleBackColor = false;
            this.btnAjouter.Click += new System.EventHandler(this.btnAjouter_Click);
            // 
            // btnModifier
            // 
            this.btnModifier.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnModifier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModifier.ForeColor = System.Drawing.Color.White;
            this.btnModifier.Location = new System.Drawing.Point(95, 4);
            this.btnModifier.Name = "btnModifier";
            this.btnModifier.Size = new System.Drawing.Size(85, 26);
            this.btnModifier.TabIndex = 1;
            this.btnModifier.Text = "✏ Modifier";
            this.btnModifier.UseVisualStyleBackColor = false;
            this.btnModifier.Click += new System.EventHandler(this.btnModifier_Click);
            // 
            // btnSupprimer
            // 
            this.btnSupprimer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnSupprimer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSupprimer.ForeColor = System.Drawing.Color.White;
            this.btnSupprimer.Location = new System.Drawing.Point(190, 4);
            this.btnSupprimer.Name = "btnSupprimer";
            this.btnSupprimer.Size = new System.Drawing.Size(85, 26);
            this.btnSupprimer.TabIndex = 2;
            this.btnSupprimer.Text = "🗑 Supprimer";
            this.btnSupprimer.UseVisualStyleBackColor = false;
            this.btnSupprimer.Click += new System.EventHandler(this.btnSupprimer_Click);
            // 
            // FrmListeFournisseurs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(22)))), ((int)(((byte)(35)))));
            this.ClientSize = new System.Drawing.Size(1057, 446);
            this.Controls.Add(this.pnlRecherche);
            this.Controls.Add(this.dgvListeFournisseur);
            this.Controls.Add(this.pnlSaisie);
            this.Controls.Add(this.pnlBoutons);
            this.Name = "FrmListeFournisseurs";
            this.Text = "🏭 Gestion des fournisseurs";
            this.Load += new System.EventHandler(this.FrmListeFournisseurs_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvListeFournisseur)).EndInit();
            this.pnlRecherche.ResumeLayout(false);
            this.pnlRecherche.PerformLayout();
            this.pnlSaisie.ResumeLayout(false);
            this.pnlSaisie.PerformLayout();
            this.pnlBoutons.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvListeFournisseur;
        private System.Windows.Forms.Panel pnlRecherche;
        private System.Windows.Forms.Label lblRecherche;
        private System.Windows.Forms.TextBox txtRecherche;
        private System.Windows.Forms.Panel pnlSaisie;
        private System.Windows.Forms.Label Fournisseur;
        private System.Windows.Forms.ComboBox cbFournisseur;
        private System.Windows.Forms.Label lblNom;
        private System.Windows.Forms.TextBox txtNom;
        private System.Windows.Forms.Label lblRue;
        private System.Windows.Forms.TextBox txtRue;
        private System.Windows.Forms.Label lblCP;
        private System.Windows.Forms.TextBox txtCP;
        private System.Windows.Forms.Label lblVille;
        private System.Windows.Forms.TextBox txtVille;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtTel;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Panel pnlBoutons;
        private System.Windows.Forms.Button btnAjouter;
        private System.Windows.Forms.Button btnModifier;
        private System.Windows.Forms.Button btnSupprimer;
    }
}