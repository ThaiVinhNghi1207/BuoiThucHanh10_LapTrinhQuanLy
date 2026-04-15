using System;
using System.Linq;
using System.Windows.Forms;
using BCrypt.Net;
using QuanLyCuaHangTivi.Data;

namespace QuanLyCuaHangTivi.Forms
{
    public partial class frmDoiMatKhau : Form
    {
        QLBHDbContext context = new QLBHDbContext();

        public frmDoiMatKhau()
        {
            InitializeComponent();

            // Cài đặt để form hiển thị ở giữa màn hình
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string mkCu = txtMatKhauCu.Text.Trim();
            string mkMoi = txtMatKhauMoi.Text.Trim();
            string xacNhanMk = txtXacNhanMatKhau.Text.Trim();

            // LỚP BẢO VỆ 1: Kiểm tra rỗng
            if (string.IsNullOrEmpty(mkCu) || string.IsNullOrEmpty(mkMoi) || string.IsNullOrEmpty(xacNhanMk))
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin vào tất cả các ô!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // LỚP BẢO VỆ 2: Kiểm tra độ dài an toàn (Tối thiểu 6 ký tự)
            if (mkMoi.Length < 6)
            {
                MessageBox.Show("Mật khẩu mới phải có ít nhất 6 ký tự để đảm bảo an toàn!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMatKhauMoi.Focus();
                return;
            }

            // LỚP BẢO VỆ 3: Kiểm tra khớp mật khẩu
            if (mkMoi != xacNhanMk)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp với mật khẩu mới. Vui lòng gõ lại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtXacNhanMatKhau.Clear();
                txtXacNhanMatKhau.Focus();
                return;
            }

            try
            {
                // Gọi Database mới nhất để kiểm tra
                context = new QLBHDbContext();

                // Lấy thông tin tài khoản đang đăng nhập từ Session
                if (Session.TaiKhoanHienTai == null)
                {
                    MessageBox.Show("Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại!", "Lỗi bảo mật", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    this.Close();
                    return;
                }

                int idUser = Session.TaiKhoanHienTai.ID;
                var userInDb = context.NhanVien.Find(idUser);

                if (userInDb != null)
                {
                    // LỚP BẢO VỆ 4: Kiểm tra mật khẩu cũ có đúng không (Dùng hàm Verify của BCrypt)
                    bool checkPassCu = BCrypt.Net.BCrypt.Verify(mkCu, userInDb.MatKhau);
                    if (!checkPassCu)
                    {
                        MessageBox.Show("Mật khẩu hiện tại không đúng! Vui lòng thử lại.", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtMatKhauCu.Focus();
                        return;
                    }

                    // LỚP BẢO VỆ 5: Kiểm tra mật khẩu mới có bị trùng với mật khẩu cũ không
                    bool checkTrungPass = BCrypt.Net.BCrypt.Verify(mkMoi, userInDb.MatKhau);
                    if (checkTrungPass)
                    {
                        MessageBox.Show("Mật khẩu mới không được trùng với mật khẩu hiện tại!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtMatKhauMoi.Focus();
                        return;
                    }

                    // VƯỢT QUA TẤT CẢ LỚP BẢO VỆ -> TIẾN HÀNH ĐỔI PASS
                    userInDb.MatKhau = BCrypt.Net.BCrypt.HashPassword(mkMoi); // Mã hóa pass mới
                    context.NhanVien.Update(userInDb);
                    context.SaveChanges();

                    MessageBox.Show("Đổi mật khẩu thành công! Hãy ghi nhớ mật khẩu mới của bạn.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close(); // Đóng form sau khi thành công
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi hệ thống: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Tùy chọn thêm: Tính năng Ẩn/Hiện mật khẩu cho UX thân thiện hơn
        private void chkHienThi_CheckedChanged(object sender, EventArgs e)
        {
            bool isShow = chkHienThi.Checked;

            // Nếu tick vào thì bỏ chế độ dấu sao (hiện chữ), nếu bỏ tick thì bật lại dấu sao
            txtMatKhauCu.UseSystemPasswordChar = !isShow;
            txtMatKhauMoi.UseSystemPasswordChar = !isShow;
            txtXacNhanMatKhau.UseSystemPasswordChar = !isShow;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}