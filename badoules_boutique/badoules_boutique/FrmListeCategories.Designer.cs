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
            this.dgvListeCategories = new System.Windows.Forms.DataGridView();
            this.pnlRecherche = new System.Windows.Forms.Panel();
            this.lblRecherche = new System.Windows.Forms.Label();
            this.txtRecherche = new System.Windows.Forms.TextBox();
            this.pnlSaisie = new System.Windows.Forms.Panel();
            this.lblId = new System.Windows.Forms.Label();
            this.cbCategories = new System.Windows.Forms.ComboBox();
            this.lblLibelle = new System.Windows.Forms.Label();
            this.txtLibelle = new System.Windows.Forms.TextBox();
            this.pnlBoutons = new System.Windows.Forms.Panel();
            this.btnAjouter = new System.Windows.Forms.Button();
            this.btnModifier = new System.Windows.Forms.Button();
            this.btnSupprimer = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvListeCategories)).BeginInit();
            this.pnlRecherche.SuspendLayout();
            this.pnlSaisie.SuspendLayout();
            this.pnlBoutons.SuspendLayout();
            this.SuspendLayout();

            // ── Panel recherche ────────────────────────────────────────
            this.pnlRecherche.BackColor = System.Drawing.Color.FromArgb(108, 99, 255);
            this.pnlRecherche.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlRecherche.Height = 38;
            this.pnlRecherche.Controls.Add(this.lblRecherche);
            this.pnlRecherche.Controls.Add(this.txtRecherche);

            this.lblRecherche.AutoSize = true;
            this.lblRecherche.ForeColor = System.Drawing.Color.White;
            this.lblRecherche.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            this.lblRecherche.Location = new System.Drawing.Point(10, 10);
            this.lblRecherche.Text = "🔍 Recherche :";

            this.txtRecherche.Location = new System.Drawing.Point(105, 7);
            this.txtRecherche.Size = new System.Drawing.Size(220, 22);
            this.txtRecherche.Name = "txtRecherche";
            this.txtRecherche.TextChanged += new System.EventHandler(this.txtRecherche_TextChanged);

            // ── DataGridView ───────────────────────────────────────────
            this.dgvListeCategories.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvListeCategories.Location = new System.Drawing.Point(8, 46);
            this.dgvListeCategories.Name = "dgvListeCategories";
            this.dgvListeCategories.RowHeadersWidth = 40;
            this.dgvListeCategories.RowTemplate.Height = 26;
            this.dgvListeCategories.Size = new System.Drawing.Size(968, 220);
            this.dgvListeCategories.TabIndex = 0;
            this.dgvListeCategories.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            // ── Panel saisie ───────────────────────────────────────────
            this.pnlSaisie.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlSaisie.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSaisie.Location = new System.Drawing.Point(8, 274);
            this.pnlSaisie.Size = new System.Drawing.Size(968, 38);
            this.pnlSaisie.Controls.Add(this.lblId);
            this.pnlSaisie.Controls.Add(this.cbCategories);
            this.pnlSaisie.Controls.Add(this.lblLibelle);
            this.pnlSaisie.Controls.Add(this.txtLibelle);

            this.lblId.AutoSize = true;
            this.lblId.Font = new System.Drawing.Font("Segoe UI", 8.5f, System.Drawing.FontStyle.Bold);
            this.lblId.Location = new System.Drawing.Point(5, 10);
            this.lblId.Text = "Catégorie :";

            this.cbCategories.FormattingEnabled = true;
            this.cbCategories.Location = new System.Drawing.Point(75, 6);
            this.cbCategories.Size = new System.Drawing.Size(160, 21);
            this.cbCategories.Name = "cbCategories";
            this.cbCategories.SelectedIndexChanged += new System.EventHandler(this.cbLibelle_SelectedIndexChanged);

            this.lblLibelle.AutoSize = true;
            this.lblLibelle.Location = new System.Drawing.Point(248, 10);
            this.lblLibelle.Text = "Libellé :";

            this.txtLibelle.Location = new System.Drawing.Point(300, 6);
            this.txtLibelle.Size = new System.Drawing.Size(200, 20);
            this.txtLibelle.Name = "txtLibelle";

            // ── Panel boutons ──────────────────────────────────────────
            this.pnlBoutons.Location = new System.Drawing.Point(8, 320);
            this.pnlBoutons.Size = new System.Drawing.Size(300, 35);
            this.pnlBoutons.Controls.Add(this.btnAjouter);
            this.pnlBoutons.Controls.Add(this.btnModifier);
            this.pnlBoutons.Controls.Add(this.btnSupprimer);

            this.btnAjouter.Location = new System.Drawing.Point(0, 4);
            this.btnAjouter.Size = new System.Drawing.Size(85, 26);
            this.btnAjouter.Text = "+  Ajouter";
            this.btnAjouter.BackColor = System.Drawing.Color.FromArgb(108, 99, 255);
            this.btnAjouter.ForeColor = System.Drawing.Color.White;
            this.btnAjouter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAjouter.Click += new System.EventHandler(this.btnAjouter_Click);

            this.btnModifier.Location = new System.Drawing.Point(95, 4);
            this.btnModifier.Size = new System.Drawing.Size(85, 26);
            this.btnModifier.Text = "✏ Modifier";
            this.btnModifier.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            this.btnModifier.ForeColor = System.Drawing.Color.White;
            this.btnModifier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModifier.Click += new System.EventHandler(this.btnModifier_Click);

            this.btnSupprimer.Location = new System.Drawing.Point(190, 4);
            this.btnSupprimer.Size = new System.Drawing.Size(85, 26);
            this.btnSupprimer.Text = "🗑 Supprimer";
            this.btnSupprimer.BackColor = System.Drawing.Color.FromArgb(220, 53, 69);
            this.btnSupprimer.ForeColor = System.Drawing.Color.White;
            this.btnSupprimer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSupprimer.Click += new System.EventHandler(this.btnSupprimer_Click);

            // ── FrmListeCategories ─────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(984, 370);
            this.Controls.Add(this.pnlRecherche);
            this.Controls.Add(this.dgvListeCategories);
            this.Controls.Add(this.pnlSaisie);
            this.Controls.Add(this.pnlBoutons);
            this.Name = "FrmListeCategories";
            this.Text = "Gestion des catégories";
            this.Load += new System.EventHandler(this.FrmListeCategories_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvListeCategories)).EndInit();
            this.pnlRecherche.ResumeLayout(false);
            this.pnlRecherche.PerformLayout();
            this.pnlSaisie.ResumeLayout(false);
            this.pnlSaisie.PerformLayout();
            this.pnlBoutons.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.DataGridView dgvListeCategories;
        private System.Windows.Forms.Panel pnlRecherche;
        private System.Windows.Forms.Label lblRecherche;
        private System.Windows.Forms.TextBox txtRecherche;
        private System.Windows.Forms.Panel pnlSaisie;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.ComboBox cbCategories;
        private System.Windows.Forms.Label lblLibelle;
        private System.Windows.Forms.TextBox txtLibelle;
        private System.Windows.Forms.Panel pnlBoutons;
        private System.Windows.Forms.Button btnAjouter;
        private System.Windows.Forms.Button btnModifier;
        private System.Windows.Forms.Button btnSupprimer;
    }
}
