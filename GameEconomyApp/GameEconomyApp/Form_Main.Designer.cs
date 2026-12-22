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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPlayers = new System.Windows.Forms.TabPage();
            this.dgv_players = new System.Windows.Forms.DataGridView();
            this.btn_player_delete = new System.Windows.Forms.Button();
            this.btn_player_update = new System.Windows.Forms.Button();
            this.btn_player_start_update = new System.Windows.Forms.Button();
            this.btn_player_add = new System.Windows.Forms.Button();
            this.btn_player_list = new System.Windows.Forms.Button();
            this.chk_banned = new System.Windows.Forms.CheckBox();
            this.txt_gold = new System.Windows.Forms.TextBox();
            this.lbl_gold = new System.Windows.Forms.Label();
            this.txt_username = new System.Windows.Forms.TextBox();
            this.lbl_username = new System.Windows.Forms.Label();
            this.tabInventory = new System.Windows.Forms.TabPage();
            this.dgv_inventory = new System.Windows.Forms.DataGridView();
            this.lbl_inv_hint = new System.Windows.Forms.Label();
            this.btn_inv_save = new System.Windows.Forms.Button();
            this.btn_inv_list = new System.Windows.Forms.Button();
            this.txt_inv_qty = new System.Windows.Forms.TextBox();
            this.lbl_inv_qty = new System.Windows.Forms.Label();
            this.combo_inv_item = new System.Windows.Forms.ComboBox();
            this.lbl_inv_item = new System.Windows.Forms.Label();
            this.combo_inv_player = new System.Windows.Forms.ComboBox();
            this.lbl_inv_player = new System.Windows.Forms.Label();
            this.tabMarket = new System.Windows.Forms.TabPage();
            this.dgv_market = new System.Windows.Forms.DataGridView();
            this.grp_buy = new System.Windows.Forms.GroupBox();
            this.btn_market_list = new System.Windows.Forms.Button();
            this.btn_buy = new System.Windows.Forms.Button();
            this.txt_buy_qty = new System.Windows.Forms.TextBox();
            this.lbl_buy_qty = new System.Windows.Forms.Label();
            this.combo_buy_buyer = new System.Windows.Forms.ComboBox();
            this.lbl_buy_buyer = new System.Windows.Forms.Label();
            this.lbl_buy_info = new System.Windows.Forms.Label();
            this.grp_list_add = new System.Windows.Forms.GroupBox();
            this.lbl_list_hint = new System.Windows.Forms.Label();
            this.btn_list_add = new System.Windows.Forms.Button();
            this.txt_list_price = new System.Windows.Forms.TextBox();
            this.lbl_list_price = new System.Windows.Forms.Label();
            this.txt_list_qty = new System.Windows.Forms.TextBox();
            this.lbl_list_qty = new System.Windows.Forms.Label();
            this.combo_list_item = new System.Windows.Forms.ComboBox();
            this.lbl_list_item = new System.Windows.Forms.Label();
            this.combo_list_seller = new System.Windows.Forms.ComboBox();
            this.lbl_list_seller = new System.Windows.Forms.Label();
            this.tabTrade = new System.Windows.Forms.TabPage();
            this.dgv_trades = new System.Windows.Forms.DataGridView();
            this.lbl_trade_hint = new System.Windows.Forms.Label();
            this.btn_trade_list = new System.Windows.Forms.Button();
            this.btn_trade_execute = new System.Windows.Forms.Button();
            this.grp_trade_receiver = new System.Windows.Forms.GroupBox();
            this.txt_trade_receiver_qty = new System.Windows.Forms.TextBox();
            this.lbl_trade_receiver_qty = new System.Windows.Forms.Label();
            this.combo_trade_receiver_item = new System.Windows.Forms.ComboBox();
            this.lbl_trade_receiver_item = new System.Windows.Forms.Label();
            this.combo_trade_receiver = new System.Windows.Forms.ComboBox();
            this.lbl_trade_receiver = new System.Windows.Forms.Label();
            this.grp_trade_sender = new System.Windows.Forms.GroupBox();
            this.txt_trade_sender_qty = new System.Windows.Forms.TextBox();
            this.lbl_trade_sender_qty = new System.Windows.Forms.Label();
            this.combo_trade_sender_item = new System.Windows.Forms.ComboBox();
            this.lbl_trade_sender_item = new System.Windows.Forms.Label();
            this.combo_trade_sender = new System.Windows.Forms.ComboBox();
            this.lbl_trade_sender = new System.Windows.Forms.Label();
            this.tabReports = new System.Windows.Forms.TabPage();
            this.dgv_reports = new System.Windows.Forms.DataGridView();
            this.btn_rep_audit = new System.Windows.Forms.Button();
            this.btn_rep_economy = new System.Windows.Forms.Button();
            this.btn_rep_suspicious = new System.Windows.Forms.Button();
            this.btn_rep_networth = new System.Windows.Forms.Button();
            this.tabControl1.SuspendLayout();
            this.tabPlayers.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_players)).BeginInit();
            this.tabInventory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_inventory)).BeginInit();
            this.tabMarket.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_market)).BeginInit();
            this.grp_buy.SuspendLayout();
            this.grp_list_add.SuspendLayout();
            this.tabTrade.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_trades)).BeginInit();
            this.grp_trade_receiver.SuspendLayout();
            this.grp_trade_sender.SuspendLayout();
            this.tabReports.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_reports)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPlayers);
            this.tabControl1.Controls.Add(this.tabInventory);
            this.tabControl1.Controls.Add(this.tabMarket);
            this.tabControl1.Controls.Add(this.tabTrade);
            this.tabControl1.Controls.Add(this.tabReports);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1020, 620);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPlayers
            // 
            this.tabPlayers.Controls.Add(this.dgv_players);
            this.tabPlayers.Controls.Add(this.btn_player_delete);
            this.tabPlayers.Controls.Add(this.btn_player_update);
            this.tabPlayers.Controls.Add(this.btn_player_start_update);
            this.tabPlayers.Controls.Add(this.btn_player_add);
            this.tabPlayers.Controls.Add(this.btn_player_list);
            this.tabPlayers.Controls.Add(this.chk_banned);
            this.tabPlayers.Controls.Add(this.txt_gold);
            this.tabPlayers.Controls.Add(this.lbl_gold);
            this.tabPlayers.Controls.Add(this.txt_username);
            this.tabPlayers.Controls.Add(this.lbl_username);
            this.tabPlayers.Location = new System.Drawing.Point(4, 22);
            this.tabPlayers.Name = "tabPlayers";
            this.tabPlayers.Padding = new System.Windows.Forms.Padding(3);
            this.tabPlayers.Size = new System.Drawing.Size(1012, 594);
            this.tabPlayers.TabIndex = 0;
            this.tabPlayers.Text = "Oyuncular";
            this.tabPlayers.UseVisualStyleBackColor = true;
            // 
            // dgv_players
            // 
            this.dgv_players.AllowUserToAddRows = false;
            this.dgv_players.AllowUserToDeleteRows = false;
            this.dgv_players.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv_players.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_players.BackgroundColor = System.Drawing.Color.White;
            this.dgv_players.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_players.Location = new System.Drawing.Point(15, 110);
            this.dgv_players.MultiSelect = false;
            this.dgv_players.Name = "dgv_players";
            this.dgv_players.ReadOnly = true;
            this.dgv_players.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_players.Size = new System.Drawing.Size(982, 468);
            this.dgv_players.TabIndex = 10;
            // 
            // btn_player_delete
            // 
            this.btn_player_delete.Location = new System.Drawing.Point(570, 58);
            this.btn_player_delete.Name = "btn_player_delete";
            this.btn_player_delete.Size = new System.Drawing.Size(120, 34);
            this.btn_player_delete.TabIndex = 9;
            this.btn_player_delete.Text = "SİL";
            this.btn_player_delete.UseVisualStyleBackColor = true;
            this.btn_player_delete.Click += new System.EventHandler(this.btn_player_delete_Click);
            // 
            // btn_player_update
            // 
            this.btn_player_update.Location = new System.Drawing.Point(440, 58);
            this.btn_player_update.Name = "btn_player_update";
            this.btn_player_update.Size = new System.Drawing.Size(120, 34);
            this.btn_player_update.TabIndex = 8;
            this.btn_player_update.Text = "GÜNCELLE";
            this.btn_player_update.UseVisualStyleBackColor = true;
            this.btn_player_update.Click += new System.EventHandler(this.btn_player_update_Click);
            // 
            // btn_player_start_update
            // 
            this.btn_player_start_update.Location = new System.Drawing.Point(280, 58);
            this.btn_player_start_update.Name = "btn_player_start_update";
            this.btn_player_start_update.Size = new System.Drawing.Size(150, 34);
            this.btn_player_start_update.TabIndex = 7;
            this.btn_player_start_update.Text = "Güncelleme Başlat";
            this.btn_player_start_update.UseVisualStyleBackColor = true;
            this.btn_player_start_update.Click += new System.EventHandler(this.btn_player_start_update_Click);
            // 
            // btn_player_add
            // 
            this.btn_player_add.Location = new System.Drawing.Point(150, 58);
            this.btn_player_add.Name = "btn_player_add";
            this.btn_player_add.Size = new System.Drawing.Size(120, 34);
            this.btn_player_add.TabIndex = 6;
            this.btn_player_add.Text = "EKLE";
            this.btn_player_add.UseVisualStyleBackColor = true;
            this.btn_player_add.Click += new System.EventHandler(this.btn_player_add_Click);
            // 
            // btn_player_list
            // 
            this.btn_player_list.Location = new System.Drawing.Point(20, 58);
            this.btn_player_list.Name = "btn_player_list";
            this.btn_player_list.Size = new System.Drawing.Size(120, 34);
            this.btn_player_list.TabIndex = 5;
            this.btn_player_list.Text = "LİSTELE";
            this.btn_player_list.UseVisualStyleBackColor = true;
            this.btn_player_list.Click += new System.EventHandler(this.btn_player_list_Click);
            // 
            // chk_banned
            // 
            this.chk_banned.AutoSize = true;
            this.chk_banned.Location = new System.Drawing.Point(555, 22);
            this.chk_banned.Name = "chk_banned";
            this.chk_banned.Size = new System.Drawing.Size(70, 17);
            this.chk_banned.TabIndex = 4;
            this.chk_banned.Text = "Banlı mı?";
            this.chk_banned.UseVisualStyleBackColor = true;
            // 
            // txt_gold
            // 
            this.txt_gold.Location = new System.Drawing.Point(385, 20);
            this.txt_gold.Name = "txt_gold";
            this.txt_gold.Size = new System.Drawing.Size(140, 20);
            this.txt_gold.TabIndex = 3;
            // 
            // lbl_gold
            // 
            this.lbl_gold.AutoSize = true;
            this.lbl_gold.Location = new System.Drawing.Point(325, 23);
            this.lbl_gold.Name = "lbl_gold";
            this.lbl_gold.Size = new System.Drawing.Size(34, 13);
            this.lbl_gold.TabIndex = 2;
            this.lbl_gold.Text = "Altın:";
            // 
            // txt_username
            // 
            this.txt_username.Location = new System.Drawing.Point(110, 20);
            this.txt_username.Name = "txt_username";
            this.txt_username.Size = new System.Drawing.Size(190, 20);
            this.txt_username.TabIndex = 1;
            // 
            // lbl_username
            // 
            this.lbl_username.AutoSize = true;
            this.lbl_username.Location = new System.Drawing.Point(20, 23);
            this.lbl_username.Name = "lbl_username";
            this.lbl_username.Size = new System.Drawing.Size(70, 13);
            this.lbl_username.TabIndex = 0;
            this.lbl_username.Text = "Kullanıcı Adı:";
            // 
            // tabInventory
            // 
            this.tabInventory.Controls.Add(this.dgv_inventory);
            this.tabInventory.Controls.Add(this.lbl_inv_hint);
            this.tabInventory.Controls.Add(this.btn_inv_save);
            this.tabInventory.Controls.Add(this.btn_inv_list);
            this.tabInventory.Controls.Add(this.txt_inv_qty);
            this.tabInventory.Controls.Add(this.lbl_inv_qty);
            this.tabInventory.Controls.Add(this.combo_inv_item);
            this.tabInventory.Controls.Add(this.lbl_inv_item);
            this.tabInventory.Controls.Add(this.combo_inv_player);
            this.tabInventory.Controls.Add(this.lbl_inv_player);
            this.tabInventory.Location = new System.Drawing.Point(4, 22);
            this.tabInventory.Name = "tabInventory";
            this.tabInventory.Padding = new System.Windows.Forms.Padding(3);
            this.tabInventory.Size = new System.Drawing.Size(1012, 594);
            this.tabInventory.TabIndex = 1;
            this.tabInventory.Text = "Envanter";
            this.tabInventory.UseVisualStyleBackColor = true;
            // 
            // dgv_inventory
            // 
            this.dgv_inventory.AllowUserToAddRows = false;
            this.dgv_inventory.AllowUserToDeleteRows = false;
            this.dgv_inventory.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv_inventory.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_inventory.BackgroundColor = System.Drawing.Color.White;
            this.dgv_inventory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_inventory.Location = new System.Drawing.Point(15, 110);
            this.dgv_inventory.MultiSelect = false;
            this.dgv_inventory.Name = "dgv_inventory";
            this.dgv_inventory.ReadOnly = true;
            this.dgv_inventory.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_inventory.Size = new System.Drawing.Size(982, 468);
            this.dgv_inventory.TabIndex = 9;
            // 
            // lbl_inv_hint
            // 
            this.lbl_inv_hint.AutoSize = true;
            this.lbl_inv_hint.ForeColor = System.Drawing.Color.DarkRed;
            this.lbl_inv_hint.Location = new System.Drawing.Point(375, 68);
            this.lbl_inv_hint.Name = "lbl_inv_hint";
            this.lbl_inv_hint.Size = new System.Drawing.Size(455, 13);
            this.lbl_inv_hint.TabIndex = 8;
            this.lbl_inv_hint.Text = "İpucu: Negatif değer (-10) girerseniz trg_inventory_non_negative trigger'ı işlemi ROLLBACK eder.";
            // 
            // btn_inv_save
            // 
            this.btn_inv_save.Location = new System.Drawing.Point(150, 58);
            this.btn_inv_save.Name = "btn_inv_save";
            this.btn_inv_save.Size = new System.Drawing.Size(210, 34);
            this.btn_inv_save.TabIndex = 7;
            this.btn_inv_save.Text = "MİKTAR KAYDET / GÜNCELLE";
            this.btn_inv_save.UseVisualStyleBackColor = true;
            this.btn_inv_save.Click += new System.EventHandler(this.btn_inv_save_Click);
            // 
            // btn_inv_list
            // 
            this.btn_inv_list.Location = new System.Drawing.Point(20, 58);
            this.btn_inv_list.Name = "btn_inv_list";
            this.btn_inv_list.Size = new System.Drawing.Size(120, 34);
            this.btn_inv_list.TabIndex = 6;
            this.btn_inv_list.Text = "LİSTELE";
            this.btn_inv_list.UseVisualStyleBackColor = true;
            this.btn_inv_list.Click += new System.EventHandler(this.btn_inv_list_Click);
            // 
            // txt_inv_qty
            // 
            this.txt_inv_qty.Location = new System.Drawing.Point(625, 20);
            this.txt_inv_qty.Name = "txt_inv_qty";
            this.txt_inv_qty.Size = new System.Drawing.Size(100, 20);
            this.txt_inv_qty.TabIndex = 5;
            // 
            // lbl_inv_qty
            // 
            this.lbl_inv_qty.AutoSize = true;
            this.lbl_inv_qty.Location = new System.Drawing.Point(575, 23);
            this.lbl_inv_qty.Name = "lbl_inv_qty";
            this.lbl_inv_qty.Size = new System.Drawing.Size(40, 13);
            this.lbl_inv_qty.TabIndex = 4;
            this.lbl_inv_qty.Text = "Miktar:";
            // 
            // combo_inv_item
            // 
            this.combo_inv_item.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combo_inv_item.FormattingEnabled = true;
            this.combo_inv_item.Location = new System.Drawing.Point(345, 20);
            this.combo_inv_item.Name = "combo_inv_item";
            this.combo_inv_item.Size = new System.Drawing.Size(205, 21);
            this.combo_inv_item.TabIndex = 3;
            // 
            // lbl_inv_item
            // 
            this.lbl_inv_item.AutoSize = true;
            this.lbl_inv_item.Location = new System.Drawing.Point(295, 23);
            this.lbl_inv_item.Name = "lbl_inv_item";
            this.lbl_inv_item.Size = new System.Drawing.Size(35, 13);
            this.lbl_inv_item.TabIndex = 2;
            this.lbl_inv_item.Text = "Eşya:";
            // 
            // combo_inv_player
            // 
            this.combo_inv_player.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combo_inv_player.FormattingEnabled = true;
            this.combo_inv_player.Location = new System.Drawing.Point(85, 20);
            this.combo_inv_player.Name = "combo_inv_player";
            this.combo_inv_player.Size = new System.Drawing.Size(190, 21);
            this.combo_inv_player.TabIndex = 1;
            // 
            // lbl_inv_player
            // 
            this.lbl_inv_player.AutoSize = true;
            this.lbl_inv_player.Location = new System.Drawing.Point(20, 23);
            this.lbl_inv_player.Name = "lbl_inv_player";
            this.lbl_inv_player.Size = new System.Drawing.Size(47, 13);
            this.lbl_inv_player.TabIndex = 0;
            this.lbl_inv_player.Text = "Oyuncu:";
            // 
            // tabMarket
            // 
            this.tabMarket.Controls.Add(this.dgv_market);
            this.tabMarket.Controls.Add(this.grp_buy);
            this.tabMarket.Controls.Add(this.grp_list_add);
            this.tabMarket.Location = new System.Drawing.Point(4, 22);
            this.tabMarket.Name = "tabMarket";
            this.tabMarket.Size = new System.Drawing.Size(1012, 594);
            this.tabMarket.TabIndex = 2;
            this.tabMarket.Text = "Pazar Yeri";
            this.tabMarket.UseVisualStyleBackColor = true;
            // 
            // dgv_market
            // 
            this.dgv_market.AllowUserToAddRows = false;
            this.dgv_market.AllowUserToDeleteRows = false;
            this.dgv_market.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv_market.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_market.BackgroundColor = System.Drawing.Color.White;
            this.dgv_market.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_market.Location = new System.Drawing.Point(15, 175);
            this.dgv_market.MultiSelect = false;
            this.dgv_market.Name = "dgv_market";
            this.dgv_market.ReadOnly = true;
            this.dgv_market.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_market.Size = new System.Drawing.Size(982, 403);
            this.dgv_market.TabIndex = 2;
            // 
            // grp_buy
            // 
            this.grp_buy.Controls.Add(this.btn_market_list);
            this.grp_buy.Controls.Add(this.btn_buy);
            this.grp_buy.Controls.Add(this.txt_buy_qty);
            this.grp_buy.Controls.Add(this.lbl_buy_qty);
            this.grp_buy.Controls.Add(this.combo_buy_buyer);
            this.grp_buy.Controls.Add(this.lbl_buy_buyer);
            this.grp_buy.Controls.Add(this.lbl_buy_info);
            this.grp_buy.Location = new System.Drawing.Point(505, 12);
            this.grp_buy.Name = "grp_buy";
            this.grp_buy.Size = new System.Drawing.Size(492, 150);
            this.grp_buy.TabIndex = 1;
            this.grp_buy.TabStop = false;
            this.grp_buy.Text = "İlandan Satın Al (sp_buy_listing)";
            // 
            // btn_market_list
            // 
            this.btn_market_list.Location = new System.Drawing.Point(250, 102);
            this.btn_market_list.Name = "btn_market_list";
            this.btn_market_list.Size = new System.Drawing.Size(160, 34);
            this.btn_market_list.TabIndex = 6;
            this.btn_market_list.Text = "İLANLARI YENİLE";
            this.btn_market_list.UseVisualStyleBackColor = true;
            this.btn_market_list.Click += new System.EventHandler(this.btn_market_list_Click);
            // 
            // btn_buy
            // 
            this.btn_buy.Location = new System.Drawing.Point(15, 102);
            this.btn_buy.Name = "btn_buy";
            this.btn_buy.Size = new System.Drawing.Size(220, 34);
            this.btn_buy.TabIndex = 5;
            this.btn_buy.Text = "SEÇİLİ İLANI SATIN AL";
            this.btn_buy.UseVisualStyleBackColor = true;
            this.btn_buy.Click += new System.EventHandler(this.btn_buy_Click);
            // 
            // txt_buy_qty
            // 
            this.txt_buy_qty.Location = new System.Drawing.Point(325, 62);
            this.txt_buy_qty.Name = "txt_buy_qty";
            this.txt_buy_qty.Size = new System.Drawing.Size(90, 20);
            this.txt_buy_qty.TabIndex = 4;
            // 
            // lbl_buy_qty
            // 
            this.lbl_buy_qty.AutoSize = true;
            this.lbl_buy_qty.Location = new System.Drawing.Point(275, 65);
            this.lbl_buy_qty.Name = "lbl_buy_qty";
            this.lbl_buy_qty.Size = new System.Drawing.Size(35, 13);
            this.lbl_buy_qty.TabIndex = 3;
            this.lbl_buy_qty.Text = "Adet:";
            // 
            // combo_buy_buyer
            // 
            this.combo_buy_buyer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combo_buy_buyer.FormattingEnabled = true;
            this.combo_buy_buyer.Location = new System.Drawing.Point(75, 62);
            this.combo_buy_buyer.Name = "combo_buy_buyer";
            this.combo_buy_buyer.Size = new System.Drawing.Size(180, 21);
            this.combo_buy_buyer.TabIndex = 2;
            // 
            // lbl_buy_buyer
            // 
            this.lbl_buy_buyer.AutoSize = true;
            this.lbl_buy_buyer.Location = new System.Drawing.Point(15, 65);
            this.lbl_buy_buyer.Name = "lbl_buy_buyer";
            this.lbl_buy_buyer.Size = new System.Drawing.Size(36, 13);
            this.lbl_buy_buyer.TabIndex = 1;
            this.lbl_buy_buyer.Text = "Alıcı:";
            // 
            // lbl_buy_info
            // 
            this.lbl_buy_info.AutoSize = true;
            this.lbl_buy_info.Location = new System.Drawing.Point(15, 28);
            this.lbl_buy_info.Name = "lbl_buy_info";
            this.lbl_buy_info.Size = new System.Drawing.Size(320, 13);
            this.lbl_buy_info.TabIndex = 0;
            this.lbl_buy_info.Text = "Önce alttaki listeden bir ilan seçin, ardından alıcı ve adedi girin.";
            // 
            // grp_list_add
            // 
            this.grp_list_add.Controls.Add(this.lbl_list_hint);
            this.grp_list_add.Controls.Add(this.btn_list_add);
            this.grp_list_add.Controls.Add(this.txt_list_price);
            this.grp_list_add.Controls.Add(this.lbl_list_price);
            this.grp_list_add.Controls.Add(this.txt_list_qty);
            this.grp_list_add.Controls.Add(this.lbl_list_qty);
            this.grp_list_add.Controls.Add(this.combo_list_item);
            this.grp_list_add.Controls.Add(this.lbl_list_item);
            this.grp_list_add.Controls.Add(this.combo_list_seller);
            this.grp_list_add.Controls.Add(this.lbl_list_seller);
            this.grp_list_add.Location = new System.Drawing.Point(15, 12);
            this.grp_list_add.Name = "grp_list_add";
            this.grp_list_add.Size = new System.Drawing.Size(475, 150);
            this.grp_list_add.TabIndex = 0;
            this.grp_list_add.TabStop = false;
            this.grp_list_add.Text = "Yeni İlan Ekle";
            // 
            // lbl_list_hint
            // 
            this.lbl_list_hint.AutoSize = true;
            this.lbl_list_hint.ForeColor = System.Drawing.Color.DarkRed;
            this.lbl_list_hint.Location = new System.Drawing.Point(225, 112);
            this.lbl_list_hint.Name = "lbl_list_hint";
            this.lbl_list_hint.Size = new System.Drawing.Size(218, 13);
            this.lbl_list_hint.TabIndex = 9;
            this.lbl_list_hint.Text = "5x üstü HIGH, 0.1x altı SUSPICIOUS loglanır.";
            // 
            // btn_list_add
            // 
            this.btn_list_add.Location = new System.Drawing.Point(15, 102);
            this.btn_list_add.Name = "btn_list_add";
            this.btn_list_add.Size = new System.Drawing.Size(200, 34);
            this.btn_list_add.TabIndex = 8;
            this.btn_list_add.Text = "İLAN EKLE";
            this.btn_list_add.UseVisualStyleBackColor = true;
            this.btn_list_add.Click += new System.EventHandler(this.btn_list_add_Click);
            // 
            // txt_list_price
            // 
            this.txt_list_price.Location = new System.Drawing.Point(305, 65);
            this.txt_list_price.Name = "txt_list_price";
            this.txt_list_price.Size = new System.Drawing.Size(150, 20);
            this.txt_list_price.TabIndex = 7;
            // 
            // lbl_list_price
            // 
            this.lbl_list_price.AutoSize = true;
            this.lbl_list_price.Location = new System.Drawing.Point(215, 68);
            this.lbl_list_price.Name = "lbl_list_price";
            this.lbl_list_price.Size = new System.Drawing.Size(62, 13);
            this.lbl_list_price.TabIndex = 6;
            this.lbl_list_price.Text = "Birim Fiyat:";
            // 
            // txt_list_qty
            // 
            this.txt_list_qty.Location = new System.Drawing.Point(95, 65);
            this.txt_list_qty.Name = "txt_list_qty";
            this.txt_list_qty.Size = new System.Drawing.Size(100, 20);
            this.txt_list_qty.TabIndex = 5;
            // 
            // lbl_list_qty
            // 
            this.lbl_list_qty.AutoSize = true;
            this.lbl_list_qty.Location = new System.Drawing.Point(15, 68);
            this.lbl_list_qty.Name = "lbl_list_qty";
            this.lbl_list_qty.Size = new System.Drawing.Size(35, 13);
            this.lbl_list_qty.TabIndex = 4;
            this.lbl_list_qty.Text = "Adet:";
            // 
            // combo_list_item
            // 
            this.combo_list_item.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combo_list_item.FormattingEnabled = true;
            this.combo_list_item.Location = new System.Drawing.Point(305, 27);
            this.combo_list_item.Name = "combo_list_item";
            this.combo_list_item.Size = new System.Drawing.Size(150, 21);
            this.combo_list_item.TabIndex = 3;
            // 
            // lbl_list_item
            // 
            this.lbl_list_item.AutoSize = true;
            this.lbl_list_item.Location = new System.Drawing.Point(260, 30);
            this.lbl_list_item.Name = "lbl_list_item";
            this.lbl_list_item.Size = new System.Drawing.Size(35, 13);
            this.lbl_list_item.TabIndex = 2;
            this.lbl_list_item.Text = "Eşya:";
            // 
            // combo_list_seller
            // 
            this.combo_list_seller.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combo_list_seller.FormattingEnabled = true;
            this.combo_list_seller.Location = new System.Drawing.Point(95, 27);
            this.combo_list_seller.Name = "combo_list_seller";
            this.combo_list_seller.Size = new System.Drawing.Size(150, 21);
            this.combo_list_seller.TabIndex = 1;
            // 
            // lbl_list_seller
            // 
            this.lbl_list_seller.AutoSize = true;
            this.lbl_list_seller.Location = new System.Drawing.Point(15, 30);
            this.lbl_list_seller.Name = "lbl_list_seller";
            this.lbl_list_seller.Size = new System.Drawing.Size(38, 13);
            this.lbl_list_seller.TabIndex = 0;
            this.lbl_list_seller.Text = "Satıcı:";
            // 
            // tabTrade
            // 
            this.tabTrade.Controls.Add(this.dgv_trades);
            this.tabTrade.Controls.Add(this.lbl_trade_hint);
            this.tabTrade.Controls.Add(this.btn_trade_list);
            this.tabTrade.Controls.Add(this.btn_trade_execute);
            this.tabTrade.Controls.Add(this.grp_trade_receiver);
            this.tabTrade.Controls.Add(this.grp_trade_sender);
            this.tabTrade.Location = new System.Drawing.Point(4, 22);
            this.tabTrade.Name = "tabTrade";
            this.tabTrade.Size = new System.Drawing.Size(1012, 594);
            this.tabTrade.TabIndex = 3;
            this.tabTrade.Text = "Takas (Trade)";
            this.tabTrade.UseVisualStyleBackColor = true;
            // 
            // dgv_trades
            // 
            this.dgv_trades.AllowUserToAddRows = false;
            this.dgv_trades.AllowUserToDeleteRows = false;
            this.dgv_trades.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv_trades.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_trades.BackgroundColor = System.Drawing.Color.White;
            this.dgv_trades.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_trades.Location = new System.Drawing.Point(15, 185);
            this.dgv_trades.MultiSelect = false;
            this.dgv_trades.Name = "dgv_trades";
            this.dgv_trades.ReadOnly = true;
            this.dgv_trades.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_trades.Size = new System.Drawing.Size(982, 393);
            this.dgv_trades.TabIndex = 5;
            // 
            // lbl_trade_hint
            // 
            this.lbl_trade_hint.AutoSize = true;
            this.lbl_trade_hint.ForeColor = System.Drawing.Color.DarkRed;
            this.lbl_trade_hint.Location = new System.Drawing.Point(425, 149);
            this.lbl_trade_hint.Name = "lbl_trade_hint";
            this.lbl_trade_hint.Size = new System.Drawing.Size(348, 13);
            this.lbl_trade_hint.TabIndex = 4;
            this.lbl_trade_hint.Text = "İki taraftan birinde stok eksikse sp_execute_trade ROLLBACK yapar.";
            // 
            // btn_trade_list
            // 
            this.btn_trade_list.Location = new System.Drawing.Point(250, 138);
            this.btn_trade_list.Name = "btn_trade_list";
            this.btn_trade_list.Size = new System.Drawing.Size(160, 34);
            this.btn_trade_list.TabIndex = 3;
            this.btn_trade_list.Text = "TAKASLARI YENİLE";
            this.btn_trade_list.UseVisualStyleBackColor = true;
            this.btn_trade_list.Click += new System.EventHandler(this.btn_trade_list_Click);
            // 
            // btn_trade_execute
            // 
            this.btn_trade_execute.Location = new System.Drawing.Point(15, 138);
            this.btn_trade_execute.Name = "btn_trade_execute";
            this.btn_trade_execute.Size = new System.Drawing.Size(220, 34);
            this.btn_trade_execute.TabIndex = 2;
            this.btn_trade_execute.Text = "TAKASI GERÇEKLEŞTİR";
            this.btn_trade_execute.UseVisualStyleBackColor = true;
            this.btn_trade_execute.Click += new System.EventHandler(this.btn_trade_execute_Click);
            // 
            // grp_trade_receiver
            // 
            this.grp_trade_receiver.Controls.Add(this.txt_trade_receiver_qty);
            this.grp_trade_receiver.Controls.Add(this.lbl_trade_receiver_qty);
            this.grp_trade_receiver.Controls.Add(this.combo_trade_receiver_item);
            this.grp_trade_receiver.Controls.Add(this.lbl_trade_receiver_item);
            this.grp_trade_receiver.Controls.Add(this.combo_trade_receiver);
            this.grp_trade_receiver.Controls.Add(this.lbl_trade_receiver);
            this.grp_trade_receiver.Location = new System.Drawing.Point(505, 12);
            this.grp_trade_receiver.Name = "grp_trade_receiver";
            this.grp_trade_receiver.Size = new System.Drawing.Size(492, 115);
            this.grp_trade_receiver.TabIndex = 1;
            this.grp_trade_receiver.TabStop = false;
            this.grp_trade_receiver.Text = "Alıcı Oyuncu";
            // 
            // txt_trade_receiver_qty
            // 
            this.txt_trade_receiver_qty.Location = new System.Drawing.Point(350, 67);
            this.txt_trade_receiver_qty.Name = "txt_trade_receiver_qty";
            this.txt_trade_receiver_qty.Size = new System.Drawing.Size(90, 20);
            this.txt_trade_receiver_qty.TabIndex = 5;
            // 
            // lbl_trade_receiver_qty
            // 
            this.lbl_trade_receiver_qty.AutoSize = true;
            this.lbl_trade_receiver_qty.Location = new System.Drawing.Point(300, 70);
            this.lbl_trade_receiver_qty.Name = "lbl_trade_receiver_qty";
            this.lbl_trade_receiver_qty.Size = new System.Drawing.Size(35, 13);
            this.lbl_trade_receiver_qty.TabIndex = 4;
            this.lbl_trade_receiver_qty.Text = "Adet:";
            // 
            // combo_trade_receiver_item
            // 
            this.combo_trade_receiver_item.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combo_trade_receiver_item.FormattingEnabled = true;
            this.combo_trade_receiver_item.Location = new System.Drawing.Point(95, 67);
            this.combo_trade_receiver_item.Name = "combo_trade_receiver_item";
            this.combo_trade_receiver_item.Size = new System.Drawing.Size(190, 21);
            this.combo_trade_receiver_item.TabIndex = 3;
            // 
            // lbl_trade_receiver_item
            // 
            this.lbl_trade_receiver_item.AutoSize = true;
            this.lbl_trade_receiver_item.Location = new System.Drawing.Point(15, 70);
            this.lbl_trade_receiver_item.Name = "lbl_trade_receiver_item";
            this.lbl_trade_receiver_item.Size = new System.Drawing.Size(70, 13);
            this.lbl_trade_receiver_item.TabIndex = 2;
            this.lbl_trade_receiver_item.Text = "Vereceği Eşya:";
            // 
            // combo_trade_receiver
            // 
            this.combo_trade_receiver.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combo_trade_receiver.FormattingEnabled = true;
            this.combo_trade_receiver.Location = new System.Drawing.Point(95, 29);
            this.combo_trade_receiver.Name = "combo_trade_receiver";
            this.combo_trade_receiver.Size = new System.Drawing.Size(190, 21);
            this.combo_trade_receiver.TabIndex = 1;
            // 
            // lbl_trade_receiver
            // 
            this.lbl_trade_receiver.AutoSize = true;
            this.lbl_trade_receiver.Location = new System.Drawing.Point(15, 32);
            this.lbl_trade_receiver.Name = "lbl_trade_receiver";
            this.lbl_trade_receiver.Size = new System.Drawing.Size(47, 13);
            this.lbl_trade_receiver.TabIndex = 0;
            this.lbl_trade_receiver.Text = "Oyuncu:";
            // 
            // grp_trade_sender
            // 
            this.grp_trade_sender.Controls.Add(this.txt_trade_sender_qty);
            this.grp_trade_sender.Controls.Add(this.lbl_trade_sender_qty);
            this.grp_trade_sender.Controls.Add(this.combo_trade_sender_item);
            this.grp_trade_sender.Controls.Add(this.lbl_trade_sender_item);
            this.grp_trade_sender.Controls.Add(this.combo_trade_sender);
            this.grp_trade_sender.Controls.Add(this.lbl_trade_sender);
            this.grp_trade_sender.Location = new System.Drawing.Point(15, 12);
            this.grp_trade_sender.Name = "grp_trade_sender";
            this.grp_trade_sender.Size = new System.Drawing.Size(475, 115);
            this.grp_trade_sender.TabIndex = 0;
            this.grp_trade_sender.TabStop = false;
            this.grp_trade_sender.Text = "Gönderen Oyuncu";
            // 
            // txt_trade_sender_qty
            // 
            this.txt_trade_sender_qty.Location = new System.Drawing.Point(350, 67);
            this.txt_trade_sender_qty.Name = "txt_trade_sender_qty";
            this.txt_trade_sender_qty.Size = new System.Drawing.Size(90, 20);
            this.txt_trade_sender_qty.TabIndex = 5;
            // 
            // lbl_trade_sender_qty
            // 
            this.lbl_trade_sender_qty.AutoSize = true;
            this.lbl_trade_sender_qty.Location = new System.Drawing.Point(300, 70);
            this.lbl_trade_sender_qty.Name = "lbl_trade_sender_qty";
            this.lbl_trade_sender_qty.Size = new System.Drawing.Size(35, 13);
            this.lbl_trade_sender_qty.TabIndex = 4;
            this.lbl_trade_sender_qty.Text = "Adet:";
            // 
            // combo_trade_sender_item
            // 
            this.combo_trade_sender_item.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combo_trade_sender_item.FormattingEnabled = true;
            this.combo_trade_sender_item.Location = new System.Drawing.Point(95, 67);
            this.combo_trade_sender_item.Name = "combo_trade_sender_item";
            this.combo_trade_sender_item.Size = new System.Drawing.Size(190, 21);
            this.combo_trade_sender_item.TabIndex = 3;
            // 
            // lbl_trade_sender_item
            // 
            this.lbl_trade_sender_item.AutoSize = true;
            this.lbl_trade_sender_item.Location = new System.Drawing.Point(15, 70);
            this.lbl_trade_sender_item.Name = "lbl_trade_sender_item";
            this.lbl_trade_sender_item.Size = new System.Drawing.Size(70, 13);
            this.lbl_trade_sender_item.TabIndex = 2;
            this.lbl_trade_sender_item.Text = "Vereceği Eşya:";
            // 
            // combo_trade_sender
            // 
            this.combo_trade_sender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combo_trade_sender.FormattingEnabled = true;
            this.combo_trade_sender.Location = new System.Drawing.Point(95, 29);
            this.combo_trade_sender.Name = "combo_trade_sender";
            this.combo_trade_sender.Size = new System.Drawing.Size(190, 21);
            this.combo_trade_sender.TabIndex = 1;
            // 
            // lbl_trade_sender
            // 
            this.lbl_trade_sender.AutoSize = true;
            this.lbl_trade_sender.Location = new System.Drawing.Point(15, 32);
            this.lbl_trade_sender.Name = "lbl_trade_sender";
            this.lbl_trade_sender.Size = new System.Drawing.Size(47, 13);
            this.lbl_trade_sender.TabIndex = 0;
            this.lbl_trade_sender.Text = "Oyuncu:";
            // 
            // tabReports
            // 
            this.tabReports.Controls.Add(this.dgv_reports);
            this.tabReports.Controls.Add(this.btn_rep_audit);
            this.tabReports.Controls.Add(this.btn_rep_economy);
            this.tabReports.Controls.Add(this.btn_rep_suspicious);
            this.tabReports.Controls.Add(this.btn_rep_networth);
            this.tabReports.Location = new System.Drawing.Point(4, 22);
            this.tabReports.Name = "tabReports";
            this.tabReports.Size = new System.Drawing.Size(1012, 594);
            this.tabReports.TabIndex = 4;
            this.tabReports.Text = "Raporlar & Loglar";
            this.tabReports.UseVisualStyleBackColor = true;
            // 
            // dgv_reports
            // 
            this.dgv_reports.AllowUserToAddRows = false;
            this.dgv_reports.AllowUserToDeleteRows = false;
            this.dgv_reports.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv_reports.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_reports.BackgroundColor = System.Drawing.Color.White;
            this.dgv_reports.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_reports.Location = new System.Drawing.Point(15, 70);
            this.dgv_reports.MultiSelect = false;
            this.dgv_reports.Name = "dgv_reports";
            this.dgv_reports.ReadOnly = true;
            this.dgv_reports.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_reports.Size = new System.Drawing.Size(982, 508);
            this.dgv_reports.TabIndex = 4;
            // 
            // btn_rep_audit
            // 
            this.btn_rep_audit.Location = new System.Drawing.Point(645, 18);
            this.btn_rep_audit.Name = "btn_rep_audit";
            this.btn_rep_audit.Size = new System.Drawing.Size(190, 38);
            this.btn_rep_audit.TabIndex = 3;
            this.btn_rep_audit.Text = "Tüm Denetim Logları";
            this.btn_rep_audit.UseVisualStyleBackColor = true;
            this.btn_rep_audit.Click += new System.EventHandler(this.btn_rep_audit_Click);
            // 
            // btn_rep_economy
            // 
            this.btn_rep_economy.Location = new System.Drawing.Point(455, 18);
            this.btn_rep_economy.Name = "btn_rep_economy";
            this.btn_rep_economy.Size = new System.Drawing.Size(180, 38);
            this.btn_rep_economy.TabIndex = 2;
            this.btn_rep_economy.Text = "Ekonomi Logları";
            this.btn_rep_economy.UseVisualStyleBackColor = true;
            this.btn_rep_economy.Click += new System.EventHandler(this.btn_rep_economy_Click);
            // 
            // btn_rep_suspicious
            // 
            this.btn_rep_suspicious.Location = new System.Drawing.Point(235, 18);
            this.btn_rep_suspicious.Name = "btn_rep_suspicious";
            this.btn_rep_suspicious.Size = new System.Drawing.Size(210, 38);
            this.btn_rep_suspicious.TabIndex = 1;
            this.btn_rep_suspicious.Text = "Şüpheli Olaylar (View)";
            this.btn_rep_suspicious.UseVisualStyleBackColor = true;
            this.btn_rep_suspicious.Click += new System.EventHandler(this.btn_rep_suspicious_Click);
            // 
            // btn_rep_networth
            // 
            this.btn_rep_networth.Location = new System.Drawing.Point(15, 18);
            this.btn_rep_networth.Name = "btn_rep_networth";
            this.btn_rep_networth.Size = new System.Drawing.Size(210, 38);
            this.btn_rep_networth.TabIndex = 0;
            this.btn_rep_networth.Text = "Oyuncu Net Serveti (View)";
            this.btn_rep_networth.UseVisualStyleBackColor = true;
            this.btn_rep_networth.Click += new System.EventHandler(this.btn_rep_networth_Click);
            // 
            // Form_Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1020, 620);
            this.Controls.Add(this.tabControl1);
            this.MinimumSize = new System.Drawing.Size(900, 520);
            this.Name = "Form_Main";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GameEconomyDB - Ekonomi ve Takas Yönetimi";
            this.Load += new System.EventHandler(this.Form_Main_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPlayers.ResumeLayout(false);
            this.tabPlayers.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_players)).EndInit();
            this.tabInventory.ResumeLayout(false);
            this.tabInventory.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_inventory)).EndInit();
            this.tabMarket.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_market)).EndInit();
            this.grp_buy.ResumeLayout(false);
            this.grp_buy.PerformLayout();
            this.grp_list_add.ResumeLayout(false);
            this.grp_list_add.PerformLayout();
            this.tabTrade.ResumeLayout(false);
            this.tabTrade.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_trades)).EndInit();
            this.grp_trade_receiver.ResumeLayout(false);
            this.grp_trade_receiver.PerformLayout();
            this.grp_trade_sender.ResumeLayout(false);
            this.grp_trade_sender.PerformLayout();
            this.tabReports.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_reports)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPlayers;
        private System.Windows.Forms.TabPage tabInventory;
        private System.Windows.Forms.TabPage tabMarket;
        private System.Windows.Forms.TabPage tabTrade;
        private System.Windows.Forms.TabPage tabReports;
        private System.Windows.Forms.DataGridView dgv_players;
        private System.Windows.Forms.Button btn_player_delete;
        private System.Windows.Forms.Button btn_player_update;
        private System.Windows.Forms.Button btn_player_start_update;
        private System.Windows.Forms.Button btn_player_add;
        private System.Windows.Forms.Button btn_player_list;
        private System.Windows.Forms.CheckBox chk_banned;
        private System.Windows.Forms.TextBox txt_gold;
        private System.Windows.Forms.Label lbl_gold;
        private System.Windows.Forms.TextBox txt_username;
        private System.Windows.Forms.Label lbl_username;
        private System.Windows.Forms.DataGridView dgv_inventory;
        private System.Windows.Forms.Label lbl_inv_hint;
        private System.Windows.Forms.Button btn_inv_save;
        private System.Windows.Forms.Button btn_inv_list;
        private System.Windows.Forms.TextBox txt_inv_qty;
        private System.Windows.Forms.Label lbl_inv_qty;
        private System.Windows.Forms.ComboBox combo_inv_item;
        private System.Windows.Forms.Label lbl_inv_item;
        private System.Windows.Forms.ComboBox combo_inv_player;
        private System.Windows.Forms.Label lbl_inv_player;
        private System.Windows.Forms.DataGridView dgv_market;
        private System.Windows.Forms.GroupBox grp_buy;
        private System.Windows.Forms.Button btn_market_list;
        private System.Windows.Forms.Button btn_buy;
        private System.Windows.Forms.TextBox txt_buy_qty;
        private System.Windows.Forms.Label lbl_buy_qty;
        private System.Windows.Forms.ComboBox combo_buy_buyer;
        private System.Windows.Forms.Label lbl_buy_buyer;
        private System.Windows.Forms.Label lbl_buy_info;
        private System.Windows.Forms.GroupBox grp_list_add;
        private System.Windows.Forms.Label lbl_list_hint;
        private System.Windows.Forms.Button btn_list_add;
        private System.Windows.Forms.TextBox txt_list_price;
        private System.Windows.Forms.Label lbl_list_price;
        private System.Windows.Forms.TextBox txt_list_qty;
        private System.Windows.Forms.Label lbl_list_qty;
        private System.Windows.Forms.ComboBox combo_list_item;
        private System.Windows.Forms.Label lbl_list_item;
        private System.Windows.Forms.ComboBox combo_list_seller;
        private System.Windows.Forms.Label lbl_list_seller;
        private System.Windows.Forms.DataGridView dgv_trades;
        private System.Windows.Forms.Label lbl_trade_hint;
        private System.Windows.Forms.Button btn_trade_list;
        private System.Windows.Forms.Button btn_trade_execute;
        private System.Windows.Forms.GroupBox grp_trade_receiver;
        private System.Windows.Forms.TextBox txt_trade_receiver_qty;
        private System.Windows.Forms.Label lbl_trade_receiver_qty;
        private System.Windows.Forms.ComboBox combo_trade_receiver_item;
        private System.Windows.Forms.Label lbl_trade_receiver_item;
        private System.Windows.Forms.ComboBox combo_trade_receiver;
        private System.Windows.Forms.Label lbl_trade_receiver;
        private System.Windows.Forms.GroupBox grp_trade_sender;
        private System.Windows.Forms.TextBox txt_trade_sender_qty;
        private System.Windows.Forms.Label lbl_trade_sender_qty;
        private System.Windows.Forms.ComboBox combo_trade_sender_item;
        private System.Windows.Forms.Label lbl_trade_sender_item;
        private System.Windows.Forms.ComboBox combo_trade_sender;
        private System.Windows.Forms.Label lbl_trade_sender;
        private System.Windows.Forms.DataGridView dgv_reports;
        private System.Windows.Forms.Button btn_rep_audit;
        private System.Windows.Forms.Button btn_rep_economy;
        private System.Windows.Forms.Button btn_rep_suspicious;
        private System.Windows.Forms.Button btn_rep_networth;
    }
}
