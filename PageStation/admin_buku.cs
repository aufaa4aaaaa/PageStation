using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace PageStation
{
    public partial class admin_buku : Form
    {
        SqlConnection conn = new SqlConnection(
        @"Data Source=DESKTOP-VJCQ8LM;Initial Catalog=PageStation;Integrated Security=True;Encrypt=True;TrustServerCertificate=True");

        public admin_buku()
        {
            InitializeComponent();
            txtIdBuku.Visible = false;
        }

        // ============================
        // LOAD DATA SAAT FORM DIBUKA
        // ============================
        private void admin_buku_Load(object sender, EventArgs e)
        {
            LoadDataBuku();
        }

        // ============================
        // LOAD DATA GRID
        // ============================
        private void LoadDataBuku()
        {
            try
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT Id, Judul, Penulis, Penerbit, Tahun, Deskripsi, Stok, Gambar FROM Buku",
                    conn);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvBuku.DataSource = dt;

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
            txtIdBuku.Text = "";
            txtJudul.Text = "";
            txtPenulis.Text = "";
            txtPenerbit.Text = "";
            txtTahun.Text = "";
            txtDeskripsi.Text = "";
            txtStock.Text = "";
            txtGambar.Text = "";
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
                    "INSERT INTO Buku (Judul, Penulis, Penerbit, Tahun, Deskripsi, Stok, Gambar) " +
                    "VALUES (@j, @p, @pb, @t, @d, @s, @g)", conn);

                cmd.Parameters.AddWithValue("@j", txtJudul.Text);
                cmd.Parameters.AddWithValue("@p", txtPenulis.Text);
                cmd.Parameters.AddWithValue("@pb", txtPenerbit.Text);
                cmd.Parameters.AddWithValue("@t", Convert.ToInt32(txtTahun.Text));
                cmd.Parameters.AddWithValue("@d", txtDeskripsi.Text);
                cmd.Parameters.AddWithValue("@s", Convert.ToInt32(txtStock.Text));
                cmd.Parameters.AddWithValue("@g", txtGambar.Text);

                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Buku berhasil ditambahkan!");
                ClearForm();
                LoadDataBuku();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal tambah buku: " + ex.Message);
            }
        }

        // ============================
        // TOMBOL EDIT (LOAD KE TEXTBOX)
        // ============================
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvBuku.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pilih buku dulu.");
                return;
            }

            var row = dgvBuku.SelectedRows[0];

            txtIdBuku.Text = row.Cells["Id"].Value.ToString();
            txtJudul.Text = row.Cells["Judul"].Value.ToString();
            txtPenulis.Text = row.Cells["Penulis"].Value.ToString();
            txtPenerbit.Text = row.Cells["Penerbit"].Value.ToString();
            txtTahun.Text = row.Cells["Tahun"].Value.ToString();
            txtDeskripsi.Text = row.Cells["Deskripsi"].Value.ToString();
            txtStock.Text = row.Cells["Stok"].Value.ToString();
            txtGambar.Text = row.Cells["Gambar"].Value.ToString();
        }

        // ============================
        // UPDATE DATA
        // ============================
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtIdBuku.Text == "")
            {
                MessageBox.Show("Pilih data dulu.");
                return;
            }

            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                    "UPDATE Buku SET Judul=@j, Penulis=@p, Penerbit=@pb, Tahun=@t, Deskripsi=@d, Stok=@s, Gambar=@g " +
                    "WHERE Id=@id", conn);

                cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtIdBuku.Text));
                cmd.Parameters.AddWithValue("@j", txtJudul.Text);
                cmd.Parameters.AddWithValue("@p", txtPenulis.Text);
                cmd.Parameters.AddWithValue("@pb", txtPenerbit.Text);
                cmd.Parameters.AddWithValue("@t", Convert.ToInt32(txtTahun.Text));
                cmd.Parameters.AddWithValue("@d", txtDeskripsi.Text);
                cmd.Parameters.AddWithValue("@s", Convert.ToInt32(txtStock.Text));
                cmd.Parameters.AddWithValue("@g", txtGambar.Text);

                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Buku berhasil diperbarui!");
                ClearForm();
                LoadDataBuku();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal update buku: " + ex.Message);
            }
        }

        // ============================
        // DELETE DATA
        // ============================
        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (txtIdBuku.Text == "")
            {
                MessageBox.Show("Pilih data yang ingin dihapus.");
                return;
            }

            try
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM Buku WHERE Id=@id", conn);
                cmd.Parameters.AddWithValue("@id", Convert.ToInt32(txtIdBuku.Text));
                cmd.ExecuteNonQuery();
                conn.Close();

                MessageBox.Show("Buku berhasil dihapus!");
                ClearForm();
                LoadDataBuku();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menghapus buku: " + ex.Message);
            }
        }

        // ============================
        // PILIH GAMBAR
        // ============================
        private void btnPilihGambar_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Image Files|*.jpg;*.jpeg;*.png";

            if (open.ShowDialog() == DialogResult.OK)
            {
                txtGambar.Text = open.FileName;
            }
        }
    }
}
