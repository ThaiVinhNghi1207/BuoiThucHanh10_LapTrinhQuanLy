using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyCuaHangTivi.Data
{
    public class KhachHang
    {
        public int ID { get; set; }
        public string HoVaTen { get; set; }
        public string? DienThoai { get; set; }
        public string? DiaChi { get; set; }

        // Quan hệ: Khách hàng có lịch sử mua hàng
        public virtual ICollection<HoaDon> HoaDon { get; set; } = new List<HoaDon>();
    }
}