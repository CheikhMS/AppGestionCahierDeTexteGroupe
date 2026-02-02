using AppGestionCahierDeTexte.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppGestionCahierDeTexte.Views.Parametre
{
    public partial class frmCahierDeTexte : Form
    {
        BdCahierTexteContext db = new BdCahierTexteContext();
        private void Effacer()
        {
            txtTitre.Text = string.Empty;
            txtDescription.Text = string.Empty;
            cbbAnnee.DataSource = Shared.FillListOption.fillAnneeAcademique();
            cbbAnnee.DisplayMember = "Text";
            cbbAnnee.ValueMember = "Value";
            cbbResponsableClasse.DataSource = Shared.FillListOption.fillResponsableClasse();
            cbbResponsableClasse.DisplayMember = "Text";
            cbbResponsableClasse.ValueMember = "Value";
            dgMatiere.DataSource = db.CahierTextes.ToList();
            txtTitre.Focus();
        }
        public frmCahierDeTexte()
        {
            InitializeComponent();
        }

        private void frmCahierDeTexte_Load(object sender, EventArgs e)
        {
            Effacer();
        }

        private void cbbNiveau_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            int? id = int.Parse(dgMatiere.CurrentRow.Cells[0].Value.ToString());
            var ct = db.CahierTextes.Find(id);
            db.CahierTextes.Remove(ct);
            db.SaveChanges();
            Effacer();
        }

        private void bntModifier_Click(object sender, EventArgs e)
        {
            int? id = int.Parse(dgMatiere.CurrentRow.Cells[0].Value.ToString());
            var ct = db.CahierTextes.Find(id);
            ct.TitreCahierTexte = txtTitre.Text;
            ct.DescriptionCahierTexte = txtDescription.Text;
            ct.Annee = Convert.ToInt32(cbbAnnee.SelectedValue);
            ct.IdResponsableClasse = Convert.ToInt32(cbbResponsableClasse.SelectedValue);
            db.SaveChanges();
            Effacer();
        }

        private void btnAjouter_Click(object sender, EventArgs e)
        {
            CahierTexte ct = new CahierTexte();
            ct.TitreCahierTexte = txtTitre.Text;
            ct.DescriptionCahierTexte = txtDescription.Text;
            ct.Annee = Convert.ToInt32(cbbAnnee.SelectedValue);
            ct.IdResponsableClasse = Convert.ToInt32(cbbResponsableClasse.SelectedValue);
            db.CahierTextes.Add(ct);
            db.SaveChanges();
            Effacer();
        }

        private void btnSelectionner_Click(object sender, EventArgs e)
        {
            txtTitre.Text = dgMatiere.CurrentRow.Cells[1].Value.ToString();
            txtDescription.Text = dgMatiere.CurrentRow.Cells[2].Value.ToString();
            cbbAnnee.SelectedValue = dgMatiere.CurrentRow.Cells[3].Value;
            cbbResponsableClasse.SelectedValue = dgMatiere.CurrentRow.Cells[4].Value;
        }
    }
}
