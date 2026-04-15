
using QuanLyCuaHangTivi.Forms;

namespace QuanLyCuaHangTivi
{
    partial class frmMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            pnlMenuTrai = new Panel();
            btnDoiTra = new Button();
            btnTraGop = new Button();
            btnThongKe = new Button();
            btnBaoHanh = new Button();
            pictureBox1 = new PictureBox();
            btnThoat = new Button();
            btnDanhSachPhieuNhap = new Button();
            btnHoaDon = new Button();
            btnTrangChu = new Button();
            btnNhanVien = new Button();
            btnKhachHang = new Button();
            btnNhaCungCap = new Button();
            btnHang = new Button();
            btnLoai = new Button();
            btnSanPham = new Button();
            pnlContent = new Panel();
            lblXinChao = new Label();
            tblTitle = new Label();
            btnDoiMatKhau = new Button();
            pnlMenuTrai.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            pnlContent.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMenuTrai
            // 
            pnlMenuTrai.BackColor = Color.FromArgb(24, 30, 54);
            pnlMenuTrai.Controls.Add(btnDoiMatKhau);
            pnlMenuTrai.Controls.Add(btnDoiTra);
            pnlMenuTrai.Controls.Add(btnTraGop);
            pnlMenuTrai.Controls.Add(btnThongKe);
            pnlMenuTrai.Controls.Add(btnBaoHanh);
            pnlMenuTrai.Controls.Add(pictureBox1);
            pnlMenuTrai.Controls.Add(btnThoat);
            pnlMenuTrai.Controls.Add(btnDanhSachPhieuNhap);
            pnlMenuTrai.Controls.Add(btnHoaDon);
            pnlMenuTrai.Controls.Add(btnTrangChu);
            pnlMenuTrai.Controls.Add(btnNhanVien);
            pnlMenuTrai.Controls.Add(btnKhachHang);
            pnlMenuTrai.Controls.Add(btnNhaCungCap);
            pnlMenuTrai.Controls.Add(btnHang);
            pnlMenuTrai.Controls.Add(btnLoai);
            pnlMenuTrai.Controls.Add(btnSanPham);
            pnlMenuTrai.Dock = DockStyle.Left;
            pnlMenuTrai.Location = new Point(0, 0);
            pnlMenuTrai.Name = "pnlMenuTrai";
            pnlMenuTrai.Size = new Size(250, 869);
            pnlMenuTrai.TabIndex = 0;
            // 
            // btnDoiTra
            // 
            btnDoiTra.BackColor = Color.Crimson;
            btnDoiTra.FlatStyle = FlatStyle.Flat;
            btnDoiTra.ForeColor = Color.White;
            btnDoiTra.Location = new Point(0, 697);
            btnDoiTra.Name = "btnDoiTra";
            btnDoiTra.Size = new Size(250, 50);
            btnDoiTra.TabIndex = 14;
            btnDoiTra.Text = "Dịch vụ đổi trả";
            btnDoiTra.TextAlign = ContentAlignment.MiddleLeft;
            btnDoiTra.UseVisualStyleBackColor = false;
            btnDoiTra.Click += btnDoiTra_Click;
            // 
            // btnTraGop
            // 
            btnTraGop.BackColor = Color.Crimson;
            btnTraGop.FlatStyle = FlatStyle.Flat;
            btnTraGop.ForeColor = Color.White;
            btnTraGop.Location = new Point(0, 650);
            btnTraGop.Name = "btnTraGop";
            btnTraGop.Size = new Size(250, 50);
            btnTraGop.TabIndex = 13;
            btnTraGop.Text = "Trả góp";
            btnTraGop.TextAlign = ContentAlignment.MiddleLeft;
            btnTraGop.UseVisualStyleBackColor = false;
            btnTraGop.Click += btnTraGop_Click;
            // 
            // btnThongKe
            // 
            btnThongKe.BackColor = Color.Crimson;
            btnThongKe.FlatStyle = FlatStyle.Flat;
            btnThongKe.ForeColor = Color.White;
            btnThongKe.Location = new Point(0, 604);
            btnThongKe.Name = "btnThongKe";
            btnThongKe.Size = new Size(250, 50);
            btnThongKe.TabIndex = 12;
            btnThongKe.Text = "Thống kê";
            btnThongKe.TextAlign = ContentAlignment.MiddleLeft;
            btnThongKe.UseVisualStyleBackColor = false;
            btnThongKe.Click += btnThongKe_Click;
            // 
            // btnBaoHanh
            // 
            btnBaoHanh.BackColor = Color.Crimson;
            btnBaoHanh.FlatStyle = FlatStyle.Flat;
            btnBaoHanh.ForeColor = Color.White;
            btnBaoHanh.Location = new Point(0, 557);
            btnBaoHanh.Name = "btnBaoHanh";
            btnBaoHanh.Size = new Size(250, 50);
            btnBaoHanh.TabIndex = 11;
            btnBaoHanh.Text = "Bảo hành";
            btnBaoHanh.TextAlign = ContentAlignment.MiddleLeft;
            btnBaoHanh.UseVisualStyleBackColor = false;
            btnBaoHanh.Click += btnBaoHanh_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.tv;
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(250, 144);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // btnThoat
            // 
            btnThoat.BackColor = Color.Crimson;
            btnThoat.Dock = DockStyle.Bottom;
            btnThoat.FlatStyle = FlatStyle.Flat;
            btnThoat.ForeColor = Color.White;
            btnThoat.Location = new Point(0, 816);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(250, 53);
            btnThoat.TabIndex = 10;
            btnThoat.Text = "Thoát";
            btnThoat.TextAlign = ContentAlignment.MiddleLeft;
            btnThoat.UseVisualStyleBackColor = false;
            btnThoat.Click += btnThoat_Click;
            // 
            // btnDanhSachPhieuNhap
            // 
            btnDanhSachPhieuNhap.BackColor = Color.Crimson;
            btnDanhSachPhieuNhap.FlatStyle = FlatStyle.Flat;
            btnDanhSachPhieuNhap.ForeColor = Color.White;
            btnDanhSachPhieuNhap.Location = new Point(0, 512);
            btnDanhSachPhieuNhap.Name = "btnDanhSachPhieuNhap";
            btnDanhSachPhieuNhap.Size = new Size(250, 50);
            btnDanhSachPhieuNhap.TabIndex = 9;
            btnDanhSachPhieuNhap.Text = "Danh sách phiếu nhập";
            btnDanhSachPhieuNhap.TextAlign = ContentAlignment.MiddleLeft;
            btnDanhSachPhieuNhap.UseVisualStyleBackColor = false;
            btnDanhSachPhieuNhap.Click += btnDanhSachPhieuNhap_Click;
            // 
            // btnHoaDon
            // 
            btnHoaDon.BackColor = Color.Crimson;
            btnHoaDon.FlatStyle = FlatStyle.Flat;
            btnHoaDon.ForeColor = Color.White;
            btnHoaDon.Location = new Point(0, 467);
            btnHoaDon.Name = "btnHoaDon";
            btnHoaDon.Size = new Size(250, 50);
            btnHoaDon.TabIndex = 8;
            btnHoaDon.Text = "Hoá đơn";
            btnHoaDon.TextAlign = ContentAlignment.MiddleLeft;
            btnHoaDon.UseVisualStyleBackColor = false;
            btnHoaDon.Click += btnHoaDon_Click;
            // 
            // btnTrangChu
            // 
            btnTrangChu.BackColor = Color.Crimson;
            btnTrangChu.FlatStyle = FlatStyle.Flat;
            btnTrangChu.ForeColor = Color.White;
            btnTrangChu.Location = new Point(0, 150);
            btnTrangChu.Name = "btnTrangChu";
            btnTrangChu.Size = new Size(250, 50);
            btnTrangChu.TabIndex = 7;
            btnTrangChu.Text = "Trang chủ";
            btnTrangChu.TextAlign = ContentAlignment.MiddleLeft;
            btnTrangChu.UseVisualStyleBackColor = false;
            btnTrangChu.Click += btnTrangChu_Click;
            // 
            // btnNhanVien
            // 
            btnNhanVien.BackColor = Color.Crimson;
            btnNhanVien.FlatStyle = FlatStyle.Flat;
            btnNhanVien.ForeColor = Color.White;
            btnNhanVien.Location = new Point(0, 424);
            btnNhanVien.Name = "btnNhanVien";
            btnNhanVien.Size = new Size(250, 50);
            btnNhanVien.TabIndex = 6;
            btnNhanVien.Text = "Nhân viên";
            btnNhanVien.TextAlign = ContentAlignment.MiddleLeft;
            btnNhanVien.UseVisualStyleBackColor = false;
            btnNhanVien.Click += btnNhanVien_Click;
            // 
            // btnKhachHang
            // 
            btnKhachHang.BackColor = Color.Crimson;
            btnKhachHang.FlatStyle = FlatStyle.Flat;
            btnKhachHang.ForeColor = Color.White;
            btnKhachHang.Location = new Point(0, 379);
            btnKhachHang.Name = "btnKhachHang";
            btnKhachHang.Size = new Size(250, 50);
            btnKhachHang.TabIndex = 5;
            btnKhachHang.Text = "Khách hàng";
            btnKhachHang.TextAlign = ContentAlignment.MiddleLeft;
            btnKhachHang.UseVisualStyleBackColor = false;
            btnKhachHang.Click += btnKhachHang_Click;
            // 
            // btnNhaCungCap
            // 
            btnNhaCungCap.BackColor = Color.Crimson;
            btnNhaCungCap.FlatStyle = FlatStyle.Flat;
            btnNhaCungCap.ForeColor = Color.White;
            btnNhaCungCap.Location = new Point(0, 332);
            btnNhaCungCap.Name = "btnNhaCungCap";
            btnNhaCungCap.Size = new Size(250, 50);
            btnNhaCungCap.TabIndex = 4;
            btnNhaCungCap.Text = "Nhà cung cấp";
            btnNhaCungCap.TextAlign = ContentAlignment.MiddleLeft;
            btnNhaCungCap.UseVisualStyleBackColor = false;
            btnNhaCungCap.Click += btnNhaCungCap_Click;
            // 
            // btnHang
            // 
            btnHang.BackColor = Color.Crimson;
            btnHang.FlatStyle = FlatStyle.Flat;
            btnHang.ForeColor = Color.White;
            btnHang.Location = new Point(0, 285);
            btnHang.Name = "btnHang";
            btnHang.Size = new Size(250, 50);
            btnHang.TabIndex = 2;
            btnHang.Text = "Hãng sản xuất";
            btnHang.TextAlign = ContentAlignment.MiddleLeft;
            btnHang.UseVisualStyleBackColor = false;
            btnHang.Click += btnHang_Click;
            // 
            // btnLoai
            // 
            btnLoai.BackColor = Color.Crimson;
            btnLoai.FlatStyle = FlatStyle.Flat;
            btnLoai.ForeColor = Color.White;
            btnLoai.Location = new Point(0, 239);
            btnLoai.Name = "btnLoai";
            btnLoai.Size = new Size(250, 50);
            btnLoai.TabIndex = 1;
            btnLoai.Text = "Loại sản phẩm";
            btnLoai.TextAlign = ContentAlignment.MiddleLeft;
            btnLoai.UseVisualStyleBackColor = false;
            btnLoai.Click += btnLoai_Click;
            // 
            // btnSanPham
            // 
            btnSanPham.BackColor = Color.Crimson;
            btnSanPham.FlatStyle = FlatStyle.Flat;
            btnSanPham.ForeColor = Color.White;
            btnSanPham.Location = new Point(0, 193);
            btnSanPham.Name = "btnSanPham";
            btnSanPham.Size = new Size(250, 50);
            btnSanPham.TabIndex = 0;
            btnSanPham.Text = "Sản phẩm";
            btnSanPham.TextAlign = ContentAlignment.MiddleLeft;
            btnSanPham.UseVisualStyleBackColor = false;
            btnSanPham.Click += btnSanPham_Click;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.Silver;
            pnlContent.BackgroundImageLayout = ImageLayout.Stretch;
            pnlContent.Controls.Add(lblXinChao);
            pnlContent.Controls.Add(tblTitle);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(250, 0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1221, 869);
            pnlContent.TabIndex = 1;
            // 
            // lblXinChao
            // 
            lblXinChao.AutoSize = true;
            lblXinChao.Location = new Point(945, 65);
            lblXinChao.Name = "lblXinChao";
            lblXinChao.Size = new Size(0, 20);
            lblXinChao.TabIndex = 1;
            // 
            // tblTitle
            // 
            tblTitle.AutoSize = true;
            tblTitle.BackColor = Color.Transparent;
            tblTitle.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tblTitle.Location = new Point(401, 0);
            tblTitle.Name = "tblTitle";
            tblTitle.Size = new Size(432, 46);
            tblTitle.TabIndex = 0;
            tblTitle.Text = "QUẢN LÝ CỬA HÀNG TIVI";
            // 
            // btnDoiMatKhau
            // 
            btnDoiMatKhau.BackColor = Color.Crimson;
            btnDoiMatKhau.FlatStyle = FlatStyle.Flat;
            btnDoiMatKhau.ForeColor = Color.White;
            btnDoiMatKhau.Location = new Point(0, 742);
            btnDoiMatKhau.Name = "btnDoiMatKhau";
            btnDoiMatKhau.Size = new Size(250, 50);
            btnDoiMatKhau.TabIndex = 15;
            btnDoiMatKhau.Text = "Đổi mật khẩu";
            btnDoiMatKhau.TextAlign = ContentAlignment.MiddleLeft;
            btnDoiMatKhau.UseVisualStyleBackColor = false;
            btnDoiMatKhau.Click += btnDoiMatKhau_Click;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1471, 869);
            Controls.Add(pnlContent);
            Controls.Add(pnlMenuTrai);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý cửa hàng tivi";
            WindowState = FormWindowState.Maximized;
            Load += frmMain_Load;
            pnlMenuTrai.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            pnlContent.ResumeLayout(false);
            pnlContent.PerformLayout();
            ResumeLayout(false);
        }

        private void pnlMenu_Paint(object sender, PaintEventArgs e)
        {
            throw new NotImplementedException();
        }

        

        private void btnHang_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmHangSanXuat());
        }

        private void Thoát_Click(object sender, EventArgs e)
        {
            //throw new NotImplementedException();
        }

        #endregion

        private Panel pnlMenuTrai;
        private Panel pnlContent;
        private Button btnHang;
        private Button btnLoai;
        private Button btnSanPham;
        private Button btnNhanVien;
        private Button btnKhachHang;
        private Button btnNhaCungCap;
        private Button btnTrangChu;
        private Label tblTitle;
        private Button btnHoaDon;
        private Button btnDanhSachPhieuNhap;
        private Button btnThoat;
        private PictureBox pictureBox1;
        private Button btnBaoHanh;
        private Button btnThongKe;
        private Label lblXinChao;
        private Button btnTraGop;
        private Button btnDoiTra;
        private Button btnDoiMatKhau;
    }
}
