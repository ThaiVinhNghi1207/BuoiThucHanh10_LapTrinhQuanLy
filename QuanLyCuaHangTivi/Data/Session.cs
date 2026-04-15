using QuanLyCuaHangTivi.Data;

namespace QuanLyCuaHangTivi
{
    public static class Session
    {
        // Biến tĩnh lưu trữ nhân viên đang đăng nhập
        public static NhanVien TaiKhoanHienTai { get; set; }

        // Hàm kiểm tra xem người đang đăng nhập có phải Quản lý/Admin không
        public static bool IsAdmin()
        {
            // Thay vì so sánh chuỗi, mình kiểm tra biến bool QuyenHan == true
            if (TaiKhoanHienTai != null && TaiKhoanHienTai.QuyenHan == true)
            {
                return true;
            }
            return false;
        }
    }
}