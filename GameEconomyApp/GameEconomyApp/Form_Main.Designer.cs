namespace GameEconomyApp
{
    partial class Form_Main
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.lblFooter = new System.Windows.Forms.Label();
            this.pnlActiveIndicator = new System.Windows.Forms.Panel();
            this.navReports = new System.Windows.Forms.Button();
            this.navPlayers = new System.Windows.Forms.Button();
            this.navInventory = new System.Windows.Forms.Button();
            this.navTrade = new System.Windows.Forms.Button();
            this.navMarket = new System.Windows.Forms.Button();
            this.pnlSideSep = new System.Windows.Forms.Panel();
            this.lblConnBadge = new System.Windows.Forms.Label();
            this.lblBrandSub = new System.Windows.Forms.Label();
            this.lblBrand = new System.Windows.Forms.Label();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.pnlPages = new System.Windows.Forms.Panel();
            this.pageMarket = new System.Windows.Forms.Panel();
            this.cardMarketGrid = new GameEconomyApp.RoundedPanel();
            this.dgv_market = new System.Windows.Forms.DataGridView();
            this.cardFilter = new GameEconomyApp.RoundedPanel();
            this.btn_market_filter = new GameEconomyApp.RoundedButton();
            this.txt_market_search = new System.Windows.Forms.TextBox();
            this.lbl_market_search = new System.Windows.Forms.Label();
            this.combo_market_game = new System.Windows.Forms.ComboBox();
            this.lbl_market_game = new System.Windows.Forms.Label();
            this.cardBuy = new GameEconomyApp.RoundedPanel();
            this.lbl_buy_hint = new System.Windows.Forms.Label();
            this.btn_buy = new GameEconomyApp.RoundedButton();
            this.txt_buy_qty = new System.Windows.Forms.TextBox();
            this.lbl_buy_qty = new System.Windows.Forms.Label();
            this.combo_buy_buyer = new System.Windows.Forms.ComboBox();
            this.lbl_buy_buyer = new System.Windows.Forms.Label();
            this.lbl_buy_info = new System.Windows.Forms.Label();
            this.lbl_buy_title = new System.Windows.Forms.Label();
            this.cardListAdd = new GameEconomyApp.RoundedPanel();
            this.lbl_list_hint = new System.Windows.Forms.Label();
            this.btn_list_add = new GameEconomyApp.RoundedButton();
            this.txt_list_price = new System.Windows.Forms.TextBox();
            this.lbl_list_price = new System.Windows.Forms.Label();
            this.txt_list_qty = new System.Windows.Forms.TextBox();
            this.lbl_list_qty = new System.Windows.Forms.Label();
            this.txt_list_title = new System.Windows.Forms.TextBox();
            this.lbl_list_title = new System.Windows.Forms.Label();
            this.combo_list_item = new System.Windows.Forms.ComboBox();
            this.lbl_list_item = new System.Windows.Forms.Label();
            this.combo_list_seller = new System.Windows.Forms.ComboBox();
            this.lbl_list_seller = new System.Windows.Forms.Label();
            this.lbl_list_section = new System.Windows.Forms.Label();
            this.pageTrade = new System.Windows.Forms.Panel();
            this.cardTradeGrid = new GameEconomyApp.RoundedPanel();
            this.dgv_trades = new System.Windows.Forms.DataGridView();
            this.cardTradeAction = new GameEconomyApp.RoundedPanel();
            this.lbl_trade_hint = new System.Windows.Forms.Label();
            this.btn_trade_list = new GameEconomyApp.RoundedButton();
            this.btn_trade_execute = new GameEconomyApp.RoundedButton();
            this.cardTradeReceiver = new GameEconomyApp.RoundedPanel();
            this.txt_trade_receiver_qty = new System.Windows.Forms.TextBox();
            this.lbl_trade_receiver_qty = new System.Windows.Forms.Label();
            this.combo_trade_receiver_item = new System.Windows.Forms.ComboBox();
            this.lbl_trade_receiver_item = new System.Windows.Forms.Label();
            this.combo_trade_receiver = new System.Windows.Forms.ComboBox();
            this.lbl_trade_receiver = new System.Windows.Forms.Label();
            this.lbl_trade_receiver_title = new System.Windows.Forms.Label();
            this.cardTradeSender = new GameEconomyApp.RoundedPanel();
            this.txt_trade_sender_qty = new System.Windows.Forms.TextBox();
            this.lbl_trade_sender_qty = new System.Windows.Forms.Label();
            this.combo_trade_sender_item = new System.Windows.Forms.ComboBox();
            this.lbl_trade_sender_item = new System.Windows.Forms.Label();
            this.combo_trade_sender = new System.Windows.Forms.ComboBox();
            this.lbl_trade_sender = new System.Windows.Forms.Label();
            this.lbl_trade_sender_title = new System.Windows.Forms.Label();
            this.pageInventory = new System.Windows.Forms.Panel();
            this.cardInvGrid = new GameEconomyApp.RoundedPanel();
            this.dgv_inventory = new System.Windows.Forms.DataGridView();
            this.cardInvForm = new GameEconomyApp.RoundedPanel();
            this.lbl_inv_hint = new System.Windows.Forms.Label();
            this.btn_inv_list = new GameEconomyApp.RoundedButton();
            this.btn_inv_save = new GameEconomyApp.RoundedButton();
            this.txt_inv_qty = new System.Windows.Forms.TextBox();
            this.lbl_inv_qty = new System.Windows.Forms.Label();
            this.combo_inv_item = new System.Windows.Forms.ComboBox();
            this.lbl_inv_item = new System.Windows.Forms.Label();
            this.combo_inv_player = new System.Windows.Forms.ComboBox();
            this.lbl_inv_player = new System.Windows.Forms.Label();
            this.lbl_inv_section = new System.Windows.Forms.Label();
            this.pagePlayers = new System.Windows.Forms.Panel();
            this.cardPlayerGrid = new GameEconomyApp.RoundedPanel();
            this.dgv_players = new System.Windows.Forms.DataGridView();
            this.cardPlayerForm = new GameEconomyApp.RoundedPanel();
            this.btn_player_delete = new GameEconomyApp.RoundedButton();
            this.btn_player_update = new GameEconomyApp.RoundedButton();
            this.btn_player_start_update = new GameEconomyApp.RoundedButton();
            this.btn_player_add = new GameEconomyApp.RoundedButton();
            this.btn_player_list = new GameEconomyApp.RoundedButton();
            this.chk_banned = new System.Windows.Forms.CheckBox();
            this.txt_gold = new System.Windows.Forms.TextBox();
            this.lbl_gold = new System.Windows.Forms.Label();
            this.txt_username = new System.Windows.Forms.TextBox();
            this.lbl_username = new System.Windows.Forms.Label();
            this.lbl_player_section = new System.Windows.Forms.Label();
            this.pageReports = new System.Windows.Forms.Panel();
            this.cardReportGrid = new GameEconomyApp.RoundedPanel();
            this.dgv_reports = new System.Windows.Forms.DataGridView();
            this.cardReportBar = new GameEconomyApp.RoundedPanel();
            this.btn_rep_audit = new GameEconomyApp.RoundedButton();
            this.btn_rep_economy = new GameEconomyApp.RoundedButton();
            this.btn_rep_suspicious = new GameEconomyApp.RoundedButton();
            this.btn_rep_networth = new GameEconomyApp.RoundedButton();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.kpiCard4 = new GameEconomyApp.RoundedPanel();
            this.lblKpiAlertsVal = new System.Windows.Forms.Label();
            this.lblKpiAlertsTitle = new System.Windows.Forms.Label();
            this.kpiCard3 = new GameEconomyApp.RoundedPanel();
            this.lblKpiVolumeVal = new System.Windows.Forms.Label();
            this.lblKpiVolumeTitle = new System.Windows.Forms.Label();
            this.kpiCard2 = new GameEconomyApp.RoundedPanel();
            this.lblKpiPlayersVal = new System.Windows.Forms.Label();
            this.lblKpiPlayersTitle = new System.Windows.Forms.Label();
            this.kpiCard1 = new GameEconomyApp.RoundedPanel();
            this.lblKpiActiveVal = new System.Windows.Forms.Label();
            this.lblKpiActiveTitle = new System.Windows.Forms.Label();
            this.btnRefreshAll = new GameEconomyApp.RoundedButton();
            this.lblPageSub = new System.Windows.Forms.Label();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.pnlSidebar.SuspendLayout();
            this.pnlRight.SuspendLayout();
            this.pnlPages.SuspendLayout();
            this.pageMarket.SuspendLayout();
            this.cardMarketGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_market)).BeginInit();
            this.cardFilter.SuspendLayout();
            this.cardBuy.SuspendLayout();
            this.cardListAdd.SuspendLayout();
            this.pageTrade.SuspendLayout();
            this.cardTradeGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_trades)).BeginInit();
            this.cardTradeAction.SuspendLayout();
            this.cardTradeReceiver.SuspendLayout();
            this.cardTradeSender.SuspendLayout();
            this.pageInventory.SuspendLayout();
            this.cardInvGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_inventory)).BeginInit();
            this.cardInvForm.SuspendLayout();
            this.pagePlayers.SuspendLayout();
            this.cardPlayerGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_players)).BeginInit();
            this.cardPlayerForm.SuspendLayout();
            this.pageReports.SuspendLayout();
            this.cardReportGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_reports)).BeginInit();
            this.cardReportBar.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.kpiCard4.SuspendLayout();
            this.kpiCard3.SuspendLayout();
            this.kpiCard2.SuspendLayout();
            this.kpiCard1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(11, 17, 32);
            this.pnlSidebar.Controls.Add(this.lblFooter);
            this.pnlSidebar.Controls.Add(this.pnlActiveIndicator);
            this.pnlSidebar.Controls.Add(this.navReports);
            this.pnlSidebar.Controls.Add(this.navPlayers);
            this.pnlSidebar.Controls.Add(this.navInventory);
            this.pnlSidebar.Controls.Add(this.navTrade);
            this.pnlSidebar.Controls.Add(this.navMarket);
            this.pnlSidebar.Controls.Add(this.pnlSideSep);
            this.pnlSidebar.Controls.Add(this.lblConnBadge);
            this.pnlSidebar.Controls.Add(this.lblBrandSub);
            this.pnlSidebar.Controls.Add(this.lblBrand);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(230, 740);
            this.pnlSidebar.TabIndex = 0;
            // 
            // lblBrand
            // 
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 16.5F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(56, 189, 248);
            this.lblBrand.Location = new System.Drawing.Point(22, 22);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(188, 32);
            this.lblBrand.TabIndex = 0;
            this.lblBrand.Text = "İTEMSATIŞ";
            // 
            // lblBrandSub
            // 
            this.lblBrandSub.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
            this.lblBrandSub.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblBrandSub.Location = new System.Drawing.Point(24, 54);
            this.lblBrandSub.Name = "lblBrandSub";
            this.lblBrandSub.Size = new System.Drawing.Size(186, 18);
            this.lblBrandSub.TabIndex = 1;
            this.lblBrandSub.Text = "Oyun Pazarı Otomasyonu";
            // 
            // lblConnBadge
            // 
            this.lblConnBadge.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblConnBadge.ForeColor = System.Drawing.Color.FromArgb(52, 211, 153);
            this.lblConnBadge.Location = new System.Drawing.Point(24, 80);
            this.lblConnBadge.Name = "lblConnBadge";
            this.lblConnBadge.Size = new System.Drawing.Size(186, 20);
            this.lblConnBadge.TabIndex = 2;
            this.lblConnBadge.Text = "● LOCALHOST Bağlı";
            // 
            // pnlSideSep
            // 
            this.pnlSideSep.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.pnlSideSep.Location = new System.Drawing.Point(20, 114);
            this.pnlSideSep.Name = "pnlSideSep";
            this.pnlSideSep.Size = new System.Drawing.Size(190, 1);
            this.pnlSideSep.TabIndex = 3;
            // 
            // navMarket
            // 
            this.navMarket.Location = new System.Drawing.Point(0, 132);
            this.navMarket.Name = "navMarket";
            this.navMarket.Size = new System.Drawing.Size(230, 46);
            this.navMarket.TabIndex = 4;
            this.navMarket.Text = "İlan Vitrini";
            this.navMarket.Click += new System.EventHandler(this.navMarket_Click);
            // 
            // navTrade
            // 
            this.navTrade.Location = new System.Drawing.Point(0, 182);
            this.navTrade.Name = "navTrade";
            this.navTrade.Size = new System.Drawing.Size(230, 46);
            this.navTrade.TabIndex = 5;
            this.navTrade.Text = "Güvenli Takas";
            this.navTrade.Click += new System.EventHandler(this.navTrade_Click);
            // 
            // navInventory
            // 
            this.navInventory.Location = new System.Drawing.Point(0, 232);
            this.navInventory.Name = "navInventory";
            this.navInventory.Size = new System.Drawing.Size(230, 46);
            this.navInventory.TabIndex = 6;
            this.navInventory.Text = "Envanter Yönetimi";
            this.navInventory.Click += new System.EventHandler(this.navInventory_Click);
            // 
            // navPlayers
            // 
            this.navPlayers.Location = new System.Drawing.Point(0, 282);
            this.navPlayers.Name = "navPlayers";
            this.navPlayers.Size = new System.Drawing.Size(230, 46);
            this.navPlayers.TabIndex = 7;
            this.navPlayers.Text = "Üyeler & Mağazalar";
            this.navPlayers.Click += new System.EventHandler(this.navPlayers_Click);
            // 
            // navReports
            // 
            this.navReports.Location = new System.Drawing.Point(0, 332);
            this.navReports.Name = "navReports";
            this.navReports.Size = new System.Drawing.Size(230, 46);
            this.navReports.TabIndex = 8;
            this.navReports.Text = "Raporlar & Güvenlik";
            this.navReports.Click += new System.EventHandler(this.navReports_Click);
            // 
            // pnlActiveIndicator
            // 
            this.pnlActiveIndicator.BackColor = System.Drawing.Color.FromArgb(56, 189, 248);
            this.pnlActiveIndicator.Location = new System.Drawing.Point(0, 132);
            this.pnlActiveIndicator.Name = "pnlActiveIndicator";
            this.pnlActiveIndicator.Size = new System.Drawing.Size(4, 46);
            this.pnlActiveIndicator.TabIndex = 9;
            // 
            // lblFooter
            // 
            this.lblFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblFooter.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular);
            this.lblFooter.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblFooter.Location = new System.Drawing.Point(0, 686);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.Padding = new System.Windows.Forms.Padding(22, 0, 10, 14);
            this.lblFooter.Size = new System.Drawing.Size(230, 54);
            this.lblFooter.TabIndex = 10;
            this.lblFooter.Text = "Veritabanı: GameEconomyDB\r\nHazırlayan: Aykut";
            this.lblFooter.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // pnlRight
            // 
            this.pnlRight.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.pnlRight.Controls.Add(this.pnlPages);
            this.pnlRight.Controls.Add(this.pnlHeader);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Location = new System.Drawing.Point(230, 0);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Padding = new System.Windows.Forms.Padding(22, 18, 22, 18);
            this.pnlRight.Size = new System.Drawing.Size(1010, 740);
            this.pnlRight.TabIndex = 1;
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.kpiCard4);
            this.pnlHeader.Controls.Add(this.kpiCard3);
            this.pnlHeader.Controls.Add(this.kpiCard2);
            this.pnlHeader.Controls.Add(this.kpiCard1);
            this.pnlHeader.Controls.Add(this.btnRefreshAll);
            this.pnlHeader.Controls.Add(this.lblPageSub);
            this.pnlHeader.Controls.Add(this.lblPageTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(22, 18);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(966, 152);
            this.pnlHeader.TabIndex = 0;
            this.pnlHeader.Resize += new System.EventHandler(this.pnlHeader_Resize);
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.lblPageTitle.Location = new System.Drawing.Point(0, 0);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(640, 30);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "İlan Vitrini";
            // 
            // lblPageSub
            // 
            this.lblPageSub.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular);
            this.lblPageSub.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblPageSub.Location = new System.Drawing.Point(0, 31);
            this.lblPageSub.Name = "lblPageSub";
            this.lblPageSub.Size = new System.Drawing.Size(760, 20);
            this.lblPageSub.TabIndex = 1;
            this.lblPageSub.Text = "Aktif oyun ilanı yayınlayın, filtreleyin ve %10 komisyonla güvenli satın alın.";
            // 
            // btnRefreshAll
            // 
            this.btnRefreshAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefreshAll.CornerRadius = 8;
            this.btnRefreshAll.Location = new System.Drawing.Point(816, 6);
            this.btnRefreshAll.Name = "btnRefreshAll";
            this.btnRefreshAll.Size = new System.Drawing.Size(150, 36);
            this.btnRefreshAll.TabIndex = 2;
            this.btnRefreshAll.Tag = "secondary";
            this.btnRefreshAll.Text = "Tümünü Yenile";
            this.btnRefreshAll.Click += new System.EventHandler(this.btnRefreshAll_Click);
            // 
            // kpiCard1
            // 
            this.kpiCard1.AccentTopColor = System.Drawing.Color.FromArgb(16, 185, 129);
            this.kpiCard1.BorderColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.kpiCard1.Controls.Add(this.lblKpiActiveVal);
            this.kpiCard1.Controls.Add(this.lblKpiActiveTitle);
            this.kpiCard1.CornerRadius = 12;
            this.kpiCard1.FillColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.kpiCard1.Location = new System.Drawing.Point(0, 62);
            this.kpiCard1.Name = "kpiCard1";
            this.kpiCard1.Size = new System.Drawing.Size(228, 80);
            this.kpiCard1.TabIndex = 3;
            // 
            // lblKpiActiveTitle
            // 
            this.lblKpiActiveTitle.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblKpiActiveTitle.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblKpiActiveTitle.Location = new System.Drawing.Point(16, 14);
            this.lblKpiActiveTitle.Name = "lblKpiActiveTitle";
            this.lblKpiActiveTitle.Size = new System.Drawing.Size(196, 16);
            this.lblKpiActiveTitle.TabIndex = 0;
            this.lblKpiActiveTitle.Text = "AKTİF İLANLAR";
            // 
            // lblKpiActiveVal
            // 
            this.lblKpiActiveVal.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblKpiActiveVal.ForeColor = System.Drawing.Color.FromArgb(52, 211, 153);
            this.lblKpiActiveVal.Location = new System.Drawing.Point(14, 34);
            this.lblKpiActiveVal.Name = "lblKpiActiveVal";
            this.lblKpiActiveVal.Size = new System.Drawing.Size(198, 34);
            this.lblKpiActiveVal.TabIndex = 1;
            this.lblKpiActiveVal.Text = "0";
            // 
            // kpiCard2
            // 
            this.kpiCard2.AccentTopColor = System.Drawing.Color.FromArgb(59, 130, 246);
            this.kpiCard2.BorderColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.kpiCard2.Controls.Add(this.lblKpiPlayersVal);
            this.kpiCard2.Controls.Add(this.lblKpiPlayersTitle);
            this.kpiCard2.CornerRadius = 12;
            this.kpiCard2.FillColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.kpiCard2.Location = new System.Drawing.Point(246, 62);
            this.kpiCard2.Name = "kpiCard2";
            this.kpiCard2.Size = new System.Drawing.Size(228, 80);
            this.kpiCard2.TabIndex = 4;
            // 
            // lblKpiPlayersTitle
            // 
            this.lblKpiPlayersTitle.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblKpiPlayersTitle.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblKpiPlayersTitle.Location = new System.Drawing.Point(16, 14);
            this.lblKpiPlayersTitle.Name = "lblKpiPlayersTitle";
            this.lblKpiPlayersTitle.Size = new System.Drawing.Size(196, 16);
            this.lblKpiPlayersTitle.TabIndex = 0;
            this.lblKpiPlayersTitle.Text = "KAYITLI ÜYELER";
            // 
            // lblKpiPlayersVal
            // 
            this.lblKpiPlayersVal.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblKpiPlayersVal.ForeColor = System.Drawing.Color.FromArgb(96, 165, 250);
            this.lblKpiPlayersVal.Location = new System.Drawing.Point(14, 34);
            this.lblKpiPlayersVal.Name = "lblKpiPlayersVal";
            this.lblKpiPlayersVal.Size = new System.Drawing.Size(198, 34);
            this.lblKpiPlayersVal.TabIndex = 1;
            this.lblKpiPlayersVal.Text = "0";
            // 
            // kpiCard3
            // 
            this.kpiCard3.AccentTopColor = System.Drawing.Color.FromArgb(245, 158, 11);
            this.kpiCard3.BorderColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.kpiCard3.Controls.Add(this.lblKpiVolumeVal);
            this.kpiCard3.Controls.Add(this.lblKpiVolumeTitle);
            this.kpiCard3.CornerRadius = 12;
            this.kpiCard3.FillColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.kpiCard3.Location = new System.Drawing.Point(492, 62);
            this.kpiCard3.Name = "kpiCard3";
            this.kpiCard3.Size = new System.Drawing.Size(228, 80);
            this.kpiCard3.TabIndex = 5;
            // 
            // lblKpiVolumeTitle
            // 
            this.lblKpiVolumeTitle.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblKpiVolumeTitle.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblKpiVolumeTitle.Location = new System.Drawing.Point(16, 14);
            this.lblKpiVolumeTitle.Name = "lblKpiVolumeTitle";
            this.lblKpiVolumeTitle.Size = new System.Drawing.Size(196, 16);
            this.lblKpiVolumeTitle.TabIndex = 0;
            this.lblKpiVolumeTitle.Text = "İŞLEM HACMİ";
            // 
            // lblKpiVolumeVal
            // 
            this.lblKpiVolumeVal.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblKpiVolumeVal.ForeColor = System.Drawing.Color.FromArgb(251, 191, 36);
            this.lblKpiVolumeVal.Location = new System.Drawing.Point(14, 34);
            this.lblKpiVolumeVal.Name = "lblKpiVolumeVal";
            this.lblKpiVolumeVal.Size = new System.Drawing.Size(198, 34);
            this.lblKpiVolumeVal.TabIndex = 1;
            this.lblKpiVolumeVal.Text = "0,00 ₺";
            // 
            // kpiCard4
            // 
            this.kpiCard4.AccentTopColor = System.Drawing.Color.FromArgb(239, 68, 68);
            this.kpiCard4.BorderColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.kpiCard4.Controls.Add(this.lblKpiAlertsVal);
            this.kpiCard4.Controls.Add(this.lblKpiAlertsTitle);
            this.kpiCard4.CornerRadius = 12;
            this.kpiCard4.FillColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.kpiCard4.Location = new System.Drawing.Point(738, 62);
            this.kpiCard4.Name = "kpiCard4";
            this.kpiCard4.Size = new System.Drawing.Size(228, 80);
            this.kpiCard4.TabIndex = 6;
            // 
            // lblKpiAlertsTitle
            // 
            this.lblKpiAlertsTitle.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblKpiAlertsTitle.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblKpiAlertsTitle.Location = new System.Drawing.Point(16, 14);
            this.lblKpiAlertsTitle.Name = "lblKpiAlertsTitle";
            this.lblKpiAlertsTitle.Size = new System.Drawing.Size(196, 16);
            this.lblKpiAlertsTitle.TabIndex = 0;
            this.lblKpiAlertsTitle.Text = "GÜVENLİK UYARISI";
            // 
            // lblKpiAlertsVal
            // 
            this.lblKpiAlertsVal.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblKpiAlertsVal.ForeColor = System.Drawing.Color.FromArgb(248, 113, 113);
            this.lblKpiAlertsVal.Location = new System.Drawing.Point(14, 34);
            this.lblKpiAlertsVal.Name = "lblKpiAlertsVal";
            this.lblKpiAlertsVal.Size = new System.Drawing.Size(198, 34);
            this.lblKpiAlertsVal.TabIndex = 1;
            this.lblKpiAlertsVal.Text = "0";
            // 
            // pnlPages
            // 
            this.pnlPages.Controls.Add(this.pageMarket);
            this.pnlPages.Controls.Add(this.pageTrade);
            this.pnlPages.Controls.Add(this.pageInventory);
            this.pnlPages.Controls.Add(this.pagePlayers);
            this.pnlPages.Controls.Add(this.pageReports);
            this.pnlPages.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPages.Location = new System.Drawing.Point(22, 170);
            this.pnlPages.Name = "pnlPages";
            this.pnlPages.Size = new System.Drawing.Size(966, 552);
            this.pnlPages.TabIndex = 1;
            // 
            // pageMarket
            // 
            this.pageMarket.Controls.Add(this.cardMarketGrid);
            this.pageMarket.Controls.Add(this.cardFilter);
            this.pageMarket.Controls.Add(this.cardBuy);
            this.pageMarket.Controls.Add(this.cardListAdd);
            this.pageMarket.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageMarket.Location = new System.Drawing.Point(0, 0);
            this.pageMarket.Name = "pageMarket";
            this.pageMarket.Size = new System.Drawing.Size(966, 552);
            this.pageMarket.TabIndex = 0;
            // 
            // cardListAdd
            // 
            this.cardListAdd.BorderColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.cardListAdd.Controls.Add(this.lbl_list_hint);
            this.cardListAdd.Controls.Add(this.btn_list_add);
            this.cardListAdd.Controls.Add(this.txt_list_price);
            this.cardListAdd.Controls.Add(this.lbl_list_price);
            this.cardListAdd.Controls.Add(this.txt_list_qty);
            this.cardListAdd.Controls.Add(this.lbl_list_qty);
            this.cardListAdd.Controls.Add(this.txt_list_title);
            this.cardListAdd.Controls.Add(this.lbl_list_title);
            this.cardListAdd.Controls.Add(this.combo_list_item);
            this.cardListAdd.Controls.Add(this.lbl_list_item);
            this.cardListAdd.Controls.Add(this.combo_list_seller);
            this.cardListAdd.Controls.Add(this.lbl_list_seller);
            this.cardListAdd.Controls.Add(this.lbl_list_section);
            this.cardListAdd.CornerRadius = 12;
            this.cardListAdd.FillColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cardListAdd.Location = new System.Drawing.Point(0, 4);
            this.cardListAdd.Name = "cardListAdd";
            this.cardListAdd.Size = new System.Drawing.Size(520, 158);
            this.cardListAdd.TabIndex = 0;
            // 
            // lbl_list_section
            // 
            this.lbl_list_section.AutoSize = true;
            this.lbl_list_section.Location = new System.Drawing.Point(16, 12);
            this.lbl_list_section.Name = "lbl_list_section";
            this.lbl_list_section.Size = new System.Drawing.Size(120, 19);
            this.lbl_list_section.TabIndex = 0;
            this.lbl_list_section.Tag = "section";
            this.lbl_list_section.Text = "Yeni İlan Yayınla";
            // 
            // lbl_list_seller
            // 
            this.lbl_list_seller.AutoSize = true;
            this.lbl_list_seller.Location = new System.Drawing.Point(16, 42);
            this.lbl_list_seller.Name = "lbl_list_seller";
            this.lbl_list_seller.Size = new System.Drawing.Size(44, 13);
            this.lbl_list_seller.TabIndex = 1;
            this.lbl_list_seller.Tag = "field";
            this.lbl_list_seller.Text = "SATICI";
            // 
            // combo_list_seller
            // 
            this.combo_list_seller.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combo_list_seller.Location = new System.Drawing.Point(68, 38);
            this.combo_list_seller.Name = "combo_list_seller";
            this.combo_list_seller.Size = new System.Drawing.Size(150, 25);
            this.combo_list_seller.TabIndex = 2;
            // 
            // lbl_list_item
            // 
            this.lbl_list_item.AutoSize = true;
            this.lbl_list_item.Location = new System.Drawing.Point(230, 42);
            this.lbl_list_item.Name = "lbl_list_item";
            this.lbl_list_item.Size = new System.Drawing.Size(38, 13);
            this.lbl_list_item.TabIndex = 3;
            this.lbl_list_item.Tag = "field";
            this.lbl_list_item.Text = "ÜRÜN";
            // 
            // combo_list_item
            // 
            this.combo_list_item.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combo_list_item.Location = new System.Drawing.Point(276, 38);
            this.combo_list_item.Name = "combo_list_item";
            this.combo_list_item.Size = new System.Drawing.Size(226, 25);
            this.combo_list_item.TabIndex = 4;
            // 
            // lbl_list_title
            // 
            this.lbl_list_title.AutoSize = true;
            this.lbl_list_title.Location = new System.Drawing.Point(16, 76);
            this.lbl_list_title.Name = "lbl_list_title";
            this.lbl_list_title.Size = new System.Drawing.Size(44, 13);
            this.lbl_list_title.TabIndex = 5;
            this.lbl_list_title.Tag = "field";
            this.lbl_list_title.Text = "BAŞLIK";
            // 
            // txt_list_title
            // 
            this.txt_list_title.Location = new System.Drawing.Point(68, 72);
            this.txt_list_title.Name = "txt_list_title";
            this.txt_list_title.Size = new System.Drawing.Size(200, 24);
            this.txt_list_title.TabIndex = 6;
            // 
            // lbl_list_qty
            // 
            this.lbl_list_qty.AutoSize = true;
            this.lbl_list_qty.Location = new System.Drawing.Point(276, 76);
            this.lbl_list_qty.Name = "lbl_list_qty";
            this.lbl_list_qty.Size = new System.Drawing.Size(36, 13);
            this.lbl_list_qty.TabIndex = 7;
            this.lbl_list_qty.Tag = "field";
            this.lbl_list_qty.Text = "ADET";
            // 
            // txt_list_qty
            // 
            this.txt_list_qty.Location = new System.Drawing.Point(316, 72);
            this.txt_list_qty.Name = "txt_list_qty";
            this.txt_list_qty.Size = new System.Drawing.Size(52, 24);
            this.txt_list_qty.TabIndex = 8;
            // 
            // lbl_list_price
            // 
            this.lbl_list_price.AutoSize = true;
            this.lbl_list_price.Location = new System.Drawing.Point(376, 76);
            this.lbl_list_price.Name = "lbl_list_price";
            this.lbl_list_price.Size = new System.Drawing.Size(44, 13);
            this.lbl_list_price.TabIndex = 9;
            this.lbl_list_price.Tag = "field";
            this.lbl_list_price.Text = "FİYAT ₺";
            // 
            // txt_list_price
            // 
            this.txt_list_price.Location = new System.Drawing.Point(426, 72);
            this.txt_list_price.Name = "txt_list_price";
            this.txt_list_price.Size = new System.Drawing.Size(76, 24);
            this.txt_list_price.TabIndex = 10;
            // 
            // btn_list_add
            // 
            this.btn_list_add.CornerRadius = 8;
            this.btn_list_add.Location = new System.Drawing.Point(16, 110);
            this.btn_list_add.Name = "btn_list_add";
            this.btn_list_add.Size = new System.Drawing.Size(160, 34);
            this.btn_list_add.TabIndex = 11;
            this.btn_list_add.Tag = "primary";
            this.btn_list_add.Text = "İLAN YAYINLA";
            this.btn_list_add.Click += new System.EventHandler(this.btn_list_add_Click);
            // 
            // lbl_list_hint
            // 
            this.lbl_list_hint.AutoSize = true;
            this.lbl_list_hint.Location = new System.Drawing.Point(188, 120);
            this.lbl_list_hint.Name = "lbl_list_hint";
            this.lbl_list_hint.Size = new System.Drawing.Size(260, 14);
            this.lbl_list_hint.TabIndex = 12;
            this.lbl_list_hint.Tag = "hint";
            this.lbl_list_hint.Text = "5x üstü HIGH, 0.1x altı SUSPICIOUS loglanır.";
            // 
            // cardBuy
            // 
            this.cardBuy.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cardBuy.BorderColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.cardBuy.Controls.Add(this.lbl_buy_hint);
            this.cardBuy.Controls.Add(this.btn_buy);
            this.cardBuy.Controls.Add(this.txt_buy_qty);
            this.cardBuy.Controls.Add(this.lbl_buy_qty);
            this.cardBuy.Controls.Add(this.combo_buy_buyer);
            this.cardBuy.Controls.Add(this.lbl_buy_buyer);
            this.cardBuy.Controls.Add(this.lbl_buy_info);
            this.cardBuy.Controls.Add(this.lbl_buy_title);
            this.cardBuy.CornerRadius = 12;
            this.cardBuy.FillColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cardBuy.Location = new System.Drawing.Point(536, 4);
            this.cardBuy.Name = "cardBuy";
            this.cardBuy.Size = new System.Drawing.Size(430, 158);
            this.cardBuy.TabIndex = 1;
            // 
            // lbl_buy_title
            // 
            this.lbl_buy_title.AutoSize = true;
            this.lbl_buy_title.Location = new System.Drawing.Point(16, 12);
            this.lbl_buy_title.Name = "lbl_buy_title";
            this.lbl_buy_title.Size = new System.Drawing.Size(210, 19);
            this.lbl_buy_title.TabIndex = 0;
            this.lbl_buy_title.Tag = "section";
            this.lbl_buy_title.Text = "Güvenli Satın Al (%10 Komisyon)";
            // 
            // lbl_buy_info
            // 
            this.lbl_buy_info.AutoSize = true;
            this.lbl_buy_info.Location = new System.Drawing.Point(16, 38);
            this.lbl_buy_info.Name = "lbl_buy_info";
            this.lbl_buy_info.Size = new System.Drawing.Size(340, 14);
            this.lbl_buy_info.TabIndex = 1;
            this.lbl_buy_info.Tag = "muted";
            this.lbl_buy_info.Text = "Alttaki vitrinden bir ilan seçip alıcı ve adedi belirleyin.";
            // 
            // lbl_buy_buyer
            // 
            this.lbl_buy_buyer.AutoSize = true;
            this.lbl_buy_buyer.Location = new System.Drawing.Point(16, 72);
            this.lbl_buy_buyer.Name = "lbl_buy_buyer";
            this.lbl_buy_buyer.Size = new System.Drawing.Size(38, 13);
            this.lbl_buy_buyer.TabIndex = 2;
            this.lbl_buy_buyer.Tag = "field";
            this.lbl_buy_buyer.Text = "ALICI";
            // 
            // combo_buy_buyer
            // 
            this.combo_buy_buyer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combo_buy_buyer.Location = new System.Drawing.Point(64, 68);
            this.combo_buy_buyer.Name = "combo_buy_buyer";
            this.combo_buy_buyer.Size = new System.Drawing.Size(195, 25);
            this.combo_buy_buyer.TabIndex = 3;
            // 
            // lbl_buy_qty
            // 
            this.lbl_buy_qty.AutoSize = true;
            this.lbl_buy_qty.Location = new System.Drawing.Point(272, 72);
            this.lbl_buy_qty.Name = "lbl_buy_qty";
            this.lbl_buy_qty.Size = new System.Drawing.Size(36, 13);
            this.lbl_buy_qty.TabIndex = 4;
            this.lbl_buy_qty.Tag = "field";
            this.lbl_buy_qty.Text = "ADET";
            // 
            // txt_buy_qty
            // 
            this.txt_buy_qty.Location = new System.Drawing.Point(314, 68);
            this.txt_buy_qty.Name = "txt_buy_qty";
            this.txt_buy_qty.Size = new System.Drawing.Size(96, 24);
            this.txt_buy_qty.TabIndex = 5;
            // 
            // btn_buy
            // 
            this.btn_buy.CornerRadius = 8;
            this.btn_buy.Location = new System.Drawing.Point(16, 110);
            this.btn_buy.Name = "btn_buy";
            this.btn_buy.Size = new System.Drawing.Size(200, 34);
            this.btn_buy.TabIndex = 6;
            this.btn_buy.Tag = "success";
            this.btn_buy.Text = "SEÇİLİ İLANI SATIN AL";
            this.btn_buy.Click += new System.EventHandler(this.btn_buy_Click);
            // 
            // lbl_buy_hint
            // 
            this.lbl_buy_hint.AutoSize = true;
            this.lbl_buy_hint.Location = new System.Drawing.Point(226, 120);
            this.lbl_buy_hint.Name = "lbl_buy_hint";
            this.lbl_buy_hint.Size = new System.Drawing.Size(185, 14);
            this.lbl_buy_hint.TabIndex = 7;
            this.lbl_buy_hint.Tag = "muted";
            this.lbl_buy_hint.Text = "Yetersiz bakiyede ROLLBACK olur.";
            // 
            // cardFilter
            // 
            this.cardFilter.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cardFilter.BorderColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.cardFilter.Controls.Add(this.btn_market_filter);
            this.cardFilter.Controls.Add(this.txt_market_search);
            this.cardFilter.Controls.Add(this.lbl_market_search);
            this.cardFilter.Controls.Add(this.combo_market_game);
            this.cardFilter.Controls.Add(this.lbl_market_game);
            this.cardFilter.CornerRadius = 10;
            this.cardFilter.FillColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cardFilter.Location = new System.Drawing.Point(0, 172);
            this.cardFilter.Name = "cardFilter";
            this.cardFilter.Size = new System.Drawing.Size(966, 48);
            this.cardFilter.TabIndex = 2;
            // 
            // lbl_market_game
            // 
            this.lbl_market_game.AutoSize = true;
            this.lbl_market_game.Location = new System.Drawing.Point(16, 16);
            this.lbl_market_game.Name = "lbl_market_game";
            this.lbl_market_game.Size = new System.Drawing.Size(80, 13);
            this.lbl_market_game.TabIndex = 0;
            this.lbl_market_game.Tag = "field";
            this.lbl_market_game.Text = "OYUN FİLTRESİ";
            // 
            // combo_market_game
            // 
            this.combo_market_game.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combo_market_game.Location = new System.Drawing.Point(116, 12);
            this.combo_market_game.Name = "combo_market_game";
            this.combo_market_game.Size = new System.Drawing.Size(180, 25);
            this.combo_market_game.TabIndex = 1;
            this.combo_market_game.SelectedIndexChanged += new System.EventHandler(this.combo_market_game_SelectedIndexChanged);
            // 
            // lbl_market_search
            // 
            this.lbl_market_search.AutoSize = true;
            this.lbl_market_search.Location = new System.Drawing.Point(314, 16);
            this.lbl_market_search.Name = "lbl_market_search";
            this.lbl_market_search.Size = new System.Drawing.Size(70, 13);
            this.lbl_market_search.TabIndex = 2;
            this.lbl_market_search.Tag = "field";
            this.lbl_market_search.Text = "İLAN ARA";
            // 
            // txt_market_search
            // 
            this.txt_market_search.Location = new System.Drawing.Point(384, 12);
            this.txt_market_search.Name = "txt_market_search";
            this.txt_market_search.Size = new System.Drawing.Size(390, 24);
            this.txt_market_search.TabIndex = 3;
            this.txt_market_search.TextChanged += new System.EventHandler(this.txt_market_search_TextChanged);
            // 
            // btn_market_filter
            // 
            this.btn_market_filter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_market_filter.CornerRadius = 8;
            this.btn_market_filter.Location = new System.Drawing.Point(796, 8);
            this.btn_market_filter.Name = "btn_market_filter";
            this.btn_market_filter.Size = new System.Drawing.Size(154, 32);
            this.btn_market_filter.TabIndex = 4;
            this.btn_market_filter.Tag = "secondary";
            this.btn_market_filter.Text = "Filtrele / Yenile";
            this.btn_market_filter.Click += new System.EventHandler(this.btn_market_filter_Click);
            // 
            // cardMarketGrid
            // 
            this.cardMarketGrid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cardMarketGrid.BorderColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.cardMarketGrid.Controls.Add(this.dgv_market);
            this.cardMarketGrid.CornerRadius = 12;
            this.cardMarketGrid.FillColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cardMarketGrid.Location = new System.Drawing.Point(0, 230);
            this.cardMarketGrid.Name = "cardMarketGrid";
            this.cardMarketGrid.Padding = new System.Windows.Forms.Padding(10);
            this.cardMarketGrid.Size = new System.Drawing.Size(966, 322);
            this.cardMarketGrid.TabIndex = 3;
            // 
            // dgv_market
            // 
            this.dgv_market.AllowUserToAddRows = false;
            this.dgv_market.AllowUserToDeleteRows = false;
            this.dgv_market.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_market.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_market.Location = new System.Drawing.Point(10, 10);
            this.dgv_market.MultiSelect = false;
            this.dgv_market.Name = "dgv_market";
            this.dgv_market.ReadOnly = true;
            this.dgv_market.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_market.Size = new System.Drawing.Size(946, 302);
            this.dgv_market.TabIndex = 0;
            // 
            // pageTrade
            // 
            this.pageTrade.Controls.Add(this.cardTradeGrid);
            this.pageTrade.Controls.Add(this.cardTradeAction);
            this.pageTrade.Controls.Add(this.cardTradeReceiver);
            this.pageTrade.Controls.Add(this.cardTradeSender);
            this.pageTrade.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageTrade.Location = new System.Drawing.Point(0, 0);
            this.pageTrade.Name = "pageTrade";
            this.pageTrade.Size = new System.Drawing.Size(966, 552);
            this.pageTrade.TabIndex = 1;
            // 
            // cardTradeSender
            // 
            this.cardTradeSender.BorderColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.cardTradeSender.Controls.Add(this.txt_trade_sender_qty);
            this.cardTradeSender.Controls.Add(this.lbl_trade_sender_qty);
            this.cardTradeSender.Controls.Add(this.combo_trade_sender_item);
            this.cardTradeSender.Controls.Add(this.lbl_trade_sender_item);
            this.cardTradeSender.Controls.Add(this.combo_trade_sender);
            this.cardTradeSender.Controls.Add(this.lbl_trade_sender);
            this.cardTradeSender.Controls.Add(this.lbl_trade_sender_title);
            this.cardTradeSender.CornerRadius = 12;
            this.cardTradeSender.FillColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cardTradeSender.Location = new System.Drawing.Point(0, 4);
            this.cardTradeSender.Name = "cardTradeSender";
            this.cardTradeSender.Size = new System.Drawing.Size(474, 126);
            this.cardTradeSender.TabIndex = 0;
            // 
            // lbl_trade_sender_title
            // 
            this.lbl_trade_sender_title.AutoSize = true;
            this.lbl_trade_sender_title.Location = new System.Drawing.Point(16, 12);
            this.lbl_trade_sender_title.Name = "lbl_trade_sender_title";
            this.lbl_trade_sender_title.Size = new System.Drawing.Size(120, 19);
            this.lbl_trade_sender_title.TabIndex = 0;
            this.lbl_trade_sender_title.Tag = "section";
            this.lbl_trade_sender_title.Text = "Gönderen Üye";
            // 
            // lbl_trade_sender
            // 
            this.lbl_trade_sender.AutoSize = true;
            this.lbl_trade_sender.Location = new System.Drawing.Point(16, 46);
            this.lbl_trade_sender.Name = "lbl_trade_sender";
            this.lbl_trade_sender.Size = new System.Drawing.Size(34, 13);
            this.lbl_trade_sender.TabIndex = 1;
            this.lbl_trade_sender.Tag = "field";
            this.lbl_trade_sender.Text = "ÜYE";
            // 
            // combo_trade_sender
            // 
            this.combo_trade_sender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combo_trade_sender.Location = new System.Drawing.Point(108, 42);
            this.combo_trade_sender.Name = "combo_trade_sender";
            this.combo_trade_sender.Size = new System.Drawing.Size(210, 25);
            this.combo_trade_sender.TabIndex = 2;
            // 
            // lbl_trade_sender_item
            // 
            this.lbl_trade_sender_item.AutoSize = true;
            this.lbl_trade_sender_item.Location = new System.Drawing.Point(16, 84);
            this.lbl_trade_sender_item.Name = "lbl_trade_sender_item";
            this.lbl_trade_sender_item.Size = new System.Drawing.Size(86, 13);
            this.lbl_trade_sender_item.TabIndex = 3;
            this.lbl_trade_sender_item.Tag = "field";
            this.lbl_trade_sender_item.Text = "VERECEĞİ ÜRÜN";
            // 
            // combo_trade_sender_item
            // 
            this.combo_trade_sender_item.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combo_trade_sender_item.Location = new System.Drawing.Point(108, 80);
            this.combo_trade_sender_item.Name = "combo_trade_sender_item";
            this.combo_trade_sender_item.Size = new System.Drawing.Size(210, 25);
            this.combo_trade_sender_item.TabIndex = 4;
            // 
            // lbl_trade_sender_qty
            // 
            this.lbl_trade_sender_qty.AutoSize = true;
            this.lbl_trade_sender_qty.Location = new System.Drawing.Point(332, 84);
            this.lbl_trade_sender_qty.Name = "lbl_trade_sender_qty";
            this.lbl_trade_sender_qty.Size = new System.Drawing.Size(36, 13);
            this.lbl_trade_sender_qty.TabIndex = 5;
            this.lbl_trade_sender_qty.Tag = "field";
            this.lbl_trade_sender_qty.Text = "ADET";
            // 
            // txt_trade_sender_qty
            // 
            this.txt_trade_sender_qty.Location = new System.Drawing.Point(374, 80);
            this.txt_trade_sender_qty.Name = "txt_trade_sender_qty";
            this.txt_trade_sender_qty.Size = new System.Drawing.Size(80, 24);
            this.txt_trade_sender_qty.TabIndex = 6;
            // 
            // cardTradeReceiver
            // 
            this.cardTradeReceiver.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cardTradeReceiver.BorderColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.cardTradeReceiver.Controls.Add(this.txt_trade_receiver_qty);
            this.cardTradeReceiver.Controls.Add(this.lbl_trade_receiver_qty);
            this.cardTradeReceiver.Controls.Add(this.combo_trade_receiver_item);
            this.cardTradeReceiver.Controls.Add(this.lbl_trade_receiver_item);
            this.cardTradeReceiver.Controls.Add(this.combo_trade_receiver);
            this.cardTradeReceiver.Controls.Add(this.lbl_trade_receiver);
            this.cardTradeReceiver.Controls.Add(this.lbl_trade_receiver_title);
            this.cardTradeReceiver.CornerRadius = 12;
            this.cardTradeReceiver.FillColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cardTradeReceiver.Location = new System.Drawing.Point(492, 4);
            this.cardTradeReceiver.Name = "cardTradeReceiver";
            this.cardTradeReceiver.Size = new System.Drawing.Size(474, 126);
            this.cardTradeReceiver.TabIndex = 1;
            // 
            // lbl_trade_receiver_title
            // 
            this.lbl_trade_receiver_title.AutoSize = true;
            this.lbl_trade_receiver_title.Location = new System.Drawing.Point(16, 12);
            this.lbl_trade_receiver_title.Name = "lbl_trade_receiver_title";
            this.lbl_trade_receiver_title.Size = new System.Drawing.Size(90, 19);
            this.lbl_trade_receiver_title.TabIndex = 0;
            this.lbl_trade_receiver_title.Tag = "section";
            this.lbl_trade_receiver_title.Text = "Alıcı Üye";
            // 
            // lbl_trade_receiver
            // 
            this.lbl_trade_receiver.AutoSize = true;
            this.lbl_trade_receiver.Location = new System.Drawing.Point(16, 46);
            this.lbl_trade_receiver.Name = "lbl_trade_receiver";
            this.lbl_trade_receiver.Size = new System.Drawing.Size(34, 13);
            this.lbl_trade_receiver.TabIndex = 1;
            this.lbl_trade_receiver.Tag = "field";
            this.lbl_trade_receiver.Text = "ÜYE";
            // 
            // combo_trade_receiver
            // 
            this.combo_trade_receiver.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combo_trade_receiver.Location = new System.Drawing.Point(108, 42);
            this.combo_trade_receiver.Name = "combo_trade_receiver";
            this.combo_trade_receiver.Size = new System.Drawing.Size(210, 25);
            this.combo_trade_receiver.TabIndex = 2;
            // 
            // lbl_trade_receiver_item
            // 
            this.lbl_trade_receiver_item.AutoSize = true;
            this.lbl_trade_receiver_item.Location = new System.Drawing.Point(16, 84);
            this.lbl_trade_receiver_item.Name = "lbl_trade_receiver_item";
            this.lbl_trade_receiver_item.Size = new System.Drawing.Size(86, 13);
            this.lbl_trade_receiver_item.TabIndex = 3;
            this.lbl_trade_receiver_item.Tag = "field";
            this.lbl_trade_receiver_item.Text = "VERECEĞİ ÜRÜN";
            // 
            // combo_trade_receiver_item
            // 
            this.combo_trade_receiver_item.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combo_trade_receiver_item.Location = new System.Drawing.Point(108, 80);
            this.combo_trade_receiver_item.Name = "combo_trade_receiver_item";
            this.combo_trade_receiver_item.Size = new System.Drawing.Size(210, 25);
            this.combo_trade_receiver_item.TabIndex = 4;
            // 
            // lbl_trade_receiver_qty
            // 
            this.lbl_trade_receiver_qty.AutoSize = true;
            this.lbl_trade_receiver_qty.Location = new System.Drawing.Point(332, 84);
            this.lbl_trade_receiver_qty.Name = "lbl_trade_receiver_qty";
            this.lbl_trade_receiver_qty.Size = new System.Drawing.Size(36, 13);
            this.lbl_trade_receiver_qty.TabIndex = 5;
            this.lbl_trade_receiver_qty.Tag = "field";
            this.lbl_trade_receiver_qty.Text = "ADET";
            // 
            // txt_trade_receiver_qty
            // 
            this.txt_trade_receiver_qty.Location = new System.Drawing.Point(374, 80);
            this.txt_trade_receiver_qty.Name = "txt_trade_receiver_qty";
            this.txt_trade_receiver_qty.Size = new System.Drawing.Size(80, 24);
            this.txt_trade_receiver_qty.TabIndex = 6;
            // 
            // cardTradeAction
            // 
            this.cardTradeAction.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cardTradeAction.BorderColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.cardTradeAction.Controls.Add(this.lbl_trade_hint);
            this.cardTradeAction.Controls.Add(this.btn_trade_list);
            this.cardTradeAction.Controls.Add(this.btn_trade_execute);
            this.cardTradeAction.CornerRadius = 10;
            this.cardTradeAction.FillColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cardTradeAction.Location = new System.Drawing.Point(0, 140);
            this.cardTradeAction.Name = "cardTradeAction";
            this.cardTradeAction.Size = new System.Drawing.Size(966, 54);
            this.cardTradeAction.TabIndex = 2;
            // 
            // btn_trade_execute
            // 
            this.btn_trade_execute.CornerRadius = 8;
            this.btn_trade_execute.Location = new System.Drawing.Point(16, 10);
            this.btn_trade_execute.Name = "btn_trade_execute";
            this.btn_trade_execute.Size = new System.Drawing.Size(215, 34);
            this.btn_trade_execute.TabIndex = 0;
            this.btn_trade_execute.Tag = "warning";
            this.btn_trade_execute.Text = "TAKASI GERÇEKLEŞTİR";
            this.btn_trade_execute.Click += new System.EventHandler(this.btn_trade_execute_Click);
            // 
            // btn_trade_list
            // 
            this.btn_trade_list.CornerRadius = 8;
            this.btn_trade_list.Location = new System.Drawing.Point(244, 10);
            this.btn_trade_list.Name = "btn_trade_list";
            this.btn_trade_list.Size = new System.Drawing.Size(165, 34);
            this.btn_trade_list.TabIndex = 1;
            this.btn_trade_list.Tag = "secondary";
            this.btn_trade_list.Text = "TAKASLARI YENİLE";
            this.btn_trade_list.Click += new System.EventHandler(this.btn_trade_list_Click);
            // 
            // lbl_trade_hint
            // 
            this.lbl_trade_hint.AutoSize = true;
            this.lbl_trade_hint.Location = new System.Drawing.Point(426, 20);
            this.lbl_trade_hint.Name = "lbl_trade_hint";
            this.lbl_trade_hint.Size = new System.Drawing.Size(370, 14);
            this.lbl_trade_hint.TabIndex = 2;
            this.lbl_trade_hint.Tag = "hint";
            this.lbl_trade_hint.Text = "İki taraftan birinde stok eksikse sp_execute_trade ROLLBACK yapar.";
            // 
            // cardTradeGrid
            // 
            this.cardTradeGrid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cardTradeGrid.BorderColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.cardTradeGrid.Controls.Add(this.dgv_trades);
            this.cardTradeGrid.CornerRadius = 12;
            this.cardTradeGrid.FillColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cardTradeGrid.Location = new System.Drawing.Point(0, 204);
            this.cardTradeGrid.Name = "cardTradeGrid";
            this.cardTradeGrid.Padding = new System.Windows.Forms.Padding(10);
            this.cardTradeGrid.Size = new System.Drawing.Size(966, 348);
            this.cardTradeGrid.TabIndex = 3;
            // 
            // dgv_trades
            // 
            this.dgv_trades.AllowUserToAddRows = false;
            this.dgv_trades.AllowUserToDeleteRows = false;
            this.dgv_trades.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_trades.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_trades.Location = new System.Drawing.Point(10, 10);
            this.dgv_trades.MultiSelect = false;
            this.dgv_trades.Name = "dgv_trades";
            this.dgv_trades.ReadOnly = true;
            this.dgv_trades.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_trades.Size = new System.Drawing.Size(946, 328);
            this.dgv_trades.TabIndex = 0;
            // 
            // pageInventory
            // 
            this.pageInventory.Controls.Add(this.cardInvGrid);
            this.pageInventory.Controls.Add(this.cardInvForm);
            this.pageInventory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageInventory.Location = new System.Drawing.Point(0, 0);
            this.pageInventory.Name = "pageInventory";
            this.pageInventory.Size = new System.Drawing.Size(966, 552);
            this.pageInventory.TabIndex = 2;
            // 
            // cardInvForm
            // 
            this.cardInvForm.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cardInvForm.BorderColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.cardInvForm.Controls.Add(this.lbl_inv_hint);
            this.cardInvForm.Controls.Add(this.btn_inv_list);
            this.cardInvForm.Controls.Add(this.btn_inv_save);
            this.cardInvForm.Controls.Add(this.txt_inv_qty);
            this.cardInvForm.Controls.Add(this.lbl_inv_qty);
            this.cardInvForm.Controls.Add(this.combo_inv_item);
            this.cardInvForm.Controls.Add(this.lbl_inv_item);
            this.cardInvForm.Controls.Add(this.combo_inv_player);
            this.cardInvForm.Controls.Add(this.lbl_inv_player);
            this.cardInvForm.Controls.Add(this.lbl_inv_section);
            this.cardInvForm.CornerRadius = 12;
            this.cardInvForm.FillColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cardInvForm.Location = new System.Drawing.Point(0, 4);
            this.cardInvForm.Name = "cardInvForm";
            this.cardInvForm.Size = new System.Drawing.Size(966, 120);
            this.cardInvForm.TabIndex = 0;
            // 
            // lbl_inv_section
            // 
            this.lbl_inv_section.AutoSize = true;
            this.lbl_inv_section.Location = new System.Drawing.Point(16, 12);
            this.lbl_inv_section.Name = "lbl_inv_section";
            this.lbl_inv_section.Size = new System.Drawing.Size(180, 19);
            this.lbl_inv_section.TabIndex = 0;
            this.lbl_inv_section.Tag = "section";
            this.lbl_inv_section.Text = "Üye Envanterini Güncelle";
            // 
            // lbl_inv_player
            // 
            this.lbl_inv_player.AutoSize = true;
            this.lbl_inv_player.Location = new System.Drawing.Point(16, 44);
            this.lbl_inv_player.Name = "lbl_inv_player";
            this.lbl_inv_player.Size = new System.Drawing.Size(34, 13);
            this.lbl_inv_player.TabIndex = 1;
            this.lbl_inv_player.Tag = "field";
            this.lbl_inv_player.Text = "ÜYE";
            // 
            // combo_inv_player
            // 
            this.combo_inv_player.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combo_inv_player.Location = new System.Drawing.Point(56, 40);
            this.combo_inv_player.Name = "combo_inv_player";
            this.combo_inv_player.Size = new System.Drawing.Size(210, 25);
            this.combo_inv_player.TabIndex = 2;
            // 
            // lbl_inv_item
            // 
            this.lbl_inv_item.AutoSize = true;
            this.lbl_inv_item.Location = new System.Drawing.Point(284, 44);
            this.lbl_inv_item.Name = "lbl_inv_item";
            this.lbl_inv_item.Size = new System.Drawing.Size(38, 13);
            this.lbl_inv_item.TabIndex = 3;
            this.lbl_inv_item.Tag = "field";
            this.lbl_inv_item.Text = "ÜRÜN";
            // 
            // combo_inv_item
            // 
            this.combo_inv_item.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combo_inv_item.Location = new System.Drawing.Point(330, 40);
            this.combo_inv_item.Name = "combo_inv_item";
            this.combo_inv_item.Size = new System.Drawing.Size(260, 25);
            this.combo_inv_item.TabIndex = 4;
            // 
            // lbl_inv_qty
            // 
            this.lbl_inv_qty.AutoSize = true;
            this.lbl_inv_qty.Location = new System.Drawing.Point(608, 44);
            this.lbl_inv_qty.Name = "lbl_inv_qty";
            this.lbl_inv_qty.Size = new System.Drawing.Size(48, 13);
            this.lbl_inv_qty.TabIndex = 5;
            this.lbl_inv_qty.Tag = "field";
            this.lbl_inv_qty.Text = "MİKTAR";
            // 
            // txt_inv_qty
            // 
            this.txt_inv_qty.Location = new System.Drawing.Point(664, 40);
            this.txt_inv_qty.Name = "txt_inv_qty";
            this.txt_inv_qty.Size = new System.Drawing.Size(100, 24);
            this.txt_inv_qty.TabIndex = 6;
            // 
            // btn_inv_save
            // 
            this.btn_inv_save.CornerRadius = 8;
            this.btn_inv_save.Location = new System.Drawing.Point(16, 76);
            this.btn_inv_save.Name = "btn_inv_save";
            this.btn_inv_save.Size = new System.Drawing.Size(200, 34);
            this.btn_inv_save.TabIndex = 7;
            this.btn_inv_save.Tag = "primary";
            this.btn_inv_save.Text = "MİKTARI KAYDET";
            this.btn_inv_save.Click += new System.EventHandler(this.btn_inv_save_Click);
            // 
            // btn_inv_list
            // 
            this.btn_inv_list.CornerRadius = 8;
            this.btn_inv_list.Location = new System.Drawing.Point(228, 76);
            this.btn_inv_list.Name = "btn_inv_list";
            this.btn_inv_list.Size = new System.Drawing.Size(130, 34);
            this.btn_inv_list.TabIndex = 8;
            this.btn_inv_list.Tag = "secondary";
            this.btn_inv_list.Text = "LİSTELE";
            this.btn_inv_list.Click += new System.EventHandler(this.btn_inv_list_Click);
            // 
            // lbl_inv_hint
            // 
            this.lbl_inv_hint.AutoSize = true;
            this.lbl_inv_hint.Location = new System.Drawing.Point(374, 86);
            this.lbl_inv_hint.Name = "lbl_inv_hint";
            this.lbl_inv_hint.Size = new System.Drawing.Size(450, 14);
            this.lbl_inv_hint.TabIndex = 9;
            this.lbl_inv_hint.Tag = "hint";
            this.lbl_inv_hint.Text = "İpucu: -10 gibi negatif değer girerseniz trg_inventory_non_negative trigger'ı ROLLBACK yapar.";
            // 
            // cardInvGrid
            // 
            this.cardInvGrid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cardInvGrid.BorderColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.cardInvGrid.Controls.Add(this.dgv_inventory);
            this.cardInvGrid.CornerRadius = 12;
            this.cardInvGrid.FillColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cardInvGrid.Location = new System.Drawing.Point(0, 134);
            this.cardInvGrid.Name = "cardInvGrid";
            this.cardInvGrid.Padding = new System.Windows.Forms.Padding(10);
            this.cardInvGrid.Size = new System.Drawing.Size(966, 418);
            this.cardInvGrid.TabIndex = 1;
            // 
            // dgv_inventory
            // 
            this.dgv_inventory.AllowUserToAddRows = false;
            this.dgv_inventory.AllowUserToDeleteRows = false;
            this.dgv_inventory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_inventory.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_inventory.Location = new System.Drawing.Point(10, 10);
            this.dgv_inventory.MultiSelect = false;
            this.dgv_inventory.Name = "dgv_inventory";
            this.dgv_inventory.ReadOnly = true;
            this.dgv_inventory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_inventory.Size = new System.Drawing.Size(946, 398);
            this.dgv_inventory.TabIndex = 0;
            // 
            // pagePlayers
            // 
            this.pagePlayers.Controls.Add(this.cardPlayerGrid);
            this.pagePlayers.Controls.Add(this.cardPlayerForm);
            this.pagePlayers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pagePlayers.Location = new System.Drawing.Point(0, 0);
            this.pagePlayers.Name = "pagePlayers";
            this.pagePlayers.Size = new System.Drawing.Size(966, 552);
            this.pagePlayers.TabIndex = 3;
            // 
            // cardPlayerForm
            // 
            this.cardPlayerForm.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cardPlayerForm.BorderColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.cardPlayerForm.Controls.Add(this.btn_player_delete);
            this.cardPlayerForm.Controls.Add(this.btn_player_update);
            this.cardPlayerForm.Controls.Add(this.btn_player_start_update);
            this.cardPlayerForm.Controls.Add(this.btn_player_add);
            this.cardPlayerForm.Controls.Add(this.btn_player_list);
            this.cardPlayerForm.Controls.Add(this.chk_banned);
            this.cardPlayerForm.Controls.Add(this.txt_gold);
            this.cardPlayerForm.Controls.Add(this.lbl_gold);
            this.cardPlayerForm.Controls.Add(this.txt_username);
            this.cardPlayerForm.Controls.Add(this.lbl_username);
            this.cardPlayerForm.Controls.Add(this.lbl_player_section);
            this.cardPlayerForm.CornerRadius = 12;
            this.cardPlayerForm.FillColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cardPlayerForm.Location = new System.Drawing.Point(0, 4);
            this.cardPlayerForm.Name = "cardPlayerForm";
            this.cardPlayerForm.Size = new System.Drawing.Size(966, 120);
            this.cardPlayerForm.TabIndex = 0;
            // 
            // lbl_player_section
            // 
            this.lbl_player_section.AutoSize = true;
            this.lbl_player_section.Location = new System.Drawing.Point(16, 12);
            this.lbl_player_section.Name = "lbl_player_section";
            this.lbl_player_section.Size = new System.Drawing.Size(180, 19);
            this.lbl_player_section.TabIndex = 0;
            this.lbl_player_section.Tag = "section";
            this.lbl_player_section.Text = "Mağaza / Üye İşlemleri";
            // 
            // lbl_username
            // 
            this.lbl_username.AutoSize = true;
            this.lbl_username.Location = new System.Drawing.Point(16, 44);
            this.lbl_username.Name = "lbl_username";
            this.lbl_username.Size = new System.Drawing.Size(90, 13);
            this.lbl_username.TabIndex = 1;
            this.lbl_username.Tag = "field";
            this.lbl_username.Text = "MAĞAZA / ÜYE";
            // 
            // txt_username
            // 
            this.txt_username.Location = new System.Drawing.Point(112, 40);
            this.txt_username.Name = "txt_username";
            this.txt_username.Size = new System.Drawing.Size(220, 24);
            this.txt_username.TabIndex = 2;
            // 
            // lbl_gold
            // 
            this.lbl_gold.AutoSize = true;
            this.lbl_gold.Location = new System.Drawing.Point(350, 44);
            this.lbl_gold.Name = "lbl_gold";
            this.lbl_gold.Size = new System.Drawing.Size(60, 13);
            this.lbl_gold.TabIndex = 3;
            this.lbl_gold.Tag = "field";
            this.lbl_gold.Text = "BAKİYE ₺";
            // 
            // txt_gold
            // 
            this.txt_gold.Location = new System.Drawing.Point(416, 40);
            this.txt_gold.Name = "txt_gold";
            this.txt_gold.Size = new System.Drawing.Size(150, 24);
            this.txt_gold.TabIndex = 4;
            // 
            // chk_banned
            // 
            this.chk_banned.AutoSize = true;
            this.chk_banned.Location = new System.Drawing.Point(586, 42);
            this.chk_banned.Name = "chk_banned";
            this.chk_banned.Size = new System.Drawing.Size(98, 21);
            this.chk_banned.TabIndex = 5;
            this.chk_banned.Text = "Hesap Banlı";
            this.chk_banned.UseVisualStyleBackColor = true;
            // 
            // btn_player_list
            // 
            this.btn_player_list.CornerRadius = 8;
            this.btn_player_list.Location = new System.Drawing.Point(16, 76);
            this.btn_player_list.Name = "btn_player_list";
            this.btn_player_list.Size = new System.Drawing.Size(120, 34);
            this.btn_player_list.TabIndex = 6;
            this.btn_player_list.Tag = "secondary";
            this.btn_player_list.Text = "LİSTELE";
            this.btn_player_list.Click += new System.EventHandler(this.btn_player_list_Click);
            // 
            // btn_player_add
            // 
            this.btn_player_add.CornerRadius = 8;
            this.btn_player_add.Location = new System.Drawing.Point(146, 76);
            this.btn_player_add.Name = "btn_player_add";
            this.btn_player_add.Size = new System.Drawing.Size(130, 34);
            this.btn_player_add.TabIndex = 7;
            this.btn_player_add.Tag = "success";
            this.btn_player_add.Text = "ÜYE EKLE";
            this.btn_player_add.Click += new System.EventHandler(this.btn_player_add_Click);
            // 
            // btn_player_start_update
            // 
            this.btn_player_start_update.CornerRadius = 8;
            this.btn_player_start_update.Location = new System.Drawing.Point(286, 76);
            this.btn_player_start_update.Name = "btn_player_start_update";
            this.btn_player_start_update.Size = new System.Drawing.Size(145, 34);
            this.btn_player_start_update.TabIndex = 8;
            this.btn_player_start_update.Tag = "primary";
            this.btn_player_start_update.Text = "Seçiliyi Aktar";
            this.btn_player_start_update.Click += new System.EventHandler(this.btn_player_start_update_Click);
            // 
            // btn_player_update
            // 
            this.btn_player_update.CornerRadius = 8;
            this.btn_player_update.Location = new System.Drawing.Point(441, 76);
            this.btn_player_update.Name = "btn_player_update";
            this.btn_player_update.Size = new System.Drawing.Size(130, 34);
            this.btn_player_update.TabIndex = 9;
            this.btn_player_update.Tag = "warning";
            this.btn_player_update.Text = "GÜNCELLE";
            this.btn_player_update.Click += new System.EventHandler(this.btn_player_update_Click);
            // 
            // btn_player_delete
            // 
            this.btn_player_delete.CornerRadius = 8;
            this.btn_player_delete.Location = new System.Drawing.Point(581, 76);
            this.btn_player_delete.Name = "btn_player_delete";
            this.btn_player_delete.Size = new System.Drawing.Size(120, 34);
            this.btn_player_delete.TabIndex = 10;
            this.btn_player_delete.Tag = "danger";
            this.btn_player_delete.Text = "SİL";
            this.btn_player_delete.Click += new System.EventHandler(this.btn_player_delete_Click);
            // 
            // cardPlayerGrid
            // 
            this.cardPlayerGrid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cardPlayerGrid.BorderColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.cardPlayerGrid.Controls.Add(this.dgv_players);
            this.cardPlayerGrid.CornerRadius = 12;
            this.cardPlayerGrid.FillColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cardPlayerGrid.Location = new System.Drawing.Point(0, 134);
            this.cardPlayerGrid.Name = "cardPlayerGrid";
            this.cardPlayerGrid.Padding = new System.Windows.Forms.Padding(10);
            this.cardPlayerGrid.Size = new System.Drawing.Size(966, 418);
            this.cardPlayerGrid.TabIndex = 1;
            // 
            // dgv_players
            // 
            this.dgv_players.AllowUserToAddRows = false;
            this.dgv_players.AllowUserToDeleteRows = false;
            this.dgv_players.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_players.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_players.Location = new System.Drawing.Point(10, 10);
            this.dgv_players.MultiSelect = false;
            this.dgv_players.Name = "dgv_players";
            this.dgv_players.ReadOnly = true;
            this.dgv_players.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_players.Size = new System.Drawing.Size(946, 398);
            this.dgv_players.TabIndex = 0;
            // 
            // pageReports
            // 
            this.pageReports.Controls.Add(this.cardReportGrid);
            this.pageReports.Controls.Add(this.cardReportBar);
            this.pageReports.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageReports.Location = new System.Drawing.Point(0, 0);
            this.pageReports.Name = "pageReports";
            this.pageReports.Size = new System.Drawing.Size(966, 552);
            this.pageReports.TabIndex = 4;
            // 
            // cardReportBar
            // 
            this.cardReportBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cardReportBar.BorderColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.cardReportBar.Controls.Add(this.btn_rep_audit);
            this.cardReportBar.Controls.Add(this.btn_rep_economy);
            this.cardReportBar.Controls.Add(this.btn_rep_suspicious);
            this.cardReportBar.Controls.Add(this.btn_rep_networth);
            this.cardReportBar.CornerRadius = 12;
            this.cardReportBar.FillColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cardReportBar.Location = new System.Drawing.Point(0, 4);
            this.cardReportBar.Name = "cardReportBar";
            this.cardReportBar.Size = new System.Drawing.Size(966, 62);
            this.cardReportBar.TabIndex = 0;
            // 
            // btn_rep_networth
            // 
            this.btn_rep_networth.CornerRadius = 8;
            this.btn_rep_networth.Location = new System.Drawing.Point(16, 13);
            this.btn_rep_networth.Name = "btn_rep_networth";
            this.btn_rep_networth.Size = new System.Drawing.Size(215, 36);
            this.btn_rep_networth.TabIndex = 0;
            this.btn_rep_networth.Tag = "primary";
            this.btn_rep_networth.Text = "Üye Net Serveti (View)";
            this.btn_rep_networth.Click += new System.EventHandler(this.btn_rep_networth_Click);
            // 
            // btn_rep_suspicious
            // 
            this.btn_rep_suspicious.CornerRadius = 8;
            this.btn_rep_suspicious.Location = new System.Drawing.Point(243, 13);
            this.btn_rep_suspicious.Name = "btn_rep_suspicious";
            this.btn_rep_suspicious.Size = new System.Drawing.Size(215, 36);
            this.btn_rep_suspicious.TabIndex = 1;
            this.btn_rep_suspicious.Tag = "danger";
            this.btn_rep_suspicious.Text = "Şüpheli Olaylar (View)";
            this.btn_rep_suspicious.Click += new System.EventHandler(this.btn_rep_suspicious_Click);
            // 
            // btn_rep_economy
            // 
            this.btn_rep_economy.CornerRadius = 8;
            this.btn_rep_economy.Location = new System.Drawing.Point(470, 13);
            this.btn_rep_economy.Name = "btn_rep_economy";
            this.btn_rep_economy.Size = new System.Drawing.Size(195, 36);
            this.btn_rep_economy.TabIndex = 2;
            this.btn_rep_economy.Tag = "success";
            this.btn_rep_economy.Text = "Ekonomi Hareketleri";
            this.btn_rep_economy.Click += new System.EventHandler(this.btn_rep_economy_Click);
            // 
            // btn_rep_audit
            // 
            this.btn_rep_audit.CornerRadius = 8;
            this.btn_rep_audit.Location = new System.Drawing.Point(677, 13);
            this.btn_rep_audit.Name = "btn_rep_audit";
            this.btn_rep_audit.Size = new System.Drawing.Size(205, 36);
            this.btn_rep_audit.TabIndex = 3;
            this.btn_rep_audit.Tag = "warning";
            this.btn_rep_audit.Text = "Tüm Denetim Logları";
            this.btn_rep_audit.Click += new System.EventHandler(this.btn_rep_audit_Click);
            // 
            // cardReportGrid
            // 
            this.cardReportGrid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cardReportGrid.BorderColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.cardReportGrid.Controls.Add(this.dgv_reports);
            this.cardReportGrid.CornerRadius = 12;
            this.cardReportGrid.FillColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cardReportGrid.Location = new System.Drawing.Point(0, 76);
            this.cardReportGrid.Name = "cardReportGrid";
            this.cardReportGrid.Padding = new System.Windows.Forms.Padding(10);
            this.cardReportGrid.Size = new System.Drawing.Size(966, 476);
            this.cardReportGrid.TabIndex = 1;
            // 
            // dgv_reports
            // 
            this.dgv_reports.AllowUserToAddRows = false;
            this.dgv_reports.AllowUserToDeleteRows = false;
            this.dgv_reports.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_reports.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_reports.Location = new System.Drawing.Point(10, 10);
            this.dgv_reports.MultiSelect = false;
            this.dgv_reports.Name = "dgv_reports";
            this.dgv_reports.ReadOnly = true;
            this.dgv_reports.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_reports.Size = new System.Drawing.Size(946, 456);
            this.dgv_reports.TabIndex = 0;
            // 
            // Form_Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.ClientSize = new System.Drawing.Size(1240, 740);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlSidebar);
            this.MinimumSize = new System.Drawing.Size(1120, 660);
            this.Name = "Form_Main";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "İTEMSATIŞ • Oyun İçi Ekonomi ve Güvenli Takas Otomasyonu";
            this.Load += new System.EventHandler(this.Form_Main_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.pnlRight.ResumeLayout(false);
            this.pnlPages.ResumeLayout(false);
            this.pageMarket.ResumeLayout(false);
            this.cardMarketGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_market)).EndInit();
            this.cardFilter.ResumeLayout(false);
            this.cardFilter.PerformLayout();
            this.cardBuy.ResumeLayout(false);
            this.cardBuy.PerformLayout();
            this.cardListAdd.ResumeLayout(false);
            this.cardListAdd.PerformLayout();
            this.pageTrade.ResumeLayout(false);
            this.cardTradeGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_trades)).EndInit();
            this.cardTradeAction.ResumeLayout(false);
            this.cardTradeAction.PerformLayout();
            this.cardTradeReceiver.ResumeLayout(false);
            this.cardTradeReceiver.PerformLayout();
            this.cardTradeSender.ResumeLayout(false);
            this.cardTradeSender.PerformLayout();
            this.pageInventory.ResumeLayout(false);
            this.cardInvGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_inventory)).EndInit();
            this.cardInvForm.ResumeLayout(false);
            this.cardInvForm.PerformLayout();
            this.pagePlayers.ResumeLayout(false);
            this.cardPlayerGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_players)).EndInit();
            this.cardPlayerForm.ResumeLayout(false);
            this.cardPlayerForm.PerformLayout();
            this.pageReports.ResumeLayout(false);
            this.cardReportGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_reports)).EndInit();
            this.cardReportBar.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.kpiCard4.ResumeLayout(false);
            this.kpiCard3.ResumeLayout(false);
            this.kpiCard2.ResumeLayout(false);
            this.kpiCard1.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblBrandSub;
        private System.Windows.Forms.Label lblConnBadge;
        private System.Windows.Forms.Panel pnlSideSep;
        private System.Windows.Forms.Button navMarket;
        private System.Windows.Forms.Button navTrade;
        private System.Windows.Forms.Button navInventory;
        private System.Windows.Forms.Button navPlayers;
        private System.Windows.Forms.Button navReports;
        private System.Windows.Forms.Panel pnlActiveIndicator;
        private System.Windows.Forms.Label lblFooter;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblPageSub;
        private GameEconomyApp.RoundedButton btnRefreshAll;
        private GameEconomyApp.RoundedPanel kpiCard1;
        private System.Windows.Forms.Label lblKpiActiveTitle;
        private System.Windows.Forms.Label lblKpiActiveVal;
        private GameEconomyApp.RoundedPanel kpiCard2;
        private System.Windows.Forms.Label lblKpiPlayersTitle;
        private System.Windows.Forms.Label lblKpiPlayersVal;
        private GameEconomyApp.RoundedPanel kpiCard3;
        private System.Windows.Forms.Label lblKpiVolumeTitle;
        private System.Windows.Forms.Label lblKpiVolumeVal;
        private GameEconomyApp.RoundedPanel kpiCard4;
        private System.Windows.Forms.Label lblKpiAlertsTitle;
        private System.Windows.Forms.Label lblKpiAlertsVal;
        private System.Windows.Forms.Panel pnlPages;
        private System.Windows.Forms.Panel pageMarket;
        private GameEconomyApp.RoundedPanel cardListAdd;
        private System.Windows.Forms.Label lbl_list_section;
        private System.Windows.Forms.Label lbl_list_seller;
        private System.Windows.Forms.ComboBox combo_list_seller;
        private System.Windows.Forms.Label lbl_list_item;
        private System.Windows.Forms.ComboBox combo_list_item;
        private System.Windows.Forms.Label lbl_list_title;
        private System.Windows.Forms.TextBox txt_list_title;
        private System.Windows.Forms.Label lbl_list_qty;
        private System.Windows.Forms.TextBox txt_list_qty;
        private System.Windows.Forms.Label lbl_list_price;
        private System.Windows.Forms.TextBox txt_list_price;
        private GameEconomyApp.RoundedButton btn_list_add;
        private System.Windows.Forms.Label lbl_list_hint;
        private GameEconomyApp.RoundedPanel cardBuy;
        private System.Windows.Forms.Label lbl_buy_title;
        private System.Windows.Forms.Label lbl_buy_info;
        private System.Windows.Forms.Label lbl_buy_buyer;
        private System.Windows.Forms.ComboBox combo_buy_buyer;
        private System.Windows.Forms.Label lbl_buy_qty;
        private System.Windows.Forms.TextBox txt_buy_qty;
        private GameEconomyApp.RoundedButton btn_buy;
        private System.Windows.Forms.Label lbl_buy_hint;
        private GameEconomyApp.RoundedPanel cardFilter;
        private System.Windows.Forms.Label lbl_market_game;
        private System.Windows.Forms.ComboBox combo_market_game;
        private System.Windows.Forms.Label lbl_market_search;
        private System.Windows.Forms.TextBox txt_market_search;
        private GameEconomyApp.RoundedButton btn_market_filter;
        private GameEconomyApp.RoundedPanel cardMarketGrid;
        private System.Windows.Forms.DataGridView dgv_market;
        private System.Windows.Forms.Panel pageTrade;
        private GameEconomyApp.RoundedPanel cardTradeSender;
        private System.Windows.Forms.Label lbl_trade_sender_title;
        private System.Windows.Forms.Label lbl_trade_sender;
        private System.Windows.Forms.ComboBox combo_trade_sender;
        private System.Windows.Forms.Label lbl_trade_sender_item;
        private System.Windows.Forms.ComboBox combo_trade_sender_item;
        private System.Windows.Forms.Label lbl_trade_sender_qty;
        private System.Windows.Forms.TextBox txt_trade_sender_qty;
        private GameEconomyApp.RoundedPanel cardTradeReceiver;
        private System.Windows.Forms.Label lbl_trade_receiver_title;
        private System.Windows.Forms.Label lbl_trade_receiver;
        private System.Windows.Forms.ComboBox combo_trade_receiver;
        private System.Windows.Forms.Label lbl_trade_receiver_item;
        private System.Windows.Forms.ComboBox combo_trade_receiver_item;
        private System.Windows.Forms.Label lbl_trade_receiver_qty;
        private System.Windows.Forms.TextBox txt_trade_receiver_qty;
        private GameEconomyApp.RoundedPanel cardTradeAction;
        private GameEconomyApp.RoundedButton btn_trade_execute;
        private GameEconomyApp.RoundedButton btn_trade_list;
        private System.Windows.Forms.Label lbl_trade_hint;
        private GameEconomyApp.RoundedPanel cardTradeGrid;
        private System.Windows.Forms.DataGridView dgv_trades;
        private System.Windows.Forms.Panel pageInventory;
        private GameEconomyApp.RoundedPanel cardInvForm;
        private System.Windows.Forms.Label lbl_inv_section;
        private System.Windows.Forms.Label lbl_inv_player;
        private System.Windows.Forms.ComboBox combo_inv_player;
        private System.Windows.Forms.Label lbl_inv_item;
        private System.Windows.Forms.ComboBox combo_inv_item;
        private System.Windows.Forms.Label lbl_inv_qty;
        private System.Windows.Forms.TextBox txt_inv_qty;
        private GameEconomyApp.RoundedButton btn_inv_save;
        private GameEconomyApp.RoundedButton btn_inv_list;
        private System.Windows.Forms.Label lbl_inv_hint;
        private GameEconomyApp.RoundedPanel cardInvGrid;
        private System.Windows.Forms.DataGridView dgv_inventory;
        private System.Windows.Forms.Panel pagePlayers;
        private GameEconomyApp.RoundedPanel cardPlayerForm;
        private System.Windows.Forms.Label lbl_player_section;
        private System.Windows.Forms.Label lbl_username;
        private System.Windows.Forms.TextBox txt_username;
        private System.Windows.Forms.Label lbl_gold;
        private System.Windows.Forms.TextBox txt_gold;
        private System.Windows.Forms.CheckBox chk_banned;
        private GameEconomyApp.RoundedButton btn_player_list;
        private GameEconomyApp.RoundedButton btn_player_add;
        private GameEconomyApp.RoundedButton btn_player_start_update;
        private GameEconomyApp.RoundedButton btn_player_update;
        private GameEconomyApp.RoundedButton btn_player_delete;
        private GameEconomyApp.RoundedPanel cardPlayerGrid;
        private System.Windows.Forms.DataGridView dgv_players;
        private System.Windows.Forms.Panel pageReports;
        private GameEconomyApp.RoundedPanel cardReportBar;
        private GameEconomyApp.RoundedButton btn_rep_networth;
        private GameEconomyApp.RoundedButton btn_rep_suspicious;
        private GameEconomyApp.RoundedButton btn_rep_economy;
        private GameEconomyApp.RoundedButton btn_rep_audit;
        private GameEconomyApp.RoundedPanel cardReportGrid;
        private System.Windows.Forms.DataGridView dgv_reports;
    }
}
