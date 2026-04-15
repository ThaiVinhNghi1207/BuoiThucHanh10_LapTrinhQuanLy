using QuanLyCuaHangTivi.Data;
using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace QuanLyCuaHangTivi.Forms
{
    public partial class frmDangNhap : Form
    {
        QLBHDbContext context = new QLBHDbContext();

        public frmDangNhap()
        {
            InitializeComponent();
            this.AcceptButton = btnDangNhap;
            // ThietKeUI.ApDungGiaoDien(this);
        }

        // =======================================================
        // KÉO FORM KHI KHÔNG CÓ VIỀN
        // =======================================================
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);

        private void frmDangNhap_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }
        // =======================================================

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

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
                // 1. CHỈ tìm user theo tên đăng nhập (không so sánh pass bằng LINQ ở đây)
                // 1. CHỈ tìm user theo tên đăng nhập
                var user = context.NhanVien.FirstOrDefault(nv => nv.TenDangNhap == taiKhoan);

                if (user != null)
                {
                    bool isPasswordCorrect = false;

                    // Kiểm tra xem mật khẩu trong CSDL có phải là dạng đã mã hóa bởi BCrypt không
                    // BCrypt hash luôn bắt đầu bằng "$2" (ví dụ: $2a$11$...)
                    if (user.MatKhau != null && user.MatKhau.StartsWith("$2"))
                    {
                        // Nếu là pass mới -> dùng BCrypt để Verify
                        isPasswordCorrect = BCrypt.Net.BCrypt.Verify(matKhau, user.MatKhau);
                    }
                    else
                    {
                        // Nếu là pass cũ (chữ thường như "123") -> so sánh bằng dấu ==
                        isPasswordCorrect = (matKhau == user.MatKhau);
                    }

                    if (isPasswordCorrect)
                    {
                        Session.TaiKhoanHienTai = user;
                        // Đăng nhập thành công!
                        bool quyen = user.QuyenHan;

                        this.Hide();

                        // Mở Form Main và truyền quyền + họ tên
                        frmMain frm = new frmMain(quyen, user.HoVaTen);
                        frm.ShowDialog();

                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Mật khẩu không chính xác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Tài khoản không tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối CSDL: " + ex.Message);
            }
        }

        private void btnDoiMatKhau_Click(object sender, EventArgs e)
        {
            frmDoiMatKhau fDmk = new frmDoiMatKhau();
            fDmk.ShowDialog(); // Dùng ShowDialog để người dùng phải đổi pass hoặc bấm Thoát mới quay lại xài app được
        }
    }
}