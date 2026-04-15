namespace QuanLyCuaHangTivi.Forms
{
    partial class frmBaoHanh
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBaoHanh));
            groupBox1 = new GroupBox();
            txtTimKiem = new TextBox();
            label7 = new Label();
            dtpNgayHetHan = new DateTimePicker();
            dtpNgayKichHoat = new DateTimePicker();
            cmbTrangThai = new ComboBox();
            txtSoSerial = new TextBox();
            cmbSanPham = new ComboBox();
            cmbHoaDon = new ComboBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            dgvBaoHanh = new DataGridView();
            MaHoaDon = new DataGridViewTextBoxColumn();
            TenSanPham = new DataGridViewTextBoxColumn();
            SoSerial = new DataGridViewTextBoxColumn();
            NgayKichHoat = new DataGridViewTextBoxColumn();
            NgayHetHan = new DataGridViewTextBoxColumn();
            TrangThai = new DataGridViewTextBoxColumn();
            btnThoat = new Button();
            btnHuy = new Button();
            btnLuu = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            btnXuatExcel = new Button();
            lblTieuDe = new Label();
            btnInPhieu = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBaoHanh).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtTimKiem);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(dtpNgayHetHan);
            groupBox1.Controls.Add(dtpNgayKichHoat);
            groupBox1.Controls.Add(cmbTrangThai);
            groupBox1.Controls.Add(txtSoSerial);
            groupBox1.Controls.Add(cmbSanPham);
            groupBox1.Controls.Add(cmbHoaDon);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(22, 55);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1099, 230);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Nhập dữ liệu bảo hành";
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(885, 107);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(125, 27);
            txtTimKiem.TabIndex = 13;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(885, 68);
            label7.Name = "label7";
            label7.Size = new Size(115, 20);
            label7.TabIndex = 12;
            label7.Text = "Tra cứu số serial";
            // 
            // dtpNgayHetHan
            // 
            dtpNgayHetHan.Location = new Point(540, 96);
            dtpNgayHetHan.Name = "dtpNgayHetHan";
            dtpNgayHetHan.Size = new Size(250, 27);
            dtpNgayHetHan.TabIndex = 11;
            // 
            // dtpNgayKichHoat
            // 
            dtpNgayKichHoat.Location = new Point(540, 41);
            dtpNgayKichHoat.Name = "dtpNgayKichHoat";
            dtpNgayKichHoat.Size = new Size(250, 27);
            dtpNgayKichHoat.TabIndex = 10;
            dtpNgayKichHoat.ValueChanged += dtpNgayKichHoat_ValueChanged;
            // 
            // cmbTrangThai
            // 
            cmbTrangThai.FormattingEnabled = true;
            cmbTrangThai.Location = new Point(540, 156);
            cmbTrangThai.Name = "cmbTrangThai";
            cmbTrangThai.Size = new Size(250, 28);
            cmbTrangThai.TabIndex = 9;
            // 
            // txtSoSerial
            // 
            txtSoSerial.Location = new Point(165, 159);
            txtSoSerial.Name = "txtSoSerial";
            txtSoSerial.Size = new Size(178, 27);
            txtSoSerial.TabIndex = 8;
            // 
            // cmbSanPham
            // 
            cmbSanPham.FormattingEnabled = true;
            cmbSanPham.Location = new Point(165, 93);
            cmbSanPham.Name = "cmbSanPham";
            cmbSanPham.Size = new Size(178, 28);
            cmbSanPham.TabIndex = 7;
            // 
            // cmbHoaDon
            // 
            cmbHoaDon.FormattingEnabled = true;
            cmbHoaDon.Location = new Point(165, 41);
            cmbHoaDon.Name = "cmbHoaDon";
            cmbHoaDon.Size = new Size(178, 28);
            cmbHoaDon.TabIndex = 6;
            cmbHoaDon.SelectedIndexChanged += cmbHoaDon_SelectedIndexChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(387, 159);
            label6.Name = "label6";
            label6.Size = new Size(75, 20);
            label6.TabIndex = 5;
            label6.Text = "Trạng thái";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(387, 93);
            label5.Name = "label5";
            label5.Size = new Size(97, 20);
            label5.TabIndex = 4;
            label5.Text = "Ngày hết hạn";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(387, 44);
            label4.Name = "label4";
            label4.Size = new Size(108, 20);
            label4.TabIndex = 3;
            label4.Text = "Ngày kích hoạt";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(44, 162);
            label3.Name = "label3";
            label3.Size = new Size(65, 20);
            label3.TabIndex = 2;
            label3.Text = "Số serial";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(44, 96);
            label2.Name = "label2";
            label2.Size = new Size(75, 20);
            label2.TabIndex = 1;
            label2.Text = "Sản phẩm";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(44, 44);
            label1.Name = "label1";
            label1.Size = new Size(89, 20);
            label1.TabIndex = 0;
            label1.Text = "Mã hoá đơn";
            // 
            // groupBox2
            // 
            groupBox2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox2.Controls.Add(dgvBaoHanh);
            groupBox2.Location = new Point(22, 316);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1331, 292);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách hoá đơn";
            // 
            // dgvBaoHanh
            // 
            dgvBaoHanh.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvBaoHanh.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBaoHanh.Columns.AddRange(new DataGridViewColumn[] { MaHoaDon, TenSanPham, SoSerial, NgayKichHoat, NgayHetHan, TrangThai });
            dgvBaoHanh.Location = new Point(6, 36);
            dgvBaoHanh.Name = "dgvBaoHanh";
            dgvBaoHanh.RowHeadersWidth = 51;
            dgvBaoHanh.Size = new Size(1319, 250);
            dgvBaoHanh.TabIndex = 0;
            // 
            // MaHoaDon
            // 
            MaHoaDon.DataPropertyName = "MaHoaDon";
            MaHoaDon.HeaderText = "Mã hoá đơn";
            MaHoaDon.MinimumWidth = 6;
            MaHoaDon.Name = "MaHoaDon";
            MaHoaDon.Width = 125;
            // 
            // TenSanPham
            // 
            TenSanPham.DataPropertyName = "TenSanPham";
            TenSanPham.HeaderText = "Tên sản phẩm";
            TenSanPham.MinimumWidth = 6;
            TenSanPham.Name = "TenSanPham";
            TenSanPham.Width = 125;
            // 
            // SoSerial
            // 
            SoSerial.DataPropertyName = "SoSerial";
            SoSerial.HeaderText = "Số serial";
            SoSerial.MinimumWidth = 6;
            SoSerial.Name = "SoSerial";
            SoSerial.Width = 125;
            // 
            // NgayKichHoat
            // 
            NgayKichHoat.DataPropertyName = "NgayKichHoat";
            NgayKichHoat.HeaderText = "Ngày kích hoạt";
            NgayKichHoat.MinimumWidth = 6;
            NgayKichHoat.Name = "NgayKichHoat";
            NgayKichHoat.Width = 125;
            // 
            // NgayHetHan
            // 
            NgayHetHan.DataPropertyName = "NgayHetHan";
            NgayHetHan.HeaderText = "Ngày hết hạn";
            NgayHetHan.MinimumWidth = 6;
            NgayHetHan.Name = "NgayHetHan";
            NgayHetHan.Width = 125;
            // 
            // TrangThai
            // 
            TrangThai.DataPropertyName = "TrangThai";
            TrangThai.HeaderText = "Trạng thái";
            TrangThai.MinimumWidth = 6;
            TrangThai.Name = "TrangThai";
            TrangThai.Width = 125;
            // 
            // btnThoat
            // 
            btnThoat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnThoat.BackColor = Color.MistyRose;
            btnThoat.Cursor = Cursors.Hand;
            btnThoat.FlatStyle = FlatStyle.Flat;
            btnThoat.Font = new Font("Segoe UI", 10.2F);
            btnThoat.ForeColor = SystemColors.Desktop;
            btnThoat.Location = new Point(1253, 218);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(106, 33);
            btnThoat.TabIndex = 38;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = false;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnHuy
            // 
            btnHuy.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnHuy.BackColor = Color.FromArgb(255, 255, 128);
            btnHuy.Cursor = Cursors.Hand;
            btnHuy.FlatStyle = FlatStyle.Flat;
            btnHuy.Font = new Font("Segoe UI", 10.2F);
            btnHuy.ForeColor = SystemColors.Desktop;
            btnHuy.Location = new Point(1253, 158);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(106, 33);
            btnHuy.TabIndex = 37;
            btnHuy.Text = "Huỷ";
            btnHuy.UseVisualStyleBackColor = false;
            btnHuy.Click += btnHuy_Click;
            // 
            // btnLuu
            // 
            btnLuu.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLuu.BackColor = Color.FromArgb(128, 255, 128);
            btnLuu.Cursor = Cursors.Hand;
            btnLuu.FlatStyle = FlatStyle.Flat;
            btnLuu.Font = new Font("Segoe UI", 10.2F);
            btnLuu.ForeColor = SystemColors.Desktop;
            btnLuu.Location = new Point(1253, 99);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(106, 33);
            btnLuu.TabIndex = 36;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnXoa
            // 
            btnXoa.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnXoa.BackColor = Color.Red;
            btnXoa.Cursor = Cursors.Hand;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 10.2F);
            btnXoa.ForeColor = SystemColors.Desktop;
            btnXoa.Location = new Point(1140, 218);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(106, 33);
            btnXoa.TabIndex = 35;
            btnXoa.Text = "Xoá";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSua.BackColor = Color.Yellow;
            btnSua.Cursor = Cursors.Hand;
            btnSua.FlatStyle = FlatStyle.Flat;
            btnSua.Font = new Font("Segoe UI", 10.2F);
            btnSua.ForeColor = SystemColors.Desktop;
            btnSua.Location = new Point(1140, 158);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(106, 33);
            btnSua.TabIndex = 34;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = false;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnThem.BackColor = Color.FromArgb(192, 192, 255);
            btnThem.Cursor = Cursors.Hand;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 10.2F);
            btnThem.ForeColor = SystemColors.Desktop;
            btnThem.Location = new Point(1140, 99);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(106, 33);
            btnThem.TabIndex = 33;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // btnXuatExcel
            // 
            btnXuatExcel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnXuatExcel.Location = new Point(1140, 271);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Size = new Size(106, 29);
            btnXuatExcel.TabIndex = 39;
            btnXuatExcel.Text = "Xuất Excel";
            btnXuatExcel.UseVisualStyleBackColor = true;
            btnXuatExcel.Click += btnXuatExcel_Click;
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDe.ForeColor = Color.FromArgb(52, 73, 94);
            lblTieuDe.Location = new Point(645, 9);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(470, 46);
            lblTieuDe.TabIndex = 40;
            lblTieuDe.Text = "QUẢN LÝ PHIẾU BẢO HÀNH";
            // 
            // btnInPhieu
            // 
            btnInPhieu.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnInPhieu.Location = new Point(1253, 271);
            btnInPhieu.Name = "btnInPhieu";
            btnInPhieu.Size = new Size(106, 29);
            btnInPhieu.TabIndex = 41;
            btnInPhieu.Text = "In phiếu";
            btnInPhieu.UseVisualStyleBackColor = true;
            btnInPhieu.Click += btnInPhieu_Click;
            // 
            // frmBaoHanh
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1398, 618);
            Controls.Add(btnInPhieu);
            Controls.Add(lblTieuDe);
            Controls.Add(btnXuatExcel);
            Controls.Add(btnThoat);
            Controls.Add(btnHuy);
            Controls.Add(btnLuu);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmBaoHanh";
            Text = "Bảo hành";
            Load += frmBaoHanh_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBaoHanh).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private DateTimePicker dtpNgayHetHan;
        private DateTimePicker dtpNgayKichHoat;
        private ComboBox cmbTrangThai;
        private TextBox txtSoSerial;
        private ComboBox cmbSanPham;
        private ComboBox cmbHoaDon;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private GroupBox groupBox2;
        private DataGridView dgvBaoHanh;
        private Button btnThoat;
        private Button btnHuy;
        private Button btnLuu;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private Label label7;
        private TextBox txtTimKiem;
        private DataGridViewTextBoxColumn MaHoaDon;
        private DataGridViewTextBoxColumn TenSanPham;
        private DataGridViewTextBoxColumn SoSerial;
        private DataGridViewTextBoxColumn NgayKichHoat;
        private DataGridViewTextBoxColumn NgayHetHan;
        private DataGridViewTextBoxColumn TrangThai;
        private Button btnXuatExcel;
        private Label lblTieuDe;
        private Button btnInPhieu;
    }
}