using QuanLyCuaHangTivi.Data;
using System;
using System.Linq;
using System.Runtime.InteropServices; // Dùng để gọi API kéo form
using System.Windows.Forms;

namespace QuanLyCuaHangTivi.Forms
{
    public partial class frmDangNhap : Form
    {
        QLBHDbContext context = new QLBHDbContext();

        public frmDangNhap()
        {
            InitializeComponent();
        }

        // =======================================================
        // ĐOẠN MA THUẬT NÀY GIÚP KÉO FORM KHI KHÔNG CÓ VIỀN
        // =======================================================
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);

        // Kéo sự kiện MouseDown của Form và dán hàm này vào
        private void frmDangNhap_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }
        // =======================================================

        // XỬ LÝ NÚT THOÁT
        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit(); // Đóng toàn bộ chương trình
        }

        // XỬ LÝ NÚT ĐĂNG NHẬP
        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string taiKhoan = txtTaiKhoan.Text.Trim();
            string matKhau = txtMatKhau.Text.Trim();

            if (string.IsNullOrEmpty(taiKhoan) || string.IsNullOrEmpty(matKhau))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // TÌM TRONG DATABASE (BẠN NHỚ ĐỔI TÊN BẢNG VÀ TÊN CỘT CHO KHỚP VỚI DB CỦA BẠN NHÉ)
                // Giả sử bạn có bảng NhanVien, cột TenDangNhap và cột MatKhau
                var user = context.NhanVien.FirstOrDefault(nv => nv.TenDangNhap == taiKhoan && nv.MatKhau == matKhau);

                if (user != null)
                {
                    // Nếu đúng -> Ẩn form đăng nhập đi và mở form Main lên
                    this.Hide();

                    frmMain frm = new frmMain();
                    frm.ShowDialog();

                    // Sau khi tắt form Main thì đóng luôn app
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Tài khoản hoặc mật khẩu không chính xác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối CSDL: " + ex.Message);
            }
        }

        // Bổ sung: Ấn nút Enter ở ô mật khẩu cũng tự đăng nhập (rất xịn)
        private void txtMatKhau_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnDangNhap.PerformClick(); // Kích hoạt nút đăng nhập
            }
        }
    }
}