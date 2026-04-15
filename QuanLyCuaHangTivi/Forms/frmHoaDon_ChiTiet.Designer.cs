namespace QuanLyCuaHangTivi.Forms
{
    partial class frmHoaDon_ChiTiet
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmHoaDon_ChiTiet));
            groupBoxThongTinChung = new GroupBox();
            btnThemNhanhKhachHang = new Button();
            txtGhiChuHoaDon = new TextBox();
            lblGhiChu = new Label();
            cboKhachHang = new ComboBox();
            lblKhachHang = new Label();
            cboNhanVien = new ComboBox();
            lblNhanVien = new Label();
            groupBoxChiTiet = new GroupBox();
            btnXoa = new Button();
            btnXacNhanBan = new Button();
            numDonGiaBan = new NumericUpDown();
            lblDonGia = new Label();
            numSoLuongBan = new NumericUpDown();
            lblSoLuong = new Label();
            cboSanPham = new ComboBox();
            lblSanPham = new Label();
            dgvHoaDonChiTiet = new DataGridView();
            SanPhamID = new DataGridViewTextBoxColumn();
            TenSanPham = new DataGridViewTextBoxColumn();
            DonGiaBan = new DataGridViewTextBoxColumn();
            SoLuongBan = new DataGridViewTextBoxColumn();
            ThanhTien = new DataGridViewTextBoxColumn();
            btnLuuHoaDon = new Button();
            btnThoat = new Button();
            groupBox1 = new GroupBox();
            radTraGop = new RadioButton();
            radTraHet = new RadioButton();
            groupBox2 = new GroupBox();
            radQuetThe = new RadioButton();
            radChuyenKhoan = new RadioButton();
            radTienMat = new RadioButton();
            picQRCode = new PictureBox();
            groupBoxThongTinChung.SuspendLayout();
            groupBoxChiTiet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numDonGiaBan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSoLuongBan).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvHoaDonChiTiet).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picQRCode).BeginInit();
            SuspendLayout();
            // 
            // groupBoxThongTinChung
            // 
            groupBoxThongTinChung.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxThongTinChung.Controls.Add(btnThemNhanhKhachHang);
            groupBoxThongTinChung.Controls.Add(txtGhiChuHoaDon);
            groupBoxThongTinChung.Controls.Add(lblGhiChu);
            groupBoxThongTinChung.Controls.Add(cboKhachHang);
            groupBoxThongTinChung.Controls.Add(lblKhachHang);
            groupBoxThongTinChung.Controls.Add(cboNhanVien);
            groupBoxThongTinChung.Controls.Add(lblNhanVien);
            groupBoxThongTinChung.Location = new Point(16, 18);
            groupBoxThongTinChung.Margin = new Padding(4, 5, 4, 5);
            groupBoxThongTinChung.Name = "groupBoxThongTinChung";
            groupBoxThongTinChung.Padding = new Padding(4, 5, 4, 5);
            groupBoxThongTinChung.Size = new Size(832, 154);
            groupBoxThongTinChung.TabIndex = 0;
            groupBoxThongTinChung.TabStop = false;
            groupBoxThongTinChung.Text = "Thông tin hóa đơn";
            // 
            // btnThemNhanhKhachHang
            // 
            btnThemNhanhKhachHang.Location = new Point(733, 43);
            btnThemNhanhKhachHang.Name = "btnThemNhanhKhachHang";
            btnThemNhanhKhachHang.Size = new Size(24, 29);
            btnThemNhanhKhachHang.TabIndex = 6;
            btnThemNhanhKhachHang.Text = "+";
            btnThemNhanhKhachHang.UseVisualStyleBackColor = true;
            btnThemNhanhKhachHang.Click += btnThemNhanhKhachHang_Click;
            // 
            // txtGhiChuHoaDon
            // 
            txtGhiChuHoaDon.Location = new Point(173, 92);
            txtGhiChuHoaDon.Margin = new Padding(4, 5, 4, 5);
            txtGhiChuHoaDon.Name = "txtGhiChuHoaDon";
            txtGhiChuHoaDon.Size = new Size(584, 27);
            txtGhiChuHoaDon.TabIndex = 5;
            // 
            // lblGhiChu
            // 
            lblGhiChu.AutoSize = true;
            lblGhiChu.Location = new Point(27, 97);
            lblGhiChu.Margin = new Padding(4, 0, 4, 0);
            lblGhiChu.Name = "lblGhiChu";
            lblGhiChu.Size = new Size(120, 20);
            lblGhiChu.TabIndex = 4;
            lblGhiChu.Text = "Ghi chú hóa đơn:";
            // 
            // cboKhachHang
            // 
            cboKhachHang.FormattingEnabled = true;
            cboKhachHang.Location = new Point(531, 43);
            cboKhachHang.Margin = new Padding(4, 5, 4, 5);
            cboKhachHang.Name = "cboKhachHang";
            cboKhachHang.Size = new Size(166, 28);
            cboKhachHang.TabIndex = 3;
            // 
            // lblKhachHang
            // 
            lblKhachHang.AutoSize = true;
            lblKhachHang.Location = new Point(402, 43);
            lblKhachHang.Margin = new Padding(4, 0, 4, 0);
            lblKhachHang.Name = "lblKhachHang";
            lblKhachHang.Size = new Size(109, 20);
            lblKhachHang.TabIndex = 2;
            lblKhachHang.Text = "Khách hàng (*):";
            // 
            // cboNhanVien
            // 
            cboNhanVien.FormattingEnabled = true;
            cboNhanVien.Location = new Point(173, 38);
            cboNhanVien.Margin = new Padding(4, 5, 4, 5);
            cboNhanVien.Name = "cboNhanVien";
            cboNhanVien.Size = new Size(159, 28);
            cboNhanVien.TabIndex = 1;
            // 
            // lblNhanVien
            // 
            lblNhanVien.AutoSize = true;
            lblNhanVien.Location = new Point(27, 43);
            lblNhanVien.Margin = new Padding(4, 0, 4, 0);
            lblNhanVien.Name = "lblNhanVien";
            lblNhanVien.Size = new Size(123, 20);
            lblNhanVien.TabIndex = 0;
            lblNhanVien.Text = "Nhân viên lập (*):";
            // 
            // groupBoxChiTiet
            // 
            groupBoxChiTiet.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxChiTiet.Controls.Add(btnXoa);
            groupBoxChiTiet.Controls.Add(btnXacNhanBan);
            groupBoxChiTiet.Controls.Add(numDonGiaBan);
            groupBoxChiTiet.Controls.Add(lblDonGia);
            groupBoxChiTiet.Controls.Add(numSoLuongBan);
            groupBoxChiTiet.Controls.Add(lblSoLuong);
            groupBoxChiTiet.Controls.Add(cboSanPham);
            groupBoxChiTiet.Controls.Add(lblSanPham);
            groupBoxChiTiet.Location = new Point(16, 182);
            groupBoxChiTiet.Margin = new Padding(4, 5, 4, 5);
            groupBoxChiTiet.Name = "groupBoxChiTiet";
            groupBoxChiTiet.Padding = new Padding(4, 5, 4, 5);
            groupBoxChiTiet.Size = new Size(1013, 170);
            groupBoxChiTiet.TabIndex = 1;
            groupBoxChiTiet.TabStop = false;
            groupBoxChiTiet.Text = "Thông tin chi tiết hóa đơn";
            // 
            // btnXoa
            // 
            btnXoa.ForeColor = Color.Red;
            btnXoa.Location = new Point(816, 87);
            btnXoa.Margin = new Padding(4, 5, 4, 5);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(100, 35);
            btnXoa.TabIndex = 7;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnXacNhanBan
            // 
            btnXacNhanBan.Location = new Point(803, 42);
            btnXacNhanBan.Margin = new Padding(4, 5, 4, 5);
            btnXacNhanBan.Name = "btnXacNhanBan";
            btnXacNhanBan.Size = new Size(127, 35);
            btnXacNhanBan.TabIndex = 6;
            btnXacNhanBan.Text = "Xác nhận bán";
            btnXacNhanBan.UseVisualStyleBackColor = true;
            btnXacNhanBan.Click += btnXacNhanBan_Click;
            // 
            // numDonGiaBan
            // 
            numDonGiaBan.Location = new Point(603, 76);
            numDonGiaBan.Margin = new Padding(4, 5, 4, 5);
            numDonGiaBan.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numDonGiaBan.Name = "numDonGiaBan";
            numDonGiaBan.Size = new Size(160, 27);
            numDonGiaBan.TabIndex = 5;
            numDonGiaBan.TextAlign = HorizontalAlignment.Right;
            numDonGiaBan.ThousandsSeparator = true;
            // 
            // lblDonGia
            // 
            lblDonGia.AutoSize = true;
            lblDonGia.Location = new Point(599, 52);
            lblDonGia.Margin = new Padding(4, 0, 4, 0);
            lblDonGia.Name = "lblDonGia";
            lblDonGia.Size = new Size(114, 20);
            lblDonGia.TabIndex = 4;
            lblDonGia.Text = "Đơn giá bán (*):";
            // 
            // numSoLuongBan
            // 
            numSoLuongBan.Location = new Point(443, 76);
            numSoLuongBan.Margin = new Padding(4, 5, 4, 5);
            numSoLuongBan.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numSoLuongBan.Name = "numSoLuongBan";
            numSoLuongBan.Size = new Size(133, 27);
            numSoLuongBan.TabIndex = 3;
            numSoLuongBan.TextAlign = HorizontalAlignment.Right;
            numSoLuongBan.ThousandsSeparator = true;
            // 
            // lblSoLuong
            // 
            lblSoLuong.AutoSize = true;
            lblSoLuong.Location = new Point(439, 52);
            lblSoLuong.Margin = new Padding(4, 0, 4, 0);
            lblSoLuong.Name = "lblSoLuong";
            lblSoLuong.Size = new Size(121, 20);
            lblSoLuong.TabIndex = 2;
            lblSoLuong.Text = "Số lượng bán (*):";
            // 
            // cboSanPham
            // 
            cboSanPham.FormattingEnabled = true;
            cboSanPham.Location = new Point(31, 49);
            cboSanPham.Margin = new Padding(4, 5, 4, 5);
            cboSanPham.Name = "cboSanPham";
            cboSanPham.Size = new Size(359, 28);
            cboSanPham.TabIndex = 1;
            cboSanPham.SelectionChangeCommitted += cboSanPham_SelectionChangeCommitted;
            // 
            // lblSanPham
            // 
            lblSanPham.AutoSize = true;
            lblSanPham.Location = new Point(27, 25);
            lblSanPham.Margin = new Padding(4, 0, 4, 0);
            lblSanPham.Name = "lblSanPham";
            lblSanPham.Size = new Size(98, 20);
            lblSanPham.TabIndex = 0;
            lblSanPham.Text = "Sản phẩm (*):";
            // 
            // dgvHoaDonChiTiet
            // 
            dgvHoaDonChiTiet.AllowUserToAddRows = false;
            dgvHoaDonChiTiet.AllowUserToDeleteRows = false;
            dgvHoaDonChiTiet.AllowUserToOrderColumns = true;
            dgvHoaDonChiTiet.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvHoaDonChiTiet.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHoaDonChiTiet.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHoaDonChiTiet.Columns.AddRange(new DataGridViewColumn[] { SanPhamID, TenSanPham, DonGiaBan, SoLuongBan, ThanhTien });
            dgvHoaDonChiTiet.Location = new Point(16, 375);
            dgvHoaDonChiTiet.Margin = new Padding(4, 5, 4, 5);
            dgvHoaDonChiTiet.MultiSelect = false;
            dgvHoaDonChiTiet.Name = "dgvHoaDonChiTiet";
            dgvHoaDonChiTiet.ReadOnly = true;
            dgvHoaDonChiTiet.RowHeadersWidth = 51;
            dgvHoaDonChiTiet.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHoaDonChiTiet.Size = new Size(1304, 231);
            dgvHoaDonChiTiet.TabIndex = 2;
            // 
            // SanPhamID
            // 
            SanPhamID.DataPropertyName = "SanPhamID";
            SanPhamID.HeaderText = "ID";
            SanPhamID.MinimumWidth = 6;
            SanPhamID.Name = "SanPhamID";
            SanPhamID.ReadOnly = true;
            // 
            // TenSanPham
            // 
            TenSanPham.DataPropertyName = "TenSanPham";
            TenSanPham.HeaderText = "Tên sản phẩm";
            TenSanPham.MinimumWidth = 6;
            TenSanPham.Name = "TenSanPham";
            TenSanPham.ReadOnly = true;
            // 
            // DonGiaBan
            // 
            DonGiaBan.DataPropertyName = "DonGiaBan";
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle1.Format = "N0";
            DonGiaBan.DefaultCellStyle = dataGridViewCellStyle1;
            DonGiaBan.HeaderText = "Đơn giá bán";
            DonGiaBan.MinimumWidth = 6;
            DonGiaBan.Name = "DonGiaBan";
            DonGiaBan.ReadOnly = true;
            // 
            // SoLuongBan
            // 
            SoLuongBan.DataPropertyName = "SoLuongBan";
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle2.NullValue = null;
            SoLuongBan.DefaultCellStyle = dataGridViewCellStyle2;
            SoLuongBan.HeaderText = "Số lượng bán";
            SoLuongBan.MinimumWidth = 6;
            SoLuongBan.Name = "SoLuongBan";
            SoLuongBan.ReadOnly = true;
            // 
            // ThanhTien
            // 
            ThanhTien.DataPropertyName = "ThanhTien";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.Blue;
            dataGridViewCellStyle3.Format = "N0";
            ThanhTien.DefaultCellStyle = dataGridViewCellStyle3;
            ThanhTien.HeaderText = "Thành tiền";
            ThanhTien.MinimumWidth = 6;
            ThanhTien.Name = "ThanhTien";
            ThanhTien.ReadOnly = true;
            // 
            // btnLuuHoaDon
            // 
            btnLuuHoaDon.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnLuuHoaDon.Location = new Point(319, 631);
            btnLuuHoaDon.Margin = new Padding(4, 5, 4, 5);
            btnLuuHoaDon.Name = "btnLuuHoaDon";
            btnLuuHoaDon.Size = new Size(239, 46);
            btnLuuHoaDon.TabIndex = 3;
            btnLuuHoaDon.Text = "Lưu hóa đơn";
            btnLuuHoaDon.UseVisualStyleBackColor = true;
            btnLuuHoaDon.Click += btnLuuHoaDon_Click;
            // 
            // btnThoat
            // 
            btnThoat.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            btnThoat.Location = new Point(832, 631);
            btnThoat.Margin = new Padding(4, 5, 4, 5);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(228, 46);
            btnThoat.TabIndex = 5;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(radTraGop);
            groupBox1.Controls.Add(radTraHet);
            groupBox1.Location = new Point(852, 18);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(177, 152);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "Loại thanh toán";
            // 
            // radTraGop
            // 
            radTraGop.AutoSize = true;
            radTraGop.Location = new Point(32, 92);
            radTraGop.Name = "radTraGop";
            radTraGop.Size = new Size(81, 24);
            radTraGop.TabIndex = 1;
            radTraGop.TabStop = true;
            radTraGop.Text = "Trả góp";
            radTraGop.UseVisualStyleBackColor = true;
            // 
            // radTraHet
            // 
            radTraHet.AutoSize = true;
            radTraHet.Location = new Point(32, 48);
            radTraHet.Name = "radTraHet";
            radTraHet.Size = new Size(75, 24);
            radTraHet.TabIndex = 0;
            radTraHet.TabStop = true;
            radTraHet.Text = "Trả hết";
            radTraHet.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(radQuetThe);
            groupBox2.Controls.Add(radChuyenKhoan);
            groupBox2.Controls.Add(radTienMat);
            groupBox2.Location = new Point(1067, 18);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(253, 152);
            groupBox2.TabIndex = 7;
            groupBox2.TabStop = false;
            groupBox2.Text = "Phương thức thanh toán";
            // 
            // radQuetThe
            // 
            radQuetThe.AutoSize = true;
            radQuetThe.Location = new Point(22, 98);
            radQuetThe.Name = "radQuetThe";
            radQuetThe.Size = new Size(87, 24);
            radQuetThe.TabIndex = 4;
            radQuetThe.TabStop = true;
            radQuetThe.Text = "Quẹt thẻ";
            radQuetThe.UseVisualStyleBackColor = true;
            radQuetThe.CheckedChanged += radQuetThe_CheckedChanged;
            // 
            // radChuyenKhoan
            // 
            radChuyenKhoan.AutoSize = true;
            radChuyenKhoan.Location = new Point(22, 68);
            radChuyenKhoan.Name = "radChuyenKhoan";
            radChuyenKhoan.Size = new Size(122, 24);
            radChuyenKhoan.TabIndex = 3;
            radChuyenKhoan.TabStop = true;
            radChuyenKhoan.Text = "Chuyển khoản";
            radChuyenKhoan.UseVisualStyleBackColor = true;
            radChuyenKhoan.CheckedChanged += radChuyenKhoan_CheckedChanged;
            // 
            // radTienMat
            // 
            radTienMat.AutoSize = true;
            radTienMat.Location = new Point(22, 38);
            radTienMat.Name = "radTienMat";
            radTienMat.Size = new Size(88, 24);
            radTienMat.TabIndex = 2;
            radTienMat.TabStop = true;
            radTienMat.Text = "Tiền mặt";
            radTienMat.UseVisualStyleBackColor = true;
            radTienMat.CheckedChanged += radTienMat_CheckedChanged;
            // 
            // picQRCode
            // 
            picQRCode.Image = Properties.Resources.qrcode;
            picQRCode.Location = new Point(1067, 182);
            picQRCode.Name = "picQRCode";
            picQRCode.Size = new Size(253, 170);
            picQRCode.SizeMode = PictureBoxSizeMode.Zoom;
            picQRCode.TabIndex = 8;
            picQRCode.TabStop = false;
            picQRCode.Visible = false;
            // 
            // frmHoaDon_ChiTiet
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1340, 708);
            Controls.Add(picQRCode);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(btnThoat);
            Controls.Add(btnLuuHoaDon);
            Controls.Add(dgvHoaDonChiTiet);
            Controls.Add(groupBoxChiTiet);
            Controls.Add(groupBoxThongTinChung);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4, 5, 4, 5);
            Name = "frmHoaDon_ChiTiet";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hóa đơn chi tiết";
            Load += frmHoaDon_ChiTiet_Load;
            groupBoxThongTinChung.ResumeLayout(false);
            groupBoxThongTinChung.PerformLayout();
            groupBoxChiTiet.ResumeLayout(false);
            groupBoxChiTiet.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numDonGiaBan).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSoLuongBan).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvHoaDonChiTiet).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picQRCode).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxThongTinChung;
        private System.Windows.Forms.TextBox txtGhiChuHoaDon;
        private System.Windows.Forms.Label lblGhiChu;
        private System.Windows.Forms.ComboBox cboKhachHang;
        private System.Windows.Forms.Label lblKhachHang;
        private System.Windows.Forms.ComboBox cboNhanVien;
        private System.Windows.Forms.Label lblNhanVien;
        private System.Windows.Forms.GroupBox groupBoxChiTiet;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnXacNhanBan;
        private System.Windows.Forms.NumericUpDown numDonGiaBan;
        private System.Windows.Forms.Label lblDonGia;
        private System.Windows.Forms.NumericUpDown numSoLuongBan;
        private System.Windows.Forms.Label lblSoLuong;
        private System.Windows.Forms.ComboBox cboSanPham;
        private System.Windows.Forms.Label lblSanPham;
        private System.Windows.Forms.DataGridView dgvHoaDonChiTiet;
        private System.Windows.Forms.Button btnLuuHoaDon;
        private System.Windows.Forms.Button btnThoat;
        private DataGridViewTextBoxColumn SanPhamID;
        private DataGridViewTextBoxColumn TenSanPham;
        private DataGridViewTextBoxColumn DonGiaBan;
        private DataGridViewTextBoxColumn SoLuongBan;
        private DataGridViewTextBoxColumn ThanhTien;
        private Button btnThemNhanhKhachHang;
        private GroupBox groupBox1;
        private RadioButton radTraGop;
        private RadioButton radTraHet;
        private GroupBox groupBox2;
        private RadioButton radChuyenKhoan;
        private RadioButton radTienMat;
        private RadioButton radQuetThe;
        private PictureBox picQRCode;
    }
}