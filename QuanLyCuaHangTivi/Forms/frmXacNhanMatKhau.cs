using System;
using System.Windows.Forms;

namespace QuanLyCuaHangTivi.Forms
{
    public partial class frmXacNhanMatKhau : Form
    {
        // Thuộc tính để form gốc biết Admin nhập đúng pass hay không
        public bool IsThanhCong { get; private set; } = false;

        public frmXacNhanMatKhau()
        {
            InitializeComponent();
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            string passNhapVao = txtMatKhau.Text;

            // Kiểm tra pass nhập vào có khớp với pass của Admin đang đăng nhập không
            // (Nếu bạn dùng BCrypt ở lúc đăng nhập, thì ở đây bạn cũng dùng BCrypt.Verify)
            // Dưới đây là cách so sánh mật khẩu thường:
            if (passNhapVao == Session.TaiKhoanHienTai.MatKhau)
            {
                IsThanhCong = true;
                this.Close(); // Đóng bảng xác nhận
            }
            else
            {
                MessageBox.Show("Mật khẩu Admin không chính xác!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMatKhau.Clear();
                txtMatKhau.Focus();
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            IsThanhCong = false;
            this.Close();
        }
    }
}