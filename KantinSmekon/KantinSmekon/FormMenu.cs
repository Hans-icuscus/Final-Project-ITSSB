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
    public partial class FormMenu : Form
    {
        public int? MenuId { get; set; } = null;
        public FormMenu()
        {
            InitializeComponent();
        }

        private void FormMenu_Load(object sender, EventArgs e)
        {
            btnEdit.Enabled = false;
            btnHapus.Enabled = false;
            LoadDataMenu();

            using (SqlConnection conn = Koneksi.GetConnection())
            {
                try
                {
                    conn.Open();
                    string query = "select Id, NamaKategori from Kategori";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();
                    Dictionary<int, string> kategoriDict = new Dictionary<int, string>();
                    while (reader.Read())
                    {
                        kategoriDict.Add((int)reader["Id"], reader["NamaKategori"].ToString());
                    }
                    cmbKategori.DataSource = new BindingSource(kategoriDict, null);
                    cmbKategori.DisplayMember = "Value";
                    cmbKategori.ValueMember = "Key";

                    reader.Close();
                }
                catch (Exception)
                {
                    MessageBox.Show("Gagal memuat kategori");
                }


            }
        }

        private int? GetSelectedMenuId()
        {
            if (dgvMenu.SelectedRows.Count > 0)
            {
                return Convert.ToInt32(dgvMenu.SelectedRows[0].Cells["Id"].Value);
            }
            return null;
        }
        private void dgvMenu_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMenu.SelectedRows.Count > 0)
            {
                btnEdit.Enabled = true;
                btnHapus.Enabled = true;
            }
            else
            {
                btnEdit.Enabled = false;
                btnHapus.Enabled = false;
            }
        }
        private void ClearInput()
        {
            txtNama.Clear();
            txtHarga.Clear();
            txtStok.Clear();
            if (cmbKategori.Items.Count > 0) cmbKategori.SelectedIndex = 0;
            MenuId = null;
            btnTambah.Text = "Tambah";
        }
        private bool IsNamaDuplikat(string nama, int? currentId)
        {
            using (SqlConnection conn = Koneksi.GetConnection())
            {
                conn.Open();
                string query = currentId.HasValue
                    ? "SELECT COUNT(*) FROM Menu WHERE NamaMenu = @nama AND Id != @id"
                    : "SELECT COUNT(*) FROM Menu WHERE NamaMenu = @nama";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@nama", nama);
                if (currentId.HasValue) cmd.Parameters.AddWithValue("@id", currentId.Value);

                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }

        private void LoadDataMenu()
        {
            if (MenuId != null)
            {
                using (SqlConnection conn = Koneksi.GetConnection())
                {
                    try
                    {
                        conn.Open();
                        string query = @"SELECT NamaMenu, Harga, Stok, KategoriId FROM Menu WHERE Id = @id";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@id", MenuId);
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            txtNama.Text = reader["NamaMenu"].ToString();
                            txtHarga.Text = reader["Harga"].ToString();
                            txtStok.Text = reader["Stok"].ToString();
                            cmbKategori.SelectedValue = Convert.ToInt32(reader["KategoriId"]);
                        }
                        reader.Close();
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("Gagal memuat detail menu");
                    }
                }
            }

            dgvMenu.Rows.Clear();

            if (dgvMenu.Columns.Count == 0)
            {
                dgvMenu.Columns.Add("Id", "ID");
                dgvMenu.Columns.Add("NamaMenu", "Nama Menu");
                dgvMenu.Columns.Add("Harga", "Harga");
                dgvMenu.Columns.Add("Stok", "Stok");
                dgvMenu.Columns.Add("Kategori", "Kategori");

                dgvMenu.Columns["Harga"].DefaultCellStyle.Format = "C0";
                dgvMenu.Columns["Harga"].DefaultCellStyle.FormatProvider = new System.Globalization.CultureInfo("id-ID");
            }

            using (SqlConnection conn = Koneksi.GetConnection())
            {
                try
                {
                    conn.Open();
                    string query = @"SELECT p.Id, p.NamaMenu, p.Harga, p.Stok, k.NamaKategori 
                             FROM Menu p 
                             LEFT JOIN Kategori k ON p.KategoriId = k.Id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        dgvMenu.Rows.Add(
                            reader["Id"],
                            reader["NamaMenu"],
                            reader["Harga"],
                            reader["Stok"],
                            reader["NamaKategori"]
                        );
                    }
                    reader.Close();
                }
                catch (Exception)
                {
                    MessageBox.Show("Gagal menampilkan daftar data");
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadDataMenu();
            MessageBox.Show("Data telah berhasil diperbarui.", "Refresh Selesai", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            int? id = GetSelectedMenuId();
            if (id == null)
            {
                MessageBox.Show("Pilih produk yang ingin dihapus.");
                return;
            }
            DialogResult result = MessageBox.Show("Yakin ingin menghapus menu ini?","Konfirmasi Hapus",MessageBoxButtons.YesNo,MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                using (SqlConnection conn = Koneksi.GetConnection())
                {
                    try
                    {
                        conn.Open();
                        string query = "DELETE FROM Produk WHERE Id = @id";
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Produk berhasil dihapus!");
                        LoadDataMenu();
                    }
                    catch (Exception)
                    {
                        MessageBox.Show("Gagal menghapus produk");
                    }
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            int? id = GetSelectedMenuId();
            if (id == null)
            {
                MessageBox.Show("Pilih menu yang ingin diedit.");
                return;
            }
            this.MenuId = id;
            LoadDataMenu();
            btnTambah.Text = "Simpan Perubahan";
            txtNama.Focus();
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            if (string.IsNullOrWhiteSpace(txtNama.Text))
            {
                errorProvider1.SetError(txtNama, "Nama tidak boleh kosong.");
                return;
            }
            if (IsNamaDuplikat(txtNama.Text.Trim(), MenuId))
            {
                MessageBox.Show("Nama produk sudah ada! Gunakan nama lain.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = Koneksi.GetConnection())
            {
                try
                {
                    conn.Open();
                    string query;
                    if (MenuId.HasValue)
                        query = @"UPDATE Menu SET NamaMenu=@nama, Harga=@harga, Stok=@stok, KategoriId=@kategori WHERE Id=@id";
                    else
                        query = @"INSERT INTO Menu (NamaMenu, Harga, Stok, KategoriId) VALUES (@nama, @harga, @stok, @kategori)";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@nama", txtNama.Text.Trim());
                    cmd.Parameters.AddWithValue("@harga", Convert.ToDecimal(txtHarga.Text));
                    cmd.Parameters.AddWithValue("@stok", Convert.ToInt32(txtStok.Text));
                    cmd.Parameters.AddWithValue("@kategori", ((KeyValuePair<int, string>)cmbKategori.SelectedItem).Key);

                    if (MenuId.HasValue) cmd.Parameters.AddWithValue("@id", MenuId);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show(MenuId.HasValue ? "Data berhasil diupdate!" : "Data berhasil ditambah!");

                    LoadDataMenu();
                    ClearInput();
                }
                catch (Exception)
                {
                    MessageBox.Show("Gagal melakukan aksi");
                }
            }
        }

        private void btnKategori_Click(object sender, EventArgs e)
        {
            FormKategori ktgr = new FormKategori();
            ktgr.ShowDialog();
        }
    }
}
