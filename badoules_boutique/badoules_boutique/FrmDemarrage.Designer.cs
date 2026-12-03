namespace badoules_boutique
{
    partial class FrmDemarrage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmDemarrage));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.Produit = new System.Windows.Forms.ToolStripMenuItem();
            this.Client = new System.Windows.Forms.ToolStripMenuItem();
            this.Categorie = new System.Windows.Forms.ToolStripMenuItem();
            this.Fournisseur = new System.Windows.Forms.ToolStripMenuItem();
            this.Commande = new System.Windows.Forms.ToolStripMenuItem();
            this.Ecurie = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip2 = new System.Windows.Forms.MenuStrip();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.connexion = new System.Windows.Forms.ToolStripMenuItem();
            this.admin = new System.Windows.Forms.ToolStripMenuItem();
            this.deconnexion = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.menuStrip2.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(45)))));
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.menuStrip1.ForeColor = System.Drawing.Color.White;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Produit,
            this.Client,
            this.Categorie,
            this.Fournisseur,
            this.Commande,
            this.Ecurie});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(8, 4, 0, 4);
            this.menuStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional;
            this.menuStrip1.Size = new System.Drawing.Size(1165, 31);
            this.menuStrip1.TabIndex = 0;
            // 
            // Produit
            // 
            this.Produit.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Produit.ForeColor = System.Drawing.Color.White;
            this.Produit.Name = "Produit";
            this.Produit.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.Produit.Size = new System.Drawing.Size(111, 23);
            this.Produit.Text = "🛍  Produits";
            this.Produit.Click += new System.EventHandler(this.Produit_Click);
            // 
            // Client
            // 
            this.Client.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Client.ForeColor = System.Drawing.Color.White;
            this.Client.Name = "Client";
            this.Client.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.Client.Size = new System.Drawing.Size(101, 23);
            this.Client.Text = "👤  Clients";
            this.Client.Visible = false;
            this.Client.Click += new System.EventHandler(this.client_Click);
            // 
            // Categorie
            // 
            this.Categorie.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Categorie.ForeColor = System.Drawing.Color.White;
            this.Categorie.Name = "Categorie";
            this.Categorie.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.Categorie.Size = new System.Drawing.Size(125, 23);
            this.Categorie.Text = "📂  Catégories";
            this.Categorie.Click += new System.EventHandler(this.Categorie_Click);
            // 
            // Fournisseur
            // 
            this.Fournisseur.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Fournisseur.ForeColor = System.Drawing.Color.White;
            this.Fournisseur.Name = "Fournisseur";
            this.Fournisseur.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.Fournisseur.Size = new System.Drawing.Size(137, 23);
            this.Fournisseur.Text = "🏭  Fournisseurs";
            this.Fournisseur.Click += new System.EventHandler(this.Fournisseur_Click);
            // 
            // Commande
            // 
            this.Commande.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Commande.ForeColor = System.Drawing.Color.White;
            this.Commande.Name = "Commande";
            this.Commande.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.Commande.Size = new System.Drawing.Size(131, 23);
            this.Commande.Text = "🧾  Commandes";
            this.Commande.Click += new System.EventHandler(this.Commande_Click);
            // 
            // Ecurie
            // 
            this.Ecurie.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Ecurie.ForeColor = System.Drawing.Color.White;
            this.Ecurie.Name = "Ecurie";
            this.Ecurie.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.Ecurie.Size = new System.Drawing.Size(101, 23);
            this.Ecurie.Text = "🐎  Écuries";
            this.Ecurie.Click += new System.EventHandler(this.Ecurie_Click);
            // 
            // menuStrip2
            // 
            // Largeur fixe : la zone des pages ne change pas quand « Connexion » devient « Déconnexion »
            this.menuStrip2.AutoSize = false;
            this.menuStrip2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(45)))));
            this.menuStrip2.Dock = System.Windows.Forms.DockStyle.Right;
            this.menuStrip2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.menuStrip2.ForeColor = System.Drawing.Color.White;
            this.menuStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1,
            this.connexion,
            this.admin,
            this.deconnexion});
            this.menuStrip2.Location = new System.Drawing.Point(1165, 0);
            this.menuStrip2.Name = "menuStrip2";
            this.menuStrip2.Size = new System.Drawing.Size(119, 720);
            this.menuStrip2.TabIndex = 1;
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(106, 4);
            // 
            // connexion
            // 
            this.connexion.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.connexion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(130)))), ((int)(((byte)(220)))), ((int)(((byte)(180)))));
            this.connexion.Name = "connexion";
            this.connexion.Size = new System.Drawing.Size(106, 23);
            this.connexion.Text = "🔑  Connexion";
            this.connexion.Click += new System.EventHandler(this.connexion_Click);
            // 
            // admin
            // 
            this.admin.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.admin.ForeColor = System.Drawing.Color.White;
            this.admin.Name = "admin";
            this.admin.Size = new System.Drawing.Size(106, 21);
            this.admin.Text = "⚙  Admin";
            this.admin.Visible = false;
            this.admin.Click += new System.EventHandler(this.admin_Click);
            //
            // deconnexion
            //
            this.deconnexion.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.deconnexion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(160)))), ((int)(((byte)(80)))));
            this.deconnexion.Name = "deconnexion";
            this.deconnexion.Size = new System.Drawing.Size(106, 23);
            this.deconnexion.Text = "🚪 Déconnexion";
            this.deconnexion.Visible = false;
            this.deconnexion.Click += new System.EventHandler(this.deconnexion_Click);
            //
            // FrmDemarrage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1284, 720);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.menuStrip2);
            this.DoubleBuffered = true;
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "FrmDemarrage";
            this.Text = "Badoules Boutique";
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
        private System.Windows.Forms.ToolStripMenuItem Commande;
        private System.Windows.Forms.MenuStrip menuStrip2;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem connexion;
        private System.Windows.Forms.ToolStripMenuItem admin;
        private System.Windows.Forms.ToolStripMenuItem deconnexion;
        private System.Windows.Forms.ToolStripMenuItem Ecurie;
    }
}