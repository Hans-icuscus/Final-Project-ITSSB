using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace KantinSmekon
{
    public partial class FormLaporan : Form
    {
        public FormLaporan()
        {
            InitializeComponent();
        }

        private void SetupChart()
        {
            chartPenjualan.Series.Clear();
            var series = new Series("Penjualan")
            {
                ChartType = SeriesChartType.Line,
                BorderWidth = 3,
                MarkerStyle = MarkerStyle.Circle
            };
            chartPenjualan.Series.Add(series);
        }

        private void LoadLaporan()
        {
            string filter = "";
            switch (cmbJenis.Text)
            {
                case "Hari Ini":
                    filter = "CAST(TanggalWaktu AS DATE) = CAST(GETDATE() AS DATE)";
                    break;
                case "Bulan Ini":
                    filter = "MONTH(TanggalWaktu) = MONTH(GETDATE()) AND YEAR(TanggalWaktu) = YEAR(GETDATE())";
                    break;
                case "Tahun Ini":
                    filter = "YEAR(TanggalWaktu) = YEAR(GETDATE())";
                    break;
            }

            using (SqlConnection conn = Koneksi.GetConnection())
            {
                try
                {
                    conn.Open();

                    string query = $@"SELECT Id, TanggalWaktu, TotalHarga FROM Transaksi 
                                      WHERE {filter} ORDER BY TanggalWaktu ASC";

                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvPenjualan.DataSource = dt;
                    dgvPenjualan.Columns["TotalHarga"].DefaultCellStyle.Format = "N0";
                    dgvPenjualan.Columns["TanggalWaktu"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";

                    decimal total = 0;
                    chartPenjualan.Series["Penjualan"].Points.Clear();

                    foreach (DataRow row in dt.Rows)
                    {
                        decimal harga = Convert.ToDecimal(row["TotalHarga"]);
                        total += harga;

                        chartPenjualan.Series["Penjualan"].Points.AddXY(
                            Convert.ToDateTime(row["TanggalWaktu"]).ToString("dd/MM"),
                            harga
                        );
                    }

                    labelTotal.Text = "Total Penjualan: Rp " + total.ToString("N0");
                }
                catch (Exception)
                {
                    MessageBox.Show("Gagal memuat laporan");
                }
            }
        }

        private void FormLaporan_Load(object sender, EventArgs e)
        {
            cmbJenis.Items.Add("Hari Ini");
            cmbJenis.Items.Add("Bulan Ini");
            cmbJenis.Items.Add("Tahun Ini");
            cmbJenis.SelectedIndex = 0;

            SetupChart();
            LoadLaporan();
        }

        private void cmbJenis_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadLaporan();
        }
    }
}