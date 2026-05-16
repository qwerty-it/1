using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace CoffeeManager
{
    public partial class frmGoiMon : Form
    {
        private string currentUser;
        private int? currentTableID = null;
        private int? currentHDID = null;
        private List<CartItem> cart = new List<CartItem>();

        private class CartItem
        {
            public int MaMon { get; set; }
            public string TenMon { get; set; }
            public double DonGia { get; set; }
            public int SoLuong { get; set; }
        }

        public frmGoiMon(string username)
        {
            InitializeComponent();
            currentUser = username;
        }

        private void frmGoiMon_Load(object sender, EventArgs e)
        {
            dgvCart.AutoGenerateColumns = false;
            LoadTables();
            LoadCategories();
        }

        private void LoadTables()
        {
            try
            {
                using (var db = new DataContext())
                {
                    cbbTable.DataSource = db.Bans.ToList();
                    cbbTable.DisplayMember = "TenBan";
                    cbbTable.ValueMember = "MaBan";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh sách bàn: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadCategories()
        {
            try
            {
                using (var db = new DataContext())
                {
                    cbbCategory.DataSource = db.DanhMucs.ToList();
                    cbbCategory.DisplayMember = "TenDanhMuc";
                    cbbCategory.ValueMember = "MaDM";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh mục: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cbbTable_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbTable.SelectedValue is int tableId)
            {
                currentTableID = tableId;
                LoadCartFromDatabase();
                RefreshCartGrid();
            }
        }

        private void LoadCartFromDatabase()
        {
            try
            {
                using (var db = new DataContext())
                {
                    var hd = db.HoaDons.FirstOrDefault(h => h.MaBan == currentTableID && h.TrangThai == "Chưa thanh toán");
                    if (hd != null)
                    {
                        currentHDID = hd.MaHD;
                        cart = db.ChiTietHoaDons.Where(c => c.MaHD == hd.MaHD).Select(c => new CartItem
                        {
                            MaMon = c.MaMon,
                            TenMon = c.Mon.TenMon,
                            DonGia = c.DonGia,
                            SoLuong = c.SoLuong
                        }).ToList();
                    }
                    else
                    {
                        currentHDID = null;
                        cart.Clear();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải giỏ hàng: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                cart.Clear();
            }
        }

        private void cbbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbbCategory.SelectedValue is int maDM)
            {
                try
                {
                    using (var db = new DataContext())
                    {
                        var foods = db.Mons.Where(m => m.MaDM == maDM && m.TrangThai == true).ToList();
                        cbbFood.DataSource = foods;
                        cbbFood.DisplayMember = "TenMon";
                        cbbFood.ValueMember = "MaMon";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi tải món: {ex.Message}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnAddFood_Click(object sender, EventArgs e)
        {
            if (cbbFood.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn món cần thêm!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (currentTableID == null)
            {
                MessageBox.Show("Vui lòng chọn bàn trước khi gọi món!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var mon = (Mon)cbbFood.SelectedItem;
            var exist = cart.FirstOrDefault(c => c.MaMon == mon.MaMon);
            if (exist != null)
                exist.SoLuong++;
            else
            {
                cart.Add(new CartItem
                {
                    MaMon = mon.MaMon,
                    TenMon = mon.TenMon,
                    DonGia = mon.DonGia,
                    SoLuong = 1
                });
            }
            RefreshCartGrid();
        }

        private void RefreshCartGrid()
        {
            var displayList = cart.Select(c => new
            {
                c.TenMon,
                c.SoLuong,
                DonGia = c.DonGia.ToString("N0"),
                ThanhTien = (c.SoLuong * c.DonGia).ToString("N0")
            }).ToList();

            dgvCart.DataSource = displayList;
            lblTotal.Text = cart.Sum(c => c.SoLuong * c.DonGia).ToString("N0") + " VNĐ";
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            if (dgvCart.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn món cần xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tenMon = dgvCart.CurrentRow.Cells["colTenMon"].Value.ToString();
            var item = cart.FirstOrDefault(c => c.TenMon == tenMon);
            if (item != null)
            {
                item.SoLuong--;
                if (item.SoLuong <= 0)
                    cart.Remove(item);
                RefreshCartGrid();
            }
        }

        private void btnSaveBill_Click(object sender, EventArgs e)
        {
            if (currentTableID == null)
            {
                MessageBox.Show("Vui lòng chọn bàn!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cart.Count == 0)
            {
                MessageBox.Show("Chưa có món nào được gọi!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var db = new DataContext())
                {
                    var nv = db.NhanViens.FirstOrDefault(n => n.TenDangNhap == currentUser);
                    if (nv == null)
                    {
                        MessageBox.Show("Không tìm thấy thông tin nhân viên!", "Lỗi",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    double tongTien = cart.Sum(c => c.SoLuong * c.DonGia);

                    if (currentHDID == null)
                    {
                        // Tạo hóa đơn mới
                        HoaDon hd = new HoaDon
                        {
                            MaBan = currentTableID.Value,
                            MaNV = nv.MaNV,
                            NgayLap = DateTime.Now,
                            TrangThai = "Chưa thanh toán",
                            TongTien = tongTien,
                            GiamGia = 0,
                            ThanhTien = tongTien
                        };
                        db.HoaDons.Add(hd);
                        db.SaveChanges();
                        currentHDID = hd.MaHD;
                    }
                    else
                    {
                        // Cập nhật hóa đơn cũ
                        var hd = db.HoaDons.Find(currentHDID);
                        if (hd != null)
                        {
                            hd.TongTien = tongTien;
                            hd.ThanhTien = tongTien - hd.GiamGia;
                        }

                        // Xóa chi tiết cũ
                        var oldDetails = db.ChiTietHoaDons.Where(c => c.MaHD == currentHDID).ToList();
                        db.ChiTietHoaDons.RemoveRange(oldDetails);
                    }

                    // Thêm chi tiết mới
                    foreach (var item in cart)
                    {
                        ChiTietHoaDon ct = new ChiTietHoaDon
                        {
                            MaHD = currentHDID.Value,
                            MaMon = item.MaMon,
                            SoLuong = item.SoLuong,
                            DonGia = item.DonGia,
                            ThanhTien = item.SoLuong * item.DonGia
                        };
                        db.ChiTietHoaDons.Add(ct);
                    }

                    // Cập nhật trạng thái bàn
                    var ban = db.Bans.Find(currentTableID);
                    if (ban != null)
                        ban.TrangThai = "Đang phục vụ";

                    db.SaveChanges();
                    MessageBox.Show("Đã lưu hóa đơn tạm thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lưu hóa đơn: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}