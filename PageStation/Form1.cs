using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PageStation
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // --- GANTI KONEKSI KE DATABASE KAMU ---
        SqlConnection conn = new SqlConnection(
            "Data Source=AUFAA;Initial Catalog=PageStation;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUsername.Text;
            string pass = txtPassword.Text;

            if (user == "" || pass == "")
            {
                MessageBox.Show("Username dan Password harus diisi!");
                return;
            }

            // LOGIN (contoh simple tanpa database)
            if (user == "admin" && pass == "admin")
            {
                home_admin home = new home_admin();
                home.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Username atau password salah!");
            }
        }

        // Tombol Cancel (icon X)
        private void btnCancel_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Label "Create Account"
        private void lblCreateAcc_Click(object sender, EventArgs e)
        {
            anggota reg = new anggota();
            reg.Show();
            this.Hide();
        }
    }
}