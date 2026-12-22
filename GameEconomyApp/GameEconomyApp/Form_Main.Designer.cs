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
            this.btnLogout = new GameEconomyApp.RoundedButton();
            this.pnlActiveIndicator = new System.Windows.Forms.Panel();
            this.navWallet = new System.Windows.Forms.Button();
            this.navTrade = new System.Windows.Forms.Button();
            this.navMyListings = new System.Windows.Forms.Button();
            this.navMarket = new System.Windows.Forms.Button();
            this.cardProfile = new GameEconomyApp.RoundedPanel();
            this.btnQuickTopUp = new GameEconomyApp.RoundedButton();
            this.lblProfileBalance = new System.Windows.Forms.Label();
            this.lblProfileName = new System.Windows.Forms.Label();
            this.lblBrandSub = new System.Windows.Forms.Label();
            this.lblBrand = new System.Windows.Forms.Label();
            this.pnlRight = new System.Windows.Forms.Panel();
            this.pnlPages = new System.Windows.Forms.Panel();
            this.pageMarket = new System.Windows.Forms.Panel();
            this.cardMarketGrid = new GameEconomyApp.RoundedPanel();
            this.dgv_market = new System.Windows.Forms.DataGridView();
            this.cardMarketTop = new GameEconomyApp.RoundedPanel();
            this.lbl_buy_hint = new System.Windows.Forms.Label();
            this.btn_buy = new GameEconomyApp.RoundedButton();
            this.txt_buy_qty = new System.Windows.Forms.TextBox();
            this.lbl_buy_qty = new System.Windows.Forms.Label();
            this.btn_market_filter = new GameEconomyApp.RoundedButton();
            this.txt_market_search = new System.Windows.Forms.TextBox();
            this.lbl_market_search = new System.Windows.Forms.Label();
            this.combo_market_game = new System.Windows.Forms.ComboBox();
            this.lbl_market_game = new System.Windows.Forms.Label();
            this.pageMyListings = new System.Windows.Forms.Panel();
            this.cardMyListingsGrid = new GameEconomyApp.RoundedPanel();
            this.dgv_my_listings = new System.Windows.Forms.DataGridView();
            this.cardMyListingsBar = new GameEconomyApp.RoundedPanel();
            this.btn_cancel_listing = new GameEconomyApp.RoundedButton();
            this.lbl_my_listings_list = new System.Windows.Forms.Label();
            this.cardSellForm = new GameEconomyApp.RoundedPanel();
            this.btn_sell_publish = new GameEconomyApp.RoundedButton();
            this.txt_sell_price = new System.Windows.Forms.TextBox();
            this.lbl_sell_price = new System.Windows.Forms.Label();
            this.txt_sell_qty = new System.Windows.Forms.TextBox();
            this.lbl_sell_qty = new System.Windows.Forms.Label();
            this.txt_sell_title = new System.Windows.Forms.TextBox();
            this.lbl_sell_title = new System.Windows.Forms.Label();
            this.combo_sell_item = new System.Windows.Forms.ComboBox();
            this.lbl_sell_item = new System.Windows.Forms.Label();
            this.lbl_sell_section = new System.Windows.Forms.Label();
            this.pageTrade = new System.Windows.Forms.Panel();
            this.cardTradeGrid = new GameEconomyApp.RoundedPanel();
            this.dgv_trades = new System.Windows.Forms.DataGridView();
            this.cardTradeAction = new GameEconomyApp.RoundedPanel();
            this.lbl_trade_hint = new System.Windows.Forms.Label();
            this.btn_trade_refresh = new GameEconomyApp.RoundedButton();
            this.btn_trade_execute = new GameEconomyApp.RoundedButton();
            this.cardTradeOther = new GameEconomyApp.RoundedPanel();
            this.txt_trade_other_qty = new System.Windows.Forms.TextBox();
            this.lbl_trade_other_qty = new System.Windows.Forms.Label();
            this.combo_trade_other_item = new System.Windows.Forms.ComboBox();
            this.lbl_trade_other_item = new System.Windows.Forms.Label();
            this.combo_trade_other_user = new System.Windows.Forms.ComboBox();
            this.lbl_trade_other_user = new System.Windows.Forms.Label();
            this.lbl_trade_other_title = new System.Windows.Forms.Label();
            this.cardTradeMine = new GameEconomyApp.RoundedPanel();
            this.txt_trade_my_qty = new System.Windows.Forms.TextBox();
            this.lbl_trade_my_qty = new System.Windows.Forms.Label();
            this.combo_trade_my_item = new System.Windows.Forms.ComboBox();
            this.lbl_trade_my_item = new System.Windows.Forms.Label();
            this.lbl_trade_me_val = new System.Windows.Forms.Label();
            this.lbl_trade_me = new System.Windows.Forms.Label();
            this.lbl_trade_mine_title = new System.Windows.Forms.Label();
            this.pageWallet = new System.Windows.Forms.Panel();
            this.cardWalletGrid = new GameEconomyApp.RoundedPanel();
            this.dgv_wallet = new System.Windows.Forms.DataGridView();
            this.btn_show_history = new GameEconomyApp.RoundedButton();
            this.btn_show_inv = new GameEconomyApp.RoundedButton();
            this.cardWalletSummary = new GameEconomyApp.RoundedPanel();
            this.lbl_sum_total_val = new System.Windows.Forms.Label();
            this.lbl_sum_total = new System.Windows.Forms.Label();
            this.lbl_sum_inv_val = new System.Windows.Forms.Label();
            this.lbl_sum_inv = new System.Windows.Forms.Label();
            this.lbl_sum_cash_val = new System.Windows.Forms.Label();
            this.lbl_sum_cash = new System.Windows.Forms.Label();
            this.lbl_sum_title = new System.Windows.Forms.Label();
            this.cardTopUp = new GameEconomyApp.RoundedPanel();
            this.btn_topup = new GameEconomyApp.RoundedButton();
            this.txt_topup = new System.Windows.Forms.TextBox();
            this.lbl_topup_amt = new System.Windows.Forms.Label();
            this.btn_topup_1000 = new GameEconomyApp.RoundedButton();
            this.btn_topup_500 = new GameEconomyApp.RoundedButton();
            this.btn_topup_250 = new GameEconomyApp.RoundedButton();
            this.lbl_topup_title = new System.Windows.Forms.Label();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.kpiCard3 = new GameEconomyApp.RoundedPanel();
            this.lblKpiListingsVal = new System.Windows.Forms.Label();
            this.lblKpiListingsTitle = new System.Windows.Forms.Label();
            this.kpiCard2 = new GameEconomyApp.RoundedPanel();
            this.lblKpiBagVal = new System.Windows.Forms.Label();
            this.lblKpiBagTitle = new System.Windows.Forms.Label();
            this.kpiCard1 = new GameEconomyApp.RoundedPanel();
            this.lblKpiBalanceVal = new System.Windows.Forms.Label();
            this.lblKpiBalanceTitle = new System.Windows.Forms.Label();
            this.btnRefreshAll = new GameEconomyApp.RoundedButton();
            this.lblPageSub = new System.Windows.Forms.Label();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.pnlSidebar.SuspendLayout();
            this.cardProfile.SuspendLayout();
            this.pnlRight.SuspendLayout();
            this.pnlPages.SuspendLayout();
            this.pageMarket.SuspendLayout();
            this.cardMarketGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_market)).BeginInit();
            this.cardMarketTop.SuspendLayout();
            this.pageMyListings.SuspendLayout();
            this.cardMyListingsGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_my_listings)).BeginInit();
            this.cardMyListingsBar.SuspendLayout();
            this.cardSellForm.SuspendLayout();
            this.pageTrade.SuspendLayout();
            this.cardTradeGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_trades)).BeginInit();
            this.cardTradeAction.SuspendLayout();
            this.cardTradeOther.SuspendLayout();
            this.cardTradeMine.SuspendLayout();
            this.pageWallet.SuspendLayout();
            this.cardWalletGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_wallet)).BeginInit();
            this.cardWalletSummary.SuspendLayout();
            this.cardTopUp.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.kpiCard3.SuspendLayout();
            this.kpiCard2.SuspendLayout();
            this.kpiCard1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(11, 17, 32);
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.Controls.Add(this.pnlActiveIndicator);
            this.pnlSidebar.Controls.Add(this.navWallet);
            this.pnlSidebar.Controls.Add(this.navTrade);
            this.pnlSidebar.Controls.Add(this.navMyListings);
            this.pnlSidebar.Controls.Add(this.navMarket);
            this.pnlSidebar.Controls.Add(this.cardProfile);
            this.pnlSidebar.Controls.Add(this.lblBrandSub);
            this.pnlSidebar.Controls.Add(this.lblBrand);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(235, 720);
            this.pnlSidebar.TabIndex = 0;
            // 
            // lblBrand
            // 
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 16.5F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(56, 189, 248);
            this.lblBrand.Location = new System.Drawing.Point(20, 20);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(195, 32);
            this.lblBrand.TabIndex = 0;
            this.lblBrand.Text = "İTEMSATIŞ";
            // 
            // lblBrandSub
            // 
            this.lblBrandSub.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
            this.lblBrandSub.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblBrandSub.Location = new System.Drawing.Point(22, 52);
            this.lblBrandSub.Name = "lblBrandSub";
            this.lblBrandSub.Size = new System.Drawing.Size(190, 18);
            this.lblBrandSub.TabIndex = 1;
            this.lblBrandSub.Text = "Oyuncu Pazarı & Takas";
            // 
            // cardProfile
            // 
            this.cardProfile.BorderColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.cardProfile.Controls.Add(this.btnQuickTopUp);
            this.cardProfile.Controls.Add(this.lblProfileBalance);
            this.cardProfile.Controls.Add(this.lblProfileName);
            this.cardProfile.CornerRadius = 10;
            this.cardProfile.FillColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cardProfile.Location = new System.Drawing.Point(16, 84);
            this.cardProfile.Name = "cardProfile";
            this.cardProfile.Size = new System.Drawing.Size(203, 102);
            this.cardProfile.TabIndex = 2;
            // 
            // lblProfileName
            // 
            this.lblProfileName.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblProfileName.ForeColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.lblProfileName.Location = new System.Drawing.Point(12, 10);
            this.lblProfileName.Name = "lblProfileName";
            this.lblProfileName.Size = new System.Drawing.Size(179, 22);
            this.lblProfileName.TabIndex = 0;
            this.lblProfileName.Text = "AykutStore";
            // 
            // lblProfileBalance
            // 
            this.lblProfileBalance.Font = new System.Drawing.Font("Segoe UI", 12.5F, System.Drawing.FontStyle.Bold);
            this.lblProfileBalance.ForeColor = System.Drawing.Color.FromArgb(52, 211, 153);
            this.lblProfileBalance.Location = new System.Drawing.Point(12, 34);
            this.lblProfileBalance.Name = "lblProfileBalance";
            this.lblProfileBalance.Size = new System.Drawing.Size(179, 26);
            this.lblProfileBalance.TabIndex = 1;
            this.lblProfileBalance.Text = "0,00 ₺";
            // 
            // btnQuickTopUp
            // 
            this.btnQuickTopUp.CornerRadius = 6;
            this.btnQuickTopUp.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnQuickTopUp.Location = new System.Drawing.Point(12, 65);
            this.btnQuickTopUp.Name = "btnQuickTopUp";
            this.btnQuickTopUp.Size = new System.Drawing.Size(179, 26);
            this.btnQuickTopUp.TabIndex = 2;
            this.btnQuickTopUp.Tag = "success";
            this.btnQuickTopUp.Text = "+ Bakiye Yükle";
            this.btnQuickTopUp.Click += new System.EventHandler(this.btnQuickTopUp_Click);
            // 
            // navMarket
            // 
            this.navMarket.Location = new System.Drawing.Point(0, 206);
            this.navMarket.Name = "navMarket";
            this.navMarket.Size = new System.Drawing.Size(235, 46);
            this.navMarket.TabIndex = 3;
            this.navMarket.Text = "İlan Vitrini";
            this.navMarket.Click += new System.EventHandler(this.navMarket_Click);
            // 
            // navMyListings
            // 
            this.navMyListings.Location = new System.Drawing.Point(0, 256);
            this.navMyListings.Name = "navMyListings";
            this.navMyListings.Size = new System.Drawing.Size(235, 46);
            this.navMyListings.TabIndex = 4;
            this.navMyListings.Text = "İlanlarım & Satış";
            this.navMyListings.Click += new System.EventHandler(this.navMyListings_Click);
            // 
            // navTrade
            // 
            this.navTrade.Location = new System.Drawing.Point(0, 306);
            this.navTrade.Name = "navTrade";
            this.navTrade.Size = new System.Drawing.Size(235, 46);
            this.navTrade.TabIndex = 5;
            this.navTrade.Text = "Güvenli Takas";
            this.navTrade.Click += new System.EventHandler(this.navTrade_Click);
            // 
            // navWallet
            // 
            this.navWallet.Location = new System.Drawing.Point(0, 356);
            this.navWallet.Name = "navWallet";
            this.navWallet.Size = new System.Drawing.Size(235, 46);
            this.navWallet.TabIndex = 6;
            this.navWallet.Text = "Çantam & Cüzdanım";
            this.navWallet.Click += new System.EventHandler(this.navWallet_Click);
            // 
            // pnlActiveIndicator
            // 
            this.pnlActiveIndicator.BackColor = System.Drawing.Color.FromArgb(56, 189, 248);
            this.pnlActiveIndicator.Location = new System.Drawing.Point(0, 206);
            this.pnlActiveIndicator.Name = "pnlActiveIndicator";
            this.pnlActiveIndicator.Size = new System.Drawing.Size(4, 46);
            this.pnlActiveIndicator.TabIndex = 7;
            // 
            // btnLogout
            // 
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnLogout.CornerRadius = 8;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLogout.Location = new System.Drawing.Point(16, 668);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(203, 36);
            this.btnLogout.TabIndex = 8;
            this.btnLogout.Tag = "secondary";
            this.btnLogout.Text = "Hesap Değiştir / Çıkış";
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // pnlRight
            // 
            this.pnlRight.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.pnlRight.Controls.Add(this.pnlPages);
            this.pnlRight.Controls.Add(this.pnlHeader);
            this.pnlRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRight.Location = new System.Drawing.Point(235, 0);
            this.pnlRight.Name = "pnlRight";
            this.pnlRight.Padding = new System.Windows.Forms.Padding(22, 18, 22, 18);
            this.pnlRight.Size = new System.Drawing.Size(985, 720);
            this.pnlRight.TabIndex = 1;
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.kpiCard3);
            this.pnlHeader.Controls.Add(this.kpiCard2);
            this.pnlHeader.Controls.Add(this.kpiCard1);
            this.pnlHeader.Controls.Add(this.btnRefreshAll);
            this.pnlHeader.Controls.Add(this.lblPageSub);
            this.pnlHeader.Controls.Add(this.lblPageTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(22, 18);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(941, 148);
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
            this.lblPageSub.Size = new System.Drawing.Size(740, 20);
            this.lblPageSub.TabIndex = 1;
            this.lblPageSub.Text = "Yayındaki oyun ilanlarını keşfedin, filtreleyin ve güvenle satın alın.";
            // 
            // btnRefreshAll
            // 
            this.btnRefreshAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefreshAll.CornerRadius = 8;
            this.btnRefreshAll.Location = new System.Drawing.Point(801, 6);
            this.btnRefreshAll.Name = "btnRefreshAll";
            this.btnRefreshAll.Size = new System.Drawing.Size(140, 36);
            this.btnRefreshAll.TabIndex = 2;
            this.btnRefreshAll.Tag = "secondary";
            this.btnRefreshAll.Text = "Yenile";
            this.btnRefreshAll.Click += new System.EventHandler(this.btnRefreshAll_Click);
            // 
            // kpiCard1
            // 
            this.kpiCard1.AccentTopColor = System.Drawing.Color.FromArgb(16, 185, 129);
            this.kpiCard1.BorderColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.kpiCard1.Controls.Add(this.lblKpiBalanceVal);
            this.kpiCard1.Controls.Add(this.lblKpiBalanceTitle);
            this.kpiCard1.CornerRadius = 12;
            this.kpiCard1.FillColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.kpiCard1.Location = new System.Drawing.Point(0, 60);
            this.kpiCard1.Name = "kpiCard1";
            this.kpiCard1.Size = new System.Drawing.Size(302, 78);
            this.kpiCard1.TabIndex = 3;
            // 
            // lblKpiBalanceTitle
            // 
            this.lblKpiBalanceTitle.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblKpiBalanceTitle.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblKpiBalanceTitle.Location = new System.Drawing.Point(16, 14);
            this.lblKpiBalanceTitle.Name = "lblKpiBalanceTitle";
            this.lblKpiBalanceTitle.Size = new System.Drawing.Size(260, 16);
            this.lblKpiBalanceTitle.TabIndex = 0;
            this.lblKpiBalanceTitle.Text = "CÜZDAN BAKİYEM";
            // 
            // lblKpiBalanceVal
            // 
            this.lblKpiBalanceVal.Font = new System.Drawing.Font("Segoe UI", 17.5F, System.Drawing.FontStyle.Bold);
            this.lblKpiBalanceVal.ForeColor = System.Drawing.Color.FromArgb(52, 211, 153);
            this.lblKpiBalanceVal.Location = new System.Drawing.Point(14, 34);
            this.lblKpiBalanceVal.Name = "lblKpiBalanceVal";
            this.lblKpiBalanceVal.Size = new System.Drawing.Size(270, 32);
            this.lblKpiBalanceVal.TabIndex = 1;
            this.lblKpiBalanceVal.Text = "0,00 ₺";
            // 
            // kpiCard2
            // 
            this.kpiCard2.AccentTopColor = System.Drawing.Color.FromArgb(59, 130, 246);
            this.kpiCard2.BorderColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.kpiCard2.Controls.Add(this.lblKpiBagVal);
            this.kpiCard2.Controls.Add(this.lblKpiBagTitle);
            this.kpiCard2.CornerRadius = 12;
            this.kpiCard2.FillColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.kpiCard2.Location = new System.Drawing.Point(319, 60);
            this.kpiCard2.Name = "kpiCard2";
            this.kpiCard2.Size = new System.Drawing.Size(302, 78);
            this.kpiCard2.TabIndex = 4;
            // 
            // lblKpiBagTitle
            // 
            this.lblKpiBagTitle.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblKpiBagTitle.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblKpiBagTitle.Location = new System.Drawing.Point(16, 14);
            this.lblKpiBagTitle.Name = "lblKpiBagTitle";
            this.lblKpiBagTitle.Size = new System.Drawing.Size(260, 16);
            this.lblKpiBagTitle.TabIndex = 0;
            this.lblKpiBagTitle.Text = "ÇANTAMDAKİ ÜRÜNLER";
            // 
            // lblKpiBagVal
            // 
            this.lblKpiBagVal.Font = new System.Drawing.Font("Segoe UI", 17.5F, System.Drawing.FontStyle.Bold);
            this.lblKpiBagVal.ForeColor = System.Drawing.Color.FromArgb(96, 165, 250);
            this.lblKpiBagVal.Location = new System.Drawing.Point(14, 34);
            this.lblKpiBagVal.Name = "lblKpiBagVal";
            this.lblKpiBagVal.Size = new System.Drawing.Size(270, 32);
            this.lblKpiBagVal.TabIndex = 1;
            this.lblKpiBagVal.Text = "0 Adet";
            // 
            // kpiCard3
            // 
            this.kpiCard3.AccentTopColor = System.Drawing.Color.FromArgb(245, 158, 11);
            this.kpiCard3.BorderColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.kpiCard3.Controls.Add(this.lblKpiListingsVal);
            this.kpiCard3.Controls.Add(this.lblKpiListingsTitle);
            this.kpiCard3.CornerRadius = 12;
            this.kpiCard3.FillColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.kpiCard3.Location = new System.Drawing.Point(638, 60);
            this.kpiCard3.Name = "kpiCard3";
            this.kpiCard3.Size = new System.Drawing.Size(303, 78);
            this.kpiCard3.TabIndex = 5;
            // 
            // lblKpiListingsTitle
            // 
            this.lblKpiListingsTitle.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblKpiListingsTitle.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblKpiListingsTitle.Location = new System.Drawing.Point(16, 14);
            this.lblKpiListingsTitle.Name = "lblKpiListingsTitle";
            this.lblKpiListingsTitle.Size = new System.Drawing.Size(260, 16);
            this.lblKpiListingsTitle.TabIndex = 0;
            this.lblKpiListingsTitle.Text = "AKTİF İLANLARIM";
            // 
            // lblKpiListingsVal
            // 
            this.lblKpiListingsVal.Font = new System.Drawing.Font("Segoe UI", 17.5F, System.Drawing.FontStyle.Bold);
            this.lblKpiListingsVal.ForeColor = System.Drawing.Color.FromArgb(251, 191, 36);
            this.lblKpiListingsVal.Location = new System.Drawing.Point(14, 34);
            this.lblKpiListingsVal.Name = "lblKpiListingsVal";
            this.lblKpiListingsVal.Size = new System.Drawing.Size(270, 32);
            this.lblKpiListingsVal.TabIndex = 1;
            this.lblKpiListingsVal.Text = "0";
            // 
            // pnlPages
            // 
            this.pnlPages.Controls.Add(this.pageMarket);
            this.pnlPages.Controls.Add(this.pageMyListings);
            this.pnlPages.Controls.Add(this.pageTrade);
            this.pnlPages.Controls.Add(this.pageWallet);
            this.pnlPages.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlPages.Location = new System.Drawing.Point(22, 166);
            this.pnlPages.Name = "pnlPages";
            this.pnlPages.Size = new System.Drawing.Size(941, 536);
            this.pnlPages.TabIndex = 1;
            // 
            // pageMarket
            // 
            this.pageMarket.Controls.Add(this.cardMarketGrid);
            this.pageMarket.Controls.Add(this.cardMarketTop);
            this.pageMarket.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageMarket.Location = new System.Drawing.Point(0, 0);
            this.pageMarket.Name = "pageMarket";
            this.pageMarket.Size = new System.Drawing.Size(941, 536);
            this.pageMarket.TabIndex = 0;
            // 
            // cardMarketTop
            // 
            this.cardMarketTop.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cardMarketTop.BorderColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.cardMarketTop.Controls.Add(this.lbl_buy_hint);
            this.cardMarketTop.Controls.Add(this.btn_buy);
            this.cardMarketTop.Controls.Add(this.txt_buy_qty);
            this.cardMarketTop.Controls.Add(this.lbl_buy_qty);
            this.cardMarketTop.Controls.Add(this.btn_market_filter);
            this.cardMarketTop.Controls.Add(this.txt_market_search);
            this.cardMarketTop.Controls.Add(this.lbl_market_search);
            this.cardMarketTop.Controls.Add(this.combo_market_game);
            this.cardMarketTop.Controls.Add(this.lbl_market_game);
            this.cardMarketTop.CornerRadius = 12;
            this.cardMarketTop.FillColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cardMarketTop.Location = new System.Drawing.Point(0, 4);
            this.cardMarketTop.Name = "cardMarketTop";
            this.cardMarketTop.Size = new System.Drawing.Size(941, 108);
            this.cardMarketTop.TabIndex = 0;
            // 
            // lbl_market_game
            // 
            this.lbl_market_game.AutoSize = true;
            this.lbl_market_game.Location = new System.Drawing.Point(16, 20);
            this.lbl_market_game.Name = "lbl_market_game";
            this.lbl_market_game.Size = new System.Drawing.Size(40, 13);
            this.lbl_market_game.TabIndex = 0;
            this.lbl_market_game.Tag = "field";
            this.lbl_market_game.Text = "OYUN";
            // 
            // combo_market_game
            // 
            this.combo_market_game.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combo_market_game.Location = new System.Drawing.Point(64, 16);
            this.combo_market_game.Name = "combo_market_game";
            this.combo_market_game.Size = new System.Drawing.Size(195, 25);
            this.combo_market_game.TabIndex = 1;
            this.combo_market_game.SelectedIndexChanged += new System.EventHandler(this.combo_market_game_SelectedIndexChanged);
            // 
            // lbl_market_search
            // 
            this.lbl_market_search.AutoSize = true;
            this.lbl_market_search.Location = new System.Drawing.Point(278, 20);
            this.lbl_market_search.Name = "lbl_market_search";
            this.lbl_market_search.Size = new System.Drawing.Size(65, 13);
            this.lbl_market_search.TabIndex = 2;
            this.lbl_market_search.Tag = "field";
            this.lbl_market_search.Text = "İLAN ARA";
            // 
            // txt_market_search
            // 
            this.txt_market_search.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_market_search.Location = new System.Drawing.Point(348, 16);
            this.txt_market_search.Name = "txt_market_search";
            this.txt_market_search.Size = new System.Drawing.Size(412, 24);
            this.txt_market_search.TabIndex = 3;
            this.txt_market_search.TextChanged += new System.EventHandler(this.txt_market_search_TextChanged);
            // 
            // btn_market_filter
            // 
            this.btn_market_filter.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_market_filter.CornerRadius = 8;
            this.btn_market_filter.Location = new System.Drawing.Point(775, 12);
            this.btn_market_filter.Name = "btn_market_filter";
            this.btn_market_filter.Size = new System.Drawing.Size(150, 32);
            this.btn_market_filter.TabIndex = 4;
            this.btn_market_filter.Tag = "secondary";
            this.btn_market_filter.Text = "Ara / Yenile";
            this.btn_market_filter.Click += new System.EventHandler(this.btn_market_filter_Click);
            // 
            // lbl_buy_qty
            // 
            this.lbl_buy_qty.AutoSize = true;
            this.lbl_buy_qty.Location = new System.Drawing.Point(16, 66);
            this.lbl_buy_qty.Name = "lbl_buy_qty";
            this.lbl_buy_qty.Size = new System.Drawing.Size(40, 13);
            this.lbl_buy_qty.TabIndex = 5;
            this.lbl_buy_qty.Tag = "field";
            this.lbl_buy_qty.Text = "ADET";
            // 
            // txt_buy_qty
            // 
            this.txt_buy_qty.Location = new System.Drawing.Point(64, 62);
            this.txt_buy_qty.Name = "txt_buy_qty";
            this.txt_buy_qty.Size = new System.Drawing.Size(80, 24);
            this.txt_buy_qty.TabIndex = 6;
            this.txt_buy_qty.Text = "1";
            // 
            // btn_buy
            // 
            this.btn_buy.CornerRadius = 8;
            this.btn_buy.Location = new System.Drawing.Point(160, 56);
            this.btn_buy.Name = "btn_buy";
            this.btn_buy.Size = new System.Drawing.Size(210, 36);
            this.btn_buy.TabIndex = 7;
            this.btn_buy.Tag = "success";
            this.btn_buy.Text = "SEÇİLİ İLANI SATIN AL";
            this.btn_buy.Click += new System.EventHandler(this.btn_buy_Click);
            // 
            // lbl_buy_hint
            // 
            this.lbl_buy_hint.AutoSize = true;
            this.lbl_buy_hint.Location = new System.Drawing.Point(388, 67);
            this.lbl_buy_hint.Name = "lbl_buy_hint";
            this.lbl_buy_hint.Size = new System.Drawing.Size(340, 14);
            this.lbl_buy_hint.TabIndex = 8;
            this.lbl_buy_hint.Tag = "muted";
            this.lbl_buy_hint.Text = "Güvenli Ticaret: Tüm alışverişlerde %10 platform hizmet bedeli uygulanır.";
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
            this.cardMarketGrid.Location = new System.Drawing.Point(0, 122);
            this.cardMarketGrid.Name = "cardMarketGrid";
            this.cardMarketGrid.Padding = new System.Windows.Forms.Padding(10);
            this.cardMarketGrid.Size = new System.Drawing.Size(941, 414);
            this.cardMarketGrid.TabIndex = 1;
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
            this.dgv_market.Size = new System.Drawing.Size(921, 394);
            this.dgv_market.TabIndex = 0;
            // 
            // pageMyListings
            // 
            this.pageMyListings.Controls.Add(this.cardMyListingsGrid);
            this.pageMyListings.Controls.Add(this.cardMyListingsBar);
            this.pageMyListings.Controls.Add(this.cardSellForm);
            this.pageMyListings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageMyListings.Location = new System.Drawing.Point(0, 0);
            this.pageMyListings.Name = "pageMyListings";
            this.pageMyListings.Size = new System.Drawing.Size(941, 536);
            this.pageMyListings.TabIndex = 1;
            // 
            // cardSellForm
            // 
            this.cardSellForm.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cardSellForm.BorderColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.cardSellForm.Controls.Add(this.btn_sell_publish);
            this.cardSellForm.Controls.Add(this.txt_sell_price);
            this.cardSellForm.Controls.Add(this.lbl_sell_price);
            this.cardSellForm.Controls.Add(this.txt_sell_qty);
            this.cardSellForm.Controls.Add(this.lbl_sell_qty);
            this.cardSellForm.Controls.Add(this.txt_sell_title);
            this.cardSellForm.Controls.Add(this.lbl_sell_title);
            this.cardSellForm.Controls.Add(this.combo_sell_item);
            this.cardSellForm.Controls.Add(this.lbl_sell_item);
            this.cardSellForm.Controls.Add(this.lbl_sell_section);
            this.cardSellForm.CornerRadius = 12;
            this.cardSellForm.FillColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cardSellForm.Location = new System.Drawing.Point(0, 4);
            this.cardSellForm.Name = "cardSellForm";
            this.cardSellForm.Size = new System.Drawing.Size(941, 126);
            this.cardSellForm.TabIndex = 0;
            // 
            // lbl_sell_section
            // 
            this.lbl_sell_section.AutoSize = true;
            this.lbl_sell_section.Location = new System.Drawing.Point(16, 12);
            this.lbl_sell_section.Name = "lbl_sell_section";
            this.lbl_sell_section.Size = new System.Drawing.Size(140, 19);
            this.lbl_sell_section.TabIndex = 0;
            this.lbl_sell_section.Tag = "section";
            this.lbl_sell_section.Text = "Yeni Satış İlanı Oluştur";
            // 
            // lbl_sell_item
            // 
            this.lbl_sell_item.AutoSize = true;
            this.lbl_sell_item.Location = new System.Drawing.Point(16, 46);
            this.lbl_sell_item.Name = "lbl_sell_item";
            this.lbl_sell_item.Size = new System.Drawing.Size(38, 13);
            this.lbl_sell_item.TabIndex = 1;
            this.lbl_sell_item.Tag = "field";
            this.lbl_sell_item.Text = "ÜRÜN";
            // 
            // combo_sell_item
            // 
            this.combo_sell_item.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combo_sell_item.Location = new System.Drawing.Point(64, 42);
            this.combo_sell_item.Name = "combo_sell_item";
            this.combo_sell_item.Size = new System.Drawing.Size(260, 25);
            this.combo_sell_item.TabIndex = 2;
            // 
            // lbl_sell_title
            // 
            this.lbl_sell_title.AutoSize = true;
            this.lbl_sell_title.Location = new System.Drawing.Point(342, 46);
            this.lbl_sell_title.Name = "lbl_sell_title";
            this.lbl_sell_title.Size = new System.Drawing.Size(80, 13);
            this.lbl_sell_title.TabIndex = 3;
            this.lbl_sell_title.Tag = "field";
            this.lbl_sell_title.Text = "İLAN BAŞLIĞI";
            // 
            // txt_sell_title
            // 
            this.txt_sell_title.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txt_sell_title.Location = new System.Drawing.Point(432, 42);
            this.txt_sell_title.Name = "txt_sell_title";
            this.txt_sell_title.Size = new System.Drawing.Size(492, 24);
            this.txt_sell_title.TabIndex = 4;
            // 
            // lbl_sell_qty
            // 
            this.lbl_sell_qty.AutoSize = true;
            this.lbl_sell_qty.Location = new System.Drawing.Point(16, 86);
            this.lbl_sell_qty.Name = "lbl_sell_qty";
            this.lbl_sell_qty.Size = new System.Drawing.Size(36, 13);
            this.lbl_sell_qty.TabIndex = 5;
            this.lbl_sell_qty.Tag = "field";
            this.lbl_sell_qty.Text = "ADET";
            // 
            // txt_sell_qty
            // 
            this.txt_sell_qty.Location = new System.Drawing.Point(64, 82);
            this.txt_sell_qty.Name = "txt_sell_qty";
            this.txt_sell_qty.Size = new System.Drawing.Size(85, 24);
            this.txt_sell_qty.TabIndex = 6;
            this.txt_sell_qty.Text = "1";
            // 
            // lbl_sell_price
            // 
            this.lbl_sell_price.AutoSize = true;
            this.lbl_sell_price.Location = new System.Drawing.Point(168, 86);
            this.lbl_sell_price.Name = "lbl_sell_price";
            this.lbl_sell_price.Size = new System.Drawing.Size(70, 13);
            this.lbl_sell_price.TabIndex = 7;
            this.lbl_sell_price.Tag = "field";
            this.lbl_sell_price.Text = "BİRİM FİYAT ₺";
            // 
            // txt_sell_price
            // 
            this.txt_sell_price.Location = new System.Drawing.Point(258, 82);
            this.txt_sell_price.Name = "txt_sell_price";
            this.txt_sell_price.Size = new System.Drawing.Size(120, 24);
            this.txt_sell_price.TabIndex = 8;
            // 
            // btn_sell_publish
            // 
            this.btn_sell_publish.CornerRadius = 8;
            this.btn_sell_publish.Location = new System.Drawing.Point(400, 77);
            this.btn_sell_publish.Name = "btn_sell_publish";
            this.btn_sell_publish.Size = new System.Drawing.Size(195, 34);
            this.btn_sell_publish.TabIndex = 9;
            this.btn_sell_publish.Tag = "primary";
            this.btn_sell_publish.Text = "İLANI YAYINLA";
            this.btn_sell_publish.Click += new System.EventHandler(this.btn_sell_publish_Click);
            // 
            // cardMyListingsBar
            // 
            this.cardMyListingsBar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cardMyListingsBar.BorderColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.cardMyListingsBar.Controls.Add(this.btn_cancel_listing);
            this.cardMyListingsBar.Controls.Add(this.lbl_my_listings_list);
            this.cardMyListingsBar.CornerRadius = 10;
            this.cardMyListingsBar.FillColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cardMyListingsBar.Location = new System.Drawing.Point(0, 140);
            this.cardMyListingsBar.Name = "cardMyListingsBar";
            this.cardMyListingsBar.Size = new System.Drawing.Size(941, 50);
            this.cardMyListingsBar.TabIndex = 1;
            // 
            // lbl_my_listings_list
            // 
            this.lbl_my_listings_list.AutoSize = true;
            this.lbl_my_listings_list.Location = new System.Drawing.Point(16, 15);
            this.lbl_my_listings_list.Name = "lbl_my_listings_list";
            this.lbl_my_listings_list.Size = new System.Drawing.Size(180, 19);
            this.lbl_my_listings_list.TabIndex = 0;
            this.lbl_my_listings_list.Tag = "section";
            this.lbl_my_listings_list.Text = "Yayındaki ve Geçmiş İlanlarım";
            // 
            // btn_cancel_listing
            // 
            this.btn_cancel_listing.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_cancel_listing.CornerRadius = 8;
            this.btn_cancel_listing.Location = new System.Drawing.Point(725, 9);
            this.btn_cancel_listing.Name = "btn_cancel_listing";
            this.btn_cancel_listing.Size = new System.Drawing.Size(200, 32);
            this.btn_cancel_listing.TabIndex = 1;
            this.btn_cancel_listing.Tag = "danger";
            this.btn_cancel_listing.Text = "SEÇİLİ İLANI İPTAL ET";
            this.btn_cancel_listing.Click += new System.EventHandler(this.btn_cancel_listing_Click);
            // 
            // cardMyListingsGrid
            // 
            this.cardMyListingsGrid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cardMyListingsGrid.BorderColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.cardMyListingsGrid.Controls.Add(this.dgv_my_listings);
            this.cardMyListingsGrid.CornerRadius = 12;
            this.cardMyListingsGrid.FillColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cardMyListingsGrid.Location = new System.Drawing.Point(0, 200);
            this.cardMyListingsGrid.Name = "cardMyListingsGrid";
            this.cardMyListingsGrid.Padding = new System.Windows.Forms.Padding(10);
            this.cardMyListingsGrid.Size = new System.Drawing.Size(941, 336);
            this.cardMyListingsGrid.TabIndex = 2;
            // 
            // dgv_my_listings
            // 
            this.dgv_my_listings.AllowUserToAddRows = false;
            this.dgv_my_listings.AllowUserToDeleteRows = false;
            this.dgv_my_listings.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_my_listings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_my_listings.Location = new System.Drawing.Point(10, 10);
            this.dgv_my_listings.MultiSelect = false;
            this.dgv_my_listings.Name = "dgv_my_listings";
            this.dgv_my_listings.ReadOnly = true;
            this.dgv_my_listings.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_my_listings.Size = new System.Drawing.Size(921, 316);
            this.dgv_my_listings.TabIndex = 0;
            // 
            // pageTrade
            // 
            this.pageTrade.Controls.Add(this.cardTradeGrid);
            this.pageTrade.Controls.Add(this.cardTradeAction);
            this.pageTrade.Controls.Add(this.cardTradeOther);
            this.pageTrade.Controls.Add(this.cardTradeMine);
            this.pageTrade.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageTrade.Location = new System.Drawing.Point(0, 0);
            this.pageTrade.Name = "pageTrade";
            this.pageTrade.Size = new System.Drawing.Size(941, 536);
            this.pageTrade.TabIndex = 2;
            // 
            // cardTradeMine
            // 
            this.cardTradeMine.BorderColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.cardTradeMine.Controls.Add(this.txt_trade_my_qty);
            this.cardTradeMine.Controls.Add(this.lbl_trade_my_qty);
            this.cardTradeMine.Controls.Add(this.combo_trade_my_item);
            this.cardTradeMine.Controls.Add(this.lbl_trade_my_item);
            this.cardTradeMine.Controls.Add(this.lbl_trade_me_val);
            this.cardTradeMine.Controls.Add(this.lbl_trade_me);
            this.cardTradeMine.Controls.Add(this.lbl_trade_mine_title);
            this.cardTradeMine.CornerRadius = 12;
            this.cardTradeMine.FillColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cardTradeMine.Location = new System.Drawing.Point(0, 4);
            this.cardTradeMine.Name = "cardTradeMine";
            this.cardTradeMine.Size = new System.Drawing.Size(462, 126);
            this.cardTradeMine.TabIndex = 0;
            // 
            // lbl_trade_mine_title
            // 
            this.lbl_trade_mine_title.AutoSize = true;
            this.lbl_trade_mine_title.Location = new System.Drawing.Point(16, 12);
            this.lbl_trade_mine_title.Name = "lbl_trade_mine_title";
            this.lbl_trade_mine_title.Size = new System.Drawing.Size(110, 19);
            this.lbl_trade_mine_title.TabIndex = 0;
            this.lbl_trade_mine_title.Tag = "section";
            this.lbl_trade_mine_title.Text = "Senin Teklifin";
            // 
            // lbl_trade_me
            // 
            this.lbl_trade_me.AutoSize = true;
            this.lbl_trade_me.Location = new System.Drawing.Point(16, 46);
            this.lbl_trade_me.Name = "lbl_trade_me";
            this.lbl_trade_me.Size = new System.Drawing.Size(55, 13);
            this.lbl_trade_me.TabIndex = 1;
            this.lbl_trade_me.Tag = "field";
            this.lbl_trade_me.Text = "HESABIN";
            // 
            // lbl_trade_me_val
            // 
            this.lbl_trade_me_val.AutoSize = true;
            this.lbl_trade_me_val.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_trade_me_val.ForeColor = System.Drawing.Color.FromArgb(56, 189, 248);
            this.lbl_trade_me_val.Location = new System.Drawing.Point(122, 43);
            this.lbl_trade_me_val.Name = "lbl_trade_me_val";
            this.lbl_trade_me_val.Size = new System.Drawing.Size(90, 19);
            this.lbl_trade_me_val.TabIndex = 2;
            this.lbl_trade_me_val.Text = "AykutStore";
            // 
            // lbl_trade_my_item
            // 
            this.lbl_trade_my_item.AutoSize = true;
            this.lbl_trade_my_item.Location = new System.Drawing.Point(16, 84);
            this.lbl_trade_my_item.Name = "lbl_trade_my_item";
            this.lbl_trade_my_item.Size = new System.Drawing.Size(98, 13);
            this.lbl_trade_my_item.TabIndex = 3;
            this.lbl_trade_my_item.Tag = "field";
            this.lbl_trade_my_item.Text = "VERECEĞİN ÜRÜN";
            // 
            // combo_trade_my_item
            // 
            this.combo_trade_my_item.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combo_trade_my_item.Location = new System.Drawing.Point(122, 80);
            this.combo_trade_my_item.Name = "combo_trade_my_item";
            this.combo_trade_my_item.Size = new System.Drawing.Size(205, 25);
            this.combo_trade_my_item.TabIndex = 4;
            // 
            // lbl_trade_my_qty
            // 
            this.lbl_trade_my_qty.AutoSize = true;
            this.lbl_trade_my_qty.Location = new System.Drawing.Point(338, 84);
            this.lbl_trade_my_qty.Name = "lbl_trade_my_qty";
            this.lbl_trade_my_qty.Size = new System.Drawing.Size(36, 13);
            this.lbl_trade_my_qty.TabIndex = 5;
            this.lbl_trade_my_qty.Tag = "field";
            this.lbl_trade_my_qty.Text = "ADET";
            // 
            // txt_trade_my_qty
            // 
            this.txt_trade_my_qty.Location = new System.Drawing.Point(380, 80);
            this.txt_trade_my_qty.Name = "txt_trade_my_qty";
            this.txt_trade_my_qty.Size = new System.Drawing.Size(64, 24);
            this.txt_trade_my_qty.TabIndex = 6;
            this.txt_trade_my_qty.Text = "1";
            // 
            // cardTradeOther
            // 
            this.cardTradeOther.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cardTradeOther.BorderColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.cardTradeOther.Controls.Add(this.txt_trade_other_qty);
            this.cardTradeOther.Controls.Add(this.lbl_trade_other_qty);
            this.cardTradeOther.Controls.Add(this.combo_trade_other_item);
            this.cardTradeOther.Controls.Add(this.lbl_trade_other_item);
            this.cardTradeOther.Controls.Add(this.combo_trade_other_user);
            this.cardTradeOther.Controls.Add(this.lbl_trade_other_user);
            this.cardTradeOther.Controls.Add(this.lbl_trade_other_title);
            this.cardTradeOther.CornerRadius = 12;
            this.cardTradeOther.FillColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cardTradeOther.Location = new System.Drawing.Point(478, 4);
            this.cardTradeOther.Name = "cardTradeOther";
            this.cardTradeOther.Size = new System.Drawing.Size(463, 126);
            this.cardTradeOther.TabIndex = 1;
            // 
            // lbl_trade_other_title
            // 
            this.lbl_trade_other_title.AutoSize = true;
            this.lbl_trade_other_title.Location = new System.Drawing.Point(16, 12);
            this.lbl_trade_other_title.Name = "lbl_trade_other_title";
            this.lbl_trade_other_title.Size = new System.Drawing.Size(90, 19);
            this.lbl_trade_other_title.TabIndex = 0;
            this.lbl_trade_other_title.Tag = "section";
            this.lbl_trade_other_title.Text = "Karşı Taraf";
            // 
            // lbl_trade_other_user
            // 
            this.lbl_trade_other_user.AutoSize = true;
            this.lbl_trade_other_user.Location = new System.Drawing.Point(16, 46);
            this.lbl_trade_other_user.Name = "lbl_trade_other_user";
            this.lbl_trade_other_user.Size = new System.Drawing.Size(70, 13);
            this.lbl_trade_other_user.TabIndex = 1;
            this.lbl_trade_other_user.Tag = "field";
            this.lbl_trade_other_user.Text = "TAKAS ÜYESİ";
            // 
            // combo_trade_other_user
            // 
            this.combo_trade_other_user.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combo_trade_other_user.Location = new System.Drawing.Point(122, 42);
            this.combo_trade_other_user.Name = "combo_trade_other_user";
            this.combo_trade_other_user.Size = new System.Drawing.Size(205, 25);
            this.combo_trade_other_user.TabIndex = 2;
            // 
            // lbl_trade_other_item
            // 
            this.lbl_trade_other_item.AutoSize = true;
            this.lbl_trade_other_item.Location = new System.Drawing.Point(16, 84);
            this.lbl_trade_other_item.Name = "lbl_trade_other_item";
            this.lbl_trade_other_item.Size = new System.Drawing.Size(98, 13);
            this.lbl_trade_other_item.TabIndex = 3;
            this.lbl_trade_other_item.Tag = "field";
            this.lbl_trade_other_item.Text = "İSTEDİĞİN ÜRÜN";
            // 
            // combo_trade_other_item
            // 
            this.combo_trade_other_item.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combo_trade_other_item.Location = new System.Drawing.Point(122, 80);
            this.combo_trade_other_item.Name = "combo_trade_other_item";
            this.combo_trade_other_item.Size = new System.Drawing.Size(205, 25);
            this.combo_trade_other_item.TabIndex = 4;
            // 
            // lbl_trade_other_qty
            // 
            this.lbl_trade_other_qty.AutoSize = true;
            this.lbl_trade_other_qty.Location = new System.Drawing.Point(338, 84);
            this.lbl_trade_other_qty.Name = "lbl_trade_other_qty";
            this.lbl_trade_other_qty.Size = new System.Drawing.Size(36, 13);
            this.lbl_trade_other_qty.TabIndex = 5;
            this.lbl_trade_other_qty.Tag = "field";
            this.lbl_trade_other_qty.Text = "ADET";
            // 
            // txt_trade_other_qty
            // 
            this.txt_trade_other_qty.Location = new System.Drawing.Point(380, 80);
            this.txt_trade_other_qty.Name = "txt_trade_other_qty";
            this.txt_trade_other_qty.Size = new System.Drawing.Size(64, 24);
            this.txt_trade_other_qty.TabIndex = 6;
            this.txt_trade_other_qty.Text = "1";
            // 
            // cardTradeAction
            // 
            this.cardTradeAction.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cardTradeAction.BorderColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.cardTradeAction.Controls.Add(this.lbl_trade_hint);
            this.cardTradeAction.Controls.Add(this.btn_trade_refresh);
            this.cardTradeAction.Controls.Add(this.btn_trade_execute);
            this.cardTradeAction.CornerRadius = 10;
            this.cardTradeAction.FillColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cardTradeAction.Location = new System.Drawing.Point(0, 140);
            this.cardTradeAction.Name = "cardTradeAction";
            this.cardTradeAction.Size = new System.Drawing.Size(941, 54);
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
            // btn_trade_refresh
            // 
            this.btn_trade_refresh.CornerRadius = 8;
            this.btn_trade_refresh.Location = new System.Drawing.Point(244, 10);
            this.btn_trade_refresh.Name = "btn_trade_refresh";
            this.btn_trade_refresh.Size = new System.Drawing.Size(130, 34);
            this.btn_trade_refresh.TabIndex = 1;
            this.btn_trade_refresh.Tag = "secondary";
            this.btn_trade_refresh.Text = "Yenile";
            this.btn_trade_refresh.Click += new System.EventHandler(this.btn_trade_refresh_Click);
            // 
            // lbl_trade_hint
            // 
            this.lbl_trade_hint.AutoSize = true;
            this.lbl_trade_hint.Location = new System.Drawing.Point(392, 20);
            this.lbl_trade_hint.Name = "lbl_trade_hint";
            this.lbl_trade_hint.Size = new System.Drawing.Size(390, 14);
            this.lbl_trade_hint.TabIndex = 2;
            this.lbl_trade_hint.Tag = "muted";
            this.lbl_trade_hint.Text = "Güvenli Takas: İki taraftan birinde ürün eksikse takas otomatik iptal edilir.";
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
            this.cardTradeGrid.Size = new System.Drawing.Size(941, 332);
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
            this.dgv_trades.Size = new System.Drawing.Size(921, 312);
            this.dgv_trades.TabIndex = 0;
            // 
            // pageWallet
            // 
            this.pageWallet.Controls.Add(this.cardWalletGrid);
            this.pageWallet.Controls.Add(this.cardWalletSummary);
            this.pageWallet.Controls.Add(this.cardTopUp);
            this.pageWallet.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageWallet.Location = new System.Drawing.Point(0, 0);
            this.pageWallet.Name = "pageWallet";
            this.pageWallet.Size = new System.Drawing.Size(941, 536);
            this.pageWallet.TabIndex = 3;
            // 
            // cardTopUp
            // 
            this.cardTopUp.BorderColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.cardTopUp.Controls.Add(this.btn_topup);
            this.cardTopUp.Controls.Add(this.txt_topup);
            this.cardTopUp.Controls.Add(this.lbl_topup_amt);
            this.cardTopUp.Controls.Add(this.btn_topup_1000);
            this.cardTopUp.Controls.Add(this.btn_topup_500);
            this.cardTopUp.Controls.Add(this.btn_topup_250);
            this.cardTopUp.Controls.Add(this.lbl_topup_title);
            this.cardTopUp.CornerRadius = 12;
            this.cardTopUp.FillColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cardTopUp.Location = new System.Drawing.Point(0, 4);
            this.cardTopUp.Name = "cardTopUp";
            this.cardTopUp.Size = new System.Drawing.Size(462, 134);
            this.cardTopUp.TabIndex = 0;
            // 
            // lbl_topup_title
            // 
            this.lbl_topup_title.AutoSize = true;
            this.lbl_topup_title.Location = new System.Drawing.Point(16, 12);
            this.lbl_topup_title.Name = "lbl_topup_title";
            this.lbl_topup_title.Size = new System.Drawing.Size(150, 19);
            this.lbl_topup_title.TabIndex = 0;
            this.lbl_topup_title.Tag = "section";
            this.lbl_topup_title.Text = "Cüzdana Bakiye Yükle";
            // 
            // btn_topup_250
            // 
            this.btn_topup_250.CornerRadius = 6;
            this.btn_topup_250.Location = new System.Drawing.Point(16, 44);
            this.btn_topup_250.Name = "btn_topup_250";
            this.btn_topup_250.Size = new System.Drawing.Size(90, 30);
            this.btn_topup_250.TabIndex = 1;
            this.btn_topup_250.Tag = "secondary";
            this.btn_topup_250.Text = "+250 ₺";
            this.btn_topup_250.Click += new System.EventHandler(this.btn_topup_250_Click);
            // 
            // btn_topup_500
            // 
            this.btn_topup_500.CornerRadius = 6;
            this.btn_topup_500.Location = new System.Drawing.Point(116, 44);
            this.btn_topup_500.Name = "btn_topup_500";
            this.btn_topup_500.Size = new System.Drawing.Size(90, 30);
            this.btn_topup_500.TabIndex = 2;
            this.btn_topup_500.Tag = "secondary";
            this.btn_topup_500.Text = "+500 ₺";
            this.btn_topup_500.Click += new System.EventHandler(this.btn_topup_500_Click);
            // 
            // btn_topup_1000
            // 
            this.btn_topup_1000.CornerRadius = 6;
            this.btn_topup_1000.Location = new System.Drawing.Point(216, 44);
            this.btn_topup_1000.Name = "btn_topup_1000";
            this.btn_topup_1000.Size = new System.Drawing.Size(100, 30);
            this.btn_topup_1000.TabIndex = 3;
            this.btn_topup_1000.Tag = "secondary";
            this.btn_topup_1000.Text = "+1.000 ₺";
            this.btn_topup_1000.Click += new System.EventHandler(this.btn_topup_1000_Click);
            // 
            // lbl_topup_amt
            // 
            this.lbl_topup_amt.AutoSize = true;
            this.lbl_topup_amt.Location = new System.Drawing.Point(16, 92);
            this.lbl_topup_amt.Name = "lbl_topup_amt";
            this.lbl_topup_amt.Size = new System.Drawing.Size(55, 13);
            this.lbl_topup_amt.TabIndex = 4;
            this.lbl_topup_amt.Tag = "field";
            this.lbl_topup_amt.Text = "TUTAR ₺";
            // 
            // txt_topup
            // 
            this.txt_topup.Location = new System.Drawing.Point(82, 88);
            this.txt_topup.Name = "txt_topup";
            this.txt_topup.Size = new System.Drawing.Size(140, 24);
            this.txt_topup.TabIndex = 5;
            this.txt_topup.Text = "500";
            // 
            // btn_topup
            // 
            this.btn_topup.CornerRadius = 8;
            this.btn_topup.Location = new System.Drawing.Point(238, 84);
            this.btn_topup.Name = "btn_topup";
            this.btn_topup.Size = new System.Drawing.Size(206, 34);
            this.btn_topup.TabIndex = 6;
            this.btn_topup.Tag = "success";
            this.btn_topup.Text = "BAKİYE YÜKLE";
            this.btn_topup.Click += new System.EventHandler(this.btn_topup_Click);
            // 
            // cardWalletSummary
            // 
            this.cardWalletSummary.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cardWalletSummary.BorderColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.cardWalletSummary.Controls.Add(this.lbl_sum_total_val);
            this.cardWalletSummary.Controls.Add(this.lbl_sum_total);
            this.cardWalletSummary.Controls.Add(this.lbl_sum_inv_val);
            this.cardWalletSummary.Controls.Add(this.lbl_sum_inv);
            this.cardWalletSummary.Controls.Add(this.lbl_sum_cash_val);
            this.cardWalletSummary.Controls.Add(this.lbl_sum_cash);
            this.cardWalletSummary.Controls.Add(this.lbl_sum_title);
            this.cardWalletSummary.CornerRadius = 12;
            this.cardWalletSummary.FillColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cardWalletSummary.Location = new System.Drawing.Point(478, 4);
            this.cardWalletSummary.Name = "cardWalletSummary";
            this.cardWalletSummary.Size = new System.Drawing.Size(463, 134);
            this.cardWalletSummary.TabIndex = 1;
            // 
            // lbl_sum_title
            // 
            this.lbl_sum_title.AutoSize = true;
            this.lbl_sum_title.Location = new System.Drawing.Point(16, 12);
            this.lbl_sum_title.Name = "lbl_sum_title";
            this.lbl_sum_title.Size = new System.Drawing.Size(140, 19);
            this.lbl_sum_title.TabIndex = 0;
            this.lbl_sum_title.Tag = "section";
            this.lbl_sum_title.Text = "Hesap Değer Özeti";
            // 
            // lbl_sum_cash
            // 
            this.lbl_sum_cash.AutoSize = true;
            this.lbl_sum_cash.Location = new System.Drawing.Point(18, 44);
            this.lbl_sum_cash.Name = "lbl_sum_cash";
            this.lbl_sum_cash.Size = new System.Drawing.Size(120, 13);
            this.lbl_sum_cash.TabIndex = 1;
            this.lbl_sum_cash.Tag = "field";
            this.lbl_sum_cash.Text = "NAKİT BAKİYE";
            // 
            // lbl_sum_cash_val
            // 
            this.lbl_sum_cash_val.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lbl_sum_cash_val.ForeColor = System.Drawing.Color.FromArgb(52, 211, 153);
            this.lbl_sum_cash_val.Location = new System.Drawing.Point(240, 40);
            this.lbl_sum_cash_val.Name = "lbl_sum_cash_val";
            this.lbl_sum_cash_val.Size = new System.Drawing.Size(200, 20);
            this.lbl_sum_cash_val.TabIndex = 2;
            this.lbl_sum_cash_val.Text = "0,00 ₺";
            this.lbl_sum_cash_val.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_sum_inv
            // 
            this.lbl_sum_inv.AutoSize = true;
            this.lbl_sum_inv.Location = new System.Drawing.Point(18, 72);
            this.lbl_sum_inv.Name = "lbl_sum_inv";
            this.lbl_sum_inv.Size = new System.Drawing.Size(140, 13);
            this.lbl_sum_inv.TabIndex = 3;
            this.lbl_sum_inv.Tag = "field";
            this.lbl_sum_inv.Text = "ÇANTA TAHMİNİ DEĞERİ";
            // 
            // lbl_sum_inv_val
            // 
            this.lbl_sum_inv_val.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lbl_sum_inv_val.ForeColor = System.Drawing.Color.FromArgb(96, 165, 250);
            this.lbl_sum_inv_val.Location = new System.Drawing.Point(240, 68);
            this.lbl_sum_inv_val.Name = "lbl_sum_inv_val";
            this.lbl_sum_inv_val.Size = new System.Drawing.Size(200, 20);
            this.lbl_sum_inv_val.TabIndex = 4;
            this.lbl_sum_inv_val.Text = "0,00 ₺";
            this.lbl_sum_inv_val.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_sum_total
            // 
            this.lbl_sum_total.AutoSize = true;
            this.lbl_sum_total.Location = new System.Drawing.Point(18, 100);
            this.lbl_sum_total.Name = "lbl_sum_total";
            this.lbl_sum_total.Size = new System.Drawing.Size(140, 13);
            this.lbl_sum_total.TabIndex = 5;
            this.lbl_sum_total.Tag = "field";
            this.lbl_sum_total.Text = "TOPLAM HESAP DEĞERİ";
            // 
            // lbl_sum_total_val
            // 
            this.lbl_sum_total_val.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lbl_sum_total_val.ForeColor = System.Drawing.Color.FromArgb(251, 191, 36);
            this.lbl_sum_total_val.Location = new System.Drawing.Point(240, 96);
            this.lbl_sum_total_val.Name = "lbl_sum_total_val";
            this.lbl_sum_total_val.Size = new System.Drawing.Size(200, 22);
            this.lbl_sum_total_val.TabIndex = 6;
            this.lbl_sum_total_val.Text = "0,00 ₺";
            this.lbl_sum_total_val.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cardWalletGrid
            // 
            this.cardWalletGrid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cardWalletGrid.BorderColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.cardWalletGrid.Controls.Add(this.dgv_wallet);
            this.cardWalletGrid.Controls.Add(this.btn_show_history);
            this.cardWalletGrid.Controls.Add(this.btn_show_inv);
            this.cardWalletGrid.CornerRadius = 12;
            this.cardWalletGrid.FillColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cardWalletGrid.Location = new System.Drawing.Point(0, 148);
            this.cardWalletGrid.Name = "cardWalletGrid";
            this.cardWalletGrid.Size = new System.Drawing.Size(941, 388);
            this.cardWalletGrid.TabIndex = 2;
            // 
            // btn_show_inv
            // 
            this.btn_show_inv.CornerRadius = 8;
            this.btn_show_inv.Location = new System.Drawing.Point(14, 12);
            this.btn_show_inv.Name = "btn_show_inv";
            this.btn_show_inv.Size = new System.Drawing.Size(185, 34);
            this.btn_show_inv.TabIndex = 0;
            this.btn_show_inv.Tag = "primary";
            this.btn_show_inv.Text = "Çantamdaki Ürünler";
            this.btn_show_inv.Click += new System.EventHandler(this.btn_show_inv_Click);
            // 
            // btn_show_history
            // 
            this.btn_show_history.CornerRadius = 8;
            this.btn_show_history.Location = new System.Drawing.Point(210, 12);
            this.btn_show_history.Name = "btn_show_history";
            this.btn_show_history.Size = new System.Drawing.Size(185, 34);
            this.btn_show_history.TabIndex = 1;
            this.btn_show_history.Tag = "secondary";
            this.btn_show_history.Text = "İşlem Geçmişim";
            this.btn_show_history.Click += new System.EventHandler(this.btn_show_history_Click);
            // 
            // dgv_wallet
            // 
            this.dgv_wallet.AllowUserToAddRows = false;
            this.dgv_wallet.AllowUserToDeleteRows = false;
            this.dgv_wallet.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv_wallet.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_wallet.Location = new System.Drawing.Point(10, 56);
            this.dgv_wallet.MultiSelect = false;
            this.dgv_wallet.Name = "dgv_wallet";
            this.dgv_wallet.ReadOnly = true;
            this.dgv_wallet.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_wallet.Size = new System.Drawing.Size(921, 322);
            this.dgv_wallet.TabIndex = 2;
            // 
            // Form_Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.ClientSize = new System.Drawing.Size(1220, 720);
            this.Controls.Add(this.pnlRight);
            this.Controls.Add(this.pnlSidebar);
            this.MinimumSize = new System.Drawing.Size(1100, 640);
            this.Name = "Form_Main";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "İTEMSATIŞ • Oyun Pazarı";
            this.Load += new System.EventHandler(this.Form_Main_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.cardProfile.ResumeLayout(false);
            this.pnlRight.ResumeLayout(false);
            this.pnlPages.ResumeLayout(false);
            this.pageMarket.ResumeLayout(false);
            this.cardMarketGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_market)).EndInit();
            this.cardMarketTop.ResumeLayout(false);
            this.cardMarketTop.PerformLayout();
            this.pageMyListings.ResumeLayout(false);
            this.cardMyListingsGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_my_listings)).EndInit();
            this.cardMyListingsBar.ResumeLayout(false);
            this.cardMyListingsBar.PerformLayout();
            this.cardSellForm.ResumeLayout(false);
            this.cardSellForm.PerformLayout();
            this.pageTrade.ResumeLayout(false);
            this.cardTradeGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_trades)).EndInit();
            this.cardTradeAction.ResumeLayout(false);
            this.cardTradeAction.PerformLayout();
            this.cardTradeOther.ResumeLayout(false);
            this.cardTradeOther.PerformLayout();
            this.cardTradeMine.ResumeLayout(false);
            this.cardTradeMine.PerformLayout();
            this.pageWallet.ResumeLayout(false);
            this.cardWalletGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_wallet)).EndInit();
            this.cardWalletSummary.ResumeLayout(false);
            this.cardWalletSummary.PerformLayout();
            this.cardTopUp.ResumeLayout(false);
            this.cardTopUp.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.kpiCard3.ResumeLayout(false);
            this.kpiCard2.ResumeLayout(false);
            this.kpiCard1.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblBrandSub;
        private GameEconomyApp.RoundedPanel cardProfile;
        private System.Windows.Forms.Label lblProfileName;
        private System.Windows.Forms.Label lblProfileBalance;
        private GameEconomyApp.RoundedButton btnQuickTopUp;
        private System.Windows.Forms.Button navMarket;
        private System.Windows.Forms.Button navMyListings;
        private System.Windows.Forms.Button navTrade;
        private System.Windows.Forms.Button navWallet;
        private System.Windows.Forms.Panel pnlActiveIndicator;
        private GameEconomyApp.RoundedButton btnLogout;
        private System.Windows.Forms.Panel pnlRight;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblPageTitle;
        private System.Windows.Forms.Label lblPageSub;
        private GameEconomyApp.RoundedButton btnRefreshAll;
        private GameEconomyApp.RoundedPanel kpiCard1;
        private System.Windows.Forms.Label lblKpiBalanceTitle;
        private System.Windows.Forms.Label lblKpiBalanceVal;
        private GameEconomyApp.RoundedPanel kpiCard2;
        private System.Windows.Forms.Label lblKpiBagTitle;
        private System.Windows.Forms.Label lblKpiBagVal;
        private GameEconomyApp.RoundedPanel kpiCard3;
        private System.Windows.Forms.Label lblKpiListingsTitle;
        private System.Windows.Forms.Label lblKpiListingsVal;
        private System.Windows.Forms.Panel pnlPages;
        private System.Windows.Forms.Panel pageMarket;
        private GameEconomyApp.RoundedPanel cardMarketTop;
        private System.Windows.Forms.Label lbl_market_game;
        private System.Windows.Forms.ComboBox combo_market_game;
        private System.Windows.Forms.Label lbl_market_search;
        private System.Windows.Forms.TextBox txt_market_search;
        private GameEconomyApp.RoundedButton btn_market_filter;
        private System.Windows.Forms.Label lbl_buy_qty;
        private System.Windows.Forms.TextBox txt_buy_qty;
        private GameEconomyApp.RoundedButton btn_buy;
        private System.Windows.Forms.Label lbl_buy_hint;
        private GameEconomyApp.RoundedPanel cardMarketGrid;
        private System.Windows.Forms.DataGridView dgv_market;
        private System.Windows.Forms.Panel pageMyListings;
        private GameEconomyApp.RoundedPanel cardSellForm;
        private System.Windows.Forms.Label lbl_sell_section;
        private System.Windows.Forms.Label lbl_sell_item;
        private System.Windows.Forms.ComboBox combo_sell_item;
        private System.Windows.Forms.Label lbl_sell_title;
        private System.Windows.Forms.TextBox txt_sell_title;
        private System.Windows.Forms.Label lbl_sell_qty;
        private System.Windows.Forms.TextBox txt_sell_qty;
        private System.Windows.Forms.Label lbl_sell_price;
        private System.Windows.Forms.TextBox txt_sell_price;
        private GameEconomyApp.RoundedButton btn_sell_publish;
        private GameEconomyApp.RoundedPanel cardMyListingsBar;
        private System.Windows.Forms.Label lbl_my_listings_list;
        private GameEconomyApp.RoundedButton btn_cancel_listing;
        private GameEconomyApp.RoundedPanel cardMyListingsGrid;
        private System.Windows.Forms.DataGridView dgv_my_listings;
        private System.Windows.Forms.Panel pageTrade;
        private GameEconomyApp.RoundedPanel cardTradeMine;
        private System.Windows.Forms.Label lbl_trade_mine_title;
        private System.Windows.Forms.Label lbl_trade_me;
        private System.Windows.Forms.Label lbl_trade_me_val;
        private System.Windows.Forms.Label lbl_trade_my_item;
        private System.Windows.Forms.ComboBox combo_trade_my_item;
        private System.Windows.Forms.Label lbl_trade_my_qty;
        private System.Windows.Forms.TextBox txt_trade_my_qty;
        private GameEconomyApp.RoundedPanel cardTradeOther;
        private System.Windows.Forms.Label lbl_trade_other_title;
        private System.Windows.Forms.Label lbl_trade_other_user;
        private System.Windows.Forms.ComboBox combo_trade_other_user;
        private System.Windows.Forms.Label lbl_trade_other_item;
        private System.Windows.Forms.ComboBox combo_trade_other_item;
        private System.Windows.Forms.Label lbl_trade_other_qty;
        private System.Windows.Forms.TextBox txt_trade_other_qty;
        private GameEconomyApp.RoundedPanel cardTradeAction;
        private GameEconomyApp.RoundedButton btn_trade_execute;
        private GameEconomyApp.RoundedButton btn_trade_refresh;
        private System.Windows.Forms.Label lbl_trade_hint;
        private GameEconomyApp.RoundedPanel cardTradeGrid;
        private System.Windows.Forms.DataGridView dgv_trades;
        private System.Windows.Forms.Panel pageWallet;
        private GameEconomyApp.RoundedPanel cardTopUp;
        private System.Windows.Forms.Label lbl_topup_title;
        private GameEconomyApp.RoundedButton btn_topup_250;
        private GameEconomyApp.RoundedButton btn_topup_500;
        private GameEconomyApp.RoundedButton btn_topup_1000;
        private System.Windows.Forms.Label lbl_topup_amt;
        private System.Windows.Forms.TextBox txt_topup;
        private GameEconomyApp.RoundedButton btn_topup;
        private GameEconomyApp.RoundedPanel cardWalletSummary;
        private System.Windows.Forms.Label lbl_sum_title;
        private System.Windows.Forms.Label lbl_sum_cash;
        private System.Windows.Forms.Label lbl_sum_cash_val;
        private System.Windows.Forms.Label lbl_sum_inv;
        private System.Windows.Forms.Label lbl_sum_inv_val;
        private System.Windows.Forms.Label lbl_sum_total;
        private System.Windows.Forms.Label lbl_sum_total_val;
        private GameEconomyApp.RoundedPanel cardWalletGrid;
        private GameEconomyApp.RoundedButton btn_show_inv;
        private GameEconomyApp.RoundedButton btn_show_history;
        private System.Windows.Forms.DataGridView dgv_wallet;
    }
}
