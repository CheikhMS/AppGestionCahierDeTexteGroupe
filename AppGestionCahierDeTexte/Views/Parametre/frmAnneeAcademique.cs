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
    public partial class frmAnneeAcademique : Form
    {
        BdCahierTexteContext db = new BdCahierTexteContext();
        private void Effacer()
        {
            txtLibelle.Text = string.Empty;
            txtAnnee.Text = string.Empty;
            //cbbAnneeAcademique.Text = string.Empty;
            //cbbAnnee.DataSource = Shared.FillListOption.fillNiveau();
            //cbbAnnee.DisplayMember = "Text";
            //cbbAnnee.ValueMember = "Value";
            dgClasse.DataSource = db.AnneeAcademiques.ToList();
            txtLibelle.Focus();
        }
        public frmAnneeAcademique()
        {
            InitializeComponent();
        }

        private void frmAnneeAcademique_Load(object sender, EventArgs e)
        {
            Effacer();
        }
        private void btnSelectionner_Click(object sender, EventArgs e)
        {
            txtLibelle.Text = dgClasse.CurrentRow.Cells[1].Value.ToString();
            txtAnnee.Text = dgClasse.CurrentRow.Cells[2].Value.ToString();
        }
        private void btnAjouter_Click(object sender, EventArgs e)
        {
            AnneeAcademique an = new AnneeAcademique();
            an.LibelleAnneeAcademique = txtLibelle.Text;
            an.ValueAnneeAcademique = int.Parse(txtAnnee.Text);
            db.AnneeAcademiques.Add(an);
            db.SaveChanges();
            Effacer();
        }
        private void bntModifier_Click(object sender, EventArgs e)
        {
            int ?id = int.Parse(dgClasse.CurrentRow.Cells[0].Value.ToString());
            var an = db.AnneeAcademiques.Find(id);
            an.LibelleAnneeAcademique = txtLibelle.Text;
            an.ValueAnneeAcademique = int.Parse(txtAnnee.Text);
            db.SaveChanges();
            Effacer();
        }
        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            int ?id = int.Parse(dgClasse.CurrentRow.Cells[0].Value.ToString());
            var an = db.AnneeAcademiques.Find(id);
            db.AnneeAcademiques.Remove(an);
            db.SaveChanges();
            Effacer();
        }
    }
}
