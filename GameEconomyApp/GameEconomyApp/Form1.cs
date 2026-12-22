using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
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

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadAccounts();
        }

        private void LoadAccounts()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    DataTable dt = new DataTable();
                    new SqlDataAdapter("SELECT player_id, username FROM Players ORDER BY player_id", connection).Fill(dt);
                    combo_account.DataSource = dt;
                    combo_account.DisplayMember = "username";
                    combo_account.ValueMember = "player_id";
                }

                lbl_status.ForeColor = Theme.TextMuted;
                lbl_status.Text = "Hesabınızı seçerek veya yeni kayıt oluşturarak giriş yapabilirsiniz.";
            }
            catch (Exception ex)
            {
                lbl_status.ForeColor = Theme.Danger;
                lbl_status.Text = "Sunucuya bağlanılamadı: " + ex.Message;
            }
        }

        private void OpenMarketplace(int playerId, string username)
        {
            Form_Main mainForm = new Form_Main(playerId, username);
            this.Hide();
            DialogResult result = mainForm.ShowDialog();
            if (result == DialogResult.Retry)
            {
                this.Show();
                LoadAccounts();
            }
            else
            {
                this.Close();
            }
        }

        private void btn_login_Click(object sender, EventArgs e)
        {
            if (combo_account.SelectedValue == null)
            {
                MessageBox.Show("Lütfen bir üye hesabı seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int playerId = Convert.ToInt32(combo_account.SelectedValue);
            string username = combo_account.Text;

            try
            {
                bool isBanned;
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("SELECT is_banned FROM Players WHERE player_id = @id", connection))
                {
                    cmd.Parameters.AddWithValue("@id", playerId);
                    connection.Open();
                    object result = cmd.ExecuteScalar();
                    if (result == null)
                    {
                        MessageBox.Show("Seçili üye bulunamadı.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    isBanned = Convert.ToBoolean(result);
                }

                if (isBanned)
                {
                    MessageBox.Show(
                        "Bu hesap askıya alınmış (banlı) olduğu için giriş yapamazsınız.",
                        "Hesap Askıda",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                OpenMarketplace(playerId, username);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Giriş sırasında hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_register_Click(object sender, EventArgs e)
        {
            string username = txt_new_username.Text.Trim();
            if (username == "")
            {
                MessageBox.Show("Lütfen bir kullanıcı adı giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal balance;
            string normalized = txt_start_balance.Text.Trim().Replace(',', '.');
            if (!decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out balance) || balance < 0)
            {
                MessageBox.Show("Başlangıç bakiyesi 0 veya büyük bir sayı olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                int newId;
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Players (username, gold_balance, is_banned) OUTPUT INSERTED.player_id VALUES (@u, @g, 0)",
                    connection))
                {
                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@g", balance);
                    connection.Open();
                    newId = Convert.ToInt32(cmd.ExecuteScalar());
                }

                txt_new_username.Clear();
                OpenMarketplace(newId, username);
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    MessageBox.Show("Bu kullanıcı adı zaten kayıtlı. Yukarıdan seçip giriş yapabilirsiniz.", "Kayıtlı Üye", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Kayıt sırasında hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt sırasında hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
