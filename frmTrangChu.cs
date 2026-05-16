using System;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;

namespace CoffeeManager
{
    public partial class frmTrangChu : Form
    {
        private string currentUser;
        private int userType;

        public frmTrangChu(string username, int type)
        {
            InitializeComponent();
            currentUser = username;
            userType = type;
            this.Text = "Coffee Manager - " + currentUser;

            // Thêm khởi tạo UI
            SetupUI();
        }

        public frmTrangChu()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            // Cập nhật lời chào
            lblWelcome.Text = $"Chào mừng, {currentUser ?? "Admin"}!";

            // Khởi tạo đồng hồ
            timerClock.Interval = 1000;
            timerClock.Enabled = true;
            timerClock_Tick(null, null);

            // Phân quyền
            SetPermissionsByUserType();
        }

        private void SetPermissionsByUserType()
        {
            switch (userType)
            {
                case 2: // Manager
                    mnTaiKhoan.Visible = false;
                    mnNhanVien.Visible = false;
                    break;
                case 3: // Staff
                    mnTaiKhoan.Visible = false;
                    mnNhanVien.Visible = false;
                    mnKho.Visible = false;
                    mnKhuyenMai.Visible = false;
                    mnThongKe.Visible = false;
                    mnDanhMuc.Visible = false;
                    mnQuanLyMon.Visible = false;
                    mnQuanLyBan.Visible = false;
                    break;
            }
        }

        private void frmTrangChu_Load(object sender, EventArgs e)
        {
            using (var db = new DataContext())
            {
                var today = DateTime.Now.Date;
                var tomorrow = today.AddDays(1);
                var billsToday = db.HoaDons.Where(h => h.TrangThai == "Đã thanh toán" && h.NgayLap >= today && h.NgayLap < tomorrow);
                decimal revenue = billsToday.Sum(h => (decimal?)h.ThanhTien) ?? 0m;
                int tablesOccupied = db.Bans.Count(b => b.TrangThai == "Đang phục vụ");
                int totalBills = billsToday.Count();
                lblRevenue.Text = revenue.ToString("N0") + " VNĐ";
                lblTablesOccupied.Text = tablesOccupied.ToString();
                lblTotalBills.Text = totalBills.ToString();
            }
        }

        private void timerClock_Tick(object sender, EventArgs e)
        {
            lblDateTime.Text = DateTime.Now.ToString("dddd, dd/MM/yyyy HH:mm:ss");
        }

        private void mnDangXuat_Click(object sender, EventArgs e) { new frmDangNhap().Show(); this.Close(); }
        private void mnDanhMuc_Click(object sender, EventArgs e) { frmDanhMuc f = new frmDanhMuc(); f.MdiParent = this; f.Show(); }
        private void mnQuanLyMon_Click(object sender, EventArgs e) { frmQuanLyMon f = new frmQuanLyMon(); f.MdiParent = this; f.Show(); }
        private void mnQuanLyBan_Click(object sender, EventArgs e) { frmQuanLyBan f = new frmQuanLyBan(); f.MdiParent = this; f.Show(); }
        private void mnNhanVien_Click(object sender, EventArgs e) { frmNhanVien f = new frmNhanVien(); f.MdiParent = this; f.Show(); }
        private void mnKho_Click(object sender, EventArgs e) { frmKho f = new frmKho(); f.MdiParent = this; f.Show(); }
        private void mnKhuyenMai_Click(object sender, EventArgs e) { frmKhuyenMai f = new frmKhuyenMai(); f.MdiParent = this; f.Show(); }
        private void mnGoiMon_Click(object sender, EventArgs e) { frmGoiMon f = new frmGoiMon(currentUser); f.MdiParent = this; f.Show(); }
        private void mnThanhToan_Click(object sender, EventArgs e) { frmThanhToan f = new frmThanhToan(); f.MdiParent = this; f.Show(); }
        private void mnTaiKhoan_Click(object sender, EventArgs e) { frmTaiKhoan f = new frmTaiKhoan(); f.MdiParent = this; f.Show(); }
        private void mnThongKe_Click(object sender, EventArgs e) { frmThongKe f = new frmThongKe(); f.MdiParent = this; f.Show(); }
    }
}