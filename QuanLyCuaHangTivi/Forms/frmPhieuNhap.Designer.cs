namespace QuanLyCuaHangTivi.Forms
{
    partial class frmPhieuNhap
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPhieuNhap));
            lblTieuDe = new Label();
            groupBox1 = new GroupBox();
            lblTongTien = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            txtGhiChu = new TextBox();
            dtpNgayNhap = new DateTimePicker();
            cboNhaCungCap = new ComboBox();
            groupBox2 = new GroupBox();
            btnThem = new Button();
            txtSoLuong = new TextBox();
            txtDonGiaNhap = new TextBox();
            cboSanPham = new ComboBox();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            groupBox3 = new GroupBox();
            btnXemDanhSach = new Button();
            btnLuuPhieuNhap = new Button();
            dgvChiTiet = new DataGridView();
            colSanPhamID = new DataGridViewTextBoxColumn();
            colTenSanPham = new DataGridViewTextBoxColumn();
            colSoLuong = new DataGridViewTextBoxColumn();
            colDonGia = new DataGridViewTextBoxColumn();
            colThanhTien = new DataGridViewTextBoxColumn();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDe.ForeColor = Color.FromArgb(52, 73, 94);
            lblTieuDe.Location = new Point(544, 9);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(384, 46);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "QUẢN LÝ PHIẾU NHẬP";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblTongTien);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtGhiChu);
            groupBox1.Controls.Add(dtpNgayNhap);
            groupBox1.Controls.Add(cboNhaCungCap);
            groupBox1.Location = new Point(26, 67);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(671, 224);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin phiếu nhập";
            // 
            // lblTongTien
            // 
            lblTongTien.AutoSize = true;
            lblTongTien.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTongTien.ForeColor = Color.Red;
            lblTongTien.Location = new Point(245, 179);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(193, 31);
            lblTongTien.TabIndex = 6;
            lblTongTien.Text = "Tổng tiền : 0 VND";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(76, 137);
            label4.Name = "label4";
            label4.Size = new Size(58, 20);
            label4.TabIndex = 5;
            label4.Text = "Ghi chú";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(76, 95);
            label3.Name = "label3";
            label3.Size = new Size(81, 20);
            label3.TabIndex = 4;
            label3.Text = "Ngày nhập";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(76, 47);
            label2.Name = "label2";
            label2.Size = new Size(100, 20);
            label2.TabIndex = 3;
            label2.Text = "Nhà cung cấp";
            // 
            // txtGhiChu
            // 
            txtGhiChu.Location = new Point(286, 130);
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(250, 27);
            txtGhiChu.TabIndex = 2;
            // 
            // dtpNgayNhap
            // 
            dtpNgayNhap.Location = new Point(286, 90);
            dtpNgayNhap.Name = "dtpNgayNhap";
            dtpNgayNhap.Size = new Size(250, 27);
            dtpNgayNhap.TabIndex = 1;
            // 
            // cboNhaCungCap
            // 
            cboNhaCungCap.FormattingEnabled = true;
            cboNhaCungCap.Location = new Point(274, 44);
            cboNhaCungCap.Name = "cboNhaCungCap";
            cboNhaCungCap.Size = new Size(284, 28);
            cboNhaCungCap.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            groupBox2.Controls.Add(btnThem);
            groupBox2.Controls.Add(txtSoLuong);
            groupBox2.Controls.Add(txtDonGiaNhap);
            groupBox2.Controls.Add(cboSanPham);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label6);
            groupBox2.Location = new Point(759, 67);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(596, 224);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "Khung nhập chi tiết";
            // 
            // btnThem
            // 
            btnThem.Location = new Point(284, 179);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(177, 29);
            btnThem.TabIndex = 7;
            btnThem.Text = "Thêm sản phẩm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // txtSoLuong
            // 
            txtSoLuong.Location = new Point(299, 88);
            txtSoLuong.Name = "txtSoLuong";
            txtSoLuong.Size = new Size(217, 27);
            txtSoLuong.TabIndex = 6;
            // 
            // txtDonGiaNhap
            // 
            txtDonGiaNhap.Location = new Point(299, 130);
            txtDonGiaNhap.Name = "txtDonGiaNhap";
            txtDonGiaNhap.Size = new Size(208, 27);
            txtDonGiaNhap.TabIndex = 5;
            // 
            // cboSanPham
            // 
            cboSanPham.FormattingEnabled = true;
            cboSanPham.Location = new Point(284, 47);
            cboSanPham.Name = "cboSanPham";
            cboSanPham.Size = new Size(232, 28);
            cboSanPham.TabIndex = 4;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(70, 137);
            label8.Name = "label8";
            label8.Size = new Size(99, 20);
            label8.TabIndex = 2;
            label8.Text = "Đơn giá nhập";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(70, 95);
            label7.Name = "label7";
            label7.Size = new Size(69, 20);
            label7.TabIndex = 1;
            label7.Text = "Số lượng";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(70, 45);
            label6.Name = "label6";
            label6.Size = new Size(75, 20);
            label6.TabIndex = 0;
            label6.Text = "Sản phẩm";
            // 
            // groupBox3
            // 
            groupBox3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox3.Controls.Add(btnXemDanhSach);
            groupBox3.Controls.Add(btnLuuPhieuNhap);
            groupBox3.Controls.Add(dgvChiTiet);
            groupBox3.Location = new Point(26, 324);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(1329, 314);
            groupBox3.TabIndex = 3;
            groupBox3.TabStop = false;
            groupBox3.Text = "Danh sách hàng chờ nhập";
            // 
            // btnXemDanhSach
            // 
            btnXemDanhSach.Location = new Point(960, 241);
            btnXemDanhSach.Name = "btnXemDanhSach";
            btnXemDanhSach.Size = new Size(140, 29);
            btnXemDanhSach.TabIndex = 2;
            btnXemDanhSach.Text = "Tải danh sách";
            btnXemDanhSach.UseVisualStyleBackColor = true;
            btnXemDanhSach.Click += btnXemDanhSach_Click;
            // 
            // btnLuuPhieuNhap
            // 
            btnLuuPhieuNhap.Location = new Point(323, 241);
            btnLuuPhieuNhap.Name = "btnLuuPhieuNhap";
            btnLuuPhieuNhap.Size = new Size(125, 29);
            btnLuuPhieuNhap.TabIndex = 1;
            btnLuuPhieuNhap.Text = "Lưu phiếu nhập";
            btnLuuPhieuNhap.UseVisualStyleBackColor = true;
            btnLuuPhieuNhap.Click += btnLuuPhieuNhap_Click;
            // 
            // dgvChiTiet
            // 
            dgvChiTiet.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvChiTiet.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvChiTiet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvChiTiet.Columns.AddRange(new DataGridViewColumn[] { colSanPhamID, colTenSanPham, colSoLuong, colDonGia, colThanhTien });
            dgvChiTiet.Location = new Point(24, 26);
            dgvChiTiet.Name = "dgvChiTiet";
            dgvChiTiet.RowHeadersWidth = 51;
            dgvChiTiet.Size = new Size(1286, 209);
            dgvChiTiet.TabIndex = 0;
            dgvChiTiet.CellEndEdit += dgvChiTiet_CellEndEdit;
            // 
            // colSanPhamID
            // 
            colSanPhamID.DataPropertyName = "colSanPhamID";
            colSanPhamID.HeaderText = "Sản phẩm";
            colSanPhamID.MinimumWidth = 6;
            colSanPhamID.Name = "colSanPhamID";
            // 
            // colTenSanPham
            // 
            colTenSanPham.DataPropertyName = "colTenSanPham";
            colTenSanPham.HeaderText = "Tên sản phẩm";
            colTenSanPham.MinimumWidth = 6;
            colTenSanPham.Name = "colTenSanPham";
            // 
            // colSoLuong
            // 
            colSoLuong.DataPropertyName = "colSoLuong";
            colSoLuong.HeaderText = "Số lượng";
            colSoLuong.MinimumWidth = 6;
            colSoLuong.Name = "colSoLuong";
            // 
            // colDonGia
            // 
            colDonGia.DataPropertyName = "colDonGia";
            colDonGia.HeaderText = "Đơn giá nhập";
            colDonGia.MinimumWidth = 6;
            colDonGia.Name = "colDonGia";
            // 
            // colThanhTien
            // 
            colThanhTien.DataPropertyName = "colThanhTien";
            colThanhTien.HeaderText = "Thành tiền";
            colThanhTien.MinimumWidth = 6;
            colThanhTien.Name = "colThanhTien";
            // 
            // frmPhieuNhap
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1367, 650);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(lblTieuDe);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmPhieuNhap";
            Text = "Phiếu nhập";
            Load += frmPhieuNhap_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Label lblTongTien;
        private Label label4;
        private Label label3;
        private Label label2;
        private TextBox txtGhiChu;
        private DateTimePicker dtpNgayNhap;
        private ComboBox cboNhaCungCap;
        private ComboBox cboSanPham;
        private Label label8;
        private Label label7;
        private Label label6;
        private GroupBox groupBox3;
        private TextBox txtSoLuong;
        private TextBox txtDonGiaNhap;
        private Button btnLuuPhieuNhap;
        private DataGridView dgvChiTiet;
        private Button btnThem;
        private DataGridViewTextBoxColumn colSanPhamID;
        private DataGridViewTextBoxColumn colTenSanPham;
        private DataGridViewTextBoxColumn colSoLuong;
        private DataGridViewTextBoxColumn colDonGia;
        private DataGridViewTextBoxColumn colThanhTien;
        private Button btnXemDanhSach;
    }
}