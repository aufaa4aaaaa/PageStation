using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PageStation
{
    public partial class admin : Form
    {
        public admin()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void admin_Load(object sender, EventArgs e)
        {

        }

        // ============================
        //  MENU PINDAH FORM
        // ============================

        private void pctBuku_Click(object sender, EventArgs e)
        {
            admin_buku frm = new admin_buku();
            frm.Show();
            this.Hide();
        }

        private void pctPengguna_Click(object sender, EventArgs e)
        {
            admin_user frm = new admin_user();
            frm.Show();
            this.Hide();
        }

        private void pctPeminjaman_Click(object sender, EventArgs e)
        {
            admin_peminjaman frm = new admin_peminjaman();
            frm.Show();
            this.Hide();
        }

        private void pctAnggota_Click(object sender, EventArgs e)
        {
            anggota frm = new anggota();
            frm.Show();
            this.Hide();
        }
    }
}
