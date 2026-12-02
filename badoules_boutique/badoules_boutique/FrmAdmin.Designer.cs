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
            this.lblLogin = new System.Windows.Forms.Label();
            this.lblValLogin = new System.Windows.Forms.Label();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblValEmail = new System.Windows.Forms.Label();
            this.lblAdmin = new System.Windows.Forms.Label();
            this.chkAdmin = new System.Windows.Forms.CheckBox();
            this.pnlEdition.SuspendLayout();
            this.SuspendLayout();
            //
            // lblLogin
            //
            this.lblLogin.AutoSize = true;
            this.lblLogin.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblLogin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(110)))), ((int)(((byte)(110)))));
            this.lblLogin.Location = new System.Drawing.Point(14, 44);
            this.lblLogin.Name = "lblLogin";
            this.lblLogin.TabIndex = 10;
            this.lblLogin.Text = "Login";
            //
            // lblValLogin
            //
            this.lblValLogin.AutoEllipsis = true;
            this.lblValLogin.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblValLogin.ForeColor = System.Drawing.Color.White;
            this.lblValLogin.Location = new System.Drawing.Point(14, 62);
            this.lblValLogin.Name = "lblValLogin";
            this.lblValLogin.Size = new System.Drawing.Size(307, 22);
            this.lblValLogin.TabIndex = 11;
            this.lblValLogin.Text = "—";
            this.lblValLogin.UseMnemonic = false;
            //
            // lblEmail
            //
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(110)))), ((int)(((byte)(110)))));
            this.lblEmail.Location = new System.Drawing.Point(14, 92);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.TabIndex = 12;
            this.lblEmail.Text = "E-mail";
            //
            // lblValEmail
            //
            this.lblValEmail.AutoEllipsis = true;
            this.lblValEmail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblValEmail.ForeColor = System.Drawing.Color.White;
            this.lblValEmail.Location = new System.Drawing.Point(14, 110);
            this.lblValEmail.Name = "lblValEmail";
            this.lblValEmail.Size = new System.Drawing.Size(307, 22);
            this.lblValEmail.TabIndex = 13;
            this.lblValEmail.Text = "—";
            this.lblValEmail.UseMnemonic = false;
            //
            // lblAdmin
            //
            this.lblAdmin.AutoSize = true;
            this.lblAdmin.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblAdmin.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(110)))), ((int)(((byte)(110)))));
            this.lblAdmin.Location = new System.Drawing.Point(14, 140);
            this.lblAdmin.Name = "lblAdmin";
            this.lblAdmin.TabIndex = 14;
            this.lblAdmin.Text = "Droits";
            //
            // chkAdmin
            //
            this.chkAdmin.BackColor = System.Drawing.Color.Transparent;
            this.chkAdmin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkAdmin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.chkAdmin.ForeColor = System.Drawing.Color.White;
            this.chkAdmin.Location = new System.Drawing.Point(14, 158);
            this.chkAdmin.Name = "chkAdmin";
            this.chkAdmin.Size = new System.Drawing.Size(307, 24);
            this.chkAdmin.TabIndex = 15;
            this.chkAdmin.Text = "Administrateur";
            this.chkAdmin.UseVisualStyleBackColor = false;
            //
            // pnlEdition
            //
            this.pnlEdition.Controls.Add(this.lblLogin);
            this.pnlEdition.Controls.Add(this.lblValLogin);
            this.pnlEdition.Controls.Add(this.lblEmail);
            this.pnlEdition.Controls.Add(this.lblValEmail);
            this.pnlEdition.Controls.Add(this.lblAdmin);
            this.pnlEdition.Controls.Add(this.chkAdmin);
            //
            // FrmAdmin
            //
            this.Name = "FrmAdmin";
            this.Text = "⚙ Administration des utilisateurs";
            this.pnlEdition.ResumeLayout(false);
            this.pnlEdition.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblLogin;
        private System.Windows.Forms.Label lblValLogin;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblValEmail;
        private System.Windows.Forms.Label lblAdmin;
        private System.Windows.Forms.CheckBox chkAdmin;
    }
}
