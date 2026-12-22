namespace GameEconomyApp
{
    partial class Form1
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
            this.cardMain = new GameEconomyApp.RoundedPanel();
            this.lbl_status = new System.Windows.Forms.Label();
            this.btn_register = new GameEconomyApp.RoundedButton();
            this.txt_start_balance = new System.Windows.Forms.TextBox();
            this.lbl_start_balance = new System.Windows.Forms.Label();
            this.txt_new_username = new System.Windows.Forms.TextBox();
            this.lbl_new_username = new System.Windows.Forms.Label();
            this.lbl_or = new System.Windows.Forms.Label();
            this.pnl_divider_right = new System.Windows.Forms.Panel();
            this.pnl_divider = new System.Windows.Forms.Panel();
            this.btn_login = new GameEconomyApp.RoundedButton();
            this.combo_account = new System.Windows.Forms.ComboBox();
            this.lbl_account = new System.Windows.Forms.Label();
            this.lbl_subtitle = new System.Windows.Forms.Label();
            this.lbl_brand = new System.Windows.Forms.Label();
            this.cardMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // cardMain
            // 
            this.cardMain.AccentTopColor = System.Drawing.Color.FromArgb(56, 189, 248);
            this.cardMain.BorderColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.cardMain.Controls.Add(this.lbl_status);
            this.cardMain.Controls.Add(this.btn_register);
            this.cardMain.Controls.Add(this.txt_start_balance);
            this.cardMain.Controls.Add(this.lbl_start_balance);
            this.cardMain.Controls.Add(this.txt_new_username);
            this.cardMain.Controls.Add(this.lbl_new_username);
            this.cardMain.Controls.Add(this.lbl_or);
            this.cardMain.Controls.Add(this.pnl_divider_right);
            this.cardMain.Controls.Add(this.pnl_divider);
            this.cardMain.Controls.Add(this.btn_login);
            this.cardMain.Controls.Add(this.combo_account);
            this.cardMain.Controls.Add(this.lbl_account);
            this.cardMain.Controls.Add(this.lbl_subtitle);
            this.cardMain.Controls.Add(this.lbl_brand);
            this.cardMain.CornerRadius = 16;
            this.cardMain.FillColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cardMain.Location = new System.Drawing.Point(28, 22);
            this.cardMain.Name = "cardMain";
            this.cardMain.Size = new System.Drawing.Size(464, 418);
            this.cardMain.TabIndex = 0;
            // 
            // lbl_brand
            // 
            this.lbl_brand.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lbl_brand.ForeColor = System.Drawing.Color.FromArgb(56, 189, 248);
            this.lbl_brand.Location = new System.Drawing.Point(24, 22);
            this.lbl_brand.Name = "lbl_brand";
            this.lbl_brand.Size = new System.Drawing.Size(416, 40);
            this.lbl_brand.TabIndex = 0;
            this.lbl_brand.Text = "İTEMSATIŞ";
            this.lbl_brand.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_subtitle
            // 
            this.lbl_subtitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular);
            this.lbl_subtitle.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lbl_subtitle.Location = new System.Drawing.Point(24, 62);
            this.lbl_subtitle.Name = "lbl_subtitle";
            this.lbl_subtitle.Size = new System.Drawing.Size(416, 22);
            this.lbl_subtitle.TabIndex = 1;
            this.lbl_subtitle.Text = "Oyun Pazarı & Güvenli Takas Platformu";
            this.lbl_subtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_account
            // 
            this.lbl_account.AutoSize = true;
            this.lbl_account.Location = new System.Drawing.Point(34, 102);
            this.lbl_account.Name = "lbl_account";
            this.lbl_account.Size = new System.Drawing.Size(80, 13);
            this.lbl_account.TabIndex = 2;
            this.lbl_account.Tag = "field";
            this.lbl_account.Text = "ÜYE HESABI";
            // 
            // combo_account
            // 
            this.combo_account.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combo_account.Location = new System.Drawing.Point(34, 121);
            this.combo_account.Name = "combo_account";
            this.combo_account.Size = new System.Drawing.Size(396, 25);
            this.combo_account.TabIndex = 3;
            // 
            // btn_login
            // 
            this.btn_login.CornerRadius = 9;
            this.btn_login.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btn_login.Location = new System.Drawing.Point(34, 156);
            this.btn_login.Name = "btn_login";
            this.btn_login.Size = new System.Drawing.Size(396, 40);
            this.btn_login.TabIndex = 4;
            this.btn_login.Tag = "primary";
            this.btn_login.Text = "GİRİŞ YAP";
            this.btn_login.Click += new System.EventHandler(this.btn_login_Click);
            // 
            // pnl_divider
            // 
            this.pnl_divider.BackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.pnl_divider.Location = new System.Drawing.Point(34, 218);
            this.pnl_divider.Name = "pnl_divider";
            this.pnl_divider.Size = new System.Drawing.Size(124, 1);
            this.pnl_divider.TabIndex = 5;
            // 
            // pnl_divider_right
            // 
            this.pnl_divider_right.BackColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.pnl_divider_right.Location = new System.Drawing.Point(306, 218);
            this.pnl_divider_right.Name = "pnl_divider_right";
            this.pnl_divider_right.Size = new System.Drawing.Size(124, 1);
            this.pnl_divider_right.TabIndex = 5;
            // 
            // lbl_or
            // 
            this.lbl_or.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lbl_or.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
            this.lbl_or.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lbl_or.Location = new System.Drawing.Point(162, 208);
            this.lbl_or.Name = "lbl_or";
            this.lbl_or.Size = new System.Drawing.Size(140, 20);
            this.lbl_or.TabIndex = 6;
            this.lbl_or.Text = "veya hızlı üye ol";
            this.lbl_or.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_new_username
            // 
            this.lbl_new_username.AutoSize = true;
            this.lbl_new_username.Location = new System.Drawing.Point(34, 240);
            this.lbl_new_username.Name = "lbl_new_username";
            this.lbl_new_username.Size = new System.Drawing.Size(90, 13);
            this.lbl_new_username.TabIndex = 7;
            this.lbl_new_username.Tag = "field";
            this.lbl_new_username.Text = "KULLANICI ADI";
            // 
            // txt_new_username
            // 
            this.txt_new_username.Location = new System.Drawing.Point(34, 259);
            this.txt_new_username.Name = "txt_new_username";
            this.txt_new_username.Size = new System.Drawing.Size(250, 24);
            this.txt_new_username.TabIndex = 8;
            // 
            // lbl_start_balance
            // 
            this.lbl_start_balance.AutoSize = true;
            this.lbl_start_balance.Location = new System.Drawing.Point(298, 240);
            this.lbl_start_balance.Name = "lbl_start_balance";
            this.lbl_start_balance.Size = new System.Drawing.Size(80, 13);
            this.lbl_start_balance.TabIndex = 9;
            this.lbl_start_balance.Tag = "field";
            this.lbl_start_balance.Text = "BAKİYE (₺)";
            // 
            // txt_start_balance
            // 
            this.txt_start_balance.Location = new System.Drawing.Point(298, 259);
            this.txt_start_balance.Name = "txt_start_balance";
            this.txt_start_balance.Size = new System.Drawing.Size(132, 24);
            this.txt_start_balance.TabIndex = 10;
            this.txt_start_balance.Text = "1000";
            // 
            // btn_register
            // 
            this.btn_register.CornerRadius = 9;
            this.btn_register.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btn_register.Location = new System.Drawing.Point(34, 298);
            this.btn_register.Name = "btn_register";
            this.btn_register.Size = new System.Drawing.Size(396, 40);
            this.btn_register.TabIndex = 11;
            this.btn_register.Tag = "success";
            this.btn_register.Text = "KAYIT OL VE GİRİŞ YAP";
            this.btn_register.Click += new System.EventHandler(this.btn_register_Click);
            // 
            // lbl_status
            // 
            this.lbl_status.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular);
            this.lbl_status.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lbl_status.Location = new System.Drawing.Point(24, 356);
            this.lbl_status.Name = "lbl_status";
            this.lbl_status.Size = new System.Drawing.Size(416, 40);
            this.lbl_status.TabIndex = 12;
            this.lbl_status.Text = "Hesabınızı seçerek veya yeni kayıt oluşturarak giriş yapabilirsiniz.";
            this.lbl_status.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.ClientSize = new System.Drawing.Size(520, 462);
            this.Controls.Add(this.cardMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "İTEMSATIŞ • Giriş Yap";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.cardMain.ResumeLayout(false);
            this.cardMain.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private GameEconomyApp.RoundedPanel cardMain;
        private System.Windows.Forms.Label lbl_brand;
        private System.Windows.Forms.Label lbl_subtitle;
        private System.Windows.Forms.Label lbl_account;
        private System.Windows.Forms.ComboBox combo_account;
        private GameEconomyApp.RoundedButton btn_login;
        private System.Windows.Forms.Panel pnl_divider;
        private System.Windows.Forms.Panel pnl_divider_right;
        private System.Windows.Forms.Label lbl_or;
        private System.Windows.Forms.Label lbl_new_username;
        private System.Windows.Forms.TextBox txt_new_username;
        private System.Windows.Forms.Label lbl_start_balance;
        private System.Windows.Forms.TextBox txt_start_balance;
        private GameEconomyApp.RoundedButton btn_register;
        private System.Windows.Forms.Label lbl_status;
    }
}
