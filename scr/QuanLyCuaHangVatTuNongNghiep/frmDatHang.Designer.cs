namespace QuanLyCuaHangVatTuNongNghiep
{
    partial class frmDatHang
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblMaDH;
        private TextBox txtMaDH;
        private Label lblNgayLap;
        private DateTimePicker dtpNgayLap;
        private Label lblKhachHang;
        private ComboBox cb_KhachHang;
        private Button btnCapNhatKH;
        private Label lblNhanVien;
        private ComboBox cb_NhanVien;
        private Label lblHinhThuc;
        private ComboBox cb_HinhThuc;
        private Label lblTTThanhToan;
        private ComboBox cb_TTThanhToan;
        private Label lblTTGiaoHang;
        private ComboBox cb_TTGiaoHang;
        private Label lblDiaChiGiao;
        private TextBox txtDiaChiGiao;
        private CheckBox chkNgayGiao;
        private DateTimePicker dtpNgayGiao;
        private Label lblGiamGia;
        private TextBox txtGiamGia;
        private Label lblPhanTram;
        private Label lblSec;
        private Label lblSanPham;
        private ComboBox cb_SanPham;
        private Label lblSL;
        private TextBox txtSoLuong;
        private Button btnThemSP;
        private Button btnXoaSP;
        private DataGridView gridView;
        private Label lblTongTien;
        private Button btnTaoDon;
        private Button btnLamMoi;
        private Button btnThoat;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblMaDH = new Label();
            txtMaDH = new TextBox();
            lblNgayLap = new Label();
            dtpNgayLap = new DateTimePicker();
            lblKhachHang = new Label();
            cb_KhachHang = new ComboBox();
            btnCapNhatKH = new Button();
            lblNhanVien = new Label();
            cb_NhanVien = new ComboBox();
            lblHinhThuc = new Label();
            cb_HinhThuc = new ComboBox();
            lblTTThanhToan = new Label();
            cb_TTThanhToan = new ComboBox();
            lblTTGiaoHang = new Label();
            cb_TTGiaoHang = new ComboBox();
            lblDiaChiGiao = new Label();
            txtDiaChiGiao = new TextBox();
            chkNgayGiao = new CheckBox();
            dtpNgayGiao = new DateTimePicker();
            lblGiamGia = new Label();
            txtGiamGia = new TextBox();
            lblPhanTram = new Label();
            lblSec = new Label();
            lblSanPham = new Label();
            cb_SanPham = new ComboBox();
            lblSL = new Label();
            txtSoLuong = new TextBox();
            btnThemSP = new Button();
            btnXoaSP = new Button();
            gridView = new DataGridView();
            lblTongTien = new Label();
            btnTaoDon = new Button();
            btnLamMoi = new Button();
            btnThoat = new Button();
            ((System.ComponentModel.ISupportInitialize)gridView).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 102, 51);
            lblTitle.Location = new Point(0, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(1000, 40);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "LẬP ĐƠN HÀNG";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblMaDH
            // 
            lblMaDH.AutoSize = true;
            lblMaDH.Location = new Point(30, 68);
            lblMaDH.Name = "lblMaDH";
            lblMaDH.Size = new Size(113, 23);
            lblMaDH.TabIndex = 1;
            lblMaDH.Text = "Mã đơn hàng";
            // 
            // txtMaDH
            // 
            txtMaDH.Location = new Point(150, 65);
            txtMaDH.Name = "txtMaDH";
            txtMaDH.ReadOnly = true;
            txtMaDH.Size = new Size(165, 30);
            txtMaDH.TabIndex = 2;
            // 
            // lblNgayLap
            // 
            lblNgayLap.AutoSize = true;
            lblNgayLap.Location = new Point(345, 68);
            lblNgayLap.Name = "lblNgayLap";
            lblNgayLap.Size = new Size(78, 23);
            lblNgayLap.TabIndex = 3;
            lblNgayLap.Text = "Ngày lập";
            // 
            // dtpNgayLap
            // 
            dtpNgayLap.CustomFormat = "dd/MM/yyyy";
            dtpNgayLap.Format = DateTimePickerFormat.Custom;
            dtpNgayLap.Location = new Point(465, 65);
            dtpNgayLap.Name = "dtpNgayLap";
            dtpNgayLap.Size = new Size(165, 30);
            dtpNgayLap.TabIndex = 4;
            // 
            // lblKhachHang
            // 
            lblKhachHang.AutoSize = true;
            lblKhachHang.Location = new Point(30, 108);
            lblKhachHang.Name = "lblKhachHang";
            lblKhachHang.Size = new Size(113, 23);
            lblKhachHang.TabIndex = 5;
            lblKhachHang.Text = "Khách hàng *";
            // 
            // cb_KhachHang
            // 
            cb_KhachHang.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_KhachHang.FormattingEnabled = true;
            cb_KhachHang.Location = new Point(150, 105);
            cb_KhachHang.Name = "cb_KhachHang";
            cb_KhachHang.Size = new Size(240, 31);
            cb_KhachHang.TabIndex = 6;
            cb_KhachHang.SelectedIndexChanged += cb_KhachHang_SelectedIndexChanged;
            // 
            // btnCapNhatKH
            // 
            btnCapNhatKH.Location = new Point(400, 103);
            btnCapNhatKH.Name = "btnCapNhatKH";
            btnCapNhatKH.Size = new Size(90, 30);
            btnCapNhatKH.TabIndex = 7;
            btnCapNhatKH.Text = "Thêm KH";
            btnCapNhatKH.UseVisualStyleBackColor = true;
            btnCapNhatKH.Click += btnCapNhatKH_Click;
            // 
            // lblNhanVien
            // 
            lblNhanVien.AutoSize = true;
            lblNhanVien.Location = new Point(515, 108);
            lblNhanVien.Name = "lblNhanVien";
            lblNhanVien.Size = new Size(116, 23);
            lblNhanVien.TabIndex = 8;
            lblNhanVien.Text = "Nhân viên lập";
            // 
            // cb_NhanVien
            // 
            cb_NhanVien.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_NhanVien.FormattingEnabled = true;
            cb_NhanVien.Location = new Point(645, 105);
            cb_NhanVien.Name = "cb_NhanVien";
            cb_NhanVien.Size = new Size(325, 31);
            cb_NhanVien.TabIndex = 9;
            // 
            // lblHinhThuc
            // 
            lblHinhThuc.AutoSize = true;
            lblHinhThuc.Location = new Point(30, 148);
            lblHinhThuc.Name = "lblHinhThuc";
            lblHinhThuc.Size = new Size(108, 23);
            lblHinhThuc.TabIndex = 10;
            lblHinhThuc.Text = "Hình thức TT";
            // 
            // cb_HinhThuc
            // 
            cb_HinhThuc.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_HinhThuc.FormattingEnabled = true;
            cb_HinhThuc.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản", "Thẻ" });
            cb_HinhThuc.Location = new Point(150, 145);
            cb_HinhThuc.Name = "cb_HinhThuc";
            cb_HinhThuc.Size = new Size(165, 31);
            cb_HinhThuc.TabIndex = 11;
            // 
            // lblTTThanhToan
            // 
            lblTTThanhToan.AutoSize = true;
            lblTTThanhToan.Location = new Point(345, 148);
            lblTTThanhToan.Name = "lblTTThanhToan";
            lblTTThanhToan.Size = new Size(118, 23);
            lblTTThanhToan.TabIndex = 12;
            lblTTThanhToan.Text = "TT thanh toán";
            // 
            // cb_TTThanhToan
            // 
            cb_TTThanhToan.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_TTThanhToan.FormattingEnabled = true;
            cb_TTThanhToan.Items.AddRange(new object[] { "Chưa thanh toán", "Đã thanh toán" });
            cb_TTThanhToan.Location = new Point(465, 145);
            cb_TTThanhToan.Name = "cb_TTThanhToan";
            cb_TTThanhToan.Size = new Size(165, 31);
            cb_TTThanhToan.TabIndex = 13;
            // 
            // lblTTGiaoHang
            // 
            lblTTGiaoHang.AutoSize = true;
            lblTTGiaoHang.Location = new Point(660, 148);
            lblTTGiaoHang.Name = "lblTTGiaoHang";
            lblTTGiaoHang.Size = new Size(110, 23);
            lblTTGiaoHang.TabIndex = 14;
            lblTTGiaoHang.Text = "TT giao hàng";
            // 
            // cb_TTGiaoHang
            // 
            cb_TTGiaoHang.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_TTGiaoHang.FormattingEnabled = true;
            cb_TTGiaoHang.Items.AddRange(new object[] { "Chờ xử lý", "Đang giao", "Đã giao" });
            cb_TTGiaoHang.Location = new Point(780, 145);
            cb_TTGiaoHang.Name = "cb_TTGiaoHang";
            cb_TTGiaoHang.Size = new Size(190, 31);
            cb_TTGiaoHang.TabIndex = 15;
            // 
            // lblDiaChiGiao
            // 
            lblDiaChiGiao.AutoSize = true;
            lblDiaChiGiao.Location = new Point(30, 188);
            lblDiaChiGiao.Name = "lblDiaChiGiao";
            lblDiaChiGiao.Size = new Size(112, 23);
            lblDiaChiGiao.TabIndex = 16;
            lblDiaChiGiao.Text = "Địa chỉ giao *";
            // 
            // txtDiaChiGiao
            // 
            txtDiaChiGiao.Location = new Point(150, 185);
            txtDiaChiGiao.Name = "txtDiaChiGiao";
            txtDiaChiGiao.Size = new Size(480, 30);
            txtDiaChiGiao.TabIndex = 17;
            // 
            // chkNgayGiao
            // 
            chkNgayGiao.AutoSize = true;
            chkNgayGiao.Location = new Point(660, 187);
            chkNgayGiao.Name = "chkNgayGiao";
            chkNgayGiao.Size = new Size(110, 27);
            chkNgayGiao.TabIndex = 18;
            chkNgayGiao.Text = "Ngày giao";
            chkNgayGiao.UseVisualStyleBackColor = true;
            chkNgayGiao.CheckedChanged += chkNgayGiao_CheckedChanged;
            // 
            // dtpNgayGiao
            // 
            dtpNgayGiao.CustomFormat = "dd/MM/yyyy";
            dtpNgayGiao.Enabled = false;
            dtpNgayGiao.Format = DateTimePickerFormat.Custom;
            dtpNgayGiao.Location = new Point(780, 185);
            dtpNgayGiao.Name = "dtpNgayGiao";
            dtpNgayGiao.Size = new Size(190, 30);
            dtpNgayGiao.TabIndex = 19;
            // 
            // lblGiamGia
            // 
            lblGiamGia.AutoSize = true;
            lblGiamGia.Location = new Point(30, 228);
            lblGiamGia.Name = "lblGiamGia";
            lblGiamGia.Size = new Size(78, 23);
            lblGiamGia.TabIndex = 20;
            lblGiamGia.Text = "Giảm giá";
            // 
            // txtGiamGia
            // 
            txtGiamGia.Location = new Point(150, 225);
            txtGiamGia.Name = "txtGiamGia";
            txtGiamGia.Size = new Size(80, 30);
            txtGiamGia.TabIndex = 21;
            txtGiamGia.TextChanged += txtGiamGia_TextChanged;
            // 
            // lblPhanTram
            // 
            lblPhanTram.AutoSize = true;
            lblPhanTram.Location = new Point(235, 228);
            lblPhanTram.Name = "lblPhanTram";
            lblPhanTram.Size = new Size(24, 23);
            lblPhanTram.TabIndex = 22;
            lblPhanTram.Text = "%";
            // 
            // lblSec
            // 
            lblSec.AutoSize = true;
            lblSec.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSec.Location = new Point(30, 270);
            lblSec.Name = "lblSec";
            lblSec.Size = new Size(175, 25);
            lblSec.TabIndex = 23;
            lblSec.Text = "CHỌN SẢN PHẨM";
            // 
            // lblSanPham
            // 
            lblSanPham.AutoSize = true;
            lblSanPham.Location = new Point(30, 308);
            lblSanPham.Name = "lblSanPham";
            lblSanPham.Size = new Size(87, 23);
            lblSanPham.TabIndex = 24;
            lblSanPham.Text = "Sản phẩm";
            // 
            // cb_SanPham
            // 
            cb_SanPham.DropDownStyle = ComboBoxStyle.DropDownList;
            cb_SanPham.FormattingEnabled = true;
            cb_SanPham.Location = new Point(150, 305);
            cb_SanPham.Name = "cb_SanPham";
            cb_SanPham.Size = new Size(315, 31);
            cb_SanPham.TabIndex = 25;
            // 
            // lblSL
            // 
            lblSL.AutoSize = true;
            lblSL.Location = new Point(485, 308);
            lblSL.Name = "lblSL";
            lblSL.Size = new Size(78, 23);
            lblSL.TabIndex = 26;
            lblSL.Text = "Số lượng";
            // 
            // txtSoLuong
            // 
            txtSoLuong.Location = new Point(570, 305);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Size = new Size(70, 30);
            txtSoLuong.TabIndex = 27;
            // 
            // btnThemSP
            // 
            btnThemSP.Location = new Point(660, 302);
            btnThemSP.Name = "btnThemSP";
            btnThemSP.Size = new Size(150, 32);
            btnThemSP.TabIndex = 28;
            btnThemSP.Text = "Thêm vào đơn";
            btnThemSP.UseVisualStyleBackColor = true;
            btnThemSP.Click += btnThemSP_Click;
            // 
            // btnXoaSP
            // 
            btnXoaSP.Location = new Point(820, 302);
            btnXoaSP.Name = "btnXoaSP";
            btnXoaSP.Size = new Size(150, 32);
            btnXoaSP.TabIndex = 29;
            btnXoaSP.Text = "Xóa dòng";
            btnXoaSP.UseVisualStyleBackColor = true;
            btnXoaSP.Click += btnXoaSP_Click;
            // 
            // gridView
            // 
            gridView.AllowUserToAddRows = false;
            gridView.AllowUserToDeleteRows = false;
            gridView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridView.BackgroundColor = Color.White;
            gridView.ColumnHeadersHeight = 29;
            gridView.Location = new Point(30, 345);
            gridView.MultiSelect = false;
            gridView.Name = "gridView";
            gridView.ReadOnly = true;
            gridView.RowHeadersVisible = false;
            gridView.RowHeadersWidth = 51;
            gridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridView.Size = new Size(940, 210);
            gridView.TabIndex = 30;
            // 
            // lblTongTien
            // 
            lblTongTien.AutoSize = true;
            lblTongTien.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTongTien.ForeColor = Color.Firebrick;
            lblTongTien.Location = new Point(30, 570);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(176, 28);
            lblTongTien.TabIndex = 31;
            lblTongTien.Text = "Tổng tiền: 0 VNĐ";
            // 
            // btnTaoDon
            // 
            btnTaoDon.Location = new Point(30, 615);
            btnTaoDon.Name = "btnTaoDon";
            btnTaoDon.Size = new Size(150, 38);
            btnTaoDon.TabIndex = 32;
            btnTaoDon.Text = "Tạo đơn hàng";
            btnTaoDon.UseVisualStyleBackColor = true;
            btnTaoDon.Click += btnTaoDon_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(190, 615);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(120, 38);
            btnLamMoi.TabIndex = 33;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(320, 615);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(100, 38);
            btnThoat.TabIndex = 34;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // frmDatHang
            // 
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(1000, 675);
            Controls.Add(lblTitle);
            Controls.Add(lblMaDH);
            Controls.Add(txtMaDH);
            Controls.Add(lblNgayLap);
            Controls.Add(dtpNgayLap);
            Controls.Add(lblKhachHang);
            Controls.Add(cb_KhachHang);
            Controls.Add(btnCapNhatKH);
            Controls.Add(lblNhanVien);
            Controls.Add(cb_NhanVien);
            Controls.Add(lblHinhThuc);
            Controls.Add(cb_HinhThuc);
            Controls.Add(lblTTThanhToan);
            Controls.Add(cb_TTThanhToan);
            Controls.Add(lblTTGiaoHang);
            Controls.Add(cb_TTGiaoHang);
            Controls.Add(lblDiaChiGiao);
            Controls.Add(txtDiaChiGiao);
            Controls.Add(chkNgayGiao);
            Controls.Add(dtpNgayGiao);
            Controls.Add(lblGiamGia);
            Controls.Add(txtGiamGia);
            Controls.Add(lblPhanTram);
            Controls.Add(lblSec);
            Controls.Add(lblSanPham);
            Controls.Add(cb_SanPham);
            Controls.Add(lblSL);
            Controls.Add(txtSoLuong);
            Controls.Add(btnThemSP);
            Controls.Add(btnXoaSP);
            Controls.Add(gridView);
            Controls.Add(lblTongTien);
            Controls.Add(btnTaoDon);
            Controls.Add(btnLamMoi);
            Controls.Add(btnThoat);
            Font = new Font("Segoe UI", 10F);
            Name = "frmDatHang";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Lập đơn hàng";
            Load += frmDatHang_Load;
            ((System.ComponentModel.ISupportInitialize)gridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
