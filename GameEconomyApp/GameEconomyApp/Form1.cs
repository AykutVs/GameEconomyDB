using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

namespace GameEconomyApp
{
    public partial class Form1 : Form
    {
        private readonly string connectionString;

        public Form1()
        {
            InitializeComponent();
            Theme.Apply(this);
            connectionString = ConfigurationManager.ConnectionStrings["GameEconomyConnectionString"].ConnectionString;
        }

        private void btn_connection_Click(object sender, EventArgs e)
        {
            btn_connection.Enabled = false;
            lbl_status.ForeColor = Theme.Accent;
            lbl_status.Text = "Veritabanına bağlanılıyor...";
            Application.DoEvents();

            try
            {
                bool baglantiAcik = false;
                using (SqlConnection baglanti = new SqlConnection(connectionString))
                {
                    baglanti.Open();
                    if (baglanti.State == ConnectionState.Open)
                    {
                        baglantiAcik = true;
                        lbl_status.ForeColor = Color.FromArgb(52, 211, 153);
                        lbl_status.Text = "● Bağlantı başarılı! Ana ekrana geçiliyor...";
                        Application.DoEvents();
                    }
                }

                if (baglantiAcik)
                {
                    Thread.Sleep(600);
                    Form_Main form2 = new Form_Main();
                    this.Hide();
                    form2.ShowDialog();
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                btn_connection.Enabled = true;
                lbl_status.ForeColor = Theme.Danger;
                lbl_status.Text = "● Bağlantı kurulamadı.";
                MessageBox.Show("Bağlantı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
