
namespace QuanLyCuaHangTivi.Forms
{
    partial class frmNhanVien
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmNhanVien));
            groupBox1 = new GroupBox();
            chkQuyenKho = new CheckBox();
            chkQuyenDoiTra = new CheckBox();
            chkQuyenBaoHanh = new CheckBox();
            chkQuyenHoaDon = new CheckBox();
            chkQuyenTraGop = new CheckBox();
            picHinhAnh = new PictureBox();
            dtpNgayVaoLam = new DateTimePicker();
            label8 = new Label();
            label1 = new Label();
            dtpNgaySinh = new DateTimePicker();
            cboQuyenHan = new ComboBox();
            txtMatKhau = new TextBox();
            txtTenDangNhap = new TextBox();
            txtDiaChi = new TextBox();
            txtDienThoai = new TextBox();
            txtHoVaTen = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            groupBox2 = new GroupBox();
            dataGridView = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            HoVaTen = new DataGridViewTextBoxColumn();
            TenDangNhap = new DataGridViewTextBoxColumn();
            QuyenHan = new DataGridViewTextBoxColumn();
            lblTieuDe = new Label();
            btnThoat = new Button();
            btnHuy = new Button();
            btnLuu = new Button();
            btnXoa = new Button();
            btnSua = new Button();
            btnThem = new Button();
            btnXuatExcel = new Button();
            btnDoiAnh = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picHinhAnh).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(chkQuyenKho);
            groupBox1.Controls.Add(chkQuyenDoiTra);
            groupBox1.Controls.Add(chkQuyenBaoHanh);
            groupBox1.Controls.Add(chkQuyenHoaDon);
            groupBox1.Controls.Add(chkQuyenTraGop);
            groupBox1.Controls.Add(picHinhAnh);
            groupBox1.Controls.Add(dtpNgayVaoLam);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(dtpNgaySinh);
            groupBox1.Controls.Add(cboQuyenHan);
            groupBox1.Controls.Add(txtMatKhau);
            groupBox1.Controls.Add(txtTenDangNhap);
            groupBox1.Controls.Add(txtDiaChi);
            groupBox1.Controls.Add(txtDienThoai);
            groupBox1.Controls.Add(txtHoVaTen);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Location = new Point(12, 81);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1119, 238);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin nhân viên";
            // 
            // chkQuyenKho
            // 
            chkQuyenKho.AutoSize = true;
            chkQuyenKho.Location = new Point(670, 143);
            chkQuyenKho.Name = "chkQuyenKho";
            chkQuyenKho.Size = new Size(101, 24);
            chkQuyenKho.TabIndex = 48;
            chkQuyenKho.Text = "Quyền kho";
            chkQuyenKho.UseVisualStyleBackColor = true;
            // 
            // chkQuyenDoiTra
            // 
            chkQuyenDoiTra.AutoSize = true;
            chkQuyenDoiTra.Location = new Point(778, 91);
            chkQuyenDoiTra.Name = "chkQuyenDoiTra";
            chkQuyenDoiTra.Size = new Size(121, 24);
            chkQuyenDoiTra.TabIndex = 47;
            chkQuyenDoiTra.Text = "Quyền đổi trả";
            chkQuyenDoiTra.UseVisualStyleBackColor = true;
            // 
            // chkQuyenBaoHanh
            // 
            chkQuyenBaoHanh.AutoSize = true;
            chkQuyenBaoHanh.Location = new Point(585, 91);
            chkQuyenBaoHanh.Name = "chkQuyenBaoHanh";
            chkQuyenBaoHanh.Size = new Size(139, 24);
            chkQuyenBaoHanh.TabIndex = 46;
            chkQuyenBaoHanh.Text = "Quyền bảo hành";
            chkQuyenBaoHanh.UseVisualStyleBackColor = true;
            // 
            // chkQuyenHoaDon
            // 
            chkQuyenHoaDon.AutoSize = true;
            chkQuyenHoaDon.Location = new Point(585, 40);
            chkQuyenHoaDon.Name = "chkQuyenHoaDon";
            chkQuyenHoaDon.Size = new Size(132, 24);
            chkQuyenHoaDon.TabIndex = 45;
            chkQuyenHoaDon.Text = "Quyền hoá đơn";
            chkQuyenHoaDon.UseVisualStyleBackColor = true;
            // 
            // chkQuyenTraGop
            // 
            chkQuyenTraGop.AutoSize = true;
            chkQuyenTraGop.Location = new Point(778, 40);
            chkQuyenTraGop.Name = "chkQuyenTraGop";
            chkQuyenTraGop.Size = new Size(126, 24);
            chkQuyenTraGop.TabIndex = 44;
            chkQuyenTraGop.Text = "Quyền trả góp";
            chkQuyenTraGop.UseVisualStyleBackColor = true;
            // 
            // picHinhAnh
            // 
            picHinhAnh.Location = new Point(935, 31);
            picHinhAnh.Name = "picHinhAnh";
            picHinhAnh.Size = new Size(178, 136);
            picHinhAnh.SizeMode = PictureBoxSizeMode.Zoom;
            picHinhAnh.TabIndex = 43;
            picHinhAnh.TabStop = false;
            // 
            // dtpNgayVaoLam
            // 
            dtpNgayVaoLam.CustomFormat = "dd/MM/yyyy";
            dtpNgayVaoLam.Format = DateTimePickerFormat.Custom;
            dtpNgayVaoLam.Location = new Point(432, 185);
            dtpNgayVaoLam.Name = "dtpNgayVaoLam";
            dtpNgayVaoLam.Size = new Size(125, 27);
            dtpNgayVaoLam.TabIndex = 42;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(325, 190);
            label8.Name = "label8";
            label8.Size = new Size(101, 20);
            label8.TabIndex = 41;
            label8.Text = "Ngày vào làm";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(23, 138);
            label1.Name = "label1";
            label1.Size = new Size(74, 20);
            label1.TabIndex = 40;
            label1.Text = "Ngày sinh";
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            dtpNgaySinh.Format = DateTimePickerFormat.Custom;
            dtpNgaySinh.Location = new Point(127, 133);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(125, 27);
            dtpNgaySinh.TabIndex = 39;
            // 
            // cboQuyenHan
            // 
            cboQuyenHan.DropDownStyle = ComboBoxStyle.DropDownList;
            cboQuyenHan.FormattingEnabled = true;
            cboQuyenHan.Items.AddRange(new object[] { "Quản lý", "Nhân viên" });
            cboQuyenHan.Location = new Point(438, 139);
            cboQuyenHan.Name = "cboQuyenHan";
            cboQuyenHan.Size = new Size(125, 28);
            cboQuyenHan.TabIndex = 38;
            // 
            // txtMatKhau
            // 
            txtMatKhau.Location = new Point(438, 91);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.PasswordChar = '*';
            txtMatKhau.Size = new Size(125, 27);
            txtMatKhau.TabIndex = 37;
            // 
            // txtTenDangNhap
            // 
            txtTenDangNhap.Location = new Point(438, 33);
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Size = new Size(125, 27);
            txtTenDangNhap.TabIndex = 36;
            // 
            // txtDiaChi
            // 
            txtDiaChi.Location = new Point(127, 183);
            txtDiaChi.Name = "txtDiaChi";
            txtDiaChi.Size = new Size(125, 27);
            txtDiaChi.TabIndex = 35;
            // 
            // txtDienThoai
            // 
            txtDienThoai.Location = new Point(127, 84);
            txtDienThoai.MaxLength = 10;
            txtDienThoai.Name = "txtDienThoai";
            txtDienThoai.Size = new Size(125, 27);
            txtDienThoai.TabIndex = 34;
            txtDienThoai.KeyPress += txtDienThoai_KeyPress;
            // 
            // txtHoVaTen
            // 
            txtHoVaTen.Location = new Point(127, 33);
            txtHoVaTen.Name = "txtHoVaTen";
            txtHoVaTen.Size = new Size(125, 27);
            txtHoVaTen.TabIndex = 33;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(325, 142);
            label7.Name = "label7";
            label7.Size = new Size(79, 20);
            label7.TabIndex = 32;
            label7.Text = "Quyền hạn";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(334, 87);
            label6.Name = "label6";
            label6.Size = new Size(70, 20);
            label6.TabIndex = 31;
            label6.Text = "Mật khẩu";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(312, 40);
            label5.Name = "label5";
            label5.Size = new Size(107, 20);
            label5.TabIndex = 30;
            label5.Text = "Tên đăng nhập";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(41, 190);
            label4.Name = "label4";
            label4.Size = new Size(55, 20);
            label4.TabIndex = 29;
            label4.Text = "Địa chỉ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(23, 91);
            label3.Name = "label3";
            label3.Size = new Size(82, 20);
            label3.TabIndex = 28;
            label3.Text = "Điện thoại ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(23, 33);
            label2.Name = "label2";
            label2.Size = new Size(73, 20);
            label2.TabIndex = 27;
            label2.Text = "Họ và tên";
            // 
            // groupBox2
            // 
            groupBox2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox2.Controls.Add(dataGridView);
            groupBox2.Location = new Point(12, 325);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1378, 156);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Danh sách nhân viên";
            // 
            // dataGridView
            // 
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.AllowUserToResizeRows = false;
            dataGridView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Columns.AddRange(new DataGridViewColumn[] { ID, HoVaTen, TenDangNhap, QuyenHan });
            dataGridView.Location = new Point(6, 26);
            dataGridView.Name = "dataGridView";
            dataGridView.RowHeadersWidth = 51;
            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.Size = new Size(1366, 124);
            dataGridView.TabIndex = 0;
            dataGridView.CellClick += dataGridView_CellClick;
            // 
            // ID
            // 
            ID.DataPropertyName = "ID";
            ID.HeaderText = "ID";
            ID.MinimumWidth = 6;
            ID.Name = "ID";
            // 
            // HoVaTen
            // 
            HoVaTen.DataPropertyName = "HoVaTen";
            HoVaTen.HeaderText = "Họ và tên";
            HoVaTen.MinimumWidth = 6;
            HoVaTen.Name = "HoVaTen";
            // 
            // TenDangNhap
            // 
            TenDangNhap.DataPropertyName = "TenDangNhap";
            TenDangNhap.HeaderText = "Tên đăng nhập ";
            TenDangNhap.MinimumWidth = 6;
            TenDangNhap.Name = "TenDangNhap";
            // 
            // QuyenHan
            // 
            QuyenHan.DataPropertyName = "QuyenHan";
            QuyenHan.HeaderText = "Quyền hạn";
            QuyenHan.MinimumWidth = 6;
            QuyenHan.Name = "QuyenHan";
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDe.ForeColor = Color.FromArgb(52, 73, 94);
            lblTieuDe.Location = new Point(671, 23);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(368, 46);
            lblTieuDe.TabIndex = 2;
            lblTieuDe.Text = "QUẢN LÝ NHÂN VIÊN";
            // 
            // btnThoat
            // 
            btnThoat.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnThoat.Location = new Point(1284, 154);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(94, 29);
            btnThoat.TabIndex = 26;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnHuy
            // 
            btnHuy.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnHuy.Location = new Point(1284, 87);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(94, 29);
            btnHuy.TabIndex = 25;
            btnHuy.Text = "Huỷ";
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // 
            // btnLuu
            // 
            btnLuu.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLuu.Location = new Point(1186, 154);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(94, 29);
            btnLuu.TabIndex = 24;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnXoa
            // 
            btnXoa.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnXoa.Location = new Point(1186, 87);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.TabIndex = 23;
            btnXoa.Text = "Xoá";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSua
            // 
            btnSua.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSua.Location = new Point(1086, 154);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 29);
            btnSua.TabIndex = 22;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnThem
            // 
            btnThem.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnThem.Location = new Point(1086, 87);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(94, 29);
            btnThem.TabIndex = 21;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            // 
            // btnXuatExcel
            // 
            btnXuatExcel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnXuatExcel.Location = new Point(1223, 212);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Size = new Size(121, 29);
            btnXuatExcel.TabIndex = 34;
            btnXuatExcel.Text = "Xuất Excel";
            btnXuatExcel.UseVisualStyleBackColor = true;
            btnXuatExcel.Click += btnXuatExcel_Click;
            // 
            // btnDoiAnh
            // 
            btnDoiAnh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDoiAnh.Location = new Point(1086, 212);
            btnDoiAnh.Name = "btnDoiAnh";
            btnDoiAnh.Size = new Size(94, 29);
            btnDoiAnh.TabIndex = 35;
            btnDoiAnh.Text = "Đổi ảnh";
            btnDoiAnh.UseVisualStyleBackColor = true;
            btnDoiAnh.Click += btnDoiAnh_Click;
            // 
            // frmNhanVien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1402, 493);
            Controls.Add(btnDoiAnh);
            Controls.Add(btnXuatExcel);
            Controls.Add(btnThoat);
            Controls.Add(btnHuy);
            Controls.Add(btnLuu);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnThem);
            Controls.Add(lblTieuDe);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmNhanVien";
            Text = "Nhân viên";
            Load += frmNhanVien_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picHinhAnh).EndInit();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            // 1. Đưa các nút về trạng thái ban đầu (Ẩn nút Lưu/Hủy, hiện nút Thêm/Sửa/Xóa)
            BatTatChucNang(false);

            // 2. Xóa trắng ô nhập liệu tên hãng
            txtHoVaTen.Clear();
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Label lblTieuDe;
        private ComboBox cboQuyenHan;
        private TextBox txtMatKhau;
        private TextBox txtTenDangNhap;
        private TextBox txtDiaChi;
        private TextBox txtDienThoai;
        private TextBox txtHoVaTen;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private DataGridView dataGridView;
        private Button btnThoat;
        private Button btnHuy;
        private Button btnLuu;
        private Button btnXoa;
        private Button btnSua;
        private Button btnThem;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn HoVaTen;
        private DataGridViewTextBoxColumn TenDangNhap;
        private DataGridViewTextBoxColumn QuyenHan;
        private Button btnXuatExcel;
        private Label label1;
        private DateTimePicker dtpNgaySinh;
        private DateTimePicker dtpNgayVaoLam;
        private Label label8;
        private PictureBox picHinhAnh;
        private Button btnDoiAnh;
        private CheckBox chkQuyenHoaDon;
        private CheckBox chkQuyenTraGop;
        private CheckBox chkQuyenKho;
        private CheckBox chkQuyenDoiTra;
        private CheckBox chkQuyenBaoHanh;
    }
}