namespace badoules_boutique
{
    partial class FrmInscription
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
            this.pnlCarte = new System.Windows.Forms.Panel();
            this.lblInscription = new System.Windows.Forms.Label();
            this.lblSous = new System.Windows.Forms.Label();
            this.lblLogin = new System.Windows.Forms.Label();
            this.txtLogin = new System.Windows.Forms.TextBox();
            this.lblPasse = new System.Windows.Forms.Label();
            this.txtPasse = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.btnInscrire = new System.Windows.Forms.Button();
            this.btnAnnuler = new System.Windows.Forms.Button();
            this.pnlCarte.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlCarte
            // 
            this.pnlCarte.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(38)))), ((int)(((byte)(58)))));
            this.pnlCarte.Controls.Add(this.lblInscription);
            this.pnlCarte.Controls.Add(this.lblSous);
            this.pnlCarte.Controls.Add(this.lblLogin);
            this.pnlCarte.Controls.Add(this.txtLogin);
            this.pnlCarte.Controls.Add(this.lblPasse);
            this.pnlCarte.Controls.Add(this.txtPasse);
            this.pnlCarte.Controls.Add(this.lblEmail);
            this.pnlCarte.Controls.Add(this.txtEmail);
            this.pnlCarte.Controls.Add(this.btnInscrire);
            this.pnlCarte.Controls.Add(this.btnAnnuler);
            this.pnlCarte.Location = new System.Drawing.Point(190, 35);
            this.pnlCarte.Name = "pnlCarte";
            this.pnlCarte.Size = new System.Drawing.Size(420, 460);
            this.pnlCarte.TabIndex = 0;
            // 
            // lblInscription
            // 
            this.lblInscription.AutoSize = true;
            this.lblInscription.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblInscription.ForeColor = System.Drawing.Color.White;
            this.lblInscription.Location = new System.Drawing.Point(95, 35);
            this.lblInscription.Name = "lblInscription";
            this.lblInscription.Size = new System.Drawing.Size(230, 37);
            this.lblInscription.TabIndex = 0;
            this.lblInscription.Text = "Créer un compte";
            // 
            // lblSous
            // 
            this.lblSous.AutoSize = true;
            this.lblSous.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSous.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(190)))));
            this.lblSous.Location = new System.Drawing.Point(118, 75);
            this.lblSous.Name = "lblSous";
            this.lblSous.Size = new System.Drawing.Size(160, 15);
            this.lblSous.TabIndex = 1;
            this.lblSous.Text = "Rejoignez Badoules Boutique";
            // 
            // lblLogin
            // 
            this.lblLogin.AutoSize = true;
            this.lblLogin.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLogin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(170)))), ((int)(((byte)(255)))));
            this.lblLogin.Location = new System.Drawing.Point(40, 118);
            this.lblLogin.Name = "lblLogin";
            this.lblLogin.Size = new System.Drawing.Size(37, 15);
            this.lblLogin.TabIndex = 2;
            this.lblLogin.Text = "Login";
            // 
            // txtLogin
            // 
            this.txtLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(78)))));
            this.txtLogin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLogin.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtLogin.ForeColor = System.Drawing.Color.White;
            this.txtLogin.Location = new System.Drawing.Point(40, 140);
            this.txtLogin.Name = "txtLogin";
            this.txtLogin.Size = new System.Drawing.Size(340, 25);
            this.txtLogin.TabIndex = 3;
            this.txtLogin.Text = "Choisissez un identifiant...";
            this.txtLogin.TextChanged += new System.EventHandler(this.txtLogin_TextChanged);
            // 
            // lblPasse
            // 
            this.lblPasse.AutoSize = true;
            this.lblPasse.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPasse.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(170)))), ((int)(((byte)(255)))));
            this.lblPasse.Location = new System.Drawing.Point(40, 188);
            this.lblPasse.Name = "lblPasse";
            this.lblPasse.Size = new System.Drawing.Size(80, 15);
            this.lblPasse.TabIndex = 4;
            this.lblPasse.Text = "Mot de passe";
            // 
            // txtPasse
            // 
            this.txtPasse.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(78)))));
            this.txtPasse.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPasse.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPasse.ForeColor = System.Drawing.Color.White;
            this.txtPasse.Location = new System.Drawing.Point(40, 210);
            this.txtPasse.Name = "txtPasse";
            this.txtPasse.Size = new System.Drawing.Size(340, 25);
            this.txtPasse.TabIndex = 5;
            this.txtPasse.Text = "Choisissez un mot de passe...";
            this.txtPasse.TextChanged += new System.EventHandler(this.txtPasse_TextChanged);
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(170)))), ((int)(((byte)(255)))));
            this.lblEmail.Location = new System.Drawing.Point(40, 258);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(36, 15);
            this.lblEmail.TabIndex = 6;
            this.lblEmail.Text = "Email";
            // 
            // txtEmail
            // 
            this.txtEmail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(78)))));
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtEmail.ForeColor = System.Drawing.Color.White;
            this.txtEmail.Location = new System.Drawing.Point(40, 280);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(340, 25);
            this.txtEmail.TabIndex = 7;
            this.txtEmail.Text = "...@sio.net";
            this.txtEmail.TextChanged += new System.EventHandler(this.txtEmail_TextChanged);
            // 
            // btnInscrire
            // 
            this.btnInscrire.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(99)))), ((int)(((byte)(255)))));
            this.btnInscrire.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInscrire.FlatAppearance.BorderSize = 0;
            this.btnInscrire.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInscrire.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnInscrire.ForeColor = System.Drawing.Color.White;
            this.btnInscrire.Location = new System.Drawing.Point(40, 335);
            this.btnInscrire.Name = "btnInscrire";
            this.btnInscrire.Size = new System.Drawing.Size(340, 38);
            this.btnInscrire.TabIndex = 8;
            this.btnInscrire.Text = "Créer mon compte →";
            this.btnInscrire.UseVisualStyleBackColor = false;
            this.btnInscrire.Click += new System.EventHandler(this.btnInscrire_Click);
            // 
            // btnAnnuler
            // 
            this.btnAnnuler.BackColor = System.Drawing.Color.Transparent;
            this.btnAnnuler.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAnnuler.FlatAppearance.BorderSize = 0;
            this.btnAnnuler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnnuler.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnAnnuler.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(160)))), ((int)(((byte)(190)))));
            this.btnAnnuler.Location = new System.Drawing.Point(100, 390);
            this.btnAnnuler.Name = "btnAnnuler";
            this.btnAnnuler.Size = new System.Drawing.Size(220, 30);
            this.btnAnnuler.TabIndex = 9;
            this.btnAnnuler.Text = "← Retour à la connexion";
            this.btnAnnuler.UseVisualStyleBackColor = false;
            this.btnAnnuler.Click += new System.EventHandler(this.btnAnnuler_Click);
            // 
            // FrmInscription
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(22)))), ((int)(((byte)(35)))));
            this.ClientSize = new System.Drawing.Size(800, 530);
            this.Controls.Add(this.pnlCarte);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmInscription";
            this.Text = "Inscription — Badoules Boutique";
            this.Load += new System.EventHandler(this.Inscription_Load);
            this.pnlCarte.ResumeLayout(false);
            this.pnlCarte.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlCarte;
        private System.Windows.Forms.Label lblInscription;
        private System.Windows.Forms.Label lblSous;
        private System.Windows.Forms.Label lblLogin;
        private System.Windows.Forms.TextBox txtLogin;
        private System.Windows.Forms.Label lblPasse;
        private System.Windows.Forms.TextBox txtPasse;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Button btnInscrire;
        private System.Windows.Forms.Button btnAnnuler;
    }
}