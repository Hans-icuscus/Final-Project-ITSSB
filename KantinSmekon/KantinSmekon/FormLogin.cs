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
using static KantinSmekon.Var;

namespace KantinSmekon
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = Koneksi.GetConnection())
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand(
                "SELECT Id, Username FROM [User] WHERE Username = @user AND Password = @pass", conn);
                cmd.Parameters.AddWithValue("@user", txtUser.Text.Trim());
                cmd.Parameters.AddWithValue("@pass", txtPass.Text.Trim());
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    LoggedInUserId = Convert.ToInt32(reader["Id"]);
                    LoggedInUsername = reader["Username"].ToString();
                    MainMenu formMenu = new MainMenu();
                    this.Hide();
                    formMenu.ShowDialog();
                    this.Show();
                }
                else
                {
                    MessageBox.Show("Login gagal. Cek username dan password.");
                }
            }
        }

        private void btnKeluar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {
            this.AcceptButton = btnLogin;
        }
    }
}
