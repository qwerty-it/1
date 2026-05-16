using System;
using System.Linq;
using System.Windows.Forms;

namespace CoffeeManager
{
    public partial class frmThanhToan : Form
    {
        DataContext db = new DataContext();
        int currentHDID = 0;
        public frmThanhToan()
        {
            InitializeComponent();
        }
        private void frmThanhToan_Load(object sender, EventArgs e)
        {
            dgvDetails.AutoGenerateColumns = false;
            cbbBill.DataSource = db.HoaDons.Where(h => h.TrangThai == "Chưa thanh toán").Select(h => new { h.MaHD, Display = "Bàn " + h.Ban.TenBan + " - " + h.TongTien.ToString("N0") + " VNĐ" }).ToList();
            cbbBill.DisplayMember = "Display";
            cbbBill.ValueMember = "MaHD";
        }
        private void cbbBill_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbBill.SelectedValue is int maHD)
            {
                currentHDID = maHD;
                var hd = db.HoaDons.Find(maHD);
                if (hd != null)
                {
                    dgvDetails.DataSource = db.ChiTietHoaDons.Where(c => c.MaHD == maHD).Select(c => new { c.Mon.TenMon, c.SoLuong, c.DonGia, c.ThanhTien }).ToList();
                    lblTotal.Text = hd.ThanhTien.ToString("N0") + " VNĐ";
                }
            }
        }
        private void btnApplyKM_Click(object sender, EventArgs e)
        {
            string code = txtKhuyenMai.Text.Trim();
            if (string.IsNullOrEmpty(code)) return;
            var km = db.KhuyenMais.FirstOrDefault(k => k.TenKhuyenMai == code && k.TrangThai == true && k.NgayBatDau <= DateTime.Now && k.NgayKetThuc >= DateTime.Now);
            if (km == null) { MessageBox.Show("Khuyến mãi không hợp lệ!"); return; }
            var hd = db.HoaDons.Find(currentHDID);
            if (hd == null) return;
            double giamGia = hd.TongTien * km.PhanTramGiam / 100;
            hd.MaKM = km.MaKM;
            hd.GiamGia = giamGia;
            hd.ThanhTien = hd.TongTien - giamGia;
            db.SaveChanges();
            cbbBill_SelectedIndexChanged(null, null);
            MessageBox.Show("Áp dụng khuyến mãi thành công!");
        }
        private void btnPayment_Click(object sender, EventArgs e)
        {
            var hd = db.HoaDons.Find(currentHDID);
            if (hd == null) return;
            hd.TrangThai = "Đã thanh toán";
            var ban = db.Bans.Find(hd.MaBan);
            if (ban != null) ban.TrangThai = "Trống";
            db.SaveChanges();
            MessageBox.Show("Thanh toán thành công!");
            frmThanhToan_Load(null, null);
        }
        private void btnPrint_Click(object sender, EventArgs e)
        {
            printDialog1.Document = printDocument1;
            if (printDialog1.ShowDialog() == DialogResult.OK) printDocument1.Print();
        }
        private void printDocument_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            var hd = db.HoaDons.Find(currentHDID);
            var details = db.ChiTietHoaDons.Where(c => c.MaHD == currentHDID).Select(c => new { c.Mon.TenMon, c.SoLuong, c.DonGia, c.ThanhTien }).ToList();
            var font = new System.Drawing.Font("Arial", 12);
            float y = 10;
            e.Graphics.DrawString("HÓA ĐƠN", new System.Drawing.Font("Arial", 16, System.Drawing.FontStyle.Bold), System.Drawing.Brushes.Black, 200, y);
            y += 30;
            e.Graphics.DrawString("Bàn: " + hd.Ban.TenBan, font, System.Drawing.Brushes.Black, 10, y);
            y += 20;
            e.Graphics.DrawString("Ngày: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm"), font, System.Drawing.Brushes.Black, 10, y);
            y += 20;
            e.Graphics.DrawString("---------------------------------------------", font, System.Drawing.Brushes.Black, 10, y);
            y += 20;
            foreach (var item in details)
            {
                string line = string.Format("{0,-20} {1,5} x {2,10:N0} = {3,10:N0}", item.TenMon, item.SoLuong, item.DonGia, item.ThanhTien);
                e.Graphics.DrawString(line, font, System.Drawing.Brushes.Black, 10, y);
                y += 20;
            }
            y += 10;
            e.Graphics.DrawString("---------------------------------------------", font, System.Drawing.Brushes.Black, 10, y);
            y += 20;
            e.Graphics.DrawString("Tổng tiền: " + hd.ThanhTien.ToString("N0") + " VNĐ", new System.Drawing.Font("Arial", 14, System.Drawing.FontStyle.Bold), System.Drawing.Brushes.Black, 10, y);
        }
        private void btnExit_Click(object sender, EventArgs e) { Close(); }
    }
}