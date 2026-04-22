namespace badoules_boutique
{
    partial class Test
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.Produit = new System.Windows.Forms.ToolStripMenuItem();
            this.Client = new System.Windows.Forms.ToolStripMenuItem();
            this.Categorie = new System.Windows.Forms.ToolStripMenuItem();
            this.Fournisseur = new System.Windows.Forms.ToolStripMenuItem();
            this.Ecurie = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip2 = new System.Windows.Forms.MenuStrip();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.connexion = new System.Windows.Forms.ToolStripMenuItem();
            this.teste = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.menuStrip2.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.Transparent;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Produit,
            this.Client,
            this.Categorie,
            this.Fournisseur,
            this.Ecurie});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.menuStrip1.Size = new System.Drawing.Size(1204, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // Produit
            // 
            this.Produit.Name = "Produit";
            this.Produit.Size = new System.Drawing.Size(58, 20);
            this.Produit.Text = "Produit";
            this.Produit.Click += new System.EventHandler(this.Produit_Click);
            // 
            // Client
            // 
            this.Client.Name = "Client";
            this.Client.Size = new System.Drawing.Size(50, 20);
            this.Client.Text = "Client";
            this.Client.Click += new System.EventHandler(this.client_Click);
            // 
            // Categorie
            // 
            this.Categorie.Name = "Categorie";
            this.Categorie.Size = new System.Drawing.Size(70, 20);
            this.Categorie.Text = "Catégorie";
            this.Categorie.Click += new System.EventHandler(this.Categorie_Click);
            // 
            // Fournisseur
            // 
            this.Fournisseur.Name = "Fournisseur";
            this.Fournisseur.Size = new System.Drawing.Size(80, 20);
            this.Fournisseur.Text = "Fournisseur";
            this.Fournisseur.Click += new System.EventHandler(this.Fournisseur_Click);
            // 
            // Ecurie
            // 
            this.Ecurie.Name = "Ecurie";
            this.Ecurie.Size = new System.Drawing.Size(51, 20);
            this.Ecurie.Text = "Ecurie";
            this.Ecurie.Click += new System.EventHandler(this.Ecurie_Click);
            // 
            // menuStrip2
            // 
            this.menuStrip2.BackColor = System.Drawing.Color.Transparent;
            this.menuStrip2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.menuStrip2.Dock = System.Windows.Forms.DockStyle.Right;
            this.menuStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1,
            this.connexion,
            this.teste});
            this.menuStrip2.Location = new System.Drawing.Point(1204, 0);
            this.menuStrip2.Name = "menuStrip2";
            this.menuStrip2.Size = new System.Drawing.Size(80, 411);
            this.menuStrip2.TabIndex = 2;
            this.menuStrip2.Text = "menuStrip2";
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(67, 4);
            // 
            // connexion
            // 
            this.connexion.Name = "connexion";
            this.connexion.Size = new System.Drawing.Size(67, 19);
            this.connexion.Text = "connexion";
            this.connexion.Click += new System.EventHandler(this.connexion_Click);
            // 
            // teste
            // 
            this.teste.Name = "teste";
            this.teste.Size = new System.Drawing.Size(73, 19);
            this.teste.Text = "commande";
            this.teste.Visible = false;
            this.teste.Click += new System.EventHandler(this.teste_Click);
            // 
            // Test
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1284, 411);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.menuStrip2);
            this.DoubleBuffered = true;
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Test";
            this.Text = "FrmDemarrage";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.menuStrip2.ResumeLayout(false);
            this.menuStrip2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem Produit;
        private System.Windows.Forms.ToolStripMenuItem Client;
        private System.Windows.Forms.ToolStripMenuItem Categorie;
        private System.Windows.Forms.ToolStripMenuItem Fournisseur;
        private System.Windows.Forms.MenuStrip menuStrip2;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem connexion;
        private System.Windows.Forms.ToolStripMenuItem teste;
        private System.Windows.Forms.ToolStripMenuItem Ecurie;
    }
}