using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PageStation
{
    public partial class admin_user : Form
    {
        SqlConnection conn = new SqlConnection(
        @"Data Source=DESKTOP-VJCQ8LM;Initial Catalog=PageStation;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");

        public admin_user()
        {
            InitializeComponent();
            txtIdUser.Visible = false;   // sembunyikan ID
        }

        // ============================
        // LOAD DATA SAAT FORM DIBUKA
        // ============================
        private void admin_user_Load(object sender, EventArgs e)
        {
            LoadDataUser();
        }

        // ============================
        // LOAD DATA GRID
        // ============================
        private void LoadDataUser()
        {
            try
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT Id, Nama, Username, Password FROM Pengguna",
                    conn);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvPengguna.DataSource = dt;

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal load data pengguna: " + ex.Message);
            }
        }

        // ============================
        // CLEAR INPUT
        // ============================
        private void ClearForm()
        {
            txtIdUser.Text = "";
            txtNama.Text = "";
            txtUsername.Text = "";
            txtPassword.Text = "";
        }

        // ============================
        // TOMBOL TAMBAH (INSERT)
        // ============================
        private void btnTambah_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Pengguna (Nama, Username, Password) " +
                    "VALUES (@n, @u, @p)", conn);

                cmd.Parameters.AddWithValue("@n", txtNama.Text);
                cmd.Parameters.AddWithValue("@u", txtUsername.Text);
                cmd.Parameters.AddWithValue("@p", txtPassword.Text);

                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Pengguna berhasil ditambahkan!");
                ClearForm();
                LoadDataUser();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal tambah pengguna: " + ex.Message);
            }
        }

        // ============================
        // LOAD DATA KE TEXTBOX (EDIT)
        // ============================
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvPengguna.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pilih data dulu.");
                return;
            }

            var row = dgvPengguna.SelectedRows[0];

            txtIdUser.Text = row.Cells["Id"].Value.ToString();
            txtNama.Text = row.Cells["Nama"].Value.ToString();
            txtUsername.Text = row.Cells["Username"].Value.ToString();
            txtPassword.Text = row.Cells["Password"].Value.ToString();
        }

        // ============================
        // UPDATE DATA
        // ============================
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtIdUser.Text == "")
            {
                MessageBox.Show("Pilih data dulu.");
                return;
            }

            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "UPDATE Pengguna SET Nama=@n, Username=@u, Password=@p WHERE Id=@id",
                    conn);

                cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtIdUser.Text));
                cmd.Parameters.AddWithValue("@n", txtNama.Text);
                cmd.Parameters.AddWithValue("@u", txtUsername.Text);
                cmd.Parameters.AddWithValue("@p", txtPassword.Text);

                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Pengguna berhasil diperbarui!");
                ClearForm();
                LoadDataUser();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal update pengguna: " + ex.Message);
            }
        }

        // ============================
        // DELETE DATA
        // ============================
        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (txtIdUser.Text == "")
            {
                MessageBox.Show("Pilih data yang ingin dihapus.");
                return;
            }

            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM Pengguna WHERE Id=@id", conn);
                cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtIdUser.Text));
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Pengguna berhasil dihapus!");
                ClearForm();
                LoadDataUser();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menghapus pengguna: " + ex.Message);
            }
        }
    }
}
