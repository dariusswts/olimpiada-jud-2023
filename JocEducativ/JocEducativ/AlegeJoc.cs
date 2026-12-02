using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace JocEducativ
{
    public partial class AlegeJoc : Form
    {
        public AlegeJoc()
        {
            InitializeComponent();

            dgvGhiceste.Columns.Add("nume", "Nume");
            dgvGhiceste.Columns.Add("email", "Email");
            dgvGhiceste.Columns.Add("punctaj", "Punctaj");

            dgvSarpe.Columns.Add("nume", "Nume");
            dgvSarpe.Columns.Add("email", "Email");
            dgvSarpe.Columns.Add("punctaj", "Punctaj");
        }

        private void AlegeJoc_Load(object sender, EventArgs e)
        {

        }

        private void btnGhiceste_Click(object sender, EventArgs e)
        {
            GhicesteCuvant f = new GhicesteCuvant();
            this.Hide();
            f.ShowDialog();
            this.Show();
        }

        private void btnSarpe_Click(object sender, EventArgs e)
        {
            Sarpe f = new Sarpe();
            this.Hide();
            f.ShowDialog();
            this.Show();
        }
    }
}
