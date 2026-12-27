using System.Data;

namespace QuanLyCuaHangVatTuNongNghiep
{
    public partial class frmSanPham : Form
    {
        SanPham dal = new SanPham();
        bool isAdding = false;

        public frmSanPham()
        {
            InitializeComponent();
        }

        private void LoadCombos()
        {
            cbMaNhom.DataSource = new NhomSanPham().getDSNhomSanPham();
            cbMaNhom.ValueMember = "MaNhom";
            cbMaNhom.DisplayMember = "TenNhom";
            cbMaNSX.DataSource = new NhaSanXuat().getDSNhaSanXuat();
            cbMaNSX.ValueMember = "MaNSX";
            cbMaNSX.DisplayMember = "TenNSX";
        }

        private void LoadGrid()
        {
            gridView.DataSource = dal.getDSSanPham(txtTimKiem.Text.Trim());
            string[,] hdr = {
                { "MaSP", "Mã SP" },
                { "TenSP", "Tên sản phẩm" },
                { "DonViTinh", "ĐVT" },
                { "QuyCach", "Quy cách" },
                { "DonGia", "Đơn giá" },
                { "SoLuongTon", "Tồn kho" },
                { "NgaySanXuat", "Ngày SX" },
                { "HanSuDung", "Hạn dùng" },
                { "MoTaSP", "Mô tả" },
                { "MaNhom", "Mã nhóm" },
                { "TenNhom", "Nhóm sản phẩm" },
                { "MaNSX", "Mã NSX" },
                { "TenNSX", "Nhà sản xuất" },
            };
            for (int i = 0; i < hdr.GetLength(0); i++)
                if (gridView.Columns.Contains(hdr[i, 0]))
                    gridView.Columns[hdr[i, 0]].HeaderText = hdr[i, 1];
            if (gridView.Columns.Contains("DonGia")) gridView.Columns["DonGia"].DefaultCellStyle.Format = "N0";
            if (gridView.Columns.Contains("NgaySanXuat")) gridView.Columns["NgaySanXuat"].DefaultCellStyle.Format = "dd/MM/yyyy";
            if (gridView.Columns.Contains("HanSuDung")) gridView.Columns["HanSuDung"].DefaultCellStyle.Format = "dd/MM/yyyy";
            if (gridView.Columns.Contains("MaSP")) gridView.Columns["MaSP"].Width = 65;
            if (gridView.Columns.Contains("TenSP")) gridView.Columns["TenSP"].Width = 195;
            if (gridView.Columns.Contains("DonViTinh")) gridView.Columns["DonViTinh"].Width = 50;
            if (gridView.Columns.Contains("QuyCach")) gridView.Columns["QuyCach"].Width = 70;
            if (gridView.Columns.Contains("DonGia")) gridView.Columns["DonGia"].Width = 82;
            if (gridView.Columns.Contains("SoLuongTon")) gridView.Columns["SoLuongTon"].Width = 70;
            if (gridView.Columns.Contains("NgaySanXuat")) gridView.Columns["NgaySanXuat"].Width = 96;
            if (gridView.Columns.Contains("HanSuDung")) gridView.Columns["HanSuDung"].Width = 96;
            if (gridView.Columns.Contains("MoTaSP")) gridView.Columns["MoTaSP"].Width = 190;
            if (gridView.Columns.Contains("TenNhom")) gridView.Columns["TenNhom"].Width = 115;
            if (gridView.Columns.Contains("TenNSX")) gridView.Columns["TenNSX"].Width = 185;
        }

        private void frmSanPham_Load(object sender, EventArgs e)
        {
            LoadCombos();
            LoadGrid();
            btnThem_Click(sender, e);
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            LoadGrid();
        }

