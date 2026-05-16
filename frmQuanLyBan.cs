using System;
using System.Linq;
using System.Windows.Forms;

namespace CoffeeManager
{
    public partial class frmQuanLyBan : Form
    {
        DataContext db = new DataContext();
        bool AddNew = false;
        public frmQuanLyBan()
        {
            InitializeComponent();
        }
        private void frmQuanLyBan_Load(object sender, EventArgs e)
        {
            dgvData.AutoGenerateColumns = false;
            LoadGridData();
        }
        private void setControl(bool check)
        {
            txtID.Enabled = false;
            txtName.Enabled = check;
            cbbStatus.Enabled = check;
            btnSave.Enabled = check;
            btnCancel.Enabled = check;
            btnAdd.Enabled = !check;
            btnEdit.Enabled = !check;
            btnDelete.Enabled = !check;
        }
        private void LoadGridData()
        {
            dgvData.DataSource = db.Bans.ToList();
            setControl(false);
        }
        private void dgvData_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvData.Rows[e.RowIndex];
            txtID.Text = row.Cells["colMaBan"].Value.ToString();
            txtName.Text = row.Cells["colTenBan"].Value.ToString();
            cbbStatus.Text = row.Cells["colTrangThai"].Value.ToString();
        }
        private void btnAdd_Click(object sender, EventArgs e) { AddNew = true; setControl(true); txtID.Clear(); txtName.Clear(); cbbStatus.SelectedIndex = 0; txtName.Focus(); }
        private void btnEdit_Click(object sender, EventArgs e) { AddNew = false; setControl(true); txtName.Focus(); }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            setControl(false);
            if (dgvData.CurrentRow != null)
                dgvData_CellEnter(null, new DataGridViewCellEventArgs(0, dgvData.CurrentRow.Index));
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvData.CurrentRow == null) return;
            if (MessageBox.Show("Xóa bàn này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int id = (int)dgvData.CurrentRow.Cells["colMaBan"].Value;
                var ban = db.Bans.Find(id);
                if (ban != null) { db.Bans.Remove(ban); db.SaveChanges(); LoadGridData(); }
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text)) { MessageBox.Show("Tên bàn không được để trống!"); return; }
            if (AddNew) { Ban ban = new Ban { TenBan = txtName.Text, TrangThai = cbbStatus.Text }; db.Bans.Add(ban); }
            else
            {
                int id = int.Parse(txtID.Text);
                var ban = db.Bans.Find(id);
                if (ban != null) { ban.TenBan = txtName.Text; ban.TrangThai = cbbStatus.Text; }
            }
            db.SaveChanges(); LoadGridData();
        }
        private void btnExit_Click(object sender, EventArgs e) { Close(); }
    }
}