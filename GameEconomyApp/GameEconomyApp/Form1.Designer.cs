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
            this.lbl_footer = new System.Windows.Forms.Label();
            this.lbl_status = new System.Windows.Forms.Label();
            this.btn_connection = new GameEconomyApp.RoundedButton();
            this.pnl_server_info = new GameEconomyApp.RoundedPanel();
            this.lbl_server_info = new System.Windows.Forms.Label();
            this.lbl_subtitle = new System.Windows.Forms.Label();
            this.lbl_brand = new System.Windows.Forms.Label();
            this.cardMain.SuspendLayout();
            this.pnl_server_info.SuspendLayout();
            this.SuspendLayout();
            // 
            // cardMain
            // 
            this.cardMain.AccentTopColor = System.Drawing.Color.FromArgb(56, 189, 248);
            this.cardMain.BorderColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.cardMain.Controls.Add(this.lbl_footer);
            this.cardMain.Controls.Add(this.lbl_status);
            this.cardMain.Controls.Add(this.btn_connection);
            this.cardMain.Controls.Add(this.pnl_server_info);
            this.cardMain.Controls.Add(this.lbl_subtitle);
            this.cardMain.Controls.Add(this.lbl_brand);
            this.cardMain.CornerRadius = 16;
            this.cardMain.FillColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.cardMain.Location = new System.Drawing.Point(28, 24);
            this.cardMain.Name = "cardMain";
            this.cardMain.Size = new System.Drawing.Size(484, 302);
            this.cardMain.TabIndex = 0;
            // 
            // lbl_brand
            // 
            this.lbl_brand.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lbl_brand.ForeColor = System.Drawing.Color.FromArgb(56, 189, 248);
            this.lbl_brand.Location = new System.Drawing.Point(24, 28);
            this.lbl_brand.Name = "lbl_brand";
            this.lbl_brand.Size = new System.Drawing.Size(436, 42);
            this.lbl_brand.TabIndex = 0;
            this.lbl_brand.Text = "İTEMSATIŞ";
            this.lbl_brand.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_subtitle
            // 
            this.lbl_subtitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular);
            this.lbl_subtitle.ForeColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.lbl_subtitle.Location = new System.Drawing.Point(24, 72);
            this.lbl_subtitle.Name = "lbl_subtitle";
            this.lbl_subtitle.Size = new System.Drawing.Size(436, 26);
            this.lbl_subtitle.TabIndex = 1;
            this.lbl_subtitle.Text = "Oyun Pazarı & Güvenli Takas Otomasyonu";
            this.lbl_subtitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnl_server_info
            // 
            this.pnl_server_info.BorderColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.pnl_server_info.Controls.Add(this.lbl_server_info);
            this.pnl_server_info.CornerRadius = 8;
            this.pnl_server_info.FillColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.pnl_server_info.Location = new System.Drawing.Point(52, 114);
            this.pnl_server_info.Name = "pnl_server_info";
            this.pnl_server_info.Size = new System.Drawing.Size(380, 36);
            this.pnl_server_info.TabIndex = 2;
            // 
            // lbl_server_info
            // 
            this.lbl_server_info.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbl_server_info.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.lbl_server_info.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lbl_server_info.Location = new System.Drawing.Point(0, 0);
            this.lbl_server_info.Name = "lbl_server_info";
            this.lbl_server_info.Size = new System.Drawing.Size(380, 36);
            this.lbl_server_info.TabIndex = 0;
            this.lbl_server_info.Text = "Sunucu: LOCALHOST   •   Veritabanı: GameEconomyDB";
            this.lbl_server_info.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_connection
            // 
            this.btn_connection.CornerRadius = 10;
            this.btn_connection.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btn_connection.Location = new System.Drawing.Point(107, 170);
            this.btn_connection.Name = "btn_connection";
            this.btn_connection.Size = new System.Drawing.Size(270, 46);
            this.btn_connection.TabIndex = 3;
            this.btn_connection.Tag = "primary";
            this.btn_connection.Text = "VERİTABANINA BAĞLAN";
            this.btn_connection.Click += new System.EventHandler(this.btn_connection_Click);
            // 
            // lbl_status
            // 
            this.lbl_status.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular);
            this.lbl_status.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lbl_status.Location = new System.Drawing.Point(24, 228);
            this.lbl_status.Name = "lbl_status";
            this.lbl_status.Size = new System.Drawing.Size(436, 24);
            this.lbl_status.TabIndex = 4;
            this.lbl_status.Text = "Bağlantı testi için butona tıklayın";
            this.lbl_status.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_footer
            // 
            this.lbl_footer.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular);
            this.lbl_footer.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lbl_footer.Location = new System.Drawing.Point(24, 266);
            this.lbl_footer.Name = "lbl_footer";
            this.lbl_footer.Size = new System.Drawing.Size(436, 20);
            this.lbl_footer.TabIndex = 5;
            this.lbl_footer.Text = "VTYS Final Projesi  •  Hazırlayan: Aykut";
            this.lbl_footer.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.ClientSize = new System.Drawing.Size(540, 350);
            this.Controls.Add(this.cardMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "İTEMSATIŞ • Veritabanı Bağlantısı";
            this.cardMain.ResumeLayout(false);
            this.pnl_server_info.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private GameEconomyApp.RoundedPanel cardMain;
        private System.Windows.Forms.Label lbl_brand;
        private System.Windows.Forms.Label lbl_subtitle;
        private GameEconomyApp.RoundedPanel pnl_server_info;
        private System.Windows.Forms.Label lbl_server_info;
        private GameEconomyApp.RoundedButton btn_connection;
        private System.Windows.Forms.Label lbl_status;
        private System.Windows.Forms.Label lbl_footer;
    }
}