        private void btnLoadGrid_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            LoadCombos();
            LoadGrid();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            isAdding = true;
            txtMaSP.ReadOnly = true;
            txtMaSP.Text = dal.taoMaMoi();
            txtTenSP.Clear();
            if (cbDonViTinh.Items.Count > 0) cbDonViTinh.SelectedIndex = 0;
            if (cbQuyCach.Items.Count > 0) cbQuyCach.SelectedIndex = 0;
            txtDonGia.Text = "0";
            txtSoLuongTon.Text = "0";
            dtpNgaySanXuat.Value = DateTime.Today;
            dtpHanSuDung.Value = DateTime.Today.AddYears(2);
            if (cbMaNhom.Items.Count > 0) cbMaNhom.SelectedIndex = 0;
            if (cbMaNSX.Items.Count > 0) cbMaNSX.SelectedIndex = 0;
            txtMoTaSP.Clear();
            gridView.ClearSelection();
            txtTenSP.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                string maSP = txtMaSP.Text.Trim();
                string tenSP = txtTenSP.Text.Trim();
                string donViTinh = cbDonViTinh.Text.Trim();
                string quyCach = cbQuyCach.Text.Trim();
                if (!decimal.TryParse(txtDonGia.Text.Trim(), out decimal donGia) || donGia < 0)
                {
                    MessageBox.Show("Đơn giá (VNĐ) phải là số không âm!");
                    txtDonGia.Focus();
                    return;
                }
                if (!int.TryParse(txtSoLuongTon.Text.Trim(), out int soLuongTon) || soLuongTon < 0)
                {
                    MessageBox.Show("Số lượng tồn phải là số nguyên không âm!");
                    txtSoLuongTon.Focus();
                    return;
                }
                DateTime ngaySanXuat = dtpNgaySanXuat.Value.Date;
                DateTime hanSuDung = dtpHanSuDung.Value.Date;
                string maNhom = cbMaNhom.SelectedValue == null ? "" : cbMaNhom.SelectedValue.ToString();
                string maNSX = cbMaNSX.SelectedValue == null ? "" : cbMaNSX.SelectedValue.ToString();
                string moTaSP = txtMoTaSP.Text.Trim();
                if (maSP == "" || tenSP == "" || donViTinh == "" || quyCach == "" || maNhom == "" || maNSX == "")
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ các thông tin bắt buộc (*)!");
                    return;
                }
                if (hanSuDung <= ngaySanXuat)
                {
                    MessageBox.Show("Hạn sử dụng phải sau ngày sản xuất!");
                    return;
                }

                if (isAdding)
                    dal.addSanPham(maSP, tenSP, donViTinh, quyCach, donGia, soLuongTon, ngaySanXuat, hanSuDung, maNhom, maNSX, moTaSP);
                else
                    dal.updateSanPham(maSP, tenSP, donViTinh, quyCach, donGia, soLuongTon, ngaySanXuat, hanSuDung, maNhom, maNSX, moTaSP);

                LoadGrid();
                MessageBox.Show("Đã lưu dữ liệu thành công!");
                btnThem_Click(sender, e);
            }
            catch (Exception ex)
            {
                TienIch.BaoLoi(ex);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                string ma = txtMaSP.Text.Trim();
                if (ma == "" || isAdding) return;
                if (MessageBox.Show("Bạn có chắc muốn xóa " + ma + "?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    dal.deleteSanPham(ma);
                    LoadGrid();
                    btnThem_Click(sender, e);
                }
            }
            catch (Exception ex)
            {
                TienIch.BaoLoi(ex);
            }
        }

        private void gridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            isAdding = false;
            DataGridViewRow r = gridView.Rows[e.RowIndex];
            txtMaSP.ReadOnly = true;
            txtMaSP.Text = Convert.ToString(r.Cells["MaSP"].Value);
            txtTenSP.Text = Convert.ToString(r.Cells["TenSP"].Value);
            string dvt = Convert.ToString(r.Cells["DonViTinh"].Value).Trim();
            if (!string.IsNullOrEmpty(dvt) && !cbDonViTinh.Items.Contains(dvt)) cbDonViTinh.Items.Add(dvt);
            cbDonViTinh.SelectedItem = dvt;
            string qc = Convert.ToString(r.Cells["QuyCach"].Value).Trim();
            if (!string.IsNullOrEmpty(qc) && !cbQuyCach.Items.Contains(qc)) cbQuyCach.Items.Add(qc);
            cbQuyCach.SelectedItem = qc;
            txtDonGia.Text = Convert.ToString(r.Cells["DonGia"].Value);
            txtSoLuongTon.Text = Convert.ToString(r.Cells["SoLuongTon"].Value);
            if (r.Cells["NgaySanXuat"].Value is DateTime dNgaySanXuat) dtpNgaySanXuat.Value = dNgaySanXuat;
            if (r.Cells["HanSuDung"].Value is DateTime dHanSuDung) dtpHanSuDung.Value = dHanSuDung;
            cbMaNhom.SelectedValue = r.Cells["MaNhom"].Value;
            cbMaNSX.SelectedValue = r.Cells["MaNSX"].Value;
            txtMoTaSP.Text = Convert.ToString(r.Cells["MoTaSP"].Value);
        }

        private void btnLienKet_Click(object sender, EventArgs e)
        {
            if (isAdding || txtMaSP.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng chọn một sản phẩm trong danh sách (hoặc lưu sản phẩm mới trước)!");
                return;
            }
            frmSanPhamLienKet f = new frmSanPhamLienKet(txtMaSP.Text.Trim(), txtTenSP.Text.Trim());
            f.ShowDialog();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
