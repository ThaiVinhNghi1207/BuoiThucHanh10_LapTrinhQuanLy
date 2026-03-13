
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
            pnlMenu = new Panel();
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
            tblTitle = new Label();
            btnThoat = new Button();
            pnlMenu.SuspendLayout();
            pnlContent.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = Color.FromArgb(24, 30, 54);
            pnlMenu.Controls.Add(btnThoat);
            pnlMenu.Controls.Add(btnDanhSachPhieuNhap);
            pnlMenu.Controls.Add(btnHoaDon);
            pnlMenu.Controls.Add(btnTrangChu);
            pnlMenu.Controls.Add(btnNhanVien);
            pnlMenu.Controls.Add(btnKhachHang);
            pnlMenu.Controls.Add(btnNhaCungCap);
            pnlMenu.Controls.Add(btnHang);
            pnlMenu.Controls.Add(btnLoai);
            pnlMenu.Controls.Add(btnSanPham);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(250, 593);
            pnlMenu.TabIndex = 0;
            // 
            // btnDanhSachPhieuNhap
            // 
            btnDanhSachPhieuNhap.BackColor = Color.Crimson;
            btnDanhSachPhieuNhap.FlatStyle = FlatStyle.Flat;
            btnDanhSachPhieuNhap.ForeColor = Color.White;
            btnDanhSachPhieuNhap.Location = new Point(0, 399);
            btnDanhSachPhieuNhap.Name = "btnDanhSachPhieuNhap";
            btnDanhSachPhieuNhap.Size = new Size(250, 53);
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
            btnHoaDon.Location = new Point(0, 349);
            btnHoaDon.Name = "btnHoaDon";
            btnHoaDon.Size = new Size(250, 53);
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
            btnTrangChu.Location = new Point(0, 0);
            btnTrangChu.Name = "btnTrangChu";
            btnTrangChu.Size = new Size(250, 46);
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
            btnNhanVien.Location = new Point(0, 300);
            btnNhanVien.Name = "btnNhanVien";
            btnNhanVien.Size = new Size(250, 53);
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
            btnKhachHang.Location = new Point(0, 243);
            btnKhachHang.Name = "btnKhachHang";
            btnKhachHang.Size = new Size(250, 61);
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
            btnNhaCungCap.Location = new Point(0, 191);
            btnNhaCungCap.Name = "btnNhaCungCap";
            btnNhaCungCap.Size = new Size(250, 55);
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
            btnHang.Location = new Point(0, 141);
            btnHang.Name = "btnHang";
            btnHang.Size = new Size(250, 53);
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
            btnLoai.Location = new Point(0, 89);
            btnLoai.Name = "btnLoai";
            btnLoai.Size = new Size(250, 55);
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
            btnSanPham.Location = new Point(0, 43);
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
            pnlContent.Controls.Add(tblTitle);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(250, 0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1221, 593);
            pnlContent.TabIndex = 1;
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
            // btnThoat
            // 
            btnThoat.BackColor = Color.Crimson;
            btnThoat.Dock = DockStyle.Bottom;
            btnThoat.FlatStyle = FlatStyle.Flat;
            btnThoat.ForeColor = Color.White;
            btnThoat.Location = new Point(0, 540);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(250, 53);
            btnThoat.TabIndex = 10;
            btnThoat.Text = "Thoát";
            btnThoat.TextAlign = ContentAlignment.MiddleLeft;
            btnThoat.UseVisualStyleBackColor = false;
            btnThoat.Click += btnThoat_Click;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1471, 593);
            Controls.Add(pnlContent);
            Controls.Add(pnlMenu);
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý cửa hàng tivi";
            WindowState = FormWindowState.Maximized;
            Load += frmMain_Load;
            Click += frmMain_Load;
            pnlMenu.ResumeLayout(false);
            pnlContent.ResumeLayout(false);
            pnlContent.PerformLayout();
            ResumeLayout(false);
        }

        private void pnlMenu_Paint(object sender, PaintEventArgs e)
        {
            throw new NotImplementedException();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            btnSanPham_Click(sender, e);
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

        private Panel pnlMenu;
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
    }
}
