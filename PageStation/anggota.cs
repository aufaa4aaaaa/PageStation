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
    public partial class anggota : Form
    {
        SqlConnection conn = new SqlConnection(
           "Data Source=AUFAA;Initial Catalog=PageStation;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");

        public anggota()
        {
            InitializeComponent();
        }

        // ============================
        // BUTTON REGISTER
        // ============================
        private void btnRegister_Click(object sender, EventArgs e)
        {
            // Validasi input
            if (txtNama.Text == "" || txtUsername.Text == "" || txtPassword.Text == "")
            {
                MessageBox.Show("Semua field harus diisi!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                conn.Open();

                // Cek apakah username sudah digunakan
                SqlCommand cek = new SqlCommand(
                    "SELECT COUNT(*) FROM tbAnggota WHERE username=@user", conn);
                cek.Parameters.AddWithValue("@user", txtUsername.Text);
                int count = (int)cek.ExecuteScalar();

                if (count > 0)
                {
                    MessageBox.Show("Username sudah digunakan!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    conn.Close();
                    return;
                }

                // Insert data anggota baru
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO tbAnggota (namaLengkap, username, password) VALUES (@nama, @user, @pass)", conn);

                cmd.Parameters.AddWithValue("@nama", txtNama.Text);
                cmd.Parameters.AddWithValue("@user", txtUsername.Text);
                cmd.Parameters.AddWithValue("@pass", txtPassword.Text);

                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Register berhasil! Silahkan login.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Bersihkan();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
                conn.Close();
            }
        }

        // Bersihkan TextBox
        private void Bersihkan()
        {
            txtNama.Text = "";
            txtUsername.Text = "";
            txtPassword.Text = "";
        }

        // ============================
        // BUTTON BACK KE LOGIN
        // ============================
        private void btnBack_Click(object sender, EventArgs e)
        {
            Form1 loginPage = new Form1();
            loginPage.Show();
            this.Hide();
        }
    }
}