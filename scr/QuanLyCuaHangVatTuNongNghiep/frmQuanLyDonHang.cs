using System.Data;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public partial class frmQuanLyDonHang : Form
    {
        DonHang dh = new DonHang();
        string maDHChon = "";

        public frmQuanLyDonHang()
        {
            InitializeComponent();
        }

        private void LoadDonHang()
        {
            gridDonHang.DataSource = dh.getDSDonHang(cb_LocTrangThai.Text);

            string[,] hdr = {
                { "MaDH", "Mã ĐH" }, { "NgayLap", "Ngày lập" }, { "MaKH", "Mã KH" }, { "TenKH", "Khách hàng" },
                { "MaNV", "Mã NV" }, { "HoTenNV", "Nhân viên lập" }, { "SLD", "SL đặt" }, { "TongTien", "Tổng tiền" },
                { "GiamGia", "Giảm giá (%)" }, { "HinhThucThanhToan", "Hình thức TT" }, { "TrangThaiThanhToan", "TT thanh toán" },
                { "TrangThaiGiaoHang", "TT giao hàng" }, { "DiaChiGiao", "Địa chỉ giao" }, { "NgayGiao", "Ngày giao" }
            };
            for (int i = 0; i < hdr.GetLength(0); i++)
                gridDonHang.Columns[hdr[i, 0]].HeaderText = hdr[i, 1];
            gridDonHang.Columns["TongTien"].DefaultCellStyle.Format = "N0";
            gridDonHang.Columns["NgayLap"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            gridDonHang.Columns["NgayGiao"].DefaultCellStyle.Format = "dd/MM/yyyy";
            if (gridDonHang.Columns.Contains("MaDH")) gridDonHang.Columns["MaDH"].Width = 62;
            if (gridDonHang.Columns.Contains("NgayLap")) gridDonHang.Columns["NgayLap"].Width = 122;
            if (gridDonHang.Columns.Contains("MaKH")) gridDonHang.Columns["MaKH"].Width = 60;
            if (gridDonHang.Columns.Contains("TenKH")) gridDonHang.Columns["TenKH"].Width = 132;
            if (gridDonHang.Columns.Contains("MaNV")) gridDonHang.Columns["MaNV"].Width = 60;
            if (gridDonHang.Columns.Contains("HoTenNV")) gridDonHang.Columns["HoTenNV"].Width = 138;
            if (gridDonHang.Columns.Contains("SLD")) gridDonHang.Columns["SLD"].Width = 54;
            if (gridDonHang.Columns.Contains("TongTien")) gridDonHang.Columns["TongTien"].Width = 92;
            if (gridDonHang.Columns.Contains("GiamGia")) gridDonHang.Columns["GiamGia"].Width = 78;
            if (gridDonHang.Columns.Contains("HinhThucThanhToan")) gridDonHang.Columns["HinhThucThanhToan"].Width = 104;
            if (gridDonHang.Columns.Contains("TrangThaiThanhToan")) gridDonHang.Columns["TrangThaiThanhToan"].Width = 114;
            if (gridDonHang.Columns.Contains("TrangThaiGiaoHang")) gridDonHang.Columns["TrangThaiGiaoHang"].Width = 102;
            if (gridDonHang.Columns.Contains("DiaChiGiao")) gridDonHang.Columns["DiaChiGiao"].Width = 175;
            if (gridDonHang.Columns.Contains("NgayGiao")) gridDonHang.Columns["NgayGiao"].Width = 92;
        }

        private void LoadChiTiet()
        {
            gridChiTiet.DataSource = dh.getChiTietDonHang(maDHChon);
            gridChiTiet.Columns["MaSP"].HeaderText = "Mã SP";
            gridChiTiet.Columns["TenSP"].HeaderText = "Tên sản phẩm";
            gridChiTiet.Columns["DonViTinh"].HeaderText = "ĐVT";
            gridChiTiet.Columns["DonGia"].HeaderText = "Đơn giá";
            gridChiTiet.Columns["DonGia"].DefaultCellStyle.Format = "N0";
            gridChiTiet.Columns["SLSanPham"].HeaderText = "Số lượng";
            gridChiTiet.Columns["ThanhTien"].HeaderText = "Thành tiền";
            gridChiTiet.Columns["ThanhTien"].DefaultCellStyle.Format = "N0";
        }

        private void frmQuanLyDonHang_Load(object sender, EventArgs e)
        {
            cb_LocTrangThai.SelectedIndex = 0;
            cb_TTThanhToanMoi.SelectedIndex = 0;
            cb_TTGiaoHangMoi.SelectedIndex = 0;
            LoadDonHang();
        }

        private void cb_LocTrangThai_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadDonHang();
        }

        private void chkNgayGiaoMoi_CheckedChanged(object sender, EventArgs e)
        {
            dtpNgayGiaoMoi.Enabled = chkNgayGiaoMoi.Checked;
        }

        private void gridDonHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow r = gridDonHang.Rows[e.RowIndex];
            maDHChon = r.Cells["MaDH"].Value.ToString();
            cb_TTThanhToanMoi.SelectedItem = Convert.ToString(r.Cells["TrangThaiThanhToan"].Value);
            cb_TTGiaoHangMoi.SelectedItem = Convert.ToString(r.Cells["TrangThaiGiaoHang"].Value);
            if (r.Cells["NgayGiao"].Value is DateTime ng)
            {
                chkNgayGiaoMoi.Checked = true;
                dtpNgayGiaoMoi.Value = ng;
            }
            else
            {
                chkNgayGiaoMoi.Checked = false;
                dtpNgayGiaoMoi.Value = DateTime.Today;
            }
            LoadChiTiet();
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            try
            {
                if (maDHChon == "")
                {
                    MessageBox.Show("Vui lòng chọn một đơn hàng!");
                    return;
                }

                string ttGH = cb_TTGiaoHangMoi.Text;
                if (ttGH == "Đã giao" && !chkNgayGiaoMoi.Checked)
                {
                    chkNgayGiaoMoi.Checked = true;
                    dtpNgayGiaoMoi.Value = DateTime.Today;
                }
                if (ttGH == "Đã hủy" &&
                    MessageBox.Show("Hủy đơn " + maDHChon + "? Tồn kho sẽ được hoàn lại và không thể khôi phục đơn.",
                                    "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes)
                    return;

                DateTime? ngayGiao = chkNgayGiaoMoi.Checked ? dtpNgayGiaoMoi.Value.Date : (DateTime?)null;
                dh.capNhatTrangThai(maDHChon, cb_TTThanhToanMoi.Text, ttGH, ngayGiao);
                LoadDonHang();
                MessageBox.Show("Đã cập nhật đơn hàng " + maDHChon);
            }
            catch (Exception ex)
            {
                TienIch.BaoLoi(ex);
            }
        }

        private void btnTaiLai_Click(object sender, EventArgs e)
        {
            LoadDonHang();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
