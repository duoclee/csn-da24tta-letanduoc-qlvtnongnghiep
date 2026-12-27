namespace QuanLyCuaHangVatTuNongNghiep
{
    partial class frmSanPhamLienKet
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblSec1;
        private DataGridView gridThanhPhan;
        private Label lblTP;
        private ComboBox cbThanhPhan;
        private Label lblTLTP;
        private TextBox txtTLTP;
        private Button btnLuuTP;
        private Button btnXoaTP;
        private Label lblSec2;
        private DataGridView gridCayTrong;
        private Label lblCT;
        private ComboBox cbCayTrong;
        private Label lblSLCT;
        private TextBox txtSLCT;
        private Button btnLuuCT;
        private Button btnXoaCT;
        private Button btnThoat;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblSec1 = new Label();
            gridThanhPhan = new DataGridView();
            lblTP = new Label();
            cbThanhPhan = new ComboBox();
            lblTLTP = new Label();
            txtTLTP = new TextBox();
            btnLuuTP = new Button();
            btnXoaTP = new Button();
            lblSec2 = new Label();
            gridCayTrong = new DataGridView();
            lblCT = new Label();
            cbCayTrong = new ComboBox();
            lblSLCT = new Label();
            txtSLCT = new TextBox();
            btnLuuCT = new Button();
            btnXoaCT = new Button();
            btnThoat = new Button();
            ((System.ComponentModel.ISupportInitialize)gridThanhPhan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridCayTrong).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 102, 51);
            lblTitle.Location = new Point(0, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(900, 40);
            lblTitle.TabIndex = 0;
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.UseMnemonic = false;
            // 
            // lblSec1
            // 
            lblSec1.AutoSize = true;
            lblSec1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSec1.Location = new Point(30, 62);
            lblSec1.Name = "lblSec1";
            lblSec1.Size = new Size(509, 25);
            lblSec1.TabIndex = 1;
            lblSec1.Text = "THÀNH PHẦN / HOẠT CHẤT CỦA SẢN PHẨM (tỷ lệ - %)";
            // 
            // gridThanhPhan
            // 
            gridThanhPhan.AllowUserToAddRows = false;
            gridThanhPhan.AllowUserToDeleteRows = false;
            gridThanhPhan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridThanhPhan.BackgroundColor = Color.White;
            gridThanhPhan.ColumnHeadersHeight = 29;
            gridThanhPhan.Location = new Point(30, 92);
            gridThanhPhan.MultiSelect = false;
            gridThanhPhan.Name = "gridThanhPhan";
            gridThanhPhan.ReadOnly = true;
            gridThanhPhan.RowHeadersVisible = false;
            gridThanhPhan.RowHeadersWidth = 51;
            gridThanhPhan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridThanhPhan.Size = new Size(840, 150);
            gridThanhPhan.TabIndex = 2;
            gridThanhPhan.CellClick += gridThanhPhan_CellClick;
            // 
            // lblTP
            // 
            lblTP.AutoSize = true;
            lblTP.Location = new Point(30, 257);
            lblTP.Name = "lblTP";
            lblTP.Size = new Size(102, 23);
            lblTP.TabIndex = 3;
            lblTP.Text = "Thành phần";
            // 
            // cbThanhPhan
            // 
            cbThanhPhan.DropDownStyle = ComboBoxStyle.DropDownList;
            cbThanhPhan.FormattingEnabled = true;
            cbThanhPhan.Location = new Point(140, 254);
            cbThanhPhan.Name = "cbThanhPhan";
            cbThanhPhan.Size = new Size(220, 31);
            cbThanhPhan.TabIndex = 4;
            // 
            // lblTLTP
            // 
            lblTLTP.AutoSize = true;
            lblTLTP.Location = new Point(378, 257);
            lblTLTP.Name = "lblTLTP";
            lblTLTP.Size = new Size(74, 23);
            lblTLTP.TabIndex = 5;
            lblTLTP.Text = "Tỷ lệ (%)";
            // 
            // txtTLTP
            // 
            txtTLTP.Location = new Point(515, 254);
            txtTLTP.Name = "txtTLTP";
            txtTLTP.Size = new Size(65, 30);
            txtTLTP.TabIndex = 6;
            // 
            // btnLuuTP
            // 
            btnLuuTP.Location = new Point(595, 252);
            btnLuuTP.Name = "btnLuuTP";
            btnLuuTP.Size = new Size(160, 32);
            btnLuuTP.TabIndex = 7;
            btnLuuTP.Text = "Thêm / Cập nhật";
            btnLuuTP.UseVisualStyleBackColor = true;
            btnLuuTP.Click += btnLuuTP_Click;
            // 
            // btnXoaTP
            // 
            btnXoaTP.Location = new Point(770, 252);
            btnXoaTP.Name = "btnXoaTP";
            btnXoaTP.Size = new Size(100, 32);
            btnXoaTP.TabIndex = 8;
            btnXoaTP.Text = "Xóa";
            btnXoaTP.UseVisualStyleBackColor = true;
            btnXoaTP.Click += btnXoaTP_Click;
            // 
            // lblSec2
            // 
            lblSec2.AutoSize = true;
            lblSec2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSec2.Location = new Point(30, 312);
            lblSec2.Name = "lblSec2";
            lblSec2.Size = new Size(578, 25);
            lblSec2.TabIndex = 9;
            lblSec2.Text = "CÂY TRỒNG SỬ DỤNG SẢN PHẨM (SLCT: lượng dùng cho 1 ha)";
            // 
            // gridCayTrong
            // 
            gridCayTrong.AllowUserToAddRows = false;
            gridCayTrong.AllowUserToDeleteRows = false;
            gridCayTrong.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridCayTrong.BackgroundColor = Color.White;
            gridCayTrong.ColumnHeadersHeight = 29;
            gridCayTrong.Location = new Point(30, 342);
            gridCayTrong.MultiSelect = false;
            gridCayTrong.Name = "gridCayTrong";
            gridCayTrong.ReadOnly = true;
            gridCayTrong.RowHeadersVisible = false;
            gridCayTrong.RowHeadersWidth = 51;
            gridCayTrong.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridCayTrong.Size = new Size(840, 150);
            gridCayTrong.TabIndex = 10;
            gridCayTrong.CellClick += gridCayTrong_CellClick;
            // 
            // lblCT
            // 
            lblCT.AutoSize = true;
            lblCT.Location = new Point(30, 507);
            lblCT.Name = "lblCT";
            lblCT.Size = new Size(85, 23);
            lblCT.TabIndex = 11;
            lblCT.Text = "Cây trồng";
            // 
            // cbCayTrong
            // 
            cbCayTrong.DropDownStyle = ComboBoxStyle.DropDownList;
            cbCayTrong.FormattingEnabled = true;
            cbCayTrong.Location = new Point(140, 504);
            cbCayTrong.Name = "cbCayTrong";
            cbCayTrong.Size = new Size(220, 31);
            cbCayTrong.TabIndex = 12;
            // 
            // lblSLCT
            // 
            lblSLCT.AutoSize = true;
            lblSLCT.Location = new Point(378, 507);
            lblSLCT.Name = "lblSLCT";
            lblSLCT.Size = new Size(129, 23);
            lblSLCT.TabIndex = 13;
            lblSLCT.Text = "Lượng dùng/ha";
            // 
            // txtSLCT
            // 
            txtSLCT.Location = new Point(515, 504);
            txtSLCT.Name = "txtSLCT";
            txtSLCT.Size = new Size(65, 30);
            txtSLCT.TabIndex = 14;
            // 
            // btnLuuCT
            // 
            btnLuuCT.Location = new Point(595, 502);
            btnLuuCT.Name = "btnLuuCT";
            btnLuuCT.Size = new Size(160, 32);
            btnLuuCT.TabIndex = 15;
            btnLuuCT.Text = "Thêm / Cập nhật";
            btnLuuCT.UseVisualStyleBackColor = true;
            btnLuuCT.Click += btnLuuCT_Click;
            // 
            // btnXoaCT
            // 
            btnXoaCT.Location = new Point(770, 502);
            btnXoaCT.Name = "btnXoaCT";
            btnXoaCT.Size = new Size(100, 32);
            btnXoaCT.TabIndex = 16;
            btnXoaCT.Text = "Xóa";
            btnXoaCT.UseVisualStyleBackColor = true;
            btnXoaCT.Click += btnXoaCT_Click;
            // 
            // btnThoat
            // 
            btnThoat.Location = new Point(770, 554);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(100, 34);
            btnThoat.TabIndex = 17;
            btnThoat.Text = "Đóng";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // frmSanPhamLienKet
            // 
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(900, 606);
            Controls.Add(lblTitle);
            Controls.Add(lblSec1);
            Controls.Add(gridThanhPhan);
            Controls.Add(lblTP);
            Controls.Add(cbThanhPhan);
            Controls.Add(lblTLTP);
            Controls.Add(txtTLTP);
            Controls.Add(btnLuuTP);
            Controls.Add(btnXoaTP);
            Controls.Add(lblSec2);
            Controls.Add(gridCayTrong);
            Controls.Add(lblCT);
            Controls.Add(cbCayTrong);
            Controls.Add(lblSLCT);
            Controls.Add(txtSLCT);
            Controls.Add(btnLuuCT);
            Controls.Add(btnXoaCT);
            Controls.Add(btnThoat);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "frmSanPhamLienKet";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Thành phần và cây trồng của sản phẩm";
            Load += frmSanPhamLienKet_Load;
            ((System.ComponentModel.ISupportInitialize)gridThanhPhan).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridCayTrong).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
