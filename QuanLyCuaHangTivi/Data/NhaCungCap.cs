using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyCuaHangTivi.Data
{
    public class NhaCungCap
    {
        public int ID { get; set; }
        public string TenNhaCungCap { get; set; }
        public string? DienThoai { get; set; }
        public string? DiaChi { get; set; }
        public string? Email { get; set; }

        // Quan hệ: Một nhà cung cấp có nhiều phiếu nhập
        public virtual ICollection<PhieuNhap> PhieuNhap { get; set; } = new List<PhieuNhap>();
    }
}