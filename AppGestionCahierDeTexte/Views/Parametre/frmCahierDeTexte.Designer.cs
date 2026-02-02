namespace AppGestionCahierDeTexte.Views.Parametre
{
    partial class frmCahierDeTexte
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
            this.cbbAnnee = new System.Windows.Forms.ComboBox();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.txtTitre = new System.Windows.Forms.TextBox();
            this.lblNiveau = new System.Windows.Forms.Label();
            this.lblVolumeHoraire = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnSupprimer = new System.Windows.Forms.Button();
            this.bntModifier = new System.Windows.Forms.Button();
            this.btnAjouter = new System.Windows.Forms.Button();
            this.cbbResponsableClasse = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.dgMatiere = new System.Windows.Forms.DataGridView();
            this.btnSelectionner = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgMatiere)).BeginInit();
            this.SuspendLayout();
            // 
            // cbbAnnee
            // 
            this.cbbAnnee.FormattingEnabled = true;
            this.cbbAnnee.Location = new System.Drawing.Point(37, 177);
            this.cbbAnnee.Name = "cbbAnnee";
            this.cbbAnnee.Size = new System.Drawing.Size(180, 24);
            this.cbbAnnee.TabIndex = 37;
            this.cbbAnnee.SelectedIndexChanged += new System.EventHandler(this.cbbNiveau_SelectedIndexChanged);
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(37, 111);
            this.txtDescription.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(180, 22);
            this.txtDescription.TabIndex = 36;
            // 
            // txtTitre
            // 
            this.txtTitre.Location = new System.Drawing.Point(37, 45);
            this.txtTitre.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtTitre.Name = "txtTitre";
            this.txtTitre.Size = new System.Drawing.Size(180, 22);
            this.txtTitre.TabIndex = 35;
            // 
            // lblNiveau
            // 
            this.lblNiveau.AutoSize = true;
            this.lblNiveau.Location = new System.Drawing.Point(34, 147);
            this.lblNiveau.Name = "lblNiveau";
            this.lblNiveau.Size = new System.Drawing.Size(46, 16);
            this.lblNiveau.TabIndex = 31;
            this.lblNiveau.Text = "Annee";
            // 
            // lblVolumeHoraire
            // 
            this.lblVolumeHoraire.AutoSize = true;
            this.lblVolumeHoraire.Location = new System.Drawing.Point(34, 81);
            this.lblVolumeHoraire.Name = "lblVolumeHoraire";
            this.lblVolumeHoraire.Size = new System.Drawing.Size(75, 16);
            this.lblVolumeHoraire.TabIndex = 30;
            this.lblVolumeHoraire.Text = "Description";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(34, 15);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(34, 16);
            this.label1.TabIndex = 29;
            this.label1.Text = "Titre";
            // 
            // btnSupprimer
            // 
            this.btnSupprimer.Location = new System.Drawing.Point(37, 397);
            this.btnSupprimer.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnSupprimer.Name = "btnSupprimer";
            this.btnSupprimer.Size = new System.Drawing.Size(163, 37);
            this.btnSupprimer.TabIndex = 34;
            this.btnSupprimer.Text = "&Supprimer";
            this.btnSupprimer.UseVisualStyleBackColor = true;
            this.btnSupprimer.Click += new System.EventHandler(this.btnSupprimer_Click);
            // 
            // bntModifier
            // 
            this.bntModifier.Location = new System.Drawing.Point(37, 345);
            this.bntModifier.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.bntModifier.Name = "bntModifier";
            this.bntModifier.Size = new System.Drawing.Size(163, 37);
            this.bntModifier.TabIndex = 33;
            this.bntModifier.Text = "&Modifier";
            this.bntModifier.UseVisualStyleBackColor = true;
            this.bntModifier.Click += new System.EventHandler(this.bntModifier_Click);
            // 
            // btnAjouter
            // 
            this.btnAjouter.Location = new System.Drawing.Point(37, 290);
            this.btnAjouter.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnAjouter.Name = "btnAjouter";
            this.btnAjouter.Size = new System.Drawing.Size(163, 37);
            this.btnAjouter.TabIndex = 32;
            this.btnAjouter.Text = "&Ajouter";
            this.btnAjouter.UseVisualStyleBackColor = true;
            this.btnAjouter.Click += new System.EventHandler(this.btnAjouter_Click);
            // 
            // cbbResponsableClasse
            // 
            this.cbbResponsableClasse.FormattingEnabled = true;
            this.cbbResponsableClasse.Location = new System.Drawing.Point(37, 245);
            this.cbbResponsableClasse.Name = "cbbResponsableClasse";
            this.cbbResponsableClasse.Size = new System.Drawing.Size(180, 24);
            this.cbbResponsableClasse.TabIndex = 39;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(34, 215);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(134, 16);
            this.label2.TabIndex = 38;
            this.label2.Text = "Responsable Classe";
            // 
            // dgMatiere
            // 
            this.dgMatiere.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgMatiere.Location = new System.Drawing.Point(245, 69);
            this.dgMatiere.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dgMatiere.Name = "dgMatiere";
            this.dgMatiere.RowHeadersWidth = 62;
            this.dgMatiere.RowTemplate.Height = 28;
            this.dgMatiere.Size = new System.Drawing.Size(550, 356);
            this.dgMatiere.TabIndex = 40;
            // 
            // btnSelectionner
            // 
            this.btnSelectionner.Location = new System.Drawing.Point(285, 15);
            this.btnSelectionner.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnSelectionner.Name = "btnSelectionner";
            this.btnSelectionner.Size = new System.Drawing.Size(181, 37);
            this.btnSelectionner.TabIndex = 41;
            this.btnSelectionner.Text = "Selectionner";
            this.btnSelectionner.UseVisualStyleBackColor = true;
            this.btnSelectionner.Click += new System.EventHandler(this.btnSelectionner_Click);
            // 
            // frmCahierDeTexte
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnSelectionner);
            this.Controls.Add(this.dgMatiere);
            this.Controls.Add(this.cbbResponsableClasse);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cbbAnnee);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.txtTitre);
            this.Controls.Add(this.lblNiveau);
            this.Controls.Add(this.lblVolumeHoraire);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnSupprimer);
            this.Controls.Add(this.bntModifier);
            this.Controls.Add(this.btnAjouter);
            this.Name = "frmCahierDeTexte";
            this.Text = "frmCahierDeTexte";
            this.Load += new System.EventHandler(this.frmCahierDeTexte_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgMatiere)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cbbAnnee;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.TextBox txtTitre;
        private System.Windows.Forms.Label lblNiveau;
        private System.Windows.Forms.Label lblVolumeHoraire;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnSupprimer;
        private System.Windows.Forms.Button bntModifier;
        private System.Windows.Forms.Button btnAjouter;
        private System.Windows.Forms.ComboBox cbbResponsableClasse;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgMatiere;
        private System.Windows.Forms.Button btnSelectionner;
    }
}