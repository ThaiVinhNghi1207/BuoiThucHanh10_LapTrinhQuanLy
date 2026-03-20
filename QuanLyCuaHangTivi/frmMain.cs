using System;
using System.Windows.Forms;
using System.Linq; // BẮT BUỘC THÊM DÒNG NÀY ĐỂ DỒN NÚT VÀ SẮP XẾP
using QuanLyCuaHangTivi.Data;
using QuanLyCuaHangTivi.Forms;
using QuanLyCuaHangTivi.Reports;

namespace QuanLyCuaHangTivi
{
    public partial class frmMain : Form
    {
        QLBHDbContext context = new QLBHDbContext(); // Khởi tạo biến ngữ cảnh CSDL
        frmDangNhap dangNhap = null;

        private bool isQuanLy;
        private string tenNguoiDung;

        // --- ĐÃ SỬA: Nhận thêm tham số 'string ten' ---
        public frmMain(bool quyen, string ten)
        {
            InitializeComponent();
            // ==========================================
            // KHỞI TẠO HELP PROVIDER BẰNG CODE
            // ==========================================
            HelpProvider helpProvider = new HelpProvider();

            // Gắn đường dẫn GitHub Pages của bạn vào đây
            string helpUrl = "https://thaivinhnghi1207.github.io/HuongDanSuDung-QLTivi/index.html";
            helpProvider.HelpNamespace = helpUrl;

            // Cài đặt để Form này nhận phím F1
            helpProvider.SetShowHelp(this, true);
            helpProvider.SetHelpNavigator(this, HelpNavigator.Topic);

            ThietKeUI.ApDungGiaoDien(this);
            ThietKeUI.ApDungGiaoDienMenuTrai(pnlMenuTrai);

            isQuanLy = quyen;
            tenNguoiDung = ten; // Gán tên nhận được vào biến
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

        // --- SỰ KIỆN LOAD FORM ĐỂ PHÂN QUYỀN ---
        private void frmMain_Load(object sender, EventArgs e)
        {
            OpenChildForm(new frmTrangChu());

            // 1. XÁC ĐỊNH VAI TRÒ VÀ HIỂN THỊ CỬA SỔ CHÀO MỪNG
            string vaiTro = isQuanLy ? "Quản lý" : "Nhân viên";
            MessageBox.Show($"Chào mừng {tenNguoiDung} ({vaiTro}) đã đăng nhập vào hệ thống!",
                            "Đăng nhập thành công",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);

            // Hiển thị tên lên góc phải (Label này bạn nhớ đặt tên là lblXinChao nhé)
            lblXinChao.Text = "Chào " + tenNguoiDung;

            // 2. PHÂN QUYỀN (Ẩn các nút không được phép)
            if (isQuanLy == false)
            {
                btnNhanVien.Visible = false;
                btnNhaCungCap.Visible = false;
                btnDanhSachPhieuNhap.Visible = false;
                btnThongKe.Visible = false;
            }

            // 3. THUẬT TOÁN TỰ ĐỘNG DỒN CÁC NÚT LÊN SÁT NHAU (Lấp đầy khoảng trống)
            // Lấy tất cả các nút trong Panel Menu Trái, sắp xếp theo thứ tự hiển thị từ trên xuống
            var danhSachNut = pnlMenuTrai.Controls.OfType<Button>().OrderBy(b => b.Top).ToList();

            if (danhSachNut.Count > 0)
            {
                // Lấy vị trí Y (Top) của cái nút đầu tiên trên cùng làm mốc bắt đầu
                int viTriY = danhSachNut.First().Top;

                foreach (var btn in danhSachNut)
                {
                    if (btn.Visible) // Chỉ lấy những nút KHÔNG bị ẩn
                    {
                        btn.Top = viTriY;       // Kéo nút này lên đúng vị trí Y
                        viTriY += btn.Height;   // Cộng dồn chiều cao để lấy vị trí xếp nút tiếp theo
                    }
                }
            }
        }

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

        // Nút Thoát
        private void btnThoat_Click(object sender, EventArgs e) { this.Close(); }

        // Nút Đăng xuất ở góc phải (Bạn nhớ thêm sự kiện click cho nút "Đăng xuất" trên form)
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

        private void btnTraGop_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmTraGop());
        }
    }
}