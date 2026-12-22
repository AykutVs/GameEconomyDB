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
        private bool _combosReady;

        public Form_Main()
        {
            InitializeComponent();

            Theme.StyleNavButton(navMarket);
            Theme.StyleNavButton(navTrade);
            Theme.StyleNavButton(navInventory);
            Theme.StyleNavButton(navPlayers);
            Theme.StyleNavButton(navReports);
            Theme.Apply(this);

            connectionString = ConfigurationManager.ConnectionStrings["GameEconomyConnectionString"].ConnectionString;
        }

        private void Form_Main_Load(object sender, EventArgs e)
        {
            LoadAllData();
            SwitchPage(
                pageMarket,
                navMarket,
                "İlan Vitrini",
                "Oyun ilanı yayınlayın, filtreleyin ve %10 komisyonla güvenli satın alın.");
        }

        private void LoadAllData()
        {
            LoadCombos();
            RefreshKpis();
            LoadMarket();
            LoadTrades();
            LoadInventory();
            LoadPlayers();
            LoadReport("SELECT * FROM v_player_net_worth ORDER BY [TOPLAM SERVET (TL)] DESC");
        }

        private void SwitchPage(Panel targetPage, Button activeNav, string title, string subtitle)
        {
            pageMarket.Visible = (targetPage == pageMarket);
            pageTrade.Visible = (targetPage == pageTrade);
            pageInventory.Visible = (targetPage == pageInventory);
            pagePlayers.Visible = (targetPage == pagePlayers);
            pageReports.Visible = (targetPage == pageReports);

            Theme.SetNavActive(navMarket, activeNav == navMarket);
            Theme.SetNavActive(navTrade, activeNav == navTrade);
            Theme.SetNavActive(navInventory, activeNav == navInventory);
            Theme.SetNavActive(navPlayers, activeNav == navPlayers);
            Theme.SetNavActive(navReports, activeNav == navReports);

            pnlActiveIndicator.Top = activeNav.Top;
            lblPageTitle.Text = title;
            lblPageSub.Text = subtitle;
        }

        private void navMarket_Click(object sender, EventArgs e)
        {
            SwitchPage(pageMarket, navMarket, "İlan Vitrini", "Oyun ilanı yayınlayın, filtreleyin ve %10 komisyonla güvenli satın alın.");
        }

        private void navTrade_Click(object sender, EventArgs e)
        {
            SwitchPage(pageTrade, navTrade, "Güvenli Takas", "İki üye arasında atomik eşya takası yapın (stok eksikse ROLLBACK).");
        }

        private void navInventory_Click(object sender, EventArgs e)
        {
            SwitchPage(pageInventory, navInventory, "Envanter Yönetimi", "Üyelerin sahip olduğu oyun ürünlerini yönetin ve negatif stok korumasını test edin.");
        }

        private void navPlayers_Click(object sender, EventArgs e)
        {
            SwitchPage(pagePlayers, navPlayers, "Üyeler & Mağazalar", "Kayıtlı mağaza bakiyelerini ve ban durumlarını yönetin.");
        }

        private void navReports_Click(object sender, EventArgs e)
        {
            SwitchPage(pageReports, navReports, "Raporlar & Güvenlik", "Net servet görünümünü, şüpheli ilanları ve ekonomi loglarını inceleyin.");
        }

        private void btnRefreshAll_Click(object sender, EventArgs e)
        {
            LoadAllData();
        }

        private void pnlHeader_Resize(object sender, EventArgs e)
        {
            int gap = 16;
            int totalW = pnlHeader.ClientSize.Width;
            if (totalW < 400)
            {
                return;
            }
            int cardW = (totalW - (gap * 3)) / 4;
            kpiCard1.SetBounds(0, 62, cardW, 80);
            kpiCard2.SetBounds(cardW + gap, 62, cardW, 80);
            kpiCard3.SetBounds((cardW + gap) * 2, 62, cardW, 80);
            kpiCard4.SetBounds((cardW + gap) * 3, 62, totalW - ((cardW + gap) * 3), 80);
        }

        private bool TryParseDecimal(string text, out decimal value)
        {
            string normalized = text.Trim().Replace(',', '.');
            return decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
        }

        private void RefreshKpis()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT " +
                        "(SELECT COUNT(*) FROM MarketListings WHERE status = N'ACTIVE'), " +
                        "(SELECT COUNT(*) FROM Players), " +
                        "(SELECT ISNULL(SUM(amount), 0) FROM EconomyLogs), " +
                        "(SELECT COUNT(*) FROM AuditLogs WHERE severity IN (N'HIGH', N'SUSPICIOUS'))",
                        connection))
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        if (r.Read())
                        {
                            lblKpiActiveVal.Text = Convert.ToInt32(r[0]).ToString();
                            lblKpiPlayersVal.Text = Convert.ToInt32(r[1]).ToString();
                            lblKpiVolumeVal.Text = Convert.ToDecimal(r[2]).ToString("N2") + " ₺";
                            lblKpiAlertsVal.Text = Convert.ToInt32(r[3]).ToString();
                        }
                    }
                }
            }
            catch
            {
                // KPI okuma hatasında ekran kilitlenmesin
            }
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
                }
            }
        }

        private void LoadCombos()
        {
            try
            {
                _combosReady = false;
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    DataTable dtPlayers = new DataTable();
                    new SqlDataAdapter("SELECT player_id, username FROM Players ORDER BY player_id", connection).Fill(dtPlayers);

                    DataTable dtItems = new DataTable();
                    new SqlDataAdapter("SELECT item_id, game_name + N' • ' + name AS display_name FROM Items ORDER BY item_id", connection).Fill(dtItems);

                    DataTable dtGames = new DataTable();
                    new SqlDataAdapter("SELECT DISTINCT game_name FROM Items ORDER BY game_name", connection).Fill(dtGames);

                    BindCombo(combo_inv_player, dtPlayers, "username", "player_id");
                    BindCombo(combo_list_seller, dtPlayers, "username", "player_id");
                    BindCombo(combo_buy_buyer, dtPlayers, "username", "player_id");
                    BindCombo(combo_trade_sender, dtPlayers, "username", "player_id");
                    BindCombo(combo_trade_receiver, dtPlayers, "username", "player_id");

                    BindCombo(combo_inv_item, dtItems, "display_name", "item_id");
                    BindCombo(combo_list_item, dtItems, "display_name", "item_id");
                    BindCombo(combo_trade_sender_item, dtItems, "display_name", "item_id");
                    BindCombo(combo_trade_receiver_item, dtItems, "display_name", "item_id");

                    string selectedGame = combo_market_game.SelectedItem != null ? combo_market_game.SelectedItem.ToString() : "Tümü";
                    combo_market_game.Items.Clear();
                    combo_market_game.Items.Add("Tümü");
                    foreach (DataRow row in dtGames.Rows)
                    {
                        combo_market_game.Items.Add(row["game_name"].ToString());
                    }
                    int idx = combo_market_game.Items.IndexOf(selectedGame);
                    combo_market_game.SelectedIndex = idx >= 0 ? idx : 0;
                }
                _combosReady = true;
            }
            catch (Exception ex)
            {
                _combosReady = true;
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
                    new SqlDataAdapter(query, connection).Fill(dt);
                    grid.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veriler getirilirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // 1. İLAN VİTRİNİ (sp_buy_listing + Filtre)
        // =====================================================================
        private void LoadMarket()
        {
            try
            {
                string gameFilter = combo_market_game.SelectedItem != null ? combo_market_game.SelectedItem.ToString() : "Tümü";
                string search = txt_market_search.Text.Trim();

                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT ml.listing_id AS [NO], it.game_name AS [OYUN], it.category AS [KATEGORİ], " +
                    "ml.title AS [İLAN BAŞLIĞI], it.name AS [ÜRÜN], it.rarity AS [NADİRLİK], p.username AS [SATICI], " +
                    "ml.quantity AS [ADET], ml.unit_price AS [FİYAT (₺)], ml.status AS [DURUM] " +
                    "FROM MarketListings AS ml " +
                    "INNER JOIN Players AS p ON ml.seller_id = p.player_id " +
                    "INNER JOIN Items AS it ON ml.item_id = it.item_id " +
                    "WHERE (@game = N'Tümü' OR it.game_name = @game) " +
                    "AND (@search = N'' OR ml.title LIKE N'%' + @search + N'%' OR it.name LIKE N'%' + @search + N'%' OR p.username LIKE N'%' + @search + N'%') " +
                    "ORDER BY ml.listing_id DESC",
                    connection))
                {
                    cmd.Parameters.AddWithValue("@game", gameFilter);
                    cmd.Parameters.AddWithValue("@search", search);
                    DataTable dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);
                    dgv_market.DataSource = dt;
                    ApplyMarketColumnWeights();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("İlanlar yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyMarketColumnWeights()
        {
            if (dgv_market.Columns.Count < 10)
            {
                return;
            }
            dgv_market.Columns[0].FillWeight = 36;  // NO
            dgv_market.Columns[1].FillWeight = 95;  // OYUN
            dgv_market.Columns[2].FillWeight = 76;  // KATEGORİ
            dgv_market.Columns[3].FillWeight = 185; // İLAN BAŞLIĞI
            dgv_market.Columns[4].FillWeight = 125; // ÜRÜN
            dgv_market.Columns[5].FillWeight = 95;  // NADİRLİK
            dgv_market.Columns[6].FillWeight = 102; // SATICI
            dgv_market.Columns[7].FillWeight = 52;  // ADET
            dgv_market.Columns[8].FillWeight = 82;  // FİYAT (₺)
            dgv_market.Columns[9].FillWeight = 72;  // DURUM
        }

        private void combo_market_game_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_combosReady)
            {
                LoadMarket();
            }
        }

        private void txt_market_search_TextChanged(object sender, EventArgs e)
        {
            if (_combosReady)
            {
                LoadMarket();
            }
        }

        private void btn_market_filter_Click(object sender, EventArgs e)
        {
            LoadMarket();
        }

        private void btn_list_add_Click(object sender, EventArgs e)
        {
            if (combo_list_seller.SelectedValue == null || combo_list_item.SelectedValue == null)
            {
                MessageBox.Show("Lütfen satıcı ve ürün seçiniz.");
                return;
            }

            string title = txt_list_title.Text.Trim();
            if (title == "")
            {
                title = combo_list_item.Text + " - Hızlı Teslimat";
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
                MessageBox.Show("Fiyat 0'dan büyük olmalıdır.");
                return;
            }

            int sellerId = Convert.ToInt32(combo_list_seller.SelectedValue);
            int itemId = Convert.ToInt32(combo_list_item.SelectedValue);

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO MarketListings (seller_id, item_id, title, quantity, unit_price, status) VALUES (@s, @i, @t, @q, @p, N'ACTIVE')",
                    connection))
                {
                    cmd.Parameters.AddWithValue("@s", sellerId);
                    cmd.Parameters.AddWithValue("@i", itemId);
                    cmd.Parameters.AddWithValue("@t", title);
                    cmd.Parameters.AddWithValue("@q", qty);
                    cmd.Parameters.AddWithValue("@p", price);
                    connection.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show(
                    "İlan yayınlandı. Fiyat taban fiyatın 5x üstü veya 0.1x altıysa trg_market_price_anomaly otomatik AuditLogs'a yazdı.",
                    "Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                txt_list_title.Clear();
                txt_list_qty.Clear();
                txt_list_price.Clear();
                LoadMarket();
                RefreshKpis();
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
                MessageBox.Show("Lütfen satın almak için vitrinden bir ilan seçiniz.");
                return;
            }

            if (combo_buy_buyer.SelectedValue == null)
            {
                MessageBox.Show("Lütfen alıcı üyeyi seçiniz.");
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
                RefreshKpis();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Satın alma sırasında hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // 2. GÜVENLİ TAKAS (sp_execute_trade)
        // =====================================================================
        private void LoadTrades()
        {
            FillGrid(
                dgv_trades,
                "SELECT t.trade_id AS [TAKAS NO], s.username AS [GÖNDEREN ÜYE], r.username AS [ALICI ÜYE], t.status AS [DURUM], t.created_at AS [TARİH] " +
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
                MessageBox.Show("Lütfen her iki üye ve ürün seçimlerini tamamlayınız.");
                return;
            }

            int senderId = Convert.ToInt32(combo_trade_sender.SelectedValue);
            int receiverId = Convert.ToInt32(combo_trade_receiver.SelectedValue);
            if (senderId == receiverId)
            {
                MessageBox.Show("Gönderen ve alıcı aynı üye olamaz.");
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
                RefreshKpis();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Takas sırasında hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // 3. ENVANTER YÖNETİMİ (trg_inventory_non_negative)
        // =====================================================================
        private void LoadInventory()
        {
            FillGrid(
                dgv_inventory,
                "SELECT pi.inventory_id AS [ID], p.username AS [ÜYE / MAĞAZA], it.game_name AS [OYUN], " +
                "it.name AS [ÜRÜN], it.rarity AS [NADİRLİK], pi.quantity AS [MİKTAR], pi.updated_at AS [GÜNCELLEME] " +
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
                MessageBox.Show("Lütfen üye ve ürün seçiniz.");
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
                RefreshKpis();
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
        // 4. ÜYELER & MAĞAZALAR (trg_players_audit)
        // =====================================================================
        private void LoadPlayers()
        {
            FillGrid(
                dgv_players,
                "SELECT player_id AS [ID], username AS [MAĞAZA / ÜYE], gold_balance AS [BAKİYE (₺)], is_banned AS [BANLI MI], created_at AS [KAYIT TARİHİ] FROM Players ORDER BY player_id");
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
                MessageBox.Show("Mağaza / üye adı boş bırakılamaz.");
                return;
            }

            decimal gold;
            if (!TryParseDecimal(txt_gold.Text, out gold) || gold < 0)
            {
                MessageBox.Show("Lütfen 0 veya büyük geçerli bir bakiye giriniz.");
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("INSERT INTO Players (username, gold_balance, is_banned) VALUES (@u, @g, @b)", connection))
                {
                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@g", gold);
                    cmd.Parameters.AddWithValue("@b", chk_banned.Checked);
                    connection.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Üye başarıyla eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearPlayerFields();
                LoadPlayers();
                LoadCombos();
                RefreshKpis();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Üye eklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_player_start_update_Click(object sender, EventArgs e)
        {
            if (dgv_players.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen güncellemek için listeden bir üye seçiniz.");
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
                MessageBox.Show("Lütfen güncellemek için listeden bir üye seçiniz.");
                return;
            }

            string username = txt_username.Text.Trim();
            if (username == "")
            {
                MessageBox.Show("Mağaza / üye adı boş bırakılamaz.");
                return;
            }

            decimal gold;
            if (!TryParseDecimal(txt_gold.Text, out gold) || gold < 0)
            {
                MessageBox.Show("Lütfen 0 veya büyük geçerli bir bakiye giriniz.");
                return;
            }

            int playerId = Convert.ToInt32(dgv_players.SelectedRows[0].Cells[0].Value);

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand("UPDATE Players SET username=@u, gold_balance=@g, is_banned=@b WHERE player_id=@id", connection))
                {
                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@g", gold);
                    cmd.Parameters.AddWithValue("@b", chk_banned.Checked);
                    cmd.Parameters.AddWithValue("@id", playerId);
                    connection.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Üye güncellendi. Bakiye veya ban değiştiyse trg_players_audit otomatik AuditLogs'a yazdı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearPlayerFields();
                LoadPlayers();
                LoadCombos();
                RefreshKpis();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Üye güncellenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_player_delete_Click(object sender, EventArgs e)
        {
            if (dgv_players.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek için listeden bir üye seçiniz.");
                return;
            }

            int playerId = Convert.ToInt32(dgv_players.SelectedRows[0].Cells[0].Value);
            string username = dgv_players.SelectedRows[0].Cells[1].Value.ToString();

            DialogResult onay = MessageBox.Show(
                username + " üyesini silmek istediğinize emin misiniz?",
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
                using (SqlCommand cmd = new SqlCommand("DELETE FROM Players WHERE player_id=@id", connection))
                {
                    cmd.Parameters.AddWithValue("@id", playerId);
                    connection.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Üye silindi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearPlayerFields();
                LoadPlayers();
                LoadCombos();
                RefreshKpis();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                {
                    MessageBox.Show("Bu üyenin envanter, ilan, takas veya log kaydı olduğu için silinemez.", "İlişkili Kayıt", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
        // 5. RAPORLAR & GÜVENLİK LOGLARI
        // =====================================================================
        private void LoadReport(string query)
        {
            FillGrid(dgv_reports, query);
        }

        private void btn_rep_networth_Click(object sender, EventArgs e)
        {
            LoadReport("SELECT * FROM v_player_net_worth ORDER BY [TOPLAM SERVET (TL)] DESC");
        }

        private void btn_rep_suspicious_Click(object sender, EventArgs e)
        {
            LoadReport("SELECT * FROM v_suspicious_economy_events ORDER BY [TARİH] DESC");
        }

        private void btn_rep_economy_Click(object sender, EventArgs e)
        {
            LoadReport("SELECT log_id AS [LOG ID], event_type AS [OLAY], actor_id AS [ALICI/GÖNDEREN], target_id AS [SATICI/ALICI], item_id AS [ÜRÜN ID], quantity AS [ADET], amount AS [TUTAR (₺)], fee_amount AS [KOMİSYON (₺)], note AS [NOT], created_at AS [TARİH] FROM EconomyLogs ORDER BY log_id DESC");
        }

        private void btn_rep_audit_Click(object sender, EventArgs e)
        {
            LoadReport("SELECT audit_id AS [DENETİM ID], table_name AS [TABLO], action_type AS [İŞLEM], record_id AS [KAYIT NO], old_data AS [ESKİ VERİ], new_data AS [YENİ VERİ], severity AS [RİSK], created_at AS [TARİH] FROM AuditLogs ORDER BY audit_id DESC");
        }
    }
}
