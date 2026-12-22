using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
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
            connectionString = ConfigurationManager.ConnectionStrings["GameEconomyConnectionString"].ConnectionString;
        }

        private void btn_connection_Click(object sender, EventArgs e)
        {
            try
            {
                bool baglantiAcik = false;
                using (SqlConnection baglanti = new SqlConnection(connectionString))
                {
                    baglanti.Open();
                    if (baglanti.State == ConnectionState.Open)
                    {
                        baglantiAcik = true;
                        MessageBox.Show(
                            "Bağlantı başarılı! 1 saniye sonra ana ekrana yönlendirileceksiniz.",
                            "Bağlantı AÇIK",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }

                if (baglantiAcik)
                {
                    Thread.Sleep(1000);
                    Form_Main form2 = new Form_Main();
                    this.Hide();
                    form2.ShowDialog();
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bağlantı hatası: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
