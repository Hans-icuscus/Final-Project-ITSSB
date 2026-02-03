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

namespace KantinSmekon
{
    public partial class FormKategori : Form
    {
        public int? KategoriId { get; set; } = null;
        public FormKategori()
        {
            InitializeComponent();
        }

        private void LoadJumlahProduk()
        {
            try
            {
                using (SqlConnection conn = Koneksi.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM Menu";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    int jumlahProduk = (int)cmd.ExecuteScalar();

                    labelJumlah.Text = "Total semua produk: " + jumlahProduk.ToString();
                }
            }
            catch (Exception)
            {
                labelJumlah.Text = "Total semua produk: 0";
            }
        }
        private void ClearInput()
        {
            txtNama.Clear();
            KategoriId = null;
            btnSimpan.Text = "Simpan";
            txtNama.Focus();
        }
        private bool IsNamaDuplikat(string nama, int? currentId)
        {
            using (SqlConnection conn = Koneksi.GetConnection())
            {
                conn.Open();
                string query = currentId.HasValue
                    ? "SELECT COUNT(*) FROM Kategori WHERE NamaKategori = @nama AND Id != @id"
                    : "SELECT COUNT(*) FROM Kategori WHERE NamaKategori = @nama";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@nama", nama);
                if (currentId.HasValue) cmd.Parameters.AddWithValue("@id", currentId.Value);

                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

        private void FormKategori_Load(object sender, EventArgs e)
        {
            LoadDataKategori();
            LoadJumlahProduk();
            btnEdit.Enabled = false;
        }
        private void LoadDataKategori()
        {
            dgvKategori.Rows.Clear();
            if (dgvKategori.Columns.Count == 0)
            {
                dgvKategori.Columns.Add("Id", "ID");
                dgvKategori.Columns.Add("NamaKategori", "Nama Kategori");
            }

            using (SqlConnection conn = Koneksi.GetConnection())
            {
                conn.Open();
                string query = "SELECT Id, NamaKategori FROM Kategori";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    dgvKategori.Rows.Add(reader["Id"], reader["NamaKategori"]);
                }
                reader.Close();
            }
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNama.Text))
            {
                MessageBox.Show("Nama kategori tidak boleh kosong.");
                return;
            }

            if (txtNama.TextLength < 3)
            {
                MessageBox.Show("Nama minimal 3 karakter!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (IsNamaDuplikat(txtNama.Text.Trim(), KategoriId))
            {
                MessageBox.Show("Kategori ini sudah ada!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = Koneksi.GetConnection())
            {
                try
                {
                    conn.Open();
                    string query;

                    if (KategoriId.HasValue)
                        query = "UPDATE Kategori SET NamaKategori = @nama WHERE Id = @id";
                    else
                        query = "INSERT INTO Kategori (NamaKategori) VALUES (@nama)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@nama", txtNama.Text.Trim());
                    if (KategoriId.HasValue) cmd.Parameters.AddWithValue("@id", KategoriId.Value);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show(KategoriId.HasValue ? "Kategori berhasil diupdate!" : "Kategori berhasil ditambah!");

                    LoadDataKategori();
                    ClearInput();
                }
                catch (Exception)
                {
                    MessageBox.Show("Gagal menyimpan data");
                }
            }
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            if (dgvKategori.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pilih kategori yang ingin dihapus.");
                return;
            }
            int id = Convert.ToInt32(dgvKategori.SelectedRows[0].Cells["Id"].Value);
            DialogResult confirm = MessageBox.Show(
            "Yakin ingin menghapus kategori ini?",
            "Konfirmasi",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning
            );
            if (confirm == DialogResult.Yes)
            {
                using (SqlConnection conn = Koneksi.GetConnection())
                {
                    conn.Open();
                    string query = "DELETE FROM Kategori WHERE Id = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Kategori berhasil dihapus.");
                    LoadDataKategori();
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvKategori.SelectedRows.Count > 0)
            {
                KategoriId = Convert.ToInt32(dgvKategori.SelectedRows[0].Cells["Id"].Value);
                txtNama.Text = dgvKategori.SelectedRows[0].Cells["NamaKategori"].Value.ToString();
                btnSimpan.Text = "Update";
                txtNama.Focus();
            }
        }

        private void dgvKategori_SelectionChanged(object sender, EventArgs e)
        {
            bool adaSeleksi = dgvKategori.SelectedRows.Count > 0;
            btnEdit.Enabled = adaSeleksi;
            btnHapus.Enabled = adaSeleksi;
        }
    }
}
