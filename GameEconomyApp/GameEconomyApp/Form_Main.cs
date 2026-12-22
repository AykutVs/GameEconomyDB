using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace GameEconomyApp
{
    public partial class Form_Main : Form
    {
        private readonly string connectionString;

        public Form_Main()
        {
            InitializeComponent();
            connectionString = ConfigurationManager.ConnectionStrings["GameEconomyConnectionString"].ConnectionString;
        }

        private void Form_Main_Load(object sender, EventArgs e)
        {
            LoadCombos();
            LoadPlayers();
            LoadInventory();
            LoadMarket();
            LoadTrades();
            LoadReport("SELECT * FROM v_player_net_worth ORDER BY [TOPLAM SERVET] DESC");
        }

        private bool TryParseDecimal(string text, out decimal value)
        {
            string normalized = text.Trim().Replace(',', '.');
            return decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
        }

        private void BindCombo(ComboBox combo, DataTable source, string displayMember, string valueMember)
        {
            object previousValue = combo.SelectedValue;
            combo.DataSource = source.Copy();
            combo.DisplayMember = displayMember;
            combo.ValueMember = valueMember;
            if (previousValue != null && !(previousValue is DataRowView))
            {
                try
                {
                    combo.SelectedValue = previousValue;
                }
                catch
                {
                    // Eski değer artık yoksa ilk öğe seçili kalsın
                }
            }
        }

        private void LoadCombos()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    DataTable dtPlayers = new DataTable();
                    new SqlDataAdapter("SELECT player_id, username FROM Players ORDER BY player_id", connection).Fill(dtPlayers);

                    DataTable dtItems = new DataTable();
                    new SqlDataAdapter("SELECT item_id, name FROM Items ORDER BY item_id", connection).Fill(dtItems);

                    BindCombo(combo_inv_player, dtPlayers, "username", "player_id");
                    BindCombo(combo_list_seller, dtPlayers, "username", "player_id");
                    BindCombo(combo_buy_buyer, dtPlayers, "username", "player_id");
                    BindCombo(combo_trade_sender, dtPlayers, "username", "player_id");
                    BindCombo(combo_trade_receiver, dtPlayers, "username", "player_id");

                    BindCombo(combo_inv_item, dtItems, "name", "item_id");
                    BindCombo(combo_list_item, dtItems, "name", "item_id");
                    BindCombo(combo_trade_sender_item, dtItems, "name", "item_id");
                    BindCombo(combo_trade_receiver_item, dtItems, "name", "item_id");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Listeler yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FillGrid(DataGridView grid, string query)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    DataTable dt = new DataTable();
                    SqlDataAdapter da = new SqlDataAdapter(query, connection);
                    da.Fill(dt);
                    grid.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veriler getirilirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // 1. OYUNCULAR SEKMESİ
        // =====================================================================
        private void LoadPlayers()
        {
            FillGrid(
                dgv_players,
                "SELECT player_id AS [ID], username AS [KULLANICI ADI], gold_balance AS [ALTIN], is_banned AS [BANLI MI], created_at AS [KAYIT TARİHİ] FROM Players ORDER BY player_id");
        }

        private void ClearPlayerFields()
        {
            txt_username.Clear();
            txt_gold.Clear();
            chk_banned.Checked = false;
        }

        private void btn_player_list_Click(object sender, EventArgs e)
        {
            LoadPlayers();
        }

        private void btn_player_add_Click(object sender, EventArgs e)
        {
            string username = txt_username.Text.Trim();
            if (username == "")
            {
                MessageBox.Show("Kullanıcı adı boş bırakılamaz.");
                return;
            }

            decimal gold;
            if (!TryParseDecimal(txt_gold.Text, out gold) || gold < 0)
            {
                MessageBox.Show("Lütfen geçerli ve 0 veya büyük bir altın miktarı giriniz.");
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("INSERT INTO Players (username, gold_balance, is_banned) VALUES (@u, @g, @b)", connection))
                    {
                        cmd.Parameters.AddWithValue("@u", username);
                        cmd.Parameters.AddWithValue("@g", gold);
                        cmd.Parameters.AddWithValue("@b", chk_banned.Checked);
                        connection.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Oyuncu başarıyla eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearPlayerFields();
                LoadPlayers();
                LoadCombos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Oyuncu eklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_player_start_update_Click(object sender, EventArgs e)
        {
            if (dgv_players.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen güncellemek için listeden bir oyuncu seçiniz.");
                return;
            }

            DataGridViewRow row = dgv_players.SelectedRows[0];
            txt_username.Text = row.Cells[1].Value.ToString();
            txt_gold.Text = Convert.ToDecimal(row.Cells[2].Value).ToString("0.00", CultureInfo.InvariantCulture);
            chk_banned.Checked = Convert.ToBoolean(row.Cells[3].Value);
        }

        private void btn_player_update_Click(object sender, EventArgs e)
        {
            if (dgv_players.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen güncellemek için listeden bir oyuncu seçiniz.");
                return;
            }

            string username = txt_username.Text.Trim();
            if (username == "")
            {
                MessageBox.Show("Kullanıcı adı boş bırakılamaz.");
                return;
            }

            decimal gold;
            if (!TryParseDecimal(txt_gold.Text, out gold) || gold < 0)
            {
                MessageBox.Show("Lütfen geçerli ve 0 veya büyük bir altın miktarı giriniz.");
                return;
            }

            int playerId = Convert.ToInt32(dgv_players.SelectedRows[0].Cells[0].Value);

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("UPDATE Players SET username=@u, gold_balance=@g, is_banned=@b WHERE player_id=@id", connection))
                    {
                        cmd.Parameters.AddWithValue("@u", username);
                        cmd.Parameters.AddWithValue("@g", gold);
                        cmd.Parameters.AddWithValue("@b", chk_banned.Checked);
                        cmd.Parameters.AddWithValue("@id", playerId);
                        connection.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Oyuncu güncellendi. Altın veya ban değiştiyse trg_players_audit otomatik olarak AuditLogs'a yazdı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearPlayerFields();
                LoadPlayers();
                LoadCombos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Oyuncu güncellenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_player_delete_Click(object sender, EventArgs e)
        {
            if (dgv_players.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek için listeden bir oyuncu seçiniz.");
                return;
            }

            int playerId = Convert.ToInt32(dgv_players.SelectedRows[0].Cells[0].Value);
            string username = dgv_players.SelectedRows[0].Cells[1].Value.ToString();

            DialogResult onay = MessageBox.Show(
                username + " oyuncusunu silmek istediğinize emin misiniz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (onay != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM Players WHERE player_id=@id", connection))
                    {
                        cmd.Parameters.AddWithValue("@id", playerId);
                        connection.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Oyuncu silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearPlayerFields();
                LoadPlayers();
                LoadCombos();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    MessageBox.Show("Bu oyuncunun envanter, ilan, takas veya log kaydı olduğu için silinemez.", "İlişkili Kayıt", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Silme işlemi sırasında hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme işlemi sırasında hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // 2. ENVANTER SEKMESİ
        // =====================================================================
        private void LoadInventory()
        {
            FillGrid(
                dgv_inventory,
                "SELECT pi.inventory_id AS [ENVANTER ID], p.username AS [OYUNCU], it.name AS [EŞYA], pi.quantity AS [MİKTAR], pi.updated_at AS [GÜNCELLEME TARİHİ] " +
                "FROM PlayerInventory AS pi " +
                "INNER JOIN Players AS p ON pi.player_id = p.player_id " +
                "INNER JOIN Items AS it ON pi.item_id = it.item_id " +
                "ORDER BY p.player_id, it.item_id");
        }

        private void btn_inv_list_Click(object sender, EventArgs e)
        {
            LoadInventory();
        }

        private void btn_inv_save_Click(object sender, EventArgs e)
        {
            if (combo_inv_player.SelectedValue == null || combo_inv_item.SelectedValue == null)
            {
                MessageBox.Show("Lütfen oyuncu ve eşya seçiniz.");
                return;
            }

            int qty;
            if (!int.TryParse(txt_inv_qty.Text.Trim(), out qty))
            {
                MessageBox.Show("Lütfen miktar alanına bir tam sayı giriniz.");
                return;
            }

            int playerId = Convert.ToInt32(combo_inv_player.SelectedValue);
            int itemId = Convert.ToInt32(combo_inv_item.SelectedValue);
            StringBuilder sqlMessages = new StringBuilder();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.InfoMessage += delegate (object s, SqlInfoMessageEventArgs args)
                    {
                        sqlMessages.AppendLine(args.Message);
                    };

                    connection.Open();

                    bool exists;
                    using (SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM PlayerInventory WHERE player_id=@p AND item_id=@i", connection))
                    {
                        checkCmd.Parameters.AddWithValue("@p", playerId);
                        checkCmd.Parameters.AddWithValue("@i", itemId);
                        exists = Convert.ToInt32(checkCmd.ExecuteScalar()) > 0;
                    }

                    string sql = exists
                        ? "UPDATE PlayerInventory SET quantity=@q, updated_at=SYSDATETIME() WHERE player_id=@p AND item_id=@i"
                        : "INSERT INTO PlayerInventory (player_id, item_id, quantity) VALUES (@p, @i, @q)";

                    using (SqlCommand cmd = new SqlCommand(sql, connection))
                    {
                        cmd.Parameters.AddWithValue("@p", playerId);
                        cmd.Parameters.AddWithValue("@i", itemId);
                        cmd.Parameters.AddWithValue("@q", qty);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Envanter miktarı kaydedildi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadInventory();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 3609 || ex.Message.ToLowerInvariant().Contains("trigger"))
                {
                    string extra = sqlMessages.Length > 0 ? "\n\nSQL Mesajı: " + sqlMessages.ToString().Trim() : "";
                    MessageBox.Show(
                        "Trigger işlemi geri aldı (ROLLBACK): Envanter miktarı negatif olamaz!" + extra,
                        "Trigger Engelledi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("Envanter kaydedilirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                LoadInventory();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Envanter kaydedilirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // 3. PAZAR YERİ SEKMESİ (sp_buy_listing)
        // =====================================================================
        private void LoadMarket()
        {
            FillGrid(
                dgv_market,
                "SELECT ml.listing_id AS [İLAN ID], p.username AS [SATICI], it.name AS [EŞYA], it.base_price AS [TABAN FİYAT], " +
                "ml.quantity AS [ADET], ml.unit_price AS [BİRİM FİYAT], ml.status AS [DURUM] " +
                "FROM MarketListings AS ml " +
                "INNER JOIN Players AS p ON ml.seller_id = p.player_id " +
                "INNER JOIN Items AS it ON ml.item_id = it.item_id " +
                "ORDER BY ml.listing_id DESC");
        }

        private void btn_market_list_Click(object sender, EventArgs e)
        {
            LoadMarket();
        }

        private void btn_list_add_Click(object sender, EventArgs e)
        {
            if (combo_list_seller.SelectedValue == null || combo_list_item.SelectedValue == null)
            {
                MessageBox.Show("Lütfen satıcı ve eşya seçiniz.");
                return;
            }

            int qty;
            if (!int.TryParse(txt_list_qty.Text.Trim(), out qty) || qty <= 0)
            {
                MessageBox.Show("Adet 0'dan büyük bir tam sayı olmalıdır.");
                return;
            }

            decimal price;
            if (!TryParseDecimal(txt_list_price.Text, out price) || price <= 0)
            {
                MessageBox.Show("Birim fiyat 0'dan büyük olmalıdır.");
                return;
            }

            int sellerId = Convert.ToInt32(combo_list_seller.SelectedValue);
            int itemId = Convert.ToInt32(combo_list_item.SelectedValue);

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(
                        "INSERT INTO MarketListings (seller_id, item_id, quantity, unit_price, status) VALUES (@s, @i, @q, @p, N'ACTIVE')",
                        connection))
                    {
                        cmd.Parameters.AddWithValue("@s", sellerId);
                        cmd.Parameters.AddWithValue("@i", itemId);
                        cmd.Parameters.AddWithValue("@q", qty);
                        cmd.Parameters.AddWithValue("@p", price);
                        connection.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show(
                    "İlan eklendi. Fiyat taban fiyatın 5x üstü veya 0.1x altıysa trg_market_price_anomaly otomatik AuditLogs'a yazdı.",
                    "Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                txt_list_qty.Clear();
                txt_list_price.Clear();
                LoadMarket();
            }
            catch (Exception ex)
            {
                MessageBox.Show("İlan eklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_buy_Click(object sender, EventArgs e)
        {
            if (dgv_market.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen satın almak için listeden bir ilan seçiniz.");
                return;
            }

            if (combo_buy_buyer.SelectedValue == null)
            {
                MessageBox.Show("Lütfen alıcı oyuncuyu seçiniz.");
                return;
            }

            int buyQty;
            if (!int.TryParse(txt_buy_qty.Text.Trim(), out buyQty) || buyQty <= 0)
            {
                MessageBox.Show("Alınacak adet 0'dan büyük bir tam sayı olmalıdır.");
                return;
            }

            int listingId = Convert.ToInt32(dgv_market.SelectedRows[0].Cells[0].Value);
            int buyerId = Convert.ToInt32(combo_buy_buyer.SelectedValue);
            StringBuilder sqlMessages = new StringBuilder();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.InfoMessage += delegate (object s, SqlInfoMessageEventArgs args)
                    {
                        sqlMessages.AppendLine(args.Message);
                    };

                    using (SqlCommand cmd = new SqlCommand("sp_buy_listing", connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@buyer_id", buyerId);
                        cmd.Parameters.AddWithValue("@listing_id", listingId);
                        cmd.Parameters.AddWithValue("@buy_qty", buyQty);
                        connection.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                string msg = sqlMessages.Length > 0 ? sqlMessages.ToString().Trim() : "İşlem tamamlandı.";
                MessageBoxIcon icon = msg.StartsWith("HATA") ? MessageBoxIcon.Warning : MessageBoxIcon.Information;
                MessageBox.Show(msg, "sp_buy_listing Sonucu", MessageBoxButtons.OK, icon);

                LoadMarket();
                LoadPlayers();
                LoadInventory();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Satın alma sırasında hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // 4. TAKAS SEKMESİ (sp_execute_trade)
        // =====================================================================
        private void LoadTrades()
        {
            FillGrid(
                dgv_trades,
                "SELECT t.trade_id AS [TAKAS ID], s.username AS [GÖNDEREN], r.username AS [ALICI], t.status AS [DURUM], t.created_at AS [TARİH] " +
                "FROM Trades AS t " +
                "INNER JOIN Players AS s ON t.sender_id = s.player_id " +
                "INNER JOIN Players AS r ON t.receiver_id = r.player_id " +
                "ORDER BY t.trade_id DESC");
        }

        private void btn_trade_list_Click(object sender, EventArgs e)
        {
            LoadTrades();
        }

        private void btn_trade_execute_Click(object sender, EventArgs e)
        {
            if (combo_trade_sender.SelectedValue == null || combo_trade_receiver.SelectedValue == null ||
                combo_trade_sender_item.SelectedValue == null || combo_trade_receiver_item.SelectedValue == null)
            {
                MessageBox.Show("Lütfen her iki oyuncu ve eşya seçimlerini tamamlayınız.");
                return;
            }

            int senderId = Convert.ToInt32(combo_trade_sender.SelectedValue);
            int receiverId = Convert.ToInt32(combo_trade_receiver.SelectedValue);
            if (senderId == receiverId)
            {
                MessageBox.Show("Gönderen ve alıcı aynı oyuncu olamaz.");
                return;
            }

            int senderQty;
            int receiverQty;
            if (!int.TryParse(txt_trade_sender_qty.Text.Trim(), out senderQty) || senderQty <= 0 ||
                !int.TryParse(txt_trade_receiver_qty.Text.Trim(), out receiverQty) || receiverQty <= 0)
            {
                MessageBox.Show("Her iki tarafın adet bilgisi 0'dan büyük bir tam sayı olmalıdır.");
                return;
            }

            int senderItemId = Convert.ToInt32(combo_trade_sender_item.SelectedValue);
            int receiverItemId = Convert.ToInt32(combo_trade_receiver_item.SelectedValue);
            StringBuilder sqlMessages = new StringBuilder();

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.InfoMessage += delegate (object s, SqlInfoMessageEventArgs args)
                    {
                        sqlMessages.AppendLine(args.Message);
                    };

                    connection.Open();

                    int tradeId;
                    using (SqlCommand cmdTrade = new SqlCommand(
                        "INSERT INTO Trades (sender_id, receiver_id, status) OUTPUT INSERTED.trade_id VALUES (@s, @r, N'PENDING')",
                        connection))
                    {
                        cmdTrade.Parameters.AddWithValue("@s", senderId);
                        cmdTrade.Parameters.AddWithValue("@r", receiverId);
                        tradeId = Convert.ToInt32(cmdTrade.ExecuteScalar());
                    }

                    using (SqlCommand cmdItem1 = new SqlCommand(
                        "INSERT INTO TradeItems (trade_id, player_id, item_id, quantity) VALUES (@t, @p, @i, @q)",
                        connection))
                    {
                        cmdItem1.Parameters.AddWithValue("@t", tradeId);
                        cmdItem1.Parameters.AddWithValue("@p", senderId);
                        cmdItem1.Parameters.AddWithValue("@i", senderItemId);
                        cmdItem1.Parameters.AddWithValue("@q", senderQty);
                        cmdItem1.ExecuteNonQuery();
                    }

                    using (SqlCommand cmdItem2 = new SqlCommand(
                        "INSERT INTO TradeItems (trade_id, player_id, item_id, quantity) VALUES (@t, @p, @i, @q)",
                        connection))
                    {
                        cmdItem2.Parameters.AddWithValue("@t", tradeId);
                        cmdItem2.Parameters.AddWithValue("@p", receiverId);
                        cmdItem2.Parameters.AddWithValue("@i", receiverItemId);
                        cmdItem2.Parameters.AddWithValue("@q", receiverQty);
                        cmdItem2.ExecuteNonQuery();
                    }

                    using (SqlCommand cmdExec = new SqlCommand("sp_execute_trade", connection))
                    {
                        cmdExec.CommandType = CommandType.StoredProcedure;
                        cmdExec.Parameters.AddWithValue("@trade_id", tradeId);
                        cmdExec.ExecuteNonQuery();
                    }
                }

                string msg = sqlMessages.Length > 0 ? sqlMessages.ToString().Trim() : "Takas işlemi tamamlandı.";
                MessageBoxIcon icon = msg.StartsWith("HATA") ? MessageBoxIcon.Warning : MessageBoxIcon.Information;
                MessageBox.Show(msg, "sp_execute_trade Sonucu", MessageBoxButtons.OK, icon);

                LoadTrades();
                LoadInventory();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Takas sırasında hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // 5. RAPORLAR & LOGLAR SEKMESİ
        // =====================================================================
        private void LoadReport(string query)
        {
            FillGrid(dgv_reports, query);
        }

        private void btn_rep_networth_Click(object sender, EventArgs e)
        {
            LoadReport("SELECT * FROM v_player_net_worth ORDER BY [TOPLAM SERVET] DESC");
        }

        private void btn_rep_suspicious_Click(object sender, EventArgs e)
        {
            LoadReport("SELECT * FROM v_suspicious_economy_events ORDER BY [TARİH] DESC");
        }

        private void btn_rep_economy_Click(object sender, EventArgs e)
        {
            LoadReport("SELECT * FROM EconomyLogs ORDER BY log_id DESC");
        }

        private void btn_rep_audit_Click(object sender, EventArgs e)
        {
            LoadReport("SELECT * FROM AuditLogs ORDER BY audit_id DESC");
        }
    }
}
