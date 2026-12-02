namespace badoules_boutique
{
    partial class FrmListeEcurie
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
            this.lblNom = new System.Windows.Forms.Label();
            this.txtNom = new System.Windows.Forms.TextBox();
            this.lblLogo = new System.Windows.Forms.Label();
            this.txtLogo = new System.Windows.Forms.TextBox();
            this.pnlEdition.SuspendLayout();
            this.SuspendLayout();
            //
            // lblNom
            //
            this.lblNom.AutoSize = true;
            this.lblNom.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblNom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(110)))), ((int)(((byte)(110)))));
            this.lblNom.Location = new System.Drawing.Point(14, 44);
            this.lblNom.Name = "lblNom";
            this.lblNom.TabIndex = 10;
            this.lblNom.Text = "Nom";
            //
            // txtNom
            //
            this.txtNom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(78)))));
            this.txtNom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNom.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNom.ForeColor = System.Drawing.Color.White;
            this.txtNom.Location = new System.Drawing.Point(14, 62);
            this.txtNom.MaxLength = 100;
            this.txtNom.Name = "txtNom";
            this.txtNom.Size = new System.Drawing.Size(307, 25);
            this.txtNom.TabIndex = 11;
            //
            // lblLogo
            //
            this.lblLogo.AutoSize = true;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(110)))), ((int)(((byte)(110)))));
            this.lblLogo.Location = new System.Drawing.Point(14, 92);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.TabIndex = 12;
            this.lblLogo.Text = "Logo (adresse web)";
            //
            // txtLogo
            //
            this.txtLogo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(78)))));
            this.txtLogo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLogo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtLogo.ForeColor = System.Drawing.Color.White;
            this.txtLogo.Location = new System.Drawing.Point(14, 110);
            this.txtLogo.MaxLength = 255;
            this.txtLogo.Name = "txtLogo";
            this.txtLogo.Size = new System.Drawing.Size(307, 25);
            this.txtLogo.TabIndex = 13;
            //
            // pnlEdition
            //
            this.pnlEdition.Controls.Add(this.lblNom);
            this.pnlEdition.Controls.Add(this.txtNom);
            this.pnlEdition.Controls.Add(this.lblLogo);
            this.pnlEdition.Controls.Add(this.txtLogo);
            //
            // FrmListeEcurie
            //
            this.Name = "FrmListeEcurie";
            this.Text = "🐎 Gestion des écuries";
            this.pnlEdition.ResumeLayout(false);
            this.pnlEdition.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblNom;
        private System.Windows.Forms.TextBox txtNom;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.TextBox txtLogo;
    }
}
