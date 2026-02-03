using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace KantinSmekon
{
    public partial class FormTransaksi : Form
    {
        DataTable dtMenu;
        decimal totalBelanja = 0;

        public FormTransaksi()
        {
            InitializeComponent();
        }
        private void FormTransaksi_Load(object sender, EventArgs e)
        {
            SetupGridKeranjang();
            LoadMenuToCombo();
            numJumlah.Value = 1;
        }

        private void SetupGridKeranjang()
        {
            dgvKeranjang.Columns.Clear();
            dgvKeranjang.Columns.Add("MenuId", "ID");
            dgvKeranjang.Columns.Add("NamaMenu", "Nama Produk");
            dgvKeranjang.Columns.Add("Harga", "Harga Satuan");
            dgvKeranjang.Columns.Add("Jumlah", "Qty");
            dgvKeranjang.Columns.Add("Subtotal", "Subtotal");

            dgvKeranjang.Columns["Harga"].DefaultCellStyle.Format = "N0";
            dgvKeranjang.Columns["Subtotal"].DefaultCellStyle.Format = "N0";
            dgvKeranjang.AllowUserToAddRows = false;
        }

        private void LoadMenuToCombo()
        {
            using (SqlConnection conn = Koneksi.GetConnection())
            {
                string query = "SELECT Id, NamaMenu, Harga, Stok FROM Menu";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                dtMenu = new DataTable();
                da.Fill(dtMenu);

                cmbMenu.DataSource = dtMenu;
                cmbMenu.DisplayMember = "NamaMenu";
                cmbMenu.ValueMember = "Id";
                cmbMenu.SelectedIndex = -1;
            }
        }

        private void HitungTotalBelanja()
        {
            totalBelanja = 0;
            foreach (DataGridViewRow row in dgvKeranjang.Rows)
            {
                totalBelanja += Convert.ToDecimal(row.Cells["Subtotal"].Value);
            }
            labelTotal.Text = "Total Rp " + totalBelanja.ToString("N0");
        }

        private void ResetForm()
        {
            dgvKeranjang.Rows.Clear();
            totalBelanja = 0;
            labelTotal.Text = "Total Rp 0";
            LoadMenuToCombo();
        }

        private void btnSimpan_Click_1(object sender, EventArgs e)
        {
            if (dgvKeranjang.Rows.Count == 0)
            {
                MessageBox.Show("Keranjang masih kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection conn = Koneksi.GetConnection())
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    string queryTransaksi = @"INSERT INTO Transaksi (TanggalWaktu, TotalHarga) VALUES (GETDATE(), @total); SELECT SCOPE_IDENTITY();";

                    SqlCommand cmdTrans = new SqlCommand(queryTransaksi, conn, transaction);
                    cmdTrans.Parameters.AddWithValue("@total", totalBelanja);
                    int newTransaksiId = Convert.ToInt32(cmdTrans.ExecuteScalar());

                    foreach (DataGridViewRow row in dgvKeranjang.Rows)
                    {
                        int menuId = Convert.ToInt32(row.Cells["MenuId"].Value);
                        int qty = Convert.ToInt32(row.Cells["Jumlah"].Value);
                        decimal harga = Convert.ToDecimal(row.Cells["Harga"].Value);
                        decimal subtotal = Convert.ToDecimal(row.Cells["Subtotal"].Value);

                        string queryDetail = @"INSERT INTO DetailTransaksi (TransaksiId, MenuId, Jumlah, HargaSaatItu, Subtotal) 
                                               VALUES (@tId, @mId, @qty, @harga, @sub)";
                        SqlCommand cmdDetail = new SqlCommand(queryDetail, conn, transaction);
                        cmdDetail.Parameters.AddWithValue("@tId", newTransaksiId);
                        cmdDetail.Parameters.AddWithValue("@mId", menuId);
                        cmdDetail.Parameters.AddWithValue("@qty", qty);
                        cmdDetail.Parameters.AddWithValue("@harga", harga);
                        cmdDetail.Parameters.AddWithValue("@sub", subtotal);
                        cmdDetail.ExecuteNonQuery();

                        string queryUpdateStok = "UPDATE Menu SET Stok = Stok - @qty WHERE Id = @mId";
                        SqlCommand cmdStok = new SqlCommand(queryUpdateStok, conn, transaction);
                        cmdStok.Parameters.AddWithValue("@qty", qty);
                        cmdStok.Parameters.AddWithValue("@mId", menuId);
                        cmdStok.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    MessageBox.Show("Transaksi Berhasil Disimpan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ResetForm();
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    MessageBox.Show("Transaksi Gagal: ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvKeranjang_SelectionChanged(object sender, EventArgs e)
        {
            if (cmbMenu.SelectedIndex != -1 && dtMenu != null)
            {
                DataRowView selectedRow = (DataRowView)cmbMenu.SelectedItem;
                labelHarga.Text = Convert.ToDecimal(selectedRow["Harga"]).ToString("N0");
                labelStok.Text = "Stok: " + selectedRow["Stok"].ToString();
            }
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            if (cmbMenu.SelectedIndex == -1) return;

            DataRowView row = (DataRowView)cmbMenu.SelectedItem;
            int id = Convert.ToInt32(row["Id"]);
            string nama = row["NamaMenu"].ToString();
            decimal harga = Convert.ToDecimal(row["Harga"]);
            int qty = (int)numJumlah.Value;
            int stokTersedia = Convert.ToInt32(row["Stok"]);

            if (qty > stokTersedia)
            {
                MessageBox.Show($"Stok tidak cukup! Tersedia: {stokTersedia}", "Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (qty <= 0) return;

            decimal subtotal = harga * qty;

            dgvKeranjang.Rows.Add(id, nama, harga, qty, subtotal);

            HitungTotalBelanja();
            numJumlah.Value = 1;
        }

        private void cmbMenu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbMenu.SelectedIndex != -1 && cmbMenu.SelectedItem != null)
            {
                try
                {
                    
                    DataRowView row = (DataRowView)cmbMenu.SelectedItem;

                    decimal harga = Convert.ToDecimal(row["Harga"]);
                    int stok = Convert.ToInt32(row["Stok"]);

                    labelHarga.Text = "Rp " + harga.ToString("N0");
                    labelStok.Text = "Stok: " + stok.ToString();

                    labelStok.ForeColor = (stok <= 0) ? Color.Red : Color.Black;
                }
                catch (Exception)
                {
                    MessageBox.Show("Gagal memuat data");
                }
            }
            else
            {
                labelHarga.Text = "Rp 0";
                labelStok.Text = "Stok: 0";
            }
        }

        private void numJumlah_ValueChanged(object sender, EventArgs e)
        {
            if (cmbMenu.SelectedIndex != -1)
            {

                DataRowView row = (DataRowView)cmbMenu.SelectedItem;
                decimal hargaSatuan = Convert.ToDecimal(row["Harga"]);

                int jumlah = (int)numJumlah.Value;

                decimal subtotal = hargaSatuan * jumlah;
                labelHarga.Text = "Rp " + subtotal.ToString("N0");
            }
        }
    }
}