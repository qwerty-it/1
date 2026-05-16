namespace CoffeeManager
{
    partial class frmTrangChu
    {
        private System.ComponentModel.IContainer components = null;

        // Menu Strip
        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem mnHeThong;
        private System.Windows.Forms.ToolStripMenuItem mnDangXuat;
        private System.Windows.Forms.ToolStripMenuItem mnDanhMuc;
        private System.Windows.Forms.ToolStripMenuItem mnQuanLyMon;
        private System.Windows.Forms.ToolStripMenuItem mnQuanLyBan;
        private System.Windows.Forms.ToolStripMenuItem mnNhanVien;
        private System.Windows.Forms.ToolStripMenuItem mnKho;
        private System.Windows.Forms.ToolStripMenuItem mnKhuyenMai;
        private System.Windows.Forms.ToolStripMenuItem mnGoiMon;
        private System.Windows.Forms.ToolStripMenuItem mnThanhToan;
        private System.Windows.Forms.ToolStripMenuItem mnTaiKhoan;
        private System.Windows.Forms.ToolStripMenuItem mnThongKe;

        // Header Panel
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblDateTime;
        private System.Windows.Forms.Timer timerClock;

        // Content Panel
        private System.Windows.Forms.Panel panelContent;

        // Dashboard Cards
        private System.Windows.Forms.Panel panelRevenue;
        private System.Windows.Forms.Panel panelTables;
        private System.Windows.Forms.Panel panelBills;
        private System.Windows.Forms.Label lblRevenueTitle;
        private System.Windows.Forms.Label lblRevenue;
        private System.Windows.Forms.Label lblTablesTitle;
        private System.Windows.Forms.Label lblTablesOccupied;
        private System.Windows.Forms.Label lblBillsTitle;
        private System.Windows.Forms.Label lblTotalBills;
        private System.Windows.Forms.Label iconRevenue;
        private System.Windows.Forms.Label iconTables;
        private System.Windows.Forms.Label iconBills;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            // MenuStrip
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.mnHeThong = new System.Windows.Forms.ToolStripMenuItem();
            this.mnDangXuat = new System.Windows.Forms.ToolStripMenuItem();
            this.mnDanhMuc = new System.Windows.Forms.ToolStripMenuItem();
            this.mnQuanLyMon = new System.Windows.Forms.ToolStripMenuItem();
            this.mnQuanLyBan = new System.Windows.Forms.ToolStripMenuItem();
            this.mnNhanVien = new System.Windows.Forms.ToolStripMenuItem();
            this.mnKho = new System.Windows.Forms.ToolStripMenuItem();
            this.mnKhuyenMai = new System.Windows.Forms.ToolStripMenuItem();
            this.mnGoiMon = new System.Windows.Forms.ToolStripMenuItem();
            this.mnThanhToan = new System.Windows.Forms.ToolStripMenuItem();
            this.mnTaiKhoan = new System.Windows.Forms.ToolStripMenuItem();
            this.mnThongKe = new System.Windows.Forms.ToolStripMenuItem();

            // Panels
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblDateTime = new System.Windows.Forms.Label();
            this.panelContent = new System.Windows.Forms.Panel();

            // Dashboard Cards
            this.panelRevenue = new System.Windows.Forms.Panel();
            this.panelTables = new System.Windows.Forms.Panel();
            this.panelBills = new System.Windows.Forms.Panel();

            this.iconRevenue = new System.Windows.Forms.Label();
            this.iconTables = new System.Windows.Forms.Label();
            this.iconBills = new System.Windows.Forms.Label();

            this.lblRevenueTitle = new System.Windows.Forms.Label();
            this.lblRevenue = new System.Windows.Forms.Label();
            this.lblTablesTitle = new System.Windows.Forms.Label();
            this.lblTablesOccupied = new System.Windows.Forms.Label();
            this.lblBillsTitle = new System.Windows.Forms.Label();
            this.lblTotalBills = new System.Windows.Forms.Label();

            this.timerClock = new System.Windows.Forms.Timer(this.components);

            this.menuStrip.SuspendLayout();
            this.panelHeader.SuspendLayout();
            this.panelContent.SuspendLayout();
            this.panelRevenue.SuspendLayout();
            this.panelTables.SuspendLayout();
            this.panelBills.SuspendLayout();
            this.SuspendLayout();

            // menuStrip
            this.menuStrip.BackColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.menuStrip.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.mnHeThong, this.mnDanhMuc, this.mnQuanLyMon, this.mnQuanLyBan,
                this.mnNhanVien, this.mnKho, this.mnKhuyenMai, this.mnGoiMon,
                this.mnThanhToan, this.mnTaiKhoan, this.mnThongKe});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Padding = new System.Windows.Forms.Padding(5, 2, 0, 2);
            this.menuStrip.Size = new System.Drawing.Size(1200, 36);
            this.menuStrip.TabIndex = 0;

            // mnHeThong
            this.mnHeThong.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.mnDangXuat });
            this.mnHeThong.ForeColor = System.Drawing.Color.White;
            this.mnHeThong.Name = "mnHeThong";
            this.mnHeThong.Size = new System.Drawing.Size(83, 32);
            this.mnHeThong.Text = "Hệ thống";

            // mnDangXuat
            this.mnDangXuat.Name = "mnDangXuat";
            this.mnDangXuat.Size = new System.Drawing.Size(140, 24);
            this.mnDangXuat.Text = "Đăng xuất";
            this.mnDangXuat.Click += new System.EventHandler(this.mnDangXuat_Click);

            // Các menu items
            this.mnDanhMuc.ForeColor = System.Drawing.Color.White;
            this.mnDanhMuc.Name = "mnDanhMuc";
            this.mnDanhMuc.Size = new System.Drawing.Size(78, 32);
            this.mnDanhMuc.Text = "Danh mục";
            this.mnDanhMuc.Click += new System.EventHandler(this.mnDanhMuc_Click);

            this.mnQuanLyMon.ForeColor = System.Drawing.Color.White;
            this.mnQuanLyMon.Name = "mnQuanLyMon";
            this.mnQuanLyMon.Size = new System.Drawing.Size(105, 32);
            this.mnQuanLyMon.Text = "Quản lý món";
            this.mnQuanLyMon.Click += new System.EventHandler(this.mnQuanLyMon_Click);

            this.mnQuanLyBan.ForeColor = System.Drawing.Color.White;
            this.mnQuanLyBan.Name = "mnQuanLyBan";
            this.mnQuanLyBan.Size = new System.Drawing.Size(98, 32);
            this.mnQuanLyBan.Text = "Quản lý bàn";
            this.mnQuanLyBan.Click += new System.EventHandler(this.mnQuanLyBan_Click);

            this.mnNhanVien.ForeColor = System.Drawing.Color.White;
            this.mnNhanVien.Name = "mnNhanVien";
            this.mnNhanVien.Size = new System.Drawing.Size(88, 32);
            this.mnNhanVien.Text = "Nhân viên";
            this.mnNhanVien.Click += new System.EventHandler(this.mnNhanVien_Click);

            this.mnKho.ForeColor = System.Drawing.Color.White;
            this.mnKho.Name = "mnKho";
            this.mnKho.Size = new System.Drawing.Size(50, 32);
            this.mnKho.Text = "Kho";
            this.mnKho.Click += new System.EventHandler(this.mnKho_Click);

            this.mnKhuyenMai.ForeColor = System.Drawing.Color.White;
            this.mnKhuyenMai.Name = "mnKhuyenMai";
            this.mnKhuyenMai.Size = new System.Drawing.Size(94, 32);
            this.mnKhuyenMai.Text = "Khuyến mãi";
            this.mnKhuyenMai.Click += new System.EventHandler(this.mnKhuyenMai_Click);

            this.mnGoiMon.ForeColor = System.Drawing.Color.White;
            this.mnGoiMon.Name = "mnGoiMon";
            this.mnGoiMon.Size = new System.Drawing.Size(80, 32);
            this.mnGoiMon.Text = "Gọi món";
            this.mnGoiMon.Click += new System.EventHandler(this.mnGoiMon_Click);

            this.mnThanhToan.ForeColor = System.Drawing.Color.White;
            this.mnThanhToan.Name = "mnThanhToan";
            this.mnThanhToan.Size = new System.Drawing.Size(93, 32);
            this.mnThanhToan.Text = "Thanh toán";
            this.mnThanhToan.Click += new System.EventHandler(this.mnThanhToan_Click);

            this.mnTaiKhoan.ForeColor = System.Drawing.Color.White;
            this.mnTaiKhoan.Name = "mnTaiKhoan";
            this.mnTaiKhoan.Size = new System.Drawing.Size(86, 32);
            this.mnTaiKhoan.Text = "Tài khoản";
            this.mnTaiKhoan.Click += new System.EventHandler(this.mnTaiKhoan_Click);

            this.mnThongKe.ForeColor = System.Drawing.Color.White;
            this.mnThongKe.Name = "mnThongKe";
            this.mnThongKe.Size = new System.Drawing.Size(83, 32);
            this.mnThongKe.Text = "Thống kê";
            this.mnThongKe.Click += new System.EventHandler(this.mnThongKe_Click);

            // panelHeader
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.panelHeader.Controls.Add(this.lblWelcome);
            this.panelHeader.Controls.Add(this.lblDateTime);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 36);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1200, 70);
            this.panelHeader.TabIndex = 1;

            // lblWelcome
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.ForeColor = System.Drawing.Color.White;
            this.lblWelcome.Location = new System.Drawing.Point(20, 20);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(200, 30);
            this.lblWelcome.Text = "Chào mừng, User!";

            // lblDateTime
            this.lblDateTime.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.lblDateTime.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblDateTime.ForeColor = System.Drawing.Color.White;
            this.lblDateTime.Location = new System.Drawing.Point(900, 25);
            this.lblDateTime.Name = "lblDateTime";
            this.lblDateTime.Size = new System.Drawing.Size(280, 25);
            this.lblDateTime.Text = "Thứ 2, 01/01/2024 10:00:00";
            this.lblDateTime.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // panelContent
            this.panelContent.BackColor = System.Drawing.Color.FromArgb(236, 240, 241);
            this.panelContent.Controls.Add(this.panelRevenue);
            this.panelContent.Controls.Add(this.panelTables);
            this.panelContent.Controls.Add(this.panelBills);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(0, 106);
            this.panelContent.Name = "panelContent";
            this.panelContent.Padding = new System.Windows.Forms.Padding(30);
            this.panelContent.Size = new System.Drawing.Size(1200, 544);
            this.panelContent.TabIndex = 2;

            // panelRevenue
            this.panelRevenue.BackColor = System.Drawing.Color.White;
            this.panelRevenue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelRevenue.Controls.Add(this.iconRevenue);
            this.panelRevenue.Controls.Add(this.lblRevenueTitle);
            this.panelRevenue.Controls.Add(this.lblRevenue);
            this.panelRevenue.Location = new System.Drawing.Point(30, 40);
            this.panelRevenue.Name = "panelRevenue";
            this.panelRevenue.Size = new System.Drawing.Size(360, 160);
            this.panelRevenue.TabIndex = 0;

            // iconRevenue
            this.iconRevenue.Font = new System.Drawing.Font("Segoe UI", 36F);
            this.iconRevenue.Location = new System.Drawing.Point(20, 15);
            this.iconRevenue.Name = "iconRevenue";
            this.iconRevenue.Size = new System.Drawing.Size(70, 70);
            this.iconRevenue.TabIndex = 0;
            this.iconRevenue.Text = "💰";
            this.iconRevenue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblRevenueTitle
            this.lblRevenueTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblRevenueTitle.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.lblRevenueTitle.Location = new System.Drawing.Point(100, 25);
            this.lblRevenueTitle.Name = "lblRevenueTitle";
            this.lblRevenueTitle.Size = new System.Drawing.Size(240, 25);
            this.lblRevenueTitle.TabIndex = 1;
            this.lblRevenueTitle.Text = "Doanh thu hôm nay";
            this.lblRevenueTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // lblRevenue
            this.lblRevenue.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblRevenue.ForeColor = System.Drawing.Color.FromArgb(46, 204, 113);
            this.lblRevenue.Location = new System.Drawing.Point(100, 60);
            this.lblRevenue.Name = "lblRevenue";
            this.lblRevenue.Size = new System.Drawing.Size(240, 80);
            this.lblRevenue.TabIndex = 2;
            this.lblRevenue.Text = "0 VNĐ";
            this.lblRevenue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // panelTables
            this.panelTables.BackColor = System.Drawing.Color.White;
            this.panelTables.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelTables.Controls.Add(this.iconTables);
            this.panelTables.Controls.Add(this.lblTablesTitle);
            this.panelTables.Controls.Add(this.lblTablesOccupied);
            this.panelTables.Location = new System.Drawing.Point(420, 40);
            this.panelTables.Name = "panelTables";
            this.panelTables.Size = new System.Drawing.Size(360, 160);
            this.panelTables.TabIndex = 1;

            // iconTables
            this.iconTables.Font = new System.Drawing.Font("Segoe UI", 36F);
            this.iconTables.Location = new System.Drawing.Point(20, 15);
            this.iconTables.Name = "iconTables";
            this.iconTables.Size = new System.Drawing.Size(70, 70);
            this.iconTables.TabIndex = 0;
            this.iconTables.Text = "🪑";
            this.iconTables.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblTablesTitle
            this.lblTablesTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblTablesTitle.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.lblTablesTitle.Location = new System.Drawing.Point(100, 25);
            this.lblTablesTitle.Name = "lblTablesTitle";
            this.lblTablesTitle.Size = new System.Drawing.Size(240, 25);
            this.lblTablesTitle.TabIndex = 1;
            this.lblTablesTitle.Text = "Bàn đang phục vụ";
            this.lblTablesTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // lblTablesOccupied
            this.lblTablesOccupied.Font = new System.Drawing.Font("Segoe UI", 40F, System.Drawing.FontStyle.Bold);
            this.lblTablesOccupied.ForeColor = System.Drawing.Color.FromArgb(241, 148, 138);
            this.lblTablesOccupied.Location = new System.Drawing.Point(100, 50);
            this.lblTablesOccupied.Name = "lblTablesOccupied";
            this.lblTablesOccupied.Size = new System.Drawing.Size(240, 90);
            this.lblTablesOccupied.TabIndex = 2;
            this.lblTablesOccupied.Text = "0";
            this.lblTablesOccupied.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // panelBills
            this.panelBills.BackColor = System.Drawing.Color.White;
            this.panelBills.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelBills.Controls.Add(this.iconBills);
            this.panelBills.Controls.Add(this.lblBillsTitle);
            this.panelBills.Controls.Add(this.lblTotalBills);
            this.panelBills.Location = new System.Drawing.Point(810, 40);
            this.panelBills.Name = "panelBills";
            this.panelBills.Size = new System.Drawing.Size(360, 160);
            this.panelBills.TabIndex = 2;

            // iconBills
            this.iconBills.Font = new System.Drawing.Font("Segoe UI", 36F);
            this.iconBills.Location = new System.Drawing.Point(20, 15);
            this.iconBills.Name = "iconBills";
            this.iconBills.Size = new System.Drawing.Size(70, 70);
            this.iconBills.TabIndex = 0;
            this.iconBills.Text = "📄";
            this.iconBills.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // lblBillsTitle
            this.lblBillsTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblBillsTitle.ForeColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.lblBillsTitle.Location = new System.Drawing.Point(100, 25);
            this.lblBillsTitle.Name = "lblBillsTitle";
            this.lblBillsTitle.Size = new System.Drawing.Size(240, 25);
            this.lblBillsTitle.TabIndex = 1;
            this.lblBillsTitle.Text = "Hóa đơn hôm nay";
            this.lblBillsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // lblTotalBills
            this.lblTotalBills.Font = new System.Drawing.Font("Segoe UI", 40F, System.Drawing.FontStyle.Bold);
            this.lblTotalBills.ForeColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.lblTotalBills.Location = new System.Drawing.Point(100, 50);
            this.lblTotalBills.Name = "lblTotalBills";
            this.lblTotalBills.Size = new System.Drawing.Size(240, 90);
            this.lblTotalBills.TabIndex = 2;
            this.lblTotalBills.Text = "0";
            this.lblTotalBills.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // timerClock
            this.timerClock.Tick += new System.EventHandler(this.timerClock_Tick);

            // frmTrangChu
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 650);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.menuStrip);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip;
            this.Name = "frmTrangChu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmTrangChu_Load);

            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelContent.ResumeLayout(false);
            this.panelRevenue.ResumeLayout(false);
            this.panelTables.ResumeLayout(false);
            this.panelBills.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}