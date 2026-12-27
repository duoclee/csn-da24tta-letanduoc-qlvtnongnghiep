namespace QuanLyCuaHangVatTuNongNghiep
{
    partial class frmNhanVien
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblMaNV;
        private TextBox txtMaNV;
        private Label lblHoTenNV;
        private TextBox txtHoTenNV;
        private Label lblGioiTinhNV;
        private ComboBox cbGioiTinhNV;
        private Label lblNgaySinhNV;
        private DateTimePicker dtpNgaySinhNV;
        private Label lblSoDienThoaiNV;
        private TextBox txtSoDienThoaiNV;
        private Label lblChucVuNV;
        private ComboBox cbChucVuNV;
        private Label lblTenDangNhapNV;
        private TextBox txtTenDangNhapNV;
        private Label lblMatKhauNV;
        private TextBox txtMatKhauNV;
        private Button btnThem;
        private Button btnLuu;
        private Button btnXoa;
        private Button btnLoadGrid;
        private Button btnThoat;
        private Label lblTimKiem;
        private TextBox txtTimKiem;
        private Button btnTim;
        private DataGridView gridView;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblMaNV = new Label();
            txtMaNV = new TextBox();
            lblHoTenNV = new Label();
            txtHoTenNV = new TextBox();
            lblGioiTinhNV = new Label();
            cbGioiTinhNV = new ComboBox();
            lblNgaySinhNV = new Label();
            dtpNgaySinhNV = new DateTimePicker();
            lblSoDienThoaiNV = new Label();
            txtSoDienThoaiNV = new TextBox();
            lblChucVuNV = new Label();
            cbChucVuNV = new ComboBox();
            lblTenDangNhapNV = new Label();
            txtTenDangNhapNV = new TextBox();
            lblMatKhauNV = new Label();
            txtMatKhauNV = new TextBox();
            btnThem = new Button();
            btnLuu = new Button();
            btnXoa = new Button();
            btnLoadGrid = new Button();
            btnThoat = new Button();
            lblTimKiem = new Label();
            txtTimKiem = new TextBox();
            btnTim = new Button();
            gridView = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)gridView).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 102, 51);
            lblTitle.Location = new Point(0, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(940, 40);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "QUẢN LÝ NHÂN VIÊN";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblMaNV
            // 
            lblMaNV.AutoSize = true;
            lblMaNV.Location = new Point(30, 73);
            lblMaNV.Name = "lblMaNV";
            lblMaNV.Size = new Size(126, 23);
            lblMaNV.TabIndex = 1;
            lblMaNV.Text = "Mã nhân viên *";
            // 
            // txtMaNV
            // 
            txtMaNV.Location = new Point(165, 70);
            txtMaNV.Name = "txtMaNV";
            txtMaNV.Size = new Size(250, 30);
            txtMaNV.TabIndex = 2;
            // 
            // lblHoTenNV
            // 
            lblHoTenNV.AutoSize = true;
            lblHoTenNV.Location = new Point(30, 111);
            lblHoTenNV.Name = "lblHoTenNV";
            lblHoTenNV.Size = new Size(74, 23);
            lblHoTenNV.TabIndex = 3;
            lblHoTenNV.Text = "Họ tên *";
            // 
            // txtHoTenNV
            // 
            txtHoTenNV.Location = new Point(165, 108);
            txtHoTenNV.Name = "txtHoTenNV";
            txtHoTenNV.Size = new Size(250, 30);
            txtHoTenNV.TabIndex = 4;
            // 
            // lblGioiTinhNV
            // 
            lblGioiTinhNV.AutoSize = true;
            lblGioiTinhNV.Location = new Point(30, 149);
            lblGioiTinhNV.Name = "lblGioiTinhNV";
            lblGioiTinhNV.Size = new Size(87, 23);
            lblGioiTinhNV.TabIndex = 5;
            lblGioiTinhNV.Text = "Giới tính *";
            // 
            // cbGioiTinhNV
            // 
            cbGioiTinhNV.DropDownStyle = ComboBoxStyle.DropDownList;
            cbGioiTinhNV.FormattingEnabled = true;
            cbGioiTinhNV.Items.AddRange(new object[] { "Nam", "Nữ", "Khác" });
            cbGioiTinhNV.Location = new Point(165, 146);
            cbGioiTinhNV.Name = "cbGioiTinhNV";
            cbGioiTinhNV.Size = new Size(250, 31);
            cbGioiTinhNV.TabIndex = 6;
            // 
            // lblNgaySinhNV
            // 
            lblNgaySinhNV.AutoSize = true;
            lblNgaySinhNV.Location = new Point(30, 187);
            lblNgaySinhNV.Name = "lblNgaySinhNV";
            lblNgaySinhNV.Size = new Size(98, 23);
            lblNgaySinhNV.TabIndex = 7;
            lblNgaySinhNV.Text = "Ngày sinh *";
            // 
            // dtpNgaySinhNV
            // 
            dtpNgaySinhNV.CustomFormat = "dd/MM/yyyy";
            dtpNgaySinhNV.Format = DateTimePickerFormat.Custom;
            dtpNgaySinhNV.Location = new Point(165, 184);
            dtpNgaySinhNV.Name = "dtpNgaySinhNV";
            dtpNgaySinhNV.Size = new Size(250, 30);
            dtpNgaySinhNV.TabIndex = 8;
            // 
            // lblSoDienThoaiNV
            // 
            lblSoDienThoaiNV.AutoSize = true;
            lblSoDienThoaiNV.Location = new Point(455, 73);
            lblSoDienThoaiNV.Name = "lblSoDienThoaiNV";
            lblSoDienThoaiNV.Size = new Size(101, 23);
            lblSoDienThoaiNV.TabIndex = 9;
            lblSoDienThoaiNV.Text = "Điện thoại *";
            // 
            // txtSoDienThoaiNV
            // 
            txtSoDienThoaiNV.Location = new Point(610, 70);
            txtSoDienThoaiNV.Name = "txtSoDienThoaiNV";
            txtSoDienThoaiNV.Size = new Size(260, 30);
            txtSoDienThoaiNV.TabIndex = 10;
            // 
            // lblChucVuNV
            // 
            lblChucVuNV.AutoSize = true;
            lblChucVuNV.Location = new Point(455, 111);
            lblChucVuNV.Name = "lblChucVuNV";
            lblChucVuNV.Size = new Size(84, 23);
            lblChucVuNV.TabIndex = 11;
            lblChucVuNV.Text = "Chức vụ *";
            // 
            // cbChucVuNV
            // 
            cbChucVuNV.DropDownStyle = ComboBoxStyle.DropDownList;
            cbChucVuNV.FormattingEnabled = true;
            cbChucVuNV.Items.AddRange(new object[] { "Quản lý", "Nhân viên phụ", "Nhân viên bán hàng", "Nhân viên kho" });
            cbChucVuNV.Location = new Point(610, 108);
            cbChucVuNV.Name = "cbChucVuNV";
            cbChucVuNV.Size = new Size(260, 31);
            cbChucVuNV.TabIndex = 12;
            // 
            // lblTenDangNhapNV
            // 
            lblTenDangNhapNV.AutoSize = true;
            lblTenDangNhapNV.Location = new Point(455, 149);
            lblTenDangNhapNV.Name = "lblTenDangNhapNV";
            lblTenDangNhapNV.Size = new Size(136, 23);
            lblTenDangNhapNV.TabIndex = 13;
            lblTenDangNhapNV.Text = "Tên đăng nhập *";
            // 
            // txtTenDangNhapNV
            // 
            txtTenDangNhapNV.Location = new Point(610, 146);
            txtTenDangNhapNV.Name = "txtTenDangNhapNV";
            txtTenDangNhapNV.Size = new Size(260, 30);
            txtTenDangNhapNV.TabIndex = 14;
            // 
            // lblMatKhauNV
            // 
            lblMatKhauNV.AutoSize = true;
            lblMatKhauNV.Location = new Point(455, 187);
            lblMatKhauNV.Name = "lblMatKhauNV";
            lblMatKhauNV.Size = new Size(94, 23);
            lblMatKhauNV.TabIndex = 15;
            lblMatKhauNV.Text = "Mật khẩu *";
            // 
            // txtMatKhauNV
            // 
            txtMatKhauNV.Location = new Point(610, 184);
            txtMatKhauNV.Name = "txtMatKhauNV";
            txtMatKhauNV.Size = new Size(260, 30);
            txtMatKhauNV.TabIndex = 16;
            txtMatKhauNV.UseSystemPasswordChar = true;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(30, 230);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(100, 32);
            btnThem.TabIndex = 17;
            btnThem.Text = "Thêm mới";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(140, 230);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(100, 32);
            btnLuu.TabIndex = 18;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(250, 230);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(100, 32);
            btnXoa.TabIndex = 19;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnLoadGrid
            // 
            btnLoadGrid.Location = new Point(360, 230);
            btnLoadGrid.Name = "btnLoadGrid";
            btnLoadGrid.Size = new Size(100, 32);
            btnLoadGrid.TabIndex = 20;
            btnLoadGrid.Text = "Làm mới";
            btnLoadGrid.UseVisualStyleBackColor = true;
            btnLoadGrid.Click += btnLoadGrid_Click;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(470, 230);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(100, 32);
            btnThoat.TabIndex = 21;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // lblTimKiem
            // 
            lblTimKiem.AutoSize = true;
            lblTimKiem.Location = new Point(30, 281);
            lblTimKiem.Name = "lblTimKiem";
            lblTimKiem.Size = new Size(83, 23);
            lblTimKiem.TabIndex = 22;
            lblTimKiem.Text = "Tìm kiếm:";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(115, 278);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(300, 30);
            txtTimKiem.TabIndex = 23;
            // 
            // btnTim
            // 
            btnTim.Location = new Point(425, 276);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(90, 30);
            btnTim.TabIndex = 24;
            btnTim.Text = "Tìm";
            btnTim.UseVisualStyleBackColor = true;
            btnTim.Click += btnTim_Click;
            // 
            // gridView
            // 
            gridView.AllowUserToAddRows = false;
            gridView.AllowUserToDeleteRows = false;
            gridView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridView.BackgroundColor = Color.White;
            gridView.ColumnHeadersHeight = 29;
            gridView.Location = new Point(30, 318);
            gridView.MultiSelect = false;
            gridView.Name = "gridView";
            gridView.ReadOnly = true;
            gridView.RowHeadersVisible = false;
            gridView.RowHeadersWidth = 51;
            gridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridView.Size = new Size(880, 230);
            gridView.TabIndex = 25;
            gridView.CellClick += gridView_CellClick;
            // 
            // frmNhanVien
            // 
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(940, 588);
            Controls.Add(lblTitle);
            Controls.Add(lblMaNV);
            Controls.Add(txtMaNV);
            Controls.Add(lblHoTenNV);
            Controls.Add(txtHoTenNV);
            Controls.Add(lblGioiTinhNV);
            Controls.Add(cbGioiTinhNV);
            Controls.Add(lblNgaySinhNV);
            Controls.Add(dtpNgaySinhNV);
            Controls.Add(lblSoDienThoaiNV);
            Controls.Add(txtSoDienThoaiNV);
            Controls.Add(lblChucVuNV);
            Controls.Add(cbChucVuNV);
            Controls.Add(lblTenDangNhapNV);
            Controls.Add(txtTenDangNhapNV);
            Controls.Add(lblMatKhauNV);
            Controls.Add(txtMatKhauNV);
            Controls.Add(btnThem);
            Controls.Add(btnLuu);
            Controls.Add(btnXoa);
            Controls.Add(btnLoadGrid);
            Controls.Add(btnThoat);
            Controls.Add(lblTimKiem);
            Controls.Add(txtTimKiem);
            Controls.Add(btnTim);
            Controls.Add(gridView);
            Font = new Font("Segoe UI", 10F);
            Name = "frmNhanVien";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "QUẢN LÝ NHÂN VIÊN";
            Load += frmNhanVien_Load;
            ((System.ComponentModel.ISupportInitialize)gridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
