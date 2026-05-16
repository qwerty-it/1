using System;
using System.Linq;
using System.Windows.Forms;

namespace CoffeeManager
{
    public partial class frmDanhMuc : Form
    {
        private bool AddNew = false;

        public frmDanhMuc()
        {
            InitializeComponent();
        }

        private void frmDanhMuc_Load(object sender, EventArgs e)
        {
            dgvData.AutoGenerateColumns = false;
            LoadGridData();
        }

        private void SetControl(bool check)
        {
            txtID.Enabled = false;
            txtName.Enabled = check;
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
                    dgvData.DataSource = db.DanhMucs.OrderBy(d => d.MaDM).ToList();
                }
                SetControl(false);
                txtID.Clear();
                txtName.Clear();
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
            txtID.Text = row.Cells["colMaDM"].Value?.ToString() ?? "";
            txtName.Text = row.Cells["colTenDanhMuc"].Value?.ToString() ?? "";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddNew = true;
            SetControl(true);
            txtID.Clear();
            txtName.Clear();
            txtName.Focus();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text))
            {
                MessageBox.Show("Vui lòng chọn danh mục cần sửa!", "Thông báo",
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
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvData.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn danh mục cần xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa danh mục này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                int id = Convert.ToInt32(dgvData.CurrentRow.Cells["colMaDM"].Value);
                using (var db = new DataContext())
                {
                    var dm = db.DanhMucs.Find(id);
                    if (dm == null) return;

                    // Kiểm tra ràng buộc: danh mục đã có món thì không xóa
                    bool hasMon = db.Mons.Any(m => m.MaDM == id);
                    if (hasMon)
                    {
                        MessageBox.Show("Danh mục này đã có món, không thể xóa!", "Thông báo",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    db.DanhMucs.Remove(dm);
                    db.SaveChanges();
                    LoadGridData();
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
            string tenDanhMuc = txtName.Text.Trim();
            if (string.IsNullOrWhiteSpace(tenDanhMuc))
            {
                MessageBox.Show("Tên danh mục không được để trống!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            try
            {
                using (var db = new DataContext())
                {
                    if (AddNew)
                    {
                        // Kiểm tra trùng tên
                        if (db.DanhMucs.Any(d => d.TenDanhMuc == tenDanhMuc))
                        {
                            MessageBox.Show("Tên danh mục đã tồn tại!", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtName.Focus();
                            return;
                        }

                        db.DanhMucs.Add(new DanhMuc { TenDanhMuc = tenDanhMuc });
                    }
                    else
                    {
                        int id = int.Parse(txtID.Text);
                        var dm = db.DanhMucs.Find(id);
                        if (dm != null)
                        {
                            // Kiểm tra trùng tên (trừ chính nó)
                            if (db.DanhMucs.Any(d => d.TenDanhMuc == tenDanhMuc && d.MaDM != id))
                            {
                                MessageBox.Show("Tên danh mục đã tồn tại!", "Thông báo",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                txtName.Focus();
                                return;
                            }
                            dm.TenDanhMuc = tenDanhMuc;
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