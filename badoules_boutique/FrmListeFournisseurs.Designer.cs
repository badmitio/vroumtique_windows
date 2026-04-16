namespace badoules_boutique
{
    partial class FrmListeFournisseurs
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtPrix = new System.Windows.Forms.TextBox();
            this.lblPrix = new System.Windows.Forms.Label();
            this.txtTel = new System.Windows.Forms.TextBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtNom = new System.Windows.Forms.TextBox();
            this.lblNom = new System.Windows.Forms.Label();
            this.cbFournisseur = new System.Windows.Forms.ComboBox();
            this.Fournisseur = new System.Windows.Forms.Label();
            this.dgvListeFournisseur = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListeFournisseur)).BeginInit();
            this.SuspendLayout();
            // 
            // txtPrix
            // 
            this.txtPrix.Location = new System.Drawing.Point(721, 312);
            this.txtPrix.Margin = new System.Windows.Forms.Padding(2);
            this.txtPrix.Name = "txtPrix";
            this.txtPrix.Size = new System.Drawing.Size(121, 20);
            this.txtPrix.TabIndex = 23;
            // 
            // lblPrix
            // 
            this.lblPrix.AutoSize = true;
            this.lblPrix.Location = new System.Drawing.Point(687, 315);
            this.lblPrix.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPrix.Name = "lblPrix";
            this.lblPrix.Size = new System.Drawing.Size(30, 13);
            this.lblPrix.TabIndex = 22;
            this.lblPrix.Text = "Prix :";
            // 
            // txtTel
            // 
            this.txtTel.Location = new System.Drawing.Point(498, 308);
            this.txtTel.Margin = new System.Windows.Forms.Padding(2);
            this.txtTel.Name = "txtTel";
            this.txtTel.Size = new System.Drawing.Size(121, 20);
            this.txtTel.TabIndex = 21;
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Location = new System.Drawing.Point(405, 315);
            this.lblDescription.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(66, 13);
            this.lblDescription.TabIndex = 20;
            this.lblDescription.Text = "Description :";
            // 
            // txtNom
            // 
            this.txtNom.Location = new System.Drawing.Point(266, 308);
            this.txtNom.Margin = new System.Windows.Forms.Padding(2);
            this.txtNom.Name = "txtNom";
            this.txtNom.Size = new System.Drawing.Size(121, 20);
            this.txtNom.TabIndex = 19;
            // 
            // lblNom
            // 
            this.lblNom.AutoSize = true;
            this.lblNom.Location = new System.Drawing.Point(212, 315);
            this.lblNom.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNom.Name = "lblNom";
            this.lblNom.Size = new System.Drawing.Size(35, 13);
            this.lblNom.TabIndex = 18;
            this.lblNom.Text = "Nom :";
            // 
            // cbFournisseur
            // 
            this.cbFournisseur.FormattingEnabled = true;
            this.cbFournisseur.Location = new System.Drawing.Point(60, 310);
            this.cbFournisseur.Margin = new System.Windows.Forms.Padding(2);
            this.cbFournisseur.Name = "cbFournisseur";
            this.cbFournisseur.Size = new System.Drawing.Size(132, 21);
            this.cbFournisseur.TabIndex = 17;
            this.cbFournisseur.SelectedIndexChanged += new System.EventHandler(this.cbFournisseur_SelectedIndexChanged);
            // 
            // Fournisseur
            // 
            this.Fournisseur.AutoSize = true;
            this.Fournisseur.Location = new System.Drawing.Point(5, 315);
            this.Fournisseur.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Fournisseur.Name = "Fournisseur";
            this.Fournisseur.Size = new System.Drawing.Size(51, 13);
            this.Fournisseur.TabIndex = 16;
            this.Fournisseur.Text = "Produits :";
            // 
            // dgvListeFournisseur
            // 
            this.dgvListeFournisseur.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvListeFournisseur.Location = new System.Drawing.Point(5, 11);
            this.dgvListeFournisseur.Margin = new System.Windows.Forms.Padding(2);
            this.dgvListeFournisseur.Name = "dgvListeFournisseur";
            this.dgvListeFournisseur.RowHeadersWidth = 62;
            this.dgvListeFournisseur.RowTemplate.Height = 28;
            this.dgvListeFournisseur.Size = new System.Drawing.Size(968, 277);
            this.dgvListeFournisseur.TabIndex = 15;
            // 
            // FrmListeFournisseurs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 360);
            this.Controls.Add(this.txtPrix);
            this.Controls.Add(this.lblPrix);
            this.Controls.Add(this.txtTel);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.txtNom);
            this.Controls.Add(this.lblNom);
            this.Controls.Add(this.cbFournisseur);
            this.Controls.Add(this.Fournisseur);
            this.Controls.Add(this.dgvListeFournisseur);
            this.Name = "FrmListeFournisseurs";
            this.Text = "FrmListeFournisseurs";
            this.Load += new System.EventHandler(this.FrmListeFournisseurs_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvListeFournisseur)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtPrix;
        private System.Windows.Forms.Label lblPrix;
        private System.Windows.Forms.TextBox txtTel;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtNom;
        private System.Windows.Forms.Label lblNom;
        private System.Windows.Forms.ComboBox cbFournisseur;
        private System.Windows.Forms.Label Fournisseur;
        private System.Windows.Forms.DataGridView dgvListeFournisseur;
    }
}