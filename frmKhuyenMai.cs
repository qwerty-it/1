using System;
using System.Linq;
using System.Windows.Forms;

namespace CoffeeManager
{
    public partial class frmKhuyenMai : Form
    {
        private bool AddNew = false;

        public frmKhuyenMai()
        {
            InitializeComponent();
        }

        private void frmKhuyenMai_Load(object sender, EventArgs e)
        {
            dgvData.AutoGenerateColumns = false;
            LoadGridData();
        }

        private void SetControl(bool check)
        {
            txtID.Enabled = false;
            txtCode.Enabled = check;
            numPercent.Enabled = check;
            numMaxDiscount.Enabled = check;
            numAmount.Enabled = check;
            dtpExpired.Enabled = check;
            chkStatus.Enabled = check;
            btnSave.Enabled = check;
            btnCancel.Enabled = check;
            btnAdd.Enabled = !check;
            btnEdit.Enabled = !check;
            btnDelete.Enabled = !check;
        }

        private void LoadGridData()
        {
            try
            {
                using (var db = new DataContext())
                {
                    dgvData.DataSource = db.KhuyenMais.OrderBy(k => k.MaKM).ToList();
                }
                SetControl(false);
                txtID.Clear();
                txtCode.Clear();
                numPercent.Value = 0;
                numMaxDiscount.Value = 0;
                numAmount.Value = 0;
                dtpExpired.Value = DateTime.Now.AddMonths(1);
                chkStatus.Checked = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải dữ liệu: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvData_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvData.Rows.Count == 0) return;
            var row = dgvData.Rows[e.RowIndex];
            txtID.Text = row.Cells["colMaKM"].Value?.ToString() ?? "";
            txtCode.Text = row.Cells["colTenKM"].Value?.ToString() ?? "";
            numPercent.Value = Convert.ToDecimal(row.Cells["colPhanTram"].Value ?? 0);
            numMaxDiscount.Value = Convert.ToDecimal(row.Cells["colMaxDiscount"].Value ?? 0);
            numAmount.Value = Convert.ToDecimal(row.Cells["colSoTienToiThieu"]?.Value ?? 0); // Thêm cột nếu có, tạm dùng 0
            dtpExpired.Value = Convert.ToDateTime(row.Cells["colNgayKetThuc"].Value ?? DateTime.Now);
            chkStatus.Checked = Convert.ToBoolean(row.Cells["colTrangThai"].Value ?? false);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddNew = true;
            SetControl(true);
            txtID.Clear();
            txtCode.Clear();
            numPercent.Value = 10;
            numMaxDiscount.Value = 100000;
            numAmount.Value = 0;
            dtpExpired.Value = DateTime.Now.AddMonths(1);
            chkStatus.Checked = true;
            txtCode.Focus();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text))
            {
                MessageBox.Show("Vui lòng chọn khuyến mãi cần sửa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            AddNew = false;
            SetControl(true);
            txtCode.Focus();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            SetControl(false);
            if (dgvData.CurrentRow != null)
                dgvData_CellEnter(null, new DataGridViewCellEventArgs(0, dgvData.CurrentRow.Index));
            else
            {
                txtID.Clear();
                txtCode.Clear();
                numPercent.Value = 0;
                numMaxDiscount.Value = 0;
                numAmount.Value = 0;
                dtpExpired.Value = DateTime.Now.AddMonths(1);
                chkStatus.Checked = true;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvData.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn khuyến mãi cần xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa khuyến mãi này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                int id = Convert.ToInt32(dgvData.CurrentRow.Cells["colMaKM"].Value);
                using (var db = new DataContext())
                {
                    var km = db.KhuyenMais.Find(id);
                    if (km != null)
                    {
                        db.KhuyenMais.Remove(km);
                        db.SaveChanges();
                        LoadGridData();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xóa: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string tenKM = txtCode.Text.Trim();
            double phanTram = (double)numPercent.Value;
            double soTienToiDa = (double)numMaxDiscount.Value;
            DateTime ngayKetThuc = dtpExpired.Value.Date;
            bool trangThai = chkStatus.Checked;

            if (string.IsNullOrWhiteSpace(tenKM))
            {
                MessageBox.Show("Tên khuyến mãi không được để trống!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCode.Focus();
                return;
            }

            if (phanTram <= 0 || phanTram > 100)
            {
                MessageBox.Show("Phần trăm giảm phải từ 1 đến 100!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numPercent.Focus();
                return;
            }

            if (soTienToiDa < 0)
            {
                MessageBox.Show("Số tiền giảm tối đa không hợp lệ!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numMaxDiscount.Focus();
                return;
            }

            if (ngayKetThuc <= DateTime.Now.Date)
            {
                MessageBox.Show("Ngày kết thúc phải sau ngày hiện tại!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtpExpired.Focus();
                return;
            }

            try
            {
                using (var db = new DataContext())
                {
                    if (AddNew)
                    {
                        // Kiểm tra trùng tên
                        if (db.KhuyenMais.Any(k => k.TenKhuyenMai == tenKM))
                        {
                            MessageBox.Show("Tên khuyến mãi đã tồn tại!", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtCode.Focus();
                            return;
                        }

                        var km = new KhuyenMai
                        {
                            TenKhuyenMai = tenKM,
                            PhanTramGiam = phanTram,
                            SoTienToiDa = soTienToiDa,
                            NgayBatDau = DateTime.Now,
                            NgayKetThuc = ngayKetThuc,
                            TrangThai = trangThai
                        };
                        db.KhuyenMais.Add(km);
                    }
                    else
                    {
                        int id = int.Parse(txtID.Text);
                        var km = db.KhuyenMais.Find(id);
                        if (km != null)
                        {
                            // Kiểm tra trùng tên (trừ chính nó)
                            if (db.KhuyenMais.Any(k => k.TenKhuyenMai == tenKM && k.MaKM != id))
                            {
                                MessageBox.Show("Tên khuyến mãi đã tồn tại!", "Thông báo",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                txtCode.Focus();
                                return;
                            }
                            km.TenKhuyenMai = tenKM;
                            km.PhanTramGiam = phanTram;
                            km.SoTienToiDa = soTienToiDa;
                            km.NgayKetThuc = ngayKetThuc;
                            km.TrangThai = trangThai;
                        }
                    }
                    db.SaveChanges();
                }
                LoadGridData();
                MessageBox.Show("Lưu thành công!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi lưu: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}