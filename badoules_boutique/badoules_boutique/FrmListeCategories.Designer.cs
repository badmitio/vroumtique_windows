namespace badoules_boutique
{
    partial class FrmListeCategories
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
            this.cbCategories = new System.Windows.Forms.ComboBox();
            this.lblId = new System.Windows.Forms.Label();
            this.dgvListeCategories = new System.Windows.Forms.DataGridView();
            this.txtLibelle = new System.Windows.Forms.TextBox();
            this.lblLibelle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListeCategories)).BeginInit();
            this.SuspendLayout();
            // 
            // cbCategories
            // 
            this.cbCategories.FormattingEnabled = true;
            this.cbCategories.Location = new System.Drawing.Point(60, 310);
            this.cbCategories.Margin = new System.Windows.Forms.Padding(2);
            this.cbCategories.Name = "cbCategories";
            this.cbCategories.Size = new System.Drawing.Size(132, 21);
            this.cbCategories.TabIndex = 17;
            this.cbCategories.SelectedIndexChanged += new System.EventHandler(this.cbLibelle_SelectedIndexChanged);
            // 
            // lblId
            // 
            this.lblId.AutoSize = true;
            this.lblId.Location = new System.Drawing.Point(5, 315);
            this.lblId.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblId.Name = "lblId";
            this.lblId.Size = new System.Drawing.Size(51, 13);
            this.lblId.TabIndex = 16;
            this.lblId.Text = "Produits :";
            // 
            // dgvListeCategories
            // 
            this.dgvListeCategories.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvListeCategories.Location = new System.Drawing.Point(5, 11);
            this.dgvListeCategories.Margin = new System.Windows.Forms.Padding(2);
            this.dgvListeCategories.Name = "dgvListeCategories";
            this.dgvListeCategories.RowHeadersWidth = 62;
            this.dgvListeCategories.RowTemplate.Height = 28;
            this.dgvListeCategories.Size = new System.Drawing.Size(968, 277);
            this.dgvListeCategories.TabIndex = 15;
            // 
            // txtLibelle
            // 
            this.txtLibelle.Location = new System.Drawing.Point(301, 308);
            this.txtLibelle.Margin = new System.Windows.Forms.Padding(2);
            this.txtLibelle.Name = "txtLibelle";
            this.txtLibelle.Size = new System.Drawing.Size(121, 20);
            this.txtLibelle.TabIndex = 19;
            // 
            // lblLibelle
            // 
            this.lblLibelle.AutoSize = true;
            this.lblLibelle.Location = new System.Drawing.Point(247, 315);
            this.lblLibelle.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblLibelle.Name = "lblLibelle";
            this.lblLibelle.Size = new System.Drawing.Size(43, 13);
            this.lblLibelle.TabIndex = 18;
            this.lblLibelle.Text = "Libelle :";
            // 
            // FrmListeCategories
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 360);
            this.Controls.Add(this.txtLibelle);
            this.Controls.Add(this.lblLibelle);
            this.Controls.Add(this.cbCategories);
            this.Controls.Add(this.lblId);
            this.Controls.Add(this.dgvListeCategories);
            this.Name = "FrmListeCategories";
            this.Text = "FrmListeCategorie";
            this.Load += new System.EventHandler(this.FrmListeCategories_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvListeCategories)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ComboBox cbCategories;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.DataGridView dgvListeCategories;
        private System.Windows.Forms.TextBox txtLibelle;
        private System.Windows.Forms.Label lblLibelle;
    }
}