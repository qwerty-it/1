using System;
using System.Linq;
using System.Windows.Forms;

namespace CoffeeManager
{
    public partial class frmNhanVien : Form
    {
        private bool AddNew = false;

        public frmNhanVien()
        {
            InitializeComponent();
        }

        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            dgvData.AutoGenerateColumns = false;
            LoadComboBoxData();
            LoadGridData();
        }

        private void LoadComboBoxData()
        {
            try
            {
                using (var db = new DataContext())
                {
                    var accounts = db.TaiKhoans.Select(t => t.TenDangNhap).ToList();
                    cbbUsername.DataSource = accounts;
                    // Nếu muốn hiển thị cả giá trị và display member thì dùng:
                    // cbbUsername.DisplayMember = "TenDangNhap";
                    // cbbUsername.ValueMember = "TenDangNhap";
                    // cbbUsername.DataSource = db.TaiKhoans.ToList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải danh sách tài khoản: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetControl(bool check)
        {
            txtID.Enabled = false;
            txtFullName.Enabled = check;
            txtPhone.Enabled = check;
            txtAddress.Enabled = check;
            cbbPosition.Enabled = check;
            txtShift.Enabled = check;
            cbbUsername.Enabled = check;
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
                    var data = db.NhanViens
                        .Select(n => new
                        {
                            n.MaNV,
                            n.HoTen,
                            n.SDT,
                            n.DiaChi,
                            n.ChucVu,
                            TenDangNhap = n.TaiKhoan != null ? n.TaiKhoan.TenDangNhap : ""
                        })
                        .ToList();
                    dgvData.DataSource = data;
                }
                SetControl(false);
                txtID.Clear();
                txtFullName.Clear();
                txtPhone.Clear();
                txtAddress.Clear();
                cbbPosition.SelectedIndex = 0;
                txtShift.Clear();
                cbbUsername.SelectedIndex = -1;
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
            txtID.Text = row.Cells["colMaNV"].Value?.ToString() ?? "";
            txtFullName.Text = row.Cells["colHoTen"].Value?.ToString() ?? "";
            txtPhone.Text = row.Cells["colSDT"].Value?.ToString() ?? "";
            txtAddress.Text = row.Cells["colDiaChi"].Value?.ToString() ?? "";
            cbbPosition.Text = row.Cells["colChucVu"].Value?.ToString() ?? "Nhân viên";
            cbbUsername.Text = row.Cells["colTaiKhoan"].Value?.ToString() ?? "";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddNew = true;
            SetControl(true);
            txtID.Clear();
            txtFullName.Clear();
            txtPhone.Clear();
            txtAddress.Clear();
            cbbPosition.SelectedIndex = 0;
            cbbUsername.SelectedIndex = -1;
            txtFullName.Focus();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text))
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            AddNew = false;
            SetControl(true);
            txtFullName.Focus();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            SetControl(false);
            if (dgvData.CurrentRow != null)
                dgvData_CellEnter(null, new DataGridViewCellEventArgs(0, dgvData.CurrentRow.Index));
            else
            {
                txtID.Clear();
                txtFullName.Clear();
                txtPhone.Clear();
                txtAddress.Clear();
                cbbPosition.SelectedIndex = 0;
                cbbUsername.SelectedIndex = -1;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvData.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa nhân viên này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                int id = Convert.ToInt32(dgvData.CurrentRow.Cells["colMaNV"].Value);
                using (var db = new DataContext())
                {
                    var nv = db.NhanViens.Find(id);
                    if (nv != null)
                    {
                        // Kiểm tra ràng buộc: nếu nhân viên đã tạo hóa đơn thì không xóa
                        bool hasBills = db.HoaDons.Any(h => h.MaNV == id);
                        if (hasBills)
                        {
                            MessageBox.Show("Nhân viên này đã có hóa đơn, không thể xóa!", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        db.NhanViens.Remove(nv);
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
            string hoTen = txtFullName.Text.Trim();
            string sdt = txtPhone.Text.Trim();
            string diaChi = txtAddress.Text.Trim();
            string chucVu = cbbPosition.Text;
            string tenDangNhap = cbbUsername.SelectedItem?.ToString();

            if (string.IsNullOrWhiteSpace(hoTen))
            {
                MessageBox.Show("Họ tên không được để trống!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(sdt))
            {
                MessageBox.Show("Số điện thoại không được để trống!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhone.Focus();
                return;
            }

            try
            {
                using (var db = new DataContext())
                {
                    if (AddNew)
                    {
                        // Kiểm tra số điện thoại đã tồn tại
                        if (db.NhanViens.Any(n => n.SDT == sdt))
                        {
                            MessageBox.Show("Số điện thoại đã được đăng ký cho nhân viên khác!", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtPhone.Focus();
                            return;
                        }

                        var nv = new NhanVien
                        {
                            HoTen = hoTen,
                            SDT = sdt,
                            DiaChi = diaChi,
                            ChucVu = chucVu,
                            TenDangNhap = tenDangNhap
                        };
                        db.NhanViens.Add(nv);
                    }
                    else
                    {
                        int id = int.Parse(txtID.Text);
                        var nv = db.NhanViens.Find(id);
                        if (nv != null)
                        {
                            // Kiểm tra số điện thoại trùng (trừ chính nó)
                            if (db.NhanViens.Any(n => n.SDT == sdt && n.MaNV != id))
                            {
                                MessageBox.Show("Số điện thoại đã được đăng ký cho nhân viên khác!", "Thông báo",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                txtPhone.Focus();
                                return;
                            }
                            nv.HoTen = hoTen;
                            nv.SDT = sdt;
                            nv.DiaChi = diaChi;
                            nv.ChucVu = chucVu;
                            nv.TenDangNhap = tenDangNhap;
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