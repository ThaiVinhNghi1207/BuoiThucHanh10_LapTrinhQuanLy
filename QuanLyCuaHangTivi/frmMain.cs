using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Linq;
using QuanLyCuaHangTivi.Data;
using QuanLyCuaHangTivi.Forms;
using QuanLyCuaHangTivi.Reports;

namespace QuanLyCuaHangTivi
{
    public partial class frmMain : Form
    {
        QLBHDbContext context = new QLBHDbContext();
        frmDangNhap dangNhap = null;

        private bool isQuanLy;
        private string tenNguoiDung;

        private int tabHienTaiIndex = 0;
        private List<Button> danhSachNutMenu = new List<Button>();

        public frmMain(bool quyen, string ten)
        {
            InitializeComponent();

            HelpProvider helpProvider = new HelpProvider();
            string helpUrl = "https://thaivinhnghi1207.github.io/HuongDanSuDung-QLTivi/index.html";
            helpProvider.HelpNamespace = helpUrl;
            helpProvider.SetShowHelp(this, true);
            helpProvider.SetHelpNavigator(this, HelpNavigator.Topic);

            ThietKeUI.ApDungGiaoDien(this);
            ThietKeUI.ApDungGiaoDienMenuTrai(pnlMenuTrai);

            isQuanLy = quyen;
            tenNguoiDung = ten;
        }

        private Form currentFormChild;

