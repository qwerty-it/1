namespace CoffeeManager
{
    partial class frmKhuyenMai
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvData;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel panelBottom;

        // Labels
        private System.Windows.Forms.Label lblID;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.Label lblPercent;
        private System.Windows.Forms.Label lblMaxDiscount;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.Label lblExpired;
        private System.Windows.Forms.Label lblStatus;

        // Input controls
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.NumericUpDown numPercent;
        private System.Windows.Forms.NumericUpDown numMaxDiscount;
        private System.Windows.Forms.NumericUpDown numAmount;
        private System.Windows.Forms.DateTimePicker dtpExpired;
        private System.Windows.Forms.CheckBox chkStatus;

        // Buttons
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnExit;

        // DataGridView columns
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaKM;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenKM;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPhanTram;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMaxDiscount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNgayBatDau;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNgayKetThuc;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colTrangThai;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.panelBottom = new System.Windows.Forms.Panel();
            this.dgvData = new System.Windows.Forms.DataGridView();

            // Labels
            this.lblID = new System.Windows.Forms.Label();
            this.lblCode = new System.Windows.Forms.Label();
            this.lblPercent = new System.Windows.Forms.Label();
            this.lblMaxDiscount = new System.Windows.Forms.Label();
            this.lblAmount = new System.Windows.Forms.Label();
            this.lblExpired = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();

            // Inputs
            this.txtID = new System.Windows.Forms.TextBox();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.numPercent = new System.Windows.Forms.NumericUpDown();
            this.numMaxDiscount = new System.Windows.Forms.NumericUpDown();
            this.numAmount = new System.Windows.Forms.NumericUpDown();
            this.dtpExpired = new System.Windows.Forms.DateTimePicker();
            this.chkStatus = new System.Windows.Forms.CheckBox();

            // Buttons
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();

            // Columns
            this.colMaKM = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTenKM = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPhanTram = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMaxDiscount = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNgayBatDau = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNgayKetThuc = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTrangThai = new System.Windows.Forms.DataGridViewCheckBoxColumn();

            this.panelTop.SuspendLayout();
            this.panelBottom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPercent)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxDiscount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAmount)).BeginInit();
            this.SuspendLayout();

            // panelTop
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(52, 73, 94);
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(850, 60);
            this.panelTop.TabIndex = 0;

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 14);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(210, 32);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Quản lý khuyến mãi";

            // dgvData
            this.dgvData.AllowUserToAddRows = false;
            this.dgvData.AllowUserToDeleteRows = false;
            this.dgvData.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvData.BackgroundColor = System.Drawing.Color.White;
            this.dgvData.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgvData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvData.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colMaKM, this.colTenKM, this.colPhanTram, this.colMaxDiscount,
                this.colNgayBatDau, this.colNgayKetThuc, this.colTrangThai});
            this.dgvData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvData.Location = new System.Drawing.Point(0, 60);
            this.dgvData.MultiSelect = false;
            this.dgvData.Name = "dgvData";
            this.dgvData.ReadOnly = true;
            this.dgvData.RowHeadersVisible = false;
            this.dgvData.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvData.Size = new System.Drawing.Size(850, 290);
            this.dgvData.TabIndex = 1;
            this.dgvData.CellEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvData_CellEnter);

            // Columns setup
            this.colMaKM.DataPropertyName = "MaKM";
            this.colMaKM.HeaderText = "Mã KM";
            this.colMaKM.Name = "colMaKM";
            this.colMaKM.Width = 80;

            this.colTenKM.DataPropertyName = "TenKhuyenMai";
            this.colTenKM.HeaderText = "Tên khuyến mãi";
            this.colTenKM.Name = "colTenKM";

            this.colPhanTram.DataPropertyName = "PhanTramGiam";
            this.colPhanTram.HeaderText = "% giảm";
            this.colPhanTram.Name = "colPhanTram";
            this.colPhanTram.Width = 80;

            this.colMaxDiscount.DataPropertyName = "SoTienToiDa";
            this.colMaxDiscount.HeaderText = "Tối đa (VNĐ)";
            this.colMaxDiscount.Name = "colMaxDiscount";
            this.colMaxDiscount.Width = 100;

            this.colNgayBatDau.DataPropertyName = "NgayBatDau";
            this.colNgayBatDau.HeaderText = "Ngày bắt đầu";
            this.colNgayBatDau.Name = "colNgayBatDau";
            this.colNgayBatDau.Width = 120;

            this.colNgayKetThuc.DataPropertyName = "NgayKetThuc";
            this.colNgayKetThuc.HeaderText = "Ngày kết thúc";
            this.colNgayKetThuc.Name = "colNgayKetThuc";
            this.colNgayKetThuc.Width = 120;

            this.colTrangThai.DataPropertyName = "TrangThai";
            this.colTrangThai.HeaderText = "Kích hoạt";
            this.colTrangThai.Name = "colTrangThai";
            this.colTrangThai.Width = 80;

            // panelBottom
            this.panelBottom.BackColor = System.Drawing.Color.FromArgb(236, 240, 241);
            this.panelBottom.Controls.Add(this.lblID);
            this.panelBottom.Controls.Add(this.txtID);
            this.panelBottom.Controls.Add(this.lblCode);
            this.panelBottom.Controls.Add(this.txtCode);
            this.panelBottom.Controls.Add(this.lblPercent);
            this.panelBottom.Controls.Add(this.numPercent);
            this.panelBottom.Controls.Add(this.lblMaxDiscount);
            this.panelBottom.Controls.Add(this.numMaxDiscount);
            this.panelBottom.Controls.Add(this.lblAmount);
            this.panelBottom.Controls.Add(this.numAmount);
            this.panelBottom.Controls.Add(this.lblExpired);
            this.panelBottom.Controls.Add(this.dtpExpired);
            this.panelBottom.Controls.Add(this.lblStatus);
            this.panelBottom.Controls.Add(this.chkStatus);
            this.panelBottom.Controls.Add(this.btnAdd);
            this.panelBottom.Controls.Add(this.btnEdit);
            this.panelBottom.Controls.Add(this.btnDelete);
            this.panelBottom.Controls.Add(this.btnSave);
            this.panelBottom.Controls.Add(this.btnCancel);
            this.panelBottom.Controls.Add(this.btnExit);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(0, 350);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Size = new System.Drawing.Size(850, 200);
            this.panelBottom.TabIndex = 2;

            // lblID
            this.lblID.AutoSize = true;
            this.lblID.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblID.Location = new System.Drawing.Point(20, 20);
            this.lblID.Name = "lblID";
            this.lblID.Size = new System.Drawing.Size(77, 17);
            this.lblID.TabIndex = 0;
            this.lblID.Text = "Mã khuyến mãi:";

            // txtID
            this.txtID.Enabled = false;
            this.txtID.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtID.Location = new System.Drawing.Point(130, 17);
            this.txtID.Name = "txtID";
            this.txtID.ReadOnly = true;
            this.txtID.Size = new System.Drawing.Size(120, 24);
            this.txtID.TabIndex = 1;

            // lblCode
            this.lblCode.AutoSize = true;
            this.lblCode.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblCode.Location = new System.Drawing.Point(20, 55);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new System.Drawing.Size(81, 17);
            this.lblCode.TabIndex = 2;
            this.lblCode.Text = "Tên chương trình:";

            // txtCode
            this.txtCode.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtCode.Location = new System.Drawing.Point(130, 52);
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(220, 24);
            this.txtCode.TabIndex = 3;

            // lblPercent
            this.lblPercent.AutoSize = true;
            this.lblPercent.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPercent.Location = new System.Drawing.Point(20, 90);
            this.lblPercent.Name = "lblPercent";
            this.lblPercent.Size = new System.Drawing.Size(78, 17);
            this.lblPercent.TabIndex = 4;
            this.lblPercent.Text = "Phần trăm giảm:";

            // numPercent
            this.numPercent.DecimalPlaces = 0;
            this.numPercent.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numPercent.Location = new System.Drawing.Point(130, 87);
            this.numPercent.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            this.numPercent.Name = "numPercent";
            this.numPercent.Size = new System.Drawing.Size(80, 24);
            this.numPercent.TabIndex = 5;
            this.numPercent.Value = new decimal(new int[] { 10, 0, 0, 0 });

            // lblMaxDiscount
            this.lblMaxDiscount.AutoSize = true;
            this.lblMaxDiscount.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblMaxDiscount.Location = new System.Drawing.Point(250, 90);
            this.lblMaxDiscount.Name = "lblMaxDiscount";
            this.lblMaxDiscount.Size = new System.Drawing.Size(96, 17);
            this.lblMaxDiscount.TabIndex = 6;
            this.lblMaxDiscount.Text = "Giảm tối đa (VNĐ):";

            // numMaxDiscount
            this.numMaxDiscount.DecimalPlaces = 0;
            this.numMaxDiscount.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numMaxDiscount.Location = new System.Drawing.Point(360, 87);
            this.numMaxDiscount.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            this.numMaxDiscount.Name = "numMaxDiscount";
            this.numMaxDiscount.Size = new System.Drawing.Size(120, 24);
            this.numMaxDiscount.TabIndex = 7;
            this.numMaxDiscount.ThousandsSeparator = true;

            // lblAmount
            this.lblAmount.AutoSize = true;
            this.lblAmount.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblAmount.Location = new System.Drawing.Point(20, 125);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.Size = new System.Drawing.Size(91, 17);
            this.lblAmount.TabIndex = 8;
            this.lblAmount.Text = "Đơn hàng tối thiểu:";

            // numAmount
            this.numAmount.DecimalPlaces = 0;
            this.numAmount.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.numAmount.Location = new System.Drawing.Point(130, 122);
            this.numAmount.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            this.numAmount.Name = "numAmount";
            this.numAmount.Size = new System.Drawing.Size(120, 24);
            this.numAmount.TabIndex = 9;
            this.numAmount.ThousandsSeparator = true;

            // lblExpired
            this.lblExpired.AutoSize = true;
            this.lblExpired.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblExpired.Location = new System.Drawing.Point(300, 125);
            this.lblExpired.Name = "lblExpired";
            this.lblExpired.Size = new System.Drawing.Size(80, 17);
            this.lblExpired.TabIndex = 10;
            this.lblExpired.Text = "Ngày kết thúc:";

            // dtpExpired
            this.dtpExpired.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtpExpired.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpExpired.Location = new System.Drawing.Point(390, 122);
            this.dtpExpired.Name = "dtpExpired";
            this.dtpExpired.Size = new System.Drawing.Size(120, 24);
            this.dtpExpired.TabIndex = 11;

            // lblStatus
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblStatus.Location = new System.Drawing.Point(20, 160);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(71, 17);
            this.lblStatus.TabIndex = 12;
            this.lblStatus.Text = "Trạng thái:";

            // chkStatus
            this.chkStatus.AutoSize = true;
            this.chkStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.chkStatus.Location = new System.Drawing.Point(130, 159);
            this.chkStatus.Name = "chkStatus";
            this.chkStatus.Size = new System.Drawing.Size(86, 21);
            this.chkStatus.TabIndex = 13;
            this.chkStatus.Text = "Kích hoạt";
            this.chkStatus.UseVisualStyleBackColor = true;

            // Buttons
            this.btnAdd.BackColor = System.Drawing.Color.FromArgb(46, 204, 113);
            this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.White;
            this.btnAdd.Location = new System.Drawing.Point(560, 17);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(70, 30);
            this.btnAdd.TabIndex = 14;
            this.btnAdd.Text = "Thêm";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            this.btnEdit.BackColor = System.Drawing.Color.FromArgb(52, 152, 219);
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnEdit.ForeColor = System.Drawing.Color.White;
            this.btnEdit.Location = new System.Drawing.Point(640, 17);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(70, 30);
            this.btnEdit.TabIndex = 15;
            this.btnEdit.Text = "Sửa";
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);

            this.btnDelete.BackColor = System.Drawing.Color.FromArgb(231, 76, 60);
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(720, 17);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(70, 30);
            this.btnDelete.TabIndex = 16;
            this.btnDelete.Text = "Xóa";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            this.btnSave.BackColor = System.Drawing.Color.FromArgb(46, 204, 113);
            this.btnSave.Enabled = false;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(560, 55);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(70, 30);
            this.btnSave.TabIndex = 17;
            this.btnSave.Text = "Lưu";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(149, 165, 166);
            this.btnCancel.Enabled = false;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(640, 55);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(70, 30);
            this.btnCancel.TabIndex = 18;
            this.btnCancel.Text = "Hủy";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            this.btnExit.BackColor = System.Drawing.Color.FromArgb(127, 140, 141);
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Location = new System.Drawing.Point(720, 55);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(70, 30);
            this.btnExit.TabIndex = 19;
            this.btnExit.Text = "Thoát";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);

            // frmKhuyenMai
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(850, 550);
            this.Controls.Add(this.dgvData);
            this.Controls.Add(this.panelTop);
            this.Controls.Add(this.panelBottom);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.Name = "frmKhuyenMai";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Khuyến mãi";
            this.Load += new System.EventHandler(this.frmKhuyenMai_Load);

            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelBottom.ResumeLayout(false);
            this.panelBottom.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPercent)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMaxDiscount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numAmount)).EndInit();
            this.ResumeLayout(false);
        }
    }
}