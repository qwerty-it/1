using System;
using System.Linq;
using System.Windows.Forms;

namespace CoffeeManager
{
    public partial class frmTaiKhoan : Form
    {
        DataContext db = new DataContext();
        bool AddNew = false;
        public frmTaiKhoan()
        {
            InitializeComponent();
        }
        private void frmTaiKhoan_Load(object sender, EventArgs e)
        {
            dgvData.AutoGenerateColumns = false;
            cbbType.DisplayMember = "TenQuyen";
            cbbType.ValueMember = "MaQuyen";
            LoadGridData();
        }
        private void setControl(bool check)
        {
            txtUsername.Enabled = check;
            txtPassword.Enabled = check;
            cbbType.Enabled = check;
            chkStatus.Enabled = check;
            btnSave.Enabled = check;
            btnCancel.Enabled = check;
            btnAdd.Enabled = !check;
            btnEdit.Enabled = !check;
            btnDelete.Enabled = !check;
        }
        private void LoadGridData()
        {
            dgvData.DataSource = db.TaiKhoans.Select(t => new { t.TenDangNhap, t.MatKhau, TenQuyen = t.Quyen.TenQuyen, TrangThai = t.TrangThai == true ? "Mở" : "Khóa" }).ToList();
            setControl(false);
        }
        private void dgvData_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvData.Rows[e.RowIndex];
            txtUsername.Text = row.Cells["colTenDangNhap"].Value.ToString();
            txtPassword.Text = row.Cells["colMatKhau"].Value.ToString();
            cbbType.Text = row.Cells["colQuyen"].Value.ToString();
            chkStatus.Checked = row.Cells["colTrangThai"].Value.ToString() == "Mở";
        }
        private void btnAdd_Click(object sender, EventArgs e) { AddNew = true; setControl(true); txtUsername.Clear(); txtPassword.Clear(); cbbType.SelectedIndex = 0; chkStatus.Checked = true; txtUsername.Focus(); }
        private void btnEdit_Click(object sender, EventArgs e) { AddNew = false; setControl(true); txtPassword.Focus(); }
        private void btnCancel_Click(object sender, EventArgs e) { setControl(false); if (dgvData.CurrentRow != null) dgvData_CellEnter(null, new DataGridViewCellEventArgs(0, dgvData.CurrentRow.Index)); }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvData.CurrentRow == null) return;
            if (MessageBox.Show("Xóa tài khoản này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string user = dgvData.CurrentRow.Cells["colTenDangNhap"].Value.ToString();
                var tk = db.TaiKhoans.Find(user);
                if (tk != null) { db.TaiKhoans.Remove(tk); db.SaveChanges(); LoadGridData(); }
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text)) { MessageBox.Show("Thông tin không được để trống!"); return; }
            if (AddNew)
            {
                if (db.TaiKhoans.Any(t => t.TenDangNhap == txtUsername.Text)) { MessageBox.Show("Tên đăng nhập đã tồn tại!"); return; }
                TaiKhoan tk = new TaiKhoan { TenDangNhap = txtUsername.Text, MatKhau = txtPassword.Text, MaQuyen = (int)cbbType.SelectedValue, TrangThai = chkStatus.Checked };
                db.TaiKhoans.Add(tk);
            }
            else
            {
                string user = dgvData.CurrentRow.Cells["colTenDangNhap"].Value.ToString();
                var tk = db.TaiKhoans.Find(user);
                if (tk != null) { tk.MatKhau = txtPassword.Text; tk.MaQuyen = (int)cbbType.SelectedValue; tk.TrangThai = chkStatus.Checked; }
            }
            db.SaveChanges(); LoadGridData();
        }
        private void btnExit_Click(object sender, EventArgs e) { Close(); }
    }
}