        public void OpenChildForm(Form childForm)
        {
            if (currentFormChild != null)
            {
                currentFormChild.Close();
            }

            currentFormChild = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(childForm);
            pnlContent.Tag = childForm;

            childForm.BringToFront();
            childForm.Show();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            OpenChildForm(new frmTrangChu());

            string vaiTro = isQuanLy ? "Quản lý" : "Nhân viên";
            MessageBox.Show($"Chào mừng {tenNguoiDung} ({vaiTro}) đã đăng nhập vào hệ thống!",
                            "Đăng nhập thành công",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

            lblXinChao.Text = "Chào " + tenNguoiDung;

            // ==========================================================
            // 1. PHÂN QUYỀN CHI TIẾT DỰA VÀO CHECKBOX TỪ DATABASE
            // ==========================================================
            if (isQuanLy == true)
            {
                // Nếu là Quản lý tối cao: Tất cả các nút được bật sẵn, không cần ẩn gì cả.
            }
            else
            {
                // Tắt các quyền cấm kỵ của Quản Lý trước
                btnNhanVien.Visible = false;
                btnThongKe.Visible = false;

                // Cấp quyền dựa vào phiên đăng nhập
                if (Session.TaiKhoanHienTai != null)
                {
                    // Các quyền nghiệp vụ riêng lẻ
                    btnHoaDon.Visible = Session.TaiKhoanHienTai.QuyenHoaDon;
                    btnTraGop.Visible = Session.TaiKhoanHienTai.QuyenTraGop;
                    btnBaoHanh.Visible = Session.TaiKhoanHienTai.QuyenBaoHanh;
                    btnDoiTra.Visible = Session.TaiKhoanHienTai.QuyenDoiTra;

                    // Nhóm quyền thủ kho (Sản phẩm, Loại, Hãng, Nhập hàng)
                    btnSanPham.Visible = Session.TaiKhoanHienTai.QuyenKho;
                    btnLoai.Visible = Session.TaiKhoanHienTai.QuyenKho;
                    btnHang.Visible = Session.TaiKhoanHienTai.QuyenKho;
                    btnNhaCungCap.Visible = Session.TaiKhoanHienTai.QuyenKho;
                    btnDanhSachPhieuNhap.Visible = Session.TaiKhoanHienTai.QuyenKho;
                }
            }

            // ==========================================================
            // 2. LẤY DANH SÁCH MENU DÀNH CHO CTRL + TAB (ĐÃ LOẠI TRỪ NÚT THOÁT)
            // ==========================================================
            danhSachNutMenu = pnlMenuTrai.Controls.OfType<Button>()
     .Where(b => b.Visible && b.Name != "btnThoat" && b.Name != "btnDangXuat" && b.Name != "btnDoiMatKhau") // <--- Thêm cái tên nút Đổi pass vào đây để né nó ra
     .OrderBy(b => b.Top).ToList();
             
            // ==========================================================
            // 3. THUẬT TOÁN TỰ ĐỘNG DỒN NÚT
            // ==========================================================
            if (danhSachNutMenu.Count > 0)
            {
                // Riêng phần dồn nút (giao diện) thì phải lấy lại toàn bộ để dồn cả nút Thoát lên
                var tatCaNutHienThi = pnlMenuTrai.Controls.OfType<Button>().Where(b => b.Visible).OrderBy(b => b.Top).ToList();
                int viTriY = tatCaNutHienThi.First().Top;

                foreach (var btn in tatCaNutHienThi)
                {
                    btn.Top = viTriY;
                    viTriY += btn.Height;

                    // Nếu click bằng chuột, hệ thống sẽ nhớ vị trí đó để Ctrl+Tab đi tiếp
                    btn.Click += (s, ev) =>
                    {
                        int index = danhSachNutMenu.IndexOf((Button)s);
                        if (index != -1) // Đảm bảo nút click nằm trong danh sách xoay vòng
                        {
                            tabHienTaiIndex = index;
                        }
                    };
                }
            }
        }

        // ==========================================================
        // HÀM BẮT TỔ HỢP PHÍM CTRL + TAB 
        // ==========================================================
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.Tab))
            {
                if (danhSachNutMenu.Count > 0)
                {
                    tabHienTaiIndex++;

                    if (tabHienTaiIndex >= danhSachNutMenu.Count)
                    {
                        tabHienTaiIndex = 0;
                    }

                    danhSachNutMenu[tabHienTaiIndex].PerformClick();
                }
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        // ==========================================================
        // CÁC SỰ KIỆN CLICK MỞ MÀN HÌNH
        // ==========================================================
        private void btnTrangChu_Click(object sender, EventArgs e) { OpenChildForm(new frmTrangChu()); }
        private void btnSanPham_Click(object sender, EventArgs e) { OpenChildForm(new frmSanPham()); }
        private void btnLoai_Click(object sender, EventArgs e) { OpenChildForm(new frmLoaiSanPham()); }
        private void btnNhaCungCap_Click(object sender, EventArgs e) { OpenChildForm(new frmNhaCungCap()); }
        private void btnNhanVien_Click(object sender, EventArgs e) { OpenChildForm(new frmNhanVien()); }
        private void btnKhachHang_Click(object sender, EventArgs e) { OpenChildForm(new frmKhachHang()); }
        private void btnHoaDon_Click(object sender, EventArgs e) { OpenChildForm(new frmHoaDon()); }
        private void btnDanhSachPhieuNhap_Click(object sender, EventArgs e) { OpenChildForm(new frmDanhSachPhieuNhap()); }
        private void btnBaoHanh_Click(object sender, EventArgs e) { OpenChildForm(new frmBaoHanh()); }
        private void btnThongKe_Click(object sender, EventArgs e) { OpenChildForm(new frmThongKeDoanhThu()); }
        private void btnTraGop_Click(object sender, EventArgs e) { OpenChildForm(new frmTraGop()); }
        private void btnDoiTra_Click(object sender, EventArgs e) { OpenChildForm(new frmDoiTra()); }

        private void btnThoat_Click(object sender, EventArgs e) { this.Close(); }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult tl = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất khỏi hệ thống?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (tl == DialogResult.Yes)
            {
                this.Hide();
                frmDangNhap fDangNhap = new frmDangNhap();
                fDangNhap.ShowDialog();
                this.Close();
            }
        }

        private void btnDoiMatKhau_Click(object sender, EventArgs e)
        {
            frmDoiMatKhau fDmk = new frmDoiMatKhau();
            fDmk.ShowDialog(); // Dùng ShowDialog để người dùng phải đổi pass hoặc bấm Thoát mới quay lại xài app được
        }
    }
}