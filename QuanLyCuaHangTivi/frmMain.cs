using System;
using System.Windows.Forms;
using QuanLyCuaHangTivi.Data;
using QuanLyCuaHangTivi.Forms;

namespace QuanLyCuaHangTivi
{
    public partial class frmMain : Form
    {
        QLBHDbContext context = new QLBHDbContext(); // Khởi tạo biến ngữ cảnh CSDL
        frmDangNhap dangNhap = null;

        // --- ĐÃ SỬA: Biến kiểu bool để khớp với Class NhanVien ---
        private bool isQuanLy;

        // --- ĐÃ SỬA: Nhận tham số kiểu bool ---
        public frmMain(bool quyen)
        {
            InitializeComponent();
            ThietKeUI.ApDungGiaoDien(this);
            ThietKeUI.ApDungGiaoDienMenuTrai(pnlMenuTrai);
            isQuanLy = quyen;
        }

        private Form currentFormChild;

        private void OpenChildForm(Form childForm)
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

        // --- SỰ KIỆN LOAD FORM ĐỂ PHÂN QUYỀN ---
        private void frmMain_Load(object sender, EventArgs e)
        {
            OpenChildForm(new frmTrangChu());

            // Phân quyền: Nếu quyền hạn là False (Nhân viên thường)
            if (isQuanLy == false)
            {
                btnNhanVien.Visible = false;           // Cấm quản lý nhân viên
                btnNhaCungCap.Visible = false;         // Cấm xem nhà cung cấp
                btnDanhSachPhieuNhap.Visible = false;  // Cấm xem phiếu nhập
            }
        }

        private void btnTrangChu_Click(object sender, EventArgs e) { OpenChildForm(new frmTrangChu()); }
        private void btnSanPham_Click(object sender, EventArgs e) { OpenChildForm(new frmSanPham()); }
        private void btnLoai_Click(object sender, EventArgs e) { OpenChildForm(new frmLoaiSanPham()); }
        private void btnNhaCungCap_Click(object sender, EventArgs e) { OpenChildForm(new frmNhaCungCap()); }
        private void btnNhanVien_Click(object sender, EventArgs e) { OpenChildForm(new frmNhanVien()); }
        private void btnKhachHang_Click(object sender, EventArgs e) { OpenChildForm(new frmKhachHang()); }
        private void btnThoat_Click(object sender, EventArgs e) { this.Close(); }
        private void btnHoaDon_Click(object sender, EventArgs e) { OpenChildForm(new frmHoaDon()); }
        private void btnDanhSachPhieuNhap_Click(object sender, EventArgs e) { OpenChildForm(new frmDanhSachPhieuNhap()); }

        private void btnBaoHanh_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmBaoHanh());
        }
    }
}