using QuanLyCuaHangTivi.Data;
using QuanLyCuaHangTivi.Forms;

namespace QuanLyCuaHangTivi
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }
        QLBHDbContext context = new QLBHDbContext(); // Khởi tạo biến ngữ cảnh CSDL
        frmDangNhap dangNhap = null;



        // Biến để lưu form hiện tại đang mở
        private Form currentFormChild;

        // Hàm mở Form con
        private void OpenChildForm(Form childForm)
        {
            // Nếu có form nào đang mở thì đóng lại
            if (currentFormChild != null)
            {
                currentFormChild.Close();
            }

            currentFormChild = childForm;

            // Thiết lập để form con có thể hiển thị trong Panel
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None; // Bỏ viền window
            childForm.Dock = DockStyle.Fill; // Lấp đầy Panel

            // Thêm form vào Panel Content
            pnlContent.Controls.Add(childForm);
            pnlContent.Tag = childForm;

            // Đưa form lên trên cùng và hiển thị
            childForm.BringToFront();
            childForm.Show();
        }

        // --- SỰ KIỆN CLICK CÁC NÚT MENU ---


        private void btnTrangChu_Click(object sender, EventArgs e)
        {
            // Gọi hàm mở form và truyền vào frmSanPham
            OpenChildForm(new frmTrangChu());

            // (Tùy chọn) Đổi màu tiêu đề hoặc làm gì đó...
            //  lblTitle.Text = "CHÀO MỪNG ĐẾN VỚI QUẢN LÝ CỬA HÀNG TIVI TVN";
        }

        private void btnSanPham_Click(object sender, EventArgs e)
        {
            // Gọi hàm mở form và truyền vào frmSanPham
            OpenChildForm(new frmSanPham());

            // (Tùy chọn) Đổi màu tiêu đề hoặc làm gì đó...
            // lblTitle.Text = "QUẢN LÝ SẢN PHẨM";
        }


        private void btnLoai_Click(object sender, EventArgs e)
        {
            // Ví dụ bạn có form Loại
            OpenChildForm(new frmLoaiSanPham());
            // lblTitle.Text = "DANH MỤC LOẠI SẢN PHẨM";
        }
        private void btnNhaCungCap_Click(object sender, EventArgs e)
        {
            // Gọi hàm mở form và truyền vào frmSanPham
            OpenChildForm(new frmNhaCungCap());

            // (Tùy chọn) Đổi màu tiêu đề hoặc làm gì đó...
            //   lblTitle.Text = "QUẢN LÝ NHÀ CUNG CẤP";
        }
        private void btnNhanVien_Click(object sender, EventArgs e)
        {
            // Gọi hàm mở form và truyền vào frmSanPham
            OpenChildForm(new frmNhanVien());

            // (Tùy chọn) Đổi màu tiêu đề hoặc làm gì đó...
            //  lblTitle.Text = "QUẢN LÝ NHÂN VIÊN";
        }
        private void btnKhachHang_Click(object sender, EventArgs e)
        {
            // Gọi hàm mở form và truyền vào frmSanPham
            OpenChildForm(new frmKhachHang());

            // (Tùy chọn) Đổi màu tiêu đề hoặc làm gì đó...
            // lblTitle.Text = "QUẢN LÝ KHÁCH HÀNG";
        }
        private void btnThoat_Click(object sender, EventArgs e) { this.Close(); }

        private void btnHoaDon_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmHoaDon());
        }

        private void btnDanhSachPhieuNhap_Click(object sender, EventArgs e)
        {
            OpenChildForm(new frmDanhSachPhieuNhap());
        }
    }
}

