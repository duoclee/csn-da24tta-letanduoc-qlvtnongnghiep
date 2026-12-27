namespace QuanLyCuaHangVatTuNongNghiep
{
    partial class frmMain
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblSubTitle;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuDanhMuc;
        private ToolStripMenuItem mnuSanPham;
        private ToolStripMenuItem mnuNhomSanPham;
        private ToolStripMenuItem mnuNhaSanXuat;
        private ToolStripMenuItem mnuThanhPhan;
        private ToolStripMenuItem mnuCayTrong;
        private ToolStripMenuItem mnuNhapSanPham;
        private ToolStripMenuItem mnuBanHang;
        private ToolStripMenuItem mnuKhachHang;
        private ToolStripMenuItem mnuDatHang;
        private ToolStripMenuItem mnuQuanLyDonHang;
        private ToolStripMenuItem mnuNhanSu;
        private ToolStripMenuItem mnuNhanVien;
        private ToolStripMenuItem mnuBaoCao;
        private ToolStripMenuItem mnuThongKe;
        private ToolStripMenuItem mnuHeThong;
        private ToolStripMenuItem mnuDoiMatKhau;
        private ToolStripMenuItem mnuDangXuat;
        private ToolStripMenuItem mnuThoat;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            lblTitle = new Label();
            lblSubTitle = new Label();
            menuStrip1 = new MenuStrip();
            mnuDanhMuc = new ToolStripMenuItem();
            mnuSanPham = new ToolStripMenuItem();
            mnuNhomSanPham = new ToolStripMenuItem();
            mnuNhaSanXuat = new ToolStripMenuItem();
            mnuThanhPhan = new ToolStripMenuItem();
            mnuCayTrong = new ToolStripMenuItem();
            mnuNhapSanPham = new ToolStripMenuItem();
            mnuBanHang = new ToolStripMenuItem();
            mnuKhachHang = new ToolStripMenuItem();
            mnuDatHang = new ToolStripMenuItem();
            mnuQuanLyDonHang = new ToolStripMenuItem();
            mnuNhanSu = new ToolStripMenuItem();
            mnuNhanVien = new ToolStripMenuItem();
            mnuBaoCao = new ToolStripMenuItem();
            mnuThongKe = new ToolStripMenuItem();
            mnuHeThong = new ToolStripMenuItem();
            mnuDoiMatKhau = new ToolStripMenuItem();
            mnuDangXuat = new ToolStripMenuItem();
            mnuThoat = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 102, 51);
            lblTitle.Location = new Point(0, 175);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(1000, 55);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "QUẢN LÝ CỬA HÀNG VẬT TƯ NÔNG NGHIỆP";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSubTitle
            // 
            lblSubTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblSubTitle.BackColor = Color.Transparent;
            lblSubTitle.Font = new Font("Segoe UI", 12F);
            lblSubTitle.ForeColor = Color.FromArgb(64, 64, 64);
            lblSubTitle.Location = new Point(0, 240);
            lblSubTitle.Name = "lblSubTitle";
            lblSubTitle.Size = new Size(1000, 75);
            lblSubTitle.TabIndex = 1;
            lblSubTitle.Text = "Vui lòng đăng nhập để sử dụng hệ thống";
            lblSubTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuDanhMuc, mnuBanHang, mnuNhanSu, mnuBaoCao, mnuHeThong });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1000, 28);
            menuStrip1.TabIndex = 2;
            // 
            // mnuDanhMuc
            // 
            mnuDanhMuc.DropDownItems.AddRange(new ToolStripItem[] { mnuSanPham, mnuNhomSanPham, mnuNhaSanXuat, mnuThanhPhan, mnuCayTrong, mnuNhapSanPham });
            mnuDanhMuc.Image = Properties.Resources.icondanhmuc;
            mnuDanhMuc.Name = "mnuDanhMuc";
            mnuDanhMuc.Size = new Size(110, 24);
            mnuDanhMuc.Text = "Danh mục";
            mnuDanhMuc.Click += mnuDanhMuc_Click;
            // 
            // mnuSanPham
            // 
            mnuSanPham.Image = Properties.Resources.iconsanpham;
            mnuSanPham.Name = "mnuSanPham";
            mnuSanPham.Size = new Size(224, 26);
            mnuSanPham.Text = "Sản phẩm";
            mnuSanPham.Click += mnuSanPham_Click;
            // 
            // mnuNhomSanPham
            // 
            mnuNhomSanPham.Image = Properties.Resources._5caf16f5_de92_4954_b3db_10785eeb8c9e;
            mnuNhomSanPham.Name = "mnuNhomSanPham";
            mnuNhomSanPham.Size = new Size(224, 26);
            mnuNhomSanPham.Text = "Nhóm sản phẩm";
            mnuNhomSanPham.Click += mnuNhomSanPham_Click;
            // 
            // mnuNhaSanXuat
            // 
            mnuNhaSanXuat.Image = Properties.Resources.icon_nsx;
            mnuNhaSanXuat.Name = "mnuNhaSanXuat";
            mnuNhaSanXuat.Size = new Size(224, 26);
            mnuNhaSanXuat.Text = "Nhà sản xuất";
            mnuNhaSanXuat.Click += mnuNhaSanXuat_Click;
            // 
            // mnuThanhPhan
            // 
            mnuThanhPhan.Image = Properties.Resources.icon_thanh_phan;
            mnuThanhPhan.Name = "mnuThanhPhan";
            mnuThanhPhan.Size = new Size(224, 26);
            mnuThanhPhan.Text = "Thành phần";
            mnuThanhPhan.Click += mnuThanhPhan_Click;
            // 
            // mnuCayTrong
            // 
            mnuCayTrong.Image = (Image)resources.GetObject("mnuCayTrong.Image");
            mnuCayTrong.Name = "mnuCayTrong";
            mnuCayTrong.Size = new Size(224, 26);
            mnuCayTrong.Text = "Cây trồng";
            mnuCayTrong.Click += mnuCayTrong_Click;
            // 
            // mnuNhapSanPham
            // 
            mnuNhapSanPham.Image = Properties.Resources.icon_nhapkho_san_pham;
            mnuNhapSanPham.Name = "mnuNhapSanPham";
            mnuNhapSanPham.Size = new Size(224, 26);
            mnuNhapSanPham.Text = "Nhập kho sản phẩm";
            mnuNhapSanPham.Click += mnuNhapSanPham_Click;
            // 
            // mnuBanHang
            // 
            mnuBanHang.DropDownItems.AddRange(new ToolStripItem[] { mnuKhachHang, mnuDatHang, mnuQuanLyDonHang });
            mnuBanHang.Image = Properties.Resources.icon_banhang;
            mnuBanHang.Name = "mnuBanHang";
            mnuBanHang.Size = new Size(105, 24);
            mnuBanHang.Text = "Bán hàng";
            // 
            // mnuKhachHang
            // 
            mnuKhachHang.Image = Properties.Resources.icon_khachhang;
            mnuKhachHang.Name = "mnuKhachHang";
            mnuKhachHang.Size = new Size(209, 26);
            mnuKhachHang.Text = "Khách hàng";
            mnuKhachHang.Click += mnuKhachHang_Click;
            // 
            // mnuDatHang
            // 
            mnuDatHang.Image = Properties.Resources.icon_lapdonhang;
            mnuDatHang.Name = "mnuDatHang";
            mnuDatHang.Size = new Size(209, 26);
            mnuDatHang.Text = "Lập đơn hàng";
            mnuDatHang.Click += mnuDatHang_Click;
            // 
            // mnuQuanLyDonHang
            // 
            mnuQuanLyDonHang.Image = Properties.Resources.icon_quanlydonhang;
            mnuQuanLyDonHang.Name = "mnuQuanLyDonHang";
            mnuQuanLyDonHang.Size = new Size(209, 26);
            mnuQuanLyDonHang.Text = "Quản lý đơn hàng";
            mnuQuanLyDonHang.Click += mnuQuanLyDonHang_Click;
            // 
            // mnuNhanSu
            // 
            mnuNhanSu.DropDownItems.AddRange(new ToolStripItem[] { mnuNhanVien });
            mnuNhanSu.Image = Properties.Resources.icon_nhansu;
            mnuNhanSu.Name = "mnuNhanSu";
            mnuNhanSu.Size = new Size(97, 24);
            mnuNhanSu.Text = "Nhân sự";
            // 
            // mnuNhanVien
            // 
            mnuNhanVien.Image = Properties.Resources.icon_nhanvien;
            mnuNhanVien.Name = "mnuNhanVien";
            mnuNhanVien.Size = new Size(158, 26);
            mnuNhanVien.Text = "Nhân viên";
            mnuNhanVien.Click += mnuNhanVien_Click;
            // 
            // mnuBaoCao
            // 
            mnuBaoCao.DropDownItems.AddRange(new ToolStripItem[] { mnuThongKe });
            mnuBaoCao.Image = Properties.Resources.icon_báo_cáo;
            mnuBaoCao.Name = "mnuBaoCao";
            mnuBaoCao.Size = new Size(97, 24);
            mnuBaoCao.Text = "Báo cáo";
            // 
            // mnuThongKe
            // 
            mnuThongKe.Image = Properties.Resources.icon_thongkedoanhthu;
            mnuThongKe.Name = "mnuThongKe";
            mnuThongKe.Size = new Size(224, 26);
            mnuThongKe.Text = "Thống kê doanh thu";
            mnuThongKe.Click += mnuThongKe_Click;
            // 
            // mnuHeThong
            // 
            mnuHeThong.DropDownItems.AddRange(new ToolStripItem[] { mnuDoiMatKhau, mnuDangXuat, mnuThoat });
            mnuHeThong.Image = Properties.Resources.icon_hethong;
            mnuHeThong.Name = "mnuHeThong";
            mnuHeThong.Size = new Size(105, 24);
            mnuHeThong.Text = "Hệ thống";
            // 
            // mnuDoiMatKhau
            // 
            mnuDoiMatKhau.Image = Properties.Resources.icon_doi_mat_khau;
            mnuDoiMatKhau.Name = "mnuDoiMatKhau";
            mnuDoiMatKhau.Size = new Size(181, 26);
            mnuDoiMatKhau.Text = "Đổi mật khẩu";
            mnuDoiMatKhau.Click += mnuDoiMatKhau_Click;
            // 
            // mnuDangXuat
            // 
            mnuDangXuat.Image = Properties.Resources.icon_dang_xuat;
            mnuDangXuat.Name = "mnuDangXuat";
            mnuDangXuat.Size = new Size(181, 26);
            mnuDangXuat.Text = "Đăng xuất";
            mnuDangXuat.Click += mnuDangXuat_Click;
            // 
            // mnuThoat
            // 
            mnuThoat.Image = Properties.Resources.icon_thoat;
            mnuThoat.Name = "mnuThoat";
            mnuThoat.Size = new Size(181, 26);
            mnuThoat.Text = "Thoát";
            mnuThoat.Click += mnuThoat_Click;
            // 
            // frmMain
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.White;
            ClientSize = new Size(1000, 560);
            Controls.Add(lblTitle);
            Controls.Add(lblSubTitle);
            Controls.Add(menuStrip1);
            Font = new Font("Segoe UI", 10F);
            MainMenuStrip = menuStrip1;
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý cửa hàng vật tư nông nghiệp";
            Shown += frmMain_Shown;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
