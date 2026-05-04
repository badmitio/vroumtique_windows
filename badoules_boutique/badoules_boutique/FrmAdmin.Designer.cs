namespace badoules_boutique
{
    partial class FrmAdmin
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvUtilisateurs = new System.Windows.Forms.DataGridView();
            this.pnlTitre = new System.Windows.Forms.Panel();
            this.lblTitre = new System.Windows.Forms.Label();
            this.lblSousTitre = new System.Windows.Forms.Label();
            this.pnlSaisie = new System.Windows.Forms.Panel();
            this.lblUser = new System.Windows.Forms.Label();
            this.cbUtilisateurs = new System.Windows.Forms.ComboBox();
            this.lblLogin = new System.Windows.Forms.Label();
            this.lblLoginValeur = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblEmailValeur = new System.Windows.Forms.Label();
            this.lblStatut = new System.Windows.Forms.Label();
            this.chkAdmin = new System.Windows.Forms.CheckBox();
            this.btnAppliquer = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUtilisateurs)).BeginInit();
            this.pnlTitre.SuspendLayout();
            this.pnlSaisie.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvUtilisateurs
            // 
            this.dgvUtilisateurs.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(45)))));
            this.dgvUtilisateurs.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(45)))));
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(160)))), ((int)(((byte)(80)))));
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvUtilisateurs.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dgvUtilisateurs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(38)))), ((int)(((byte)(58)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(160)))), ((int)(((byte)(80)))));
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvUtilisateurs.DefaultCellStyle = dataGridViewCellStyle8;
            this.dgvUtilisateurs.EnableHeadersVisualStyles = false;
            this.dgvUtilisateurs.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(85)))));
            this.dgvUtilisateurs.Location = new System.Drawing.Point(8, 68);
            this.dgvUtilisateurs.Name = "dgvUtilisateurs";
            this.dgvUtilisateurs.RowHeadersWidth = 40;
            this.dgvUtilisateurs.RowTemplate.Height = 26;
            this.dgvUtilisateurs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvUtilisateurs.Size = new System.Drawing.Size(760, 220);
            this.dgvUtilisateurs.TabIndex = 0;
            // 
            // pnlTitre
            // 
            this.pnlTitre.BackColor = System.Drawing.Color.Maroon;
            this.pnlTitre.Controls.Add(this.lblTitre);
            this.pnlTitre.Controls.Add(this.lblSousTitre);
            this.pnlTitre.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTitre.Location = new System.Drawing.Point(0, 0);
            this.pnlTitre.Name = "pnlTitre";
            this.pnlTitre.Size = new System.Drawing.Size(776, 60);
            this.pnlTitre.TabIndex = 0;
            // 
            // lblTitre
            // 
            this.lblTitre.AutoSize = true;
            this.lblTitre.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitre.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(160)))), ((int)(((byte)(80)))));
            this.lblTitre.Location = new System.Drawing.Point(12, 8);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new System.Drawing.Size(291, 25);
            this.lblTitre.TabIndex = 0;
            this.lblTitre.Text = "⚙  Gestion des administrateurs";
            // 
            // lblSousTitre
            // 
            this.lblSousTitre.AutoSize = true;
            this.lblSousTitre.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSousTitre.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(130)))), ((int)(((byte)(90)))));
            this.lblSousTitre.Location = new System.Drawing.Point(14, 36);
            this.lblSousTitre.Name = "lblSousTitre";
            this.lblSousTitre.Size = new System.Drawing.Size(318, 15);
            this.lblSousTitre.TabIndex = 1;
            this.lblSousTitre.Text = "Attribuez ou retirez les droits administrateur aux utilisateurs";
            // 
            // pnlSaisie
            // 
            this.pnlSaisie.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(38)))), ((int)(((byte)(58)))));
            this.pnlSaisie.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSaisie.Controls.Add(this.lblUser);
            this.pnlSaisie.Controls.Add(this.cbUtilisateurs);
            this.pnlSaisie.Controls.Add(this.lblLogin);
            this.pnlSaisie.Controls.Add(this.lblLoginValeur);
            this.pnlSaisie.Controls.Add(this.lblEmail);
            this.pnlSaisie.Controls.Add(this.lblEmailValeur);
            this.pnlSaisie.Controls.Add(this.lblStatut);
            this.pnlSaisie.Controls.Add(this.chkAdmin);
            this.pnlSaisie.Controls.Add(this.btnAppliquer);
            this.pnlSaisie.Location = new System.Drawing.Point(8, 296);
            this.pnlSaisie.Name = "pnlSaisie";
            this.pnlSaisie.Size = new System.Drawing.Size(760, 80);
            this.pnlSaisie.TabIndex = 1;
            // 
            // lblUser
            // 
            this.lblUser.AutoSize = true;
            this.lblUser.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblUser.ForeColor = System.Drawing.Color.Firebrick;
            this.lblUser.Location = new System.Drawing.Point(8, 12);
            this.lblUser.Name = "lblUser";
            this.lblUser.Size = new System.Drawing.Size(71, 15);
            this.lblUser.TabIndex = 0;
            this.lblUser.Text = "Utilisateur :";
            // 
            // cbUtilisateurs
            // 
            this.cbUtilisateurs.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(78)))));
            this.cbUtilisateurs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbUtilisateurs.ForeColor = System.Drawing.Color.White;
            this.cbUtilisateurs.FormattingEnabled = true;
            this.cbUtilisateurs.Location = new System.Drawing.Point(90, 8);
            this.cbUtilisateurs.Name = "cbUtilisateurs";
            this.cbUtilisateurs.Size = new System.Drawing.Size(160, 21);
            this.cbUtilisateurs.TabIndex = 1;
            this.cbUtilisateurs.SelectedIndexChanged += new System.EventHandler(this.cbUtilisateurs_SelectedIndexChanged);
            // 
            // lblLogin
            // 
            this.lblLogin.AutoSize = true;
            this.lblLogin.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLogin.ForeColor = System.Drawing.Color.Firebrick;
            this.lblLogin.Location = new System.Drawing.Point(270, 12);
            this.lblLogin.Name = "lblLogin";
            this.lblLogin.Size = new System.Drawing.Size(43, 15);
            this.lblLogin.TabIndex = 2;
            this.lblLogin.Text = "Login :";
            // 
            // lblLoginValeur
            // 
            this.lblLoginValeur.AutoSize = true;
            this.lblLoginValeur.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblLoginValeur.ForeColor = System.Drawing.Color.White;
            this.lblLoginValeur.Location = new System.Drawing.Point(315, 12);
            this.lblLoginValeur.Name = "lblLoginValeur";
            this.lblLoginValeur.Size = new System.Drawing.Size(19, 15);
            this.lblLoginValeur.TabIndex = 3;
            this.lblLoginValeur.Text = "—";
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEmail.ForeColor = System.Drawing.Color.Firebrick;
            this.lblEmail.Location = new System.Drawing.Point(400, 12);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(42, 15);
            this.lblEmail.TabIndex = 4;
            this.lblEmail.Text = "Email :";
            // 
            // lblEmailValeur
            // 
            this.lblEmailValeur.AutoSize = true;
            this.lblEmailValeur.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblEmailValeur.ForeColor = System.Drawing.Color.White;
            this.lblEmailValeur.Location = new System.Drawing.Point(445, 12);
            this.lblEmailValeur.Name = "lblEmailValeur";
            this.lblEmailValeur.Size = new System.Drawing.Size(19, 15);
            this.lblEmailValeur.TabIndex = 5;
            this.lblEmailValeur.Text = "—";
            // 
            // lblStatut
            // 
            this.lblStatut.AutoSize = true;
            this.lblStatut.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStatut.ForeColor = System.Drawing.Color.White;
            this.lblStatut.Location = new System.Drawing.Point(8, 46);
            this.lblStatut.Name = "lblStatut";
            this.lblStatut.Size = new System.Drawing.Size(19, 15);
            this.lblStatut.TabIndex = 6;
            this.lblStatut.Text = "—";
            // 
            // chkAdmin
            // 
            this.chkAdmin.BackColor = System.Drawing.Color.Transparent;
            this.chkAdmin.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.chkAdmin.ForeColor = System.Drawing.Color.Firebrick;
            this.chkAdmin.Location = new System.Drawing.Point(140, 44);
            this.chkAdmin.Name = "chkAdmin";
            this.chkAdmin.Size = new System.Drawing.Size(130, 22);
            this.chkAdmin.TabIndex = 7;
            this.chkAdmin.Text = "Administrateur";
            this.chkAdmin.UseVisualStyleBackColor = false;
            // 
            // btnAppliquer
            // 
            this.btnAppliquer.BackColor = System.Drawing.Color.Firebrick;
            this.btnAppliquer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAppliquer.FlatAppearance.BorderSize = 0;
            this.btnAppliquer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAppliquer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAppliquer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(20)))), ((int)(((byte)(5)))));
            this.btnAppliquer.Location = new System.Drawing.Point(620, 35);
            this.btnAppliquer.Name = "btnAppliquer";
            this.btnAppliquer.Size = new System.Drawing.Size(120, 30);
            this.btnAppliquer.TabIndex = 8;
            this.btnAppliquer.Text = "✔ Appliquer";
            this.btnAppliquer.UseVisualStyleBackColor = false;
            this.btnAppliquer.Click += new System.EventHandler(this.btnAppliquer_Click);
            // 
            // FrmAdmin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(22)))), ((int)(((byte)(35)))));
            this.ClientSize = new System.Drawing.Size(776, 390);
            this.Controls.Add(this.pnlTitre);
            this.Controls.Add(this.dgvUtilisateurs);
            this.Controls.Add(this.pnlSaisie);
            this.Name = "FrmAdmin";
            this.Text = "⚙ Administration";
            this.Load += new System.EventHandler(this.FrmAdmin_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUtilisateurs)).EndInit();
            this.pnlTitre.ResumeLayout(false);
            this.pnlTitre.PerformLayout();
            this.pnlSaisie.ResumeLayout(false);
            this.pnlSaisie.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvUtilisateurs;
        private System.Windows.Forms.Panel pnlTitre;
        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.Label lblSousTitre;
        private System.Windows.Forms.Panel pnlSaisie;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.ComboBox cbUtilisateurs;
        private System.Windows.Forms.Label lblLogin;
        private System.Windows.Forms.Label lblLoginValeur;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblEmailValeur;
        private System.Windows.Forms.Label lblStatut;
        private System.Windows.Forms.CheckBox chkAdmin;
        private System.Windows.Forms.Button btnAppliquer;
    }
}