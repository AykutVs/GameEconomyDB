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
        private readonly int _currentPlayerId;
        private readonly string _currentUsername;
        private bool _combosReady;
        private bool _showingWalletHistory;

        public Form_Main() : this(1, "AykutStore")
        {
        }

        public Form_Main(int playerId, string username)
        {
            _currentPlayerId = playerId;
            _currentUsername = username;

            InitializeComponent();

            Theme.StyleNavButton(navMarket);
            Theme.StyleNavButton(navMyListings);
            Theme.StyleNavButton(navTrade);
            Theme.StyleNavButton(navWallet);
            Theme.Apply(this);

            connectionString = ConfigurationManager.ConnectionStrings["GameEconomyConnectionString"].ConnectionString;

            lblProfileName.Text = _currentUsername;
            lbl_trade_me_val.Text = _currentUsername;
            this.Text = "İTEMSATIŞ • " + _currentUsername;
        }

        private void Form_Main_Load(object sender, EventArgs e)
        {
            LoadAllData();
            SwitchPage(
                pageMarket,
                navMarket,
                "İlan Vitrini",
                "Yayındaki oyun ilanlarını keşfedin, filtreleyin ve güvenle satın alın.");
        }

        private void LoadAllData()
        {
            LoadCombos();
            RefreshSummary();
            LoadMarket();
            LoadMyListings();
            LoadTrades();
            LoadWalletGrid();
        }

        private void SwitchPage(Panel targetPage, Button activeNav, string title, string subtitle)
        {
            pageMarket.Visible = (targetPage == pageMarket);
            pageMyListings.Visible = (targetPage == pageMyListings);
            pageTrade.Visible = (targetPage == pageTrade);
            pageWallet.Visible = (targetPage == pageWallet);

            Theme.SetNavActive(navMarket, activeNav == navMarket);
            Theme.SetNavActive(navMyListings, activeNav == navMyListings);
            Theme.SetNavActive(navTrade, activeNav == navTrade);
            Theme.SetNavActive(navWallet, activeNav == navWallet);

            pnlActiveIndicator.Top = activeNav.Top;
            lblPageTitle.Text = title;
            lblPageSub.Text = subtitle;
        }

        private void navMarket_Click(object sender, EventArgs e)
        {
            SwitchPage(pageMarket, navMarket, "İlan Vitrini", "Yayındaki oyun ilanlarını keşfedin, filtreleyin ve güvenle satın alın.");
        }

        private void navMyListings_Click(object sender, EventArgs e)
        {
            SwitchPage(pageMyListings, navMyListings, "İlanlarım & Satış", "Yeni satış ilanı oluşturun veya yayındaki ilanlarınızı yönetin.");
        }

        private void navTrade_Click(object sender, EventArgs e)
        {
            SwitchPage(pageTrade, navTrade, "Güvenli Takas", "Diğer üyelerle karşılıklı güvenli eşya takası yapın.");
        }

        private void navWallet_Click(object sender, EventArgs e)
        {
            SwitchPage(pageWallet, navWallet, "Çantam & Cüzdanım", "Bakiyenizi yükleyin, çantanızdaki ürünleri ve işlem geçmişinizi görün.");
        }

        private void btnQuickTopUp_Click(object sender, EventArgs e)
        {
            navWallet_Click(sender, e);
            txt_topup.Focus();
        }

        private void btnRefreshAll_Click(object sender, EventArgs e)
        {
            LoadAllData();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Retry;
            this.Close();
        }

        private void pnlHeader_Resize(object sender, EventArgs e)
        {
            int gap = 18;
            int totalW = pnlHeader.ClientSize.Width;
            if (totalW < 400)
            {
                return;
            }
            int cardW = (totalW - (gap * 2)) / 3;
            kpiCard1.SetBounds(0, 60, cardW, 78);
            kpiCard2.SetBounds(cardW + gap, 60, cardW, 78);
            kpiCard3.SetBounds((cardW + gap) * 2, 60, totalW - ((cardW + gap) * 2), 78);
        }

        private bool TryParseDecimal(string text, out decimal value)
        {
            string normalized = text.Trim().Replace(',', '.');
            return decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out value);
        }

        private void RefreshSummary()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    decimal cash = 0;
                    int bagQty = 0;
                    int activeListings = 0;
                    decimal invValue = 0;
                    decimal totalWorth = 0;

                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT " +
                        "(SELECT ISNULL(gold_balance, 0) FROM Players WHERE player_id = @id), " +
                        "(SELECT ISNULL(SUM(quantity), 0) FROM PlayerInventory WHERE player_id = @id), " +
                        "(SELECT COUNT(*) FROM MarketListings WHERE seller_id = @id AND status = N'ACTIVE')",
                        connection))
                    {
                        cmd.Parameters.AddWithValue("@id", _currentPlayerId);
                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                cash = Convert.ToDecimal(r[0]);
                                bagQty = Convert.ToInt32(r[1]);
                                activeListings = Convert.ToInt32(r[2]);
                            }
                        }
                    }

                    using (SqlCommand cmdNet = new SqlCommand(
                        "SELECT [ENVANTER DEĞERİ (TL)], [TOPLAM SERVET (TL)] FROM v_player_net_worth WHERE [ÜYE ID] = @id",
                        connection))
                    {
                        cmdNet.Parameters.AddWithValue("@id", _currentPlayerId);
                        using (SqlDataReader rNet = cmdNet.ExecuteReader())
                        {
                            if (rNet.Read())
                            {
                                invValue = Convert.ToDecimal(rNet[0]);
                                totalWorth = Convert.ToDecimal(rNet[1]);
                            }
                            else
                            {
                                invValue = 0;
                                totalWorth = cash;
                            }
                        }
                    }

                    string cashStr = cash.ToString("N2") + " ₺";
                    lblProfileBalance.Text = cashStr;
                    lblKpiBalanceVal.Text = cashStr;
                    lblKpiBagVal.Text = bagQty.ToString() + " Adet";
                    lblKpiListingsVal.Text = activeListings.ToString();

                    lbl_sum_cash_val.Text = cashStr;
                    lbl_sum_inv_val.Text = invValue.ToString("N2") + " ₺";
                    lbl_sum_total_val.Text = totalWorth.ToString("N2") + " ₺";
                }
            }
            catch
            {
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
                    DataTable dtAllItems = new DataTable();
                    new SqlDataAdapter("SELECT item_id, game_name + N' • ' + name AS display_name FROM Items ORDER BY item_id", connection).Fill(dtAllItems);

                    DataTable dtTradeItems = new DataTable();
                    new SqlDataAdapter("SELECT item_id, game_name + N' • ' + name AS display_name FROM Items WHERE is_tradeable = 1 ORDER BY item_id", connection).Fill(dtTradeItems);

                    DataTable dtOtherUsers = new DataTable();
                    using (SqlCommand cmdUsers = new SqlCommand("SELECT player_id, username FROM Players WHERE player_id <> @me AND is_banned = 0 ORDER BY player_id", connection))
                    {
                        cmdUsers.Parameters.AddWithValue("@me", _currentPlayerId);
                        new SqlDataAdapter(cmdUsers).Fill(dtOtherUsers);
                    }

                    DataTable dtGames = new DataTable();
                    new SqlDataAdapter("SELECT DISTINCT game_name FROM Items ORDER BY game_name", connection).Fill(dtGames);

                    BindCombo(combo_sell_item, dtAllItems, "display_name", "item_id");
                    BindCombo(combo_trade_my_item, dtTradeItems, "display_name", "item_id");
                    BindCombo(combo_trade_other_item, dtTradeItems, "display_name", "item_id");
                    BindCombo(combo_trade_other_user, dtOtherUsers, "username", "player_id");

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

        // =====================================================================
        // 1. İLAN VİTRİNİ (Sadece ACTIVE ilanlar)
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
                    "ml.quantity AS [STOK], ml.unit_price AS [FİYAT (₺)] " +
                    "FROM MarketListings AS ml " +
                    "INNER JOIN Players AS p ON ml.seller_id = p.player_id " +
                    "INNER JOIN Items AS it ON ml.item_id = it.item_id " +
                    "WHERE ml.status = N'ACTIVE' " +
                    "AND (@game = N'Tümü' OR it.game_name = @game) " +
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
            if (dgv_market.Columns.Count < 9)
            {
                return;
            }
            dgv_market.Columns[0].FillWeight = 38;  // NO
            dgv_market.Columns[1].FillWeight = 98;  // OYUN
            dgv_market.Columns[2].FillWeight = 76;  // KATEGORİ
            dgv_market.Columns[3].FillWeight = 200; // İLAN BAŞLIĞI
            dgv_market.Columns[4].FillWeight = 130; // ÜRÜN
            dgv_market.Columns[5].FillWeight = 92;  // NADİRLİK
            dgv_market.Columns[6].FillWeight = 104; // SATICI
            dgv_market.Columns[7].FillWeight = 55;  // STOK
            dgv_market.Columns[8].FillWeight = 85;  // FİYAT (₺)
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

        private void btn_buy_Click(object sender, EventArgs e)
        {
            if (dgv_market.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen satın almak için listeden bir ilan seçiniz.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int buyQty;
            if (!int.TryParse(txt_buy_qty.Text.Trim(), out buyQty) || buyQty <= 0)
            {
                MessageBox.Show("Alınacak adet 0'dan büyük bir sayı olmalıdır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int listingId = Convert.ToInt32(dgv_market.SelectedRows[0].Cells[0].Value);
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
                        cmd.Parameters.AddWithValue("@buyer_id", _currentPlayerId);
                        cmd.Parameters.AddWithValue("@listing_id", listingId);
                        cmd.Parameters.AddWithValue("@buy_qty", buyQty);
                        connection.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                string msg = sqlMessages.Length > 0 ? sqlMessages.ToString().Trim() : "Satın alma tamamlandı.";
                MessageBoxIcon icon = msg.StartsWith("HATA") ? MessageBoxIcon.Warning : MessageBoxIcon.Information;
                MessageBox.Show(msg, "Satın Alma", MessageBoxButtons.OK, icon);

                LoadMarket();
                LoadMyListings();
                LoadWalletGrid();
                RefreshSummary();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Satın alma sırasında hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // 2. İLANLARIM & SATIŞ
        // =====================================================================
        private void LoadMyListings()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT ml.listing_id AS [NO], it.game_name AS [OYUN], ml.title AS [İLAN BAŞLIĞI], " +
                    "it.name AS [ÜRÜN], ml.quantity AS [ADET], ml.unit_price AS [FİYAT (₺)], ml.status AS [DURUM], ml.created_at AS [TARİH] " +
                    "FROM MarketListings AS ml " +
                    "INNER JOIN Items AS it ON ml.item_id = it.item_id " +
                    "WHERE ml.seller_id = @me " +
                    "ORDER BY ml.listing_id DESC",
                    connection))
                {
                    cmd.Parameters.AddWithValue("@me", _currentPlayerId);
                    DataTable dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);
                    dgv_my_listings.DataSource = dt;
                    if (dgv_my_listings.Columns.Count >= 8)
                    {
                        dgv_my_listings.Columns[0].FillWeight = 38;
                        dgv_my_listings.Columns[1].FillWeight = 90;
                        dgv_my_listings.Columns[2].FillWeight = 195;
                        dgv_my_listings.Columns[3].FillWeight = 125;
                        dgv_my_listings.Columns[4].FillWeight = 50;
                        dgv_my_listings.Columns[5].FillWeight = 82;
                        dgv_my_listings.Columns[6].FillWeight = 78;
                        dgv_my_listings.Columns[7].FillWeight = 95;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("İlanlarınız yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_sell_publish_Click(object sender, EventArgs e)
        {
            if (combo_sell_item.SelectedValue == null)
            {
                MessageBox.Show("Lütfen bir ürün seçiniz.");
                return;
            }

            string title = txt_sell_title.Text.Trim();
            if (title == "")
            {
                title = combo_sell_item.Text + " - Hızlı Teslimat";
            }

            int qty;
            if (!int.TryParse(txt_sell_qty.Text.Trim(), out qty) || qty <= 0)
            {
                MessageBox.Show("Adet 0'dan büyük bir sayı olmalıdır.");
                return;
            }

            decimal price;
            if (!TryParseDecimal(txt_sell_price.Text, out price) || price <= 0)
            {
                MessageBox.Show("Birim fiyat 0'dan büyük olmalıdır.");
                return;
            }

            int itemId = Convert.ToInt32(combo_sell_item.SelectedValue);

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO MarketListings (seller_id, item_id, title, quantity, unit_price, status) VALUES (@s, @i, @t, @q, @p, N'ACTIVE')",
                    connection))
                {
                    cmd.Parameters.AddWithValue("@s", _currentPlayerId);
                    cmd.Parameters.AddWithValue("@i", itemId);
                    cmd.Parameters.AddWithValue("@t", title);
                    cmd.Parameters.AddWithValue("@q", qty);
                    cmd.Parameters.AddWithValue("@p", price);
                    connection.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("İlanınız vitrinde yayınlandı!", "İlan Yayında", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txt_sell_title.Clear();
                txt_sell_qty.Text = "1";
                txt_sell_price.Clear();
                LoadMyListings();
                LoadMarket();
                RefreshSummary();
            }
            catch (Exception ex)
            {
                MessageBox.Show("İlan yayınlanırken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_cancel_listing_Click(object sender, EventArgs e)
        {
            if (dgv_my_listings.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen iptal etmek için tablodan bir ilan seçiniz.");
                return;
            }

            DataGridViewRow row = dgv_my_listings.SelectedRows[0];
            string status = row.Cells[6].Value.ToString();
            if (status != "ACTIVE")
            {
                MessageBox.Show("Sadece ACTIVE durumundaki ilanlar iptal edilebilir.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int listingId = Convert.ToInt32(row.Cells[0].Value);
            DialogResult onay = MessageBox.Show("Seçili ilanı yayından kaldırmak istiyor musunuz?", "İlan İptali", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE MarketListings SET status = N'CANCELLED', quantity = 0 WHERE listing_id = @id AND seller_id = @me AND status = N'ACTIVE'",
                    connection))
                {
                    cmd.Parameters.AddWithValue("@id", listingId);
                    cmd.Parameters.AddWithValue("@me", _currentPlayerId);
                    connection.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("İlanınız yayından kaldırıldı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadMyListings();
                LoadMarket();
                RefreshSummary();
            }
            catch (Exception ex)
            {
                MessageBox.Show("İlan iptal edilirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // 3. GÜVENLİ TAKAS
        // =====================================================================
        private void LoadTrades()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT t.trade_id AS [TAKAS NO], s.username AS [GÖNDEREN], r.username AS [ALICI], t.status AS [DURUM], t.created_at AS [TARİH] " +
                    "FROM Trades AS t " +
                    "INNER JOIN Players AS s ON t.sender_id = s.player_id " +
                    "INNER JOIN Players AS r ON t.receiver_id = r.player_id " +
                    "WHERE t.sender_id = @me OR t.receiver_id = @me " +
                    "ORDER BY t.trade_id DESC",
                    connection))
                {
                    cmd.Parameters.AddWithValue("@me", _currentPlayerId);
                    DataTable dt = new DataTable();
                    new SqlDataAdapter(cmd).Fill(dt);
                    dgv_trades.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Takas geçmişi yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_trade_refresh_Click(object sender, EventArgs e)
        {
            LoadTrades();
        }

        private void btn_trade_execute_Click(object sender, EventArgs e)
        {
            if (combo_trade_my_item.SelectedValue == null || combo_trade_other_user.SelectedValue == null || combo_trade_other_item.SelectedValue == null)
            {
                MessageBox.Show("Lütfen takas yapacağınız üyeyi ve ürünleri seçiniz.");
                return;
            }

            int otherUserId = Convert.ToInt32(combo_trade_other_user.SelectedValue);
            int myQty;
            int otherQty;
            if (!int.TryParse(txt_trade_my_qty.Text.Trim(), out myQty) || myQty <= 0 ||
                !int.TryParse(txt_trade_other_qty.Text.Trim(), out otherQty) || otherQty <= 0)
            {
                MessageBox.Show("Her iki taraf için adet 0'dan büyük olmalıdır.");
                return;
            }

            int myItemId = Convert.ToInt32(combo_trade_my_item.SelectedValue);
            int otherItemId = Convert.ToInt32(combo_trade_other_item.SelectedValue);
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
                        cmdTrade.Parameters.AddWithValue("@s", _currentPlayerId);
                        cmdTrade.Parameters.AddWithValue("@r", otherUserId);
                        tradeId = Convert.ToInt32(cmdTrade.ExecuteScalar());
                    }

                    using (SqlCommand cmdItem1 = new SqlCommand(
                        "INSERT INTO TradeItems (trade_id, player_id, item_id, quantity) VALUES (@t, @p, @i, @q)",
                        connection))
                    {
                        cmdItem1.Parameters.AddWithValue("@t", tradeId);
                        cmdItem1.Parameters.AddWithValue("@p", _currentPlayerId);
                        cmdItem1.Parameters.AddWithValue("@i", myItemId);
                        cmdItem1.Parameters.AddWithValue("@q", myQty);
                        cmdItem1.ExecuteNonQuery();
                    }

                    using (SqlCommand cmdItem2 = new SqlCommand(
                        "INSERT INTO TradeItems (trade_id, player_id, item_id, quantity) VALUES (@t, @p, @i, @q)",
                        connection))
                    {
                        cmdItem2.Parameters.AddWithValue("@t", tradeId);
                        cmdItem2.Parameters.AddWithValue("@p", otherUserId);
                        cmdItem2.Parameters.AddWithValue("@i", otherItemId);
                        cmdItem2.Parameters.AddWithValue("@q", otherQty);
                        cmdItem2.ExecuteNonQuery();
                    }

                    using (SqlCommand cmdExec = new SqlCommand("sp_execute_trade", connection))
                    {
                        cmdExec.CommandType = CommandType.StoredProcedure;
                        cmdExec.Parameters.AddWithValue("@trade_id", tradeId);
                        cmdExec.ExecuteNonQuery();
                    }
                }

                string msg = sqlMessages.Length > 0 ? sqlMessages.ToString().Trim() : "Takas tamamlandı.";
                MessageBoxIcon icon = msg.StartsWith("HATA") ? MessageBoxIcon.Warning : MessageBoxIcon.Information;
                MessageBox.Show(msg, "Güvenli Takas", MessageBoxButtons.OK, icon);

                LoadTrades();
                LoadWalletGrid();
                RefreshSummary();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Takas sırasında hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        // 4. ÇANTAM & CÜZDANIM
        // =====================================================================
        private void LoadWalletGrid()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    DataTable dt = new DataTable();
                    if (!_showingWalletHistory)
                    {
                        using (SqlCommand cmd = new SqlCommand(
                            "SELECT it.game_name AS [OYUN], it.category AS [KATEGORİ], it.name AS [ÜRÜN], it.rarity AS [NADİRLİK], " +
                            "pi.quantity AS [ADET], (pi.quantity * it.base_price) AS [TAHMİNİ DEĞER (₺)] " +
                            "FROM PlayerInventory AS pi " +
                            "INNER JOIN Items AS it ON pi.item_id = it.item_id " +
                            "WHERE pi.player_id = @me AND pi.quantity > 0 " +
                            "ORDER BY it.game_name, it.name",
                            connection))
                        {
                            cmd.Parameters.AddWithValue("@me", _currentPlayerId);
                            new SqlDataAdapter(cmd).Fill(dt);
                        }
                    }
                    else
                    {
                        using (SqlCommand cmd = new SqlCommand(
                            "SELECT el.event_type AS [İŞLEM], ISNULL(it.name, N'-') AS [ÜRÜN], ISNULL(el.quantity, 0) AS [ADET], " +
                            "el.amount AS [TUTAR (₺)], el.fee_amount AS [HİZMET BEDELİ (₺)], el.note AS [AÇIKLAMA], el.created_at AS [TARİH] " +
                            "FROM EconomyLogs AS el " +
                            "LEFT JOIN Items AS it ON el.item_id = it.item_id " +
                            "WHERE el.actor_id = @me OR el.target_id = @me " +
                            "ORDER BY el.log_id DESC",
                            connection))
                        {
                            cmd.Parameters.AddWithValue("@me", _currentPlayerId);
                            new SqlDataAdapter(cmd).Fill(dt);
                        }
                    }
                    dgv_wallet.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bilgiler yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_topup_250_Click(object sender, EventArgs e)
        {
            txt_topup.Text = "250";
        }

        private void btn_topup_500_Click(object sender, EventArgs e)
        {
            txt_topup.Text = "500";
        }

        private void btn_topup_1000_Click(object sender, EventArgs e)
        {
            txt_topup.Text = "1000";
        }

        private void btn_topup_Click(object sender, EventArgs e)
        {
            decimal amount;
            if (!TryParseDecimal(txt_topup.Text, out amount) || amount <= 0)
            {
                MessageBox.Show("Lütfen 0'dan büyük bir tutar giriniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE Players SET gold_balance = gold_balance + @amt WHERE player_id = @me",
                    connection))
                {
                    cmd.Parameters.AddWithValue("@amt", amount);
                    cmd.Parameters.AddWithValue("@me", _currentPlayerId);
                    connection.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show(amount.ToString("N2") + " ₺ bakiyenize eklendi!", "Bakiye Yüklendi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                RefreshSummary();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bakiye yüklenirken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_show_inv_Click(object sender, EventArgs e)
        {
            _showingWalletHistory = false;
            btn_show_inv.SetPalette(Theme.Primary);
            btn_show_history.SetPalette(Theme.Secondary);
            LoadWalletGrid();
        }

        private void btn_show_history_Click(object sender, EventArgs e)
        {
            _showingWalletHistory = true;
            btn_show_inv.SetPalette(Theme.Secondary);
            btn_show_history.SetPalette(Theme.Primary);
            LoadWalletGrid();
        }
    }
}
