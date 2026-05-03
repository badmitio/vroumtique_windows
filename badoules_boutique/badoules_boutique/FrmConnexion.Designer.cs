namespace badoules_boutique
{
    partial class FrmConnexion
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
            this.lblConnexion = new System.Windows.Forms.Label();
            this.lblSous = new System.Windows.Forms.Label();
            this.lblLogin = new System.Windows.Forms.Label();
            this.txtBoxLogin = new System.Windows.Forms.TextBox();
            this.lblPasse = new System.Windows.Forms.Label();
            this.txtBoxPasse = new System.Windows.Forms.TextBox();
            this.btnConnexion = new System.Windows.Forms.Button();
            this.btnAnnuler = new System.Windows.Forms.Button();
            this.btnInscrire = new System.Windows.Forms.Button();
            this.lblSeparateur = new System.Windows.Forms.Label();
            this.pnlCarte.SuspendLayout();
            this.SuspendLayout();

            // ── Carte centrale ─────────────────────────────────────────
            this.pnlCarte.BackColor = System.Drawing.Color.FromArgb(38, 38, 58);
            this.pnlCarte.Size = new System.Drawing.Size(420, 420);
            this.pnlCarte.Location = new System.Drawing.Point(190, 55);
            this.pnlCarte.Controls.Add(this.lblConnexion);
            this.pnlCarte.Controls.Add(this.lblSous);
            this.pnlCarte.Controls.Add(this.lblLogin);
            this.pnlCarte.Controls.Add(this.txtBoxLogin);
            this.pnlCarte.Controls.Add(this.lblPasse);
            this.pnlCarte.Controls.Add(this.txtBoxPasse);
            this.pnlCarte.Controls.Add(this.btnConnexion);
            this.pnlCarte.Controls.Add(this.btnAnnuler);
            this.pnlCarte.Controls.Add(this.lblSeparateur);
            this.pnlCarte.Controls.Add(this.btnInscrire);

            // ── Titre ──────────────────────────────────────────────────
            this.lblConnexion.Text = "Connexion";
            this.lblConnexion.Font = new System.Drawing.Font("Segoe UI", 22f, System.Drawing.FontStyle.Bold);
            this.lblConnexion.ForeColor = System.Drawing.Color.White;
            this.lblConnexion.AutoSize = true;
            this.lblConnexion.Location = new System.Drawing.Point(130, 35);

            this.lblSous.Text = "Accédez à votre espace boutique";
            this.lblSous.Font = new System.Drawing.Font("Segoe UI", 9f);
            this.lblSous.ForeColor = System.Drawing.Color.FromArgb(160, 160, 190);
            this.lblSous.AutoSize = true;
            this.lblSous.Location = new System.Drawing.Point(90, 78);

            // ── Login ──────────────────────────────────────────────────
            this.lblLogin.Text = "Login";
            this.lblLogin.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            this.lblLogin.ForeColor = System.Drawing.Color.FromArgb(180, 170, 255);
            this.lblLogin.AutoSize = true;
            this.lblLogin.Location = new System.Drawing.Point(40, 125);

            this.txtBoxLogin.Location = new System.Drawing.Point(40, 148);
            this.txtBoxLogin.Size = new System.Drawing.Size(340, 26);
            this.txtBoxLogin.Font = new System.Drawing.Font("Segoe UI", 10f);
            this.txtBoxLogin.BackColor = System.Drawing.Color.FromArgb(55, 55, 78);
            this.txtBoxLogin.ForeColor = System.Drawing.Color.White;
            this.txtBoxLogin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBoxLogin.Text = "Votre identifiant...";
            this.txtBoxLogin.Name = "txtBoxLogin";
            this.txtBoxLogin.TextChanged += new System.EventHandler(this.txtBoxLogin_TextChanged);

            // ── Mot de passe ───────────────────────────────────────────
            this.lblPasse.Text = "Mot de passe";
            this.lblPasse.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            this.lblPasse.ForeColor = System.Drawing.Color.FromArgb(180, 170, 255);
            this.lblPasse.AutoSize = true;
            this.lblPasse.Location = new System.Drawing.Point(40, 200);

            this.txtBoxPasse.Location = new System.Drawing.Point(40, 223);
            this.txtBoxPasse.Size = new System.Drawing.Size(340, 26);
            this.txtBoxPasse.Font = new System.Drawing.Font("Segoe UI", 10f);
            this.txtBoxPasse.BackColor = System.Drawing.Color.FromArgb(55, 55, 78);
            this.txtBoxPasse.ForeColor = System.Drawing.Color.White;
            this.txtBoxPasse.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBoxPasse.Text = "Votre mot de passe...";
            this.txtBoxPasse.Name = "txtBoxPasse";
            this.txtBoxPasse.TextChanged += new System.EventHandler(this.txtBoxPasse_TextChanged);

            // ── Bouton Connexion ───────────────────────────────────────
            this.btnConnexion.Text = "Se connecter →";
            this.btnConnexion.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
            this.btnConnexion.BackColor = System.Drawing.Color.FromArgb(108, 99, 255);
            this.btnConnexion.ForeColor = System.Drawing.Color.White;
            this.btnConnexion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConnexion.FlatAppearance.BorderSize = 0;
            this.btnConnexion.Location = new System.Drawing.Point(40, 285);
            this.btnConnexion.Size = new System.Drawing.Size(340, 38);
            this.btnConnexion.Name = "btnConnexion";
            this.btnConnexion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConnexion.Click += new System.EventHandler(this.btnConnexion_Click);

            // ── Séparateur ─────────────────────────────────────────────
            this.lblSeparateur.Text = "─────────  ou  ─────────";
            this.lblSeparateur.Font = new System.Drawing.Font("Segoe UI", 8f);
            this.lblSeparateur.ForeColor = System.Drawing.Color.FromArgb(100, 100, 130);
            this.lblSeparateur.AutoSize = true;
            this.lblSeparateur.Location = new System.Drawing.Point(80, 340);

            // ── Bouton S'inscrire ──────────────────────────────────────
            this.btnInscrire.Text = "Créer un compte";
            this.btnInscrire.Font = new System.Drawing.Font("Segoe UI", 9f);
            this.btnInscrire.BackColor = System.Drawing.Color.Transparent;
            this.btnInscrire.ForeColor = System.Drawing.Color.FromArgb(130, 220, 180);
            this.btnInscrire.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInscrire.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(130, 220, 180);
            this.btnInscrire.FlatAppearance.BorderSize = 1;
            this.btnInscrire.Location = new System.Drawing.Point(40, 362);
            this.btnInscrire.Size = new System.Drawing.Size(160, 34);
            this.btnInscrire.Name = "btnInscrire";
            this.btnInscrire.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnInscrire.Click += new System.EventHandler(this.btnInscrire_Click);

            // ── Bouton Annuler ─────────────────────────────────────────
            this.btnAnnuler.Text = "Annuler";
            this.btnAnnuler.Font = new System.Drawing.Font("Segoe UI", 9f);
            this.btnAnnuler.BackColor = System.Drawing.Color.Transparent;
            this.btnAnnuler.ForeColor = System.Drawing.Color.FromArgb(200, 80, 80);
            this.btnAnnuler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAnnuler.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 80, 80);
            this.btnAnnuler.FlatAppearance.BorderSize = 1;
            this.btnAnnuler.Location = new System.Drawing.Point(220, 362);
            this.btnAnnuler.Size = new System.Drawing.Size(160, 34);
            this.btnAnnuler.Name = "btnAnnuler";
            this.btnAnnuler.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAnnuler.Click += new System.EventHandler(this.btnAnnuler_Click);

            // ── FrmConnexion ───────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(22, 22, 35);
            this.ClientSize = new System.Drawing.Size(800, 530);
            this.Controls.Add(this.pnlCarte);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmConnexion";
            this.Text = "Connexion — Badoulès Boutique";
            this.Load += new System.EventHandler(this.FrmConnexion_Load);
            this.pnlCarte.ResumeLayout(false);
            this.pnlCarte.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlCarte;
        private System.Windows.Forms.Label lblConnexion;
        private System.Windows.Forms.Label lblSous;
        private System.Windows.Forms.Label lblLogin;
        private System.Windows.Forms.TextBox txtBoxLogin;
        private System.Windows.Forms.Label lblPasse;
        private System.Windows.Forms.TextBox txtBoxPasse;
        private System.Windows.Forms.Button btnConnexion;
        private System.Windows.Forms.Button btnAnnuler;
        private System.Windows.Forms.Button btnInscrire;
        private System.Windows.Forms.Label lblSeparateur;
    }
}