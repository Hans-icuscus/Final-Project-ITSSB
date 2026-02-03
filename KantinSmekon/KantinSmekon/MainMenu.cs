using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static KantinSmekon.Var;

namespace KantinSmekon
{
    public partial class MainMenu : Form
    {
        public MainMenu()
        {
            InitializeComponent();
        }
        private void loadprofilpic()
        {
            try
            {
                string imageUrl = "https://picsum.photos/200";

                profilPic.SizeMode = PictureBoxSizeMode.StretchImage;
                profilPic.LoadAsync(imageUrl);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat foto profil: " + ex.Message);
            }
        }

        private void MainMenu_Load(object sender, EventArgs e)
        {
            labelGreet.Text = $"Halo, {LoggedInUsername}!\nApa yang ingin Anda lakukan hari ini?";
            labelName.Text = $"{LoggedInUsername}";
            labelTime.Text = "Waktu Login: " + DateTime.Now.ToString("dddd, dd MMMM yyyy HH:mm");
            loadprofilpic();
        }

        private void btnOut_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Apakah Anda yakin ingin logout?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                this.Hide();

                FormLogin formLogin = new FormLogin();
                formLogin.ShowDialog();

                this.Close();
            }
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            FormMenu form = new FormMenu();
            form.ShowDialog();
        }

        private void btnKategori_Click(object sender, EventArgs e)
        {
            FormKategori form = new FormKategori();
            form.ShowDialog();
        }

        private void btnTransaksi_Click(object sender, EventArgs e)
        {
            FormTransaksi form = new FormTransaksi();
            form.ShowDialog();
        }

        private void btnLaporan_Click(object sender, EventArgs e)
        {
            FormLaporan form = new FormLaporan();
            form.ShowDialog();
        }

        private void profilPic_Paint(object sender, PaintEventArgs e)
        {
            System.Drawing.Drawing2D.GraphicsPath gp = new System.Drawing.Drawing2D.GraphicsPath();
            gp.AddEllipse(0, 0, profilPic.Width - 1, profilPic.Height - 1);
            profilPic.Region = new Region(gp);
        }
    }
}
