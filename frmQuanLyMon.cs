using System;
using System.Linq;
using System.Windows.Forms;

namespace CoffeeManager
{
    public partial class frmQuanLyMon : Form
    {
        DataContext db = new DataContext();
        bool AddNew = false;
        public frmQuanLyMon()
        {
            InitializeComponent();
        }
        private void frmQuanLyMon_Load(object sender, EventArgs e)
        {
            dgvData.AutoGenerateColumns = false;
            cbbCategory.DataSource = db.DanhMucs.ToList();
            cbbCategory.DisplayMember = "TenDanhMuc";
            cbbCategory.ValueMember = "MaDM";
            LoadGridData();
        }
        private void setControl(bool check)
        {
            txtID.Enabled = false;
            txtName.Enabled = check;
            cbbCategory.Enabled = check;
            numPrice.Enabled = check;
            chkStatus.Enabled = check;
            btnSave.Enabled = check;
            btnCancel.Enabled = check;
            btnAdd.Enabled = !check;
            btnEdit.Enabled = !check;
            btnDelete.Enabled = !check;
        }
        private void LoadGridData()
        {
            dgvData.DataSource = db.Mons.Select(m => new { m.MaMon, m.TenMon, TenDanhMuc = m.DanhMuc.TenDanhMuc, m.DonGia, m.TrangThai }).ToList();
            setControl(false);
        }
        private void dgvData_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvData.Rows[e.RowIndex];
            txtID.Text = row.Cells["colMaMon"].Value.ToString();
            txtName.Text = row.Cells["colTenMon"].Value.ToString();
            cbbCategory.Text = row.Cells["colDanhMuc"].Value.ToString();
            numPrice.Value = Convert.ToDecimal(row.Cells["colDonGia"].Value);
            chkStatus.Checked = row.Cells["colTrangThai"].Value != null && (bool)row.Cells["colTrangThai"].Value;
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddNew = true; setControl(true); txtID.Clear(); txtName.Clear(); numPrice.Value = 0;
            cbbCategory.SelectedIndex = 0; chkStatus.Checked = true; txtName.Focus();
        }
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
            if (MessageBox.Show("Xóa món này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int id = (int)dgvData.CurrentRow.Cells["colMaMon"].Value;
                var mon = db.Mons.Find(id);
                if (mon != null) { db.Mons.Remove(mon); db.SaveChanges(); LoadGridData(); }
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text)) { MessageBox.Show("Tên món không được để trống!"); return; }
            if (AddNew)
            {
                Mon mon = new Mon { TenMon = txtName.Text, MaDM = (int)cbbCategory.SelectedValue, DonGia = (double)numPrice.Value, TrangThai = chkStatus.Checked };
                db.Mons.Add(mon);
            }
            else
            {
                int id = int.Parse(txtID.Text);
                var mon = db.Mons.Find(id);
                if (mon != null) { mon.TenMon = txtName.Text; mon.MaDM = (int)cbbCategory.SelectedValue; mon.DonGia = (double)numPrice.Value; mon.TrangThai = chkStatus.Checked; }
            }
            db.SaveChanges(); LoadGridData();
        }
        private void btnExit_Click(object sender, EventArgs e) { Close(); }
    }
}