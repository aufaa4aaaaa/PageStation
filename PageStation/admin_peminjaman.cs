using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PageStation
{
    public partial class admin_peminjaman : Form
    {
        SqlConnection conn = new SqlConnection(
        @"Data Source=DESKTOP-VJCQ8LM;Initial Catalog=PageStation;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");

        public admin_peminjaman()
        {
            InitializeComponent();
            txtPinjam.Visible = false; // ID disembunyikan
        }

        // ============================
        // LOAD DATA SAAT FORM DIBUKA
        // ============================
        private void admin_peminjaman_Load(object sender, EventArgs e)
        {
            LoadDataPinjam();
        }

        // ============================
        // LOAD DATA GRID
        // ============================
        private void LoadDataPinjam()
        {
            try
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT Id, IdAnggota, IdBuku, TanggalPinjam, TanggalBatas, Status FROM Peminjaman",
                    conn);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvBukuPinjam.DataSource = dt;

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal load data: " + ex.Message);
            }
        }

        // ============================
        // CLEAR INPUT
        // ============================
        private void ClearForm()
        {
            txtPinjam.Text = "";
            txtAnggota.Text = "";
            txtIdBuku.Text = "";
            txtTanggal.Text = "";
            txtBatas.Text = "";
            txtStatus.Text = "";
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
                    "INSERT INTO Peminjaman (IdAnggota, IdBuku, TanggalPinjam, TanggalBatas, Status) " +
                    "VALUES (@a, @b, @tp, @tb, @s)", conn);

                cmd.Parameters.AddWithValue("@a", Convert.ToInt32(txtAnggota.Text));
                cmd.Parameters.AddWithValue("@b", Convert.ToInt32(txtIdBuku.Text));
                cmd.Parameters.AddWithValue("@tp", txtTanggal.Text);
                cmd.Parameters.AddWithValue("@tb", txtBatas.Text);
                cmd.Parameters.AddWithValue("@s", txtStatus.Text);

                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Peminjaman berhasil ditambahkan!");
                ClearForm();
                LoadDataPinjam();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal tambah peminjaman: " + ex.Message);
            }
        }

        // ============================
        // LOAD DATA KE TEXTBOX (EDIT)
        // ============================
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvBukuPinjam.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pilih data dulu.");
                return;
            }

            var row = dgvBukuPinjam.SelectedRows[0];

            txtPinjam.Text = row.Cells["Id"].Value.ToString();
            txtAnggota.Text = row.Cells["IdAnggota"].Value.ToString();
            txtIdBuku.Text = row.Cells["IdBuku"].Value.ToString();
            txtTanggal.Text = row.Cells["TanggalPinjam"].Value.ToString();
            txtBatas.Text = row.Cells["TanggalBatas"].Value.ToString();
            txtStatus.Text = row.Cells["Status"].Value.ToString();
        }

        // ============================
        // UPDATE DATA
        // ============================
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtPinjam.Text == "")
            {
                MessageBox.Show("Pilih data dulu.");
                return;
            }

            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "UPDATE Peminjaman SET IdAnggota=@a, IdBuku=@b, TanggalPinjam=@tp, TanggalBatas=@tb, Status=@s " +
                    "WHERE Id=@id", conn);

                cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtPinjam.Text));
                cmd.Parameters.AddWithValue("@a", Convert.ToInt32(txtAnggota.Text));
                cmd.Parameters.AddWithValue("@b", Convert.ToInt32(txtIdBuku.Text));
                cmd.Parameters.AddWithValue("@tp", txtTanggal.Text);
                cmd.Parameters.AddWithValue("@tb", txtBatas.Text);
                cmd.Parameters.AddWithValue("@s", txtStatus.Text);

                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Peminjaman berhasil diperbarui!");
                ClearForm();
                LoadDataPinjam();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal update peminjaman: " + ex.Message);
            }
        }

        // ============================
        // DELETE DATA
        // ============================
        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (txtPinjam.Text == "")
            {
                MessageBox.Show("Pilih data yang ingin dihapus.");
                return;
            }

            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM Peminjaman WHERE Id=@id", conn);
                cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtPinjam.Text));
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Data peminjaman berhasil dihapus!");
                ClearForm();
                LoadDataPinjam();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menghapus peminjaman: " + ex.Message);
            }
        }

    }
}
