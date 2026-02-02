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

namespace AppGestionCahierDeTexte
{
    public partial class frmConnexion : Form
    {
        public frmConnexion()
        {
            InitializeComponent();
        }

        private void btn_Quitter(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnSeConnecter_Click(object sender, EventArgs e)
        {
            BdCahierTexteContext db = new BdCahierTexteContext();
            frmMDI f =  new frmMDI();
            f.profil = "Admin";
            f.Show();
            this.Hide();
        }

        private void frmConnexion_Load(object sender, EventArgs e)
        {

        }
    }
}
