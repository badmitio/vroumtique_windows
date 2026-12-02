namespace badoules_boutique
{
    partial class FrmListeCategories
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
            this.lblLibelle = new System.Windows.Forms.Label();
            this.txtLibelle = new System.Windows.Forms.TextBox();
            this.pnlEdition.SuspendLayout();
            this.SuspendLayout();
            //
            // lblLibelle
            //
            this.lblLibelle.AutoSize = true;
            this.lblLibelle.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblLibelle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(110)))), ((int)(((byte)(110)))));
            this.lblLibelle.Location = new System.Drawing.Point(14, 44);
            this.lblLibelle.Name = "lblLibelle";
            this.lblLibelle.TabIndex = 10;
            this.lblLibelle.Text = "Libellé";
            //
            // txtLibelle
            //
            this.txtLibelle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(55)))), ((int)(((byte)(78)))));
            this.txtLibelle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLibelle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtLibelle.ForeColor = System.Drawing.Color.White;
            this.txtLibelle.Location = new System.Drawing.Point(14, 62);
            this.txtLibelle.MaxLength = 20;
            this.txtLibelle.Name = "txtLibelle";
            this.txtLibelle.Size = new System.Drawing.Size(307, 25);
            this.txtLibelle.TabIndex = 11;
            //
            // pnlEdition
            //
            this.pnlEdition.Controls.Add(this.lblLibelle);
            this.pnlEdition.Controls.Add(this.txtLibelle);
            //
            // FrmListeCategories
            //
            this.Name = "FrmListeCategories";
            this.Text = "📂 Gestion des catégories";
            this.pnlEdition.ResumeLayout(false);
            this.pnlEdition.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblLibelle;
        private System.Windows.Forms.TextBox txtLibelle;
    }
}
