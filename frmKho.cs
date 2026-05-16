using System;
using System.Linq;
using System.Windows.Forms;

namespace CoffeeManager
{
    public partial class frmKho : Form
    {
        private bool AddNew = false;

        public frmKho()
        {
            InitializeComponent();
        }

        private void frmKho_Load(object sender, EventArgs e)
        {
            dgvData.AutoGenerateColumns = false;
            LoadGridData();
        }

        private void SetControl(bool check)
        {
            txtID.Enabled = false;
            txtName.Enabled = check;
            txtUnit.Enabled = check;
            numQuantity.Enabled = check;
            numMinQuantity.Enabled = check;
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
                    var data = db.NguyenLieus.Select(n => new
                    {
                        n.MaNL,
                        n.TenNguyenLieu,
                        n.DonViTinh,
                        n.SoLuongTon,
                        NgayCapNhat = DateTime.Now.ToString("dd/MM/yyyy HH:mm")
                    }).ToList();
                    dgvData.DataSource = data;
                }
                SetControl(false);
                txtID.Clear();
                txtName.Clear();
                txtUnit.Clear();
                numQuantity.Value = 0;
                numMinQuantity.Value = 0;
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
            txtID.Text = row.Cells["colMaNL"].Value?.ToString() ?? "";
            txtName.Text = row.Cells["colTenNL"].Value?.ToString() ?? "";
            txtUnit.Text = row.Cells["colDonVi"].Value?.ToString() ?? "";
            numQuantity.Value = Convert.ToDecimal(row.Cells["colSoLuongTon"].Value ?? 0);
            // Lưu ý: Cột tồn tối thiểu không có trong bảng, tạm thời lấy từ tồn kho (có thể thay bằng giá trị riêng)
            numMinQuantity.Value = Convert.ToDecimal(row.Cells["colSoLuongTon"].Value ?? 0);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddNew = true;
            SetControl(true);
            txtID.Clear();
            txtName.Clear();
            txtUnit.Clear();
            numQuantity.Value = 0;
            numMinQuantity.Value = 0;
            txtName.Focus();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text))
            {
                MessageBox.Show("Vui lòng chọn nguyên liệu cần sửa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            AddNew = false;
            SetControl(true);
            txtName.Focus();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            SetControl(false);
            if (dgvData.CurrentRow != null)
                dgvData_CellEnter(null, new DataGridViewCellEventArgs(0, dgvData.CurrentRow.Index));
            else
            {
                txtID.Clear();
                txtName.Clear();
                txtUnit.Clear();
                numQuantity.Value = 0;
                numMinQuantity.Value = 0;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvData.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn nguyên liệu cần xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa nguyên liệu này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                int id = Convert.ToInt32(dgvData.CurrentRow.Cells["colMaNL"].Value);
                using (var db = new DataContext())
                {
                    var nl = db.NguyenLieus.Find(id);
                    if (nl != null)
                    {
                        // Kiểm tra ràng buộc: nguyên liệu đã được dùng trong món?
                        bool usedInMon = db.MonNguyenLieus.Any(m => m.MaNL == id);
                        if (usedInMon)
                        {
                            MessageBox.Show("Nguyên liệu này đang được sử dụng trong món ăn, không thể xóa!",
                                "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        db.NguyenLieus.Remove(nl);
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
            string tenNL = txtName.Text.Trim();
            string donVi = txtUnit.Text.Trim();
            double soLuong = (double)numQuantity.Value;

            if (string.IsNullOrWhiteSpace(tenNL))
            {
                MessageBox.Show("Tên nguyên liệu không được để trống!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(donVi))
            {
                MessageBox.Show("Đơn vị tính không được để trống!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUnit.Focus();
                return;
            }

            try
            {
                using (var db = new DataContext())
                {
                    if (AddNew)
                    {
                        // Kiểm tra trùng tên
                        if (db.NguyenLieus.Any(n => n.TenNguyenLieu == tenNL))
                        {
                            MessageBox.Show("Tên nguyên liệu đã tồn tại!", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtName.Focus();
                            return;
                        }

                        db.NguyenLieus.Add(new NguyenLieu
                        {
                            TenNguyenLieu = tenNL,
                            DonViTinh = donVi,
                            SoLuongTon = soLuong
                        });
                    }
                    else
                    {
                        int id = int.Parse(txtID.Text);
                        var nl = db.NguyenLieus.Find(id);
                        if (nl != null)
                        {
                            // Kiểm tra trùng tên (trừ chính nó)
                            if (db.NguyenLieus.Any(n => n.TenNguyenLieu == tenNL && n.MaNL != id))
                            {
                                MessageBox.Show("Tên nguyên liệu đã tồn tại!", "Thông báo",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                txtName.Focus();
                                return;
                            }
                            nl.TenNguyenLieu = tenNL;
                            nl.DonViTinh = donVi;
                            nl.SoLuongTon = soLuong;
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