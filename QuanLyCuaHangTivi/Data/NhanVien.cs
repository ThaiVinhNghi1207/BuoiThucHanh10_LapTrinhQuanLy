using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyCuaHangTivi.Data
{
    public class NhanVien
    {
        public int ID { get; set; }
        public string HoVaTen { get; set; }
        public string? DienThoai { get; set; }
        public string? DiaChi { get; set; }
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
        public bool QuyenHan { get; set; } // True: Quản lý, False: Nhân viên

        // Quan hệ: Nhân viên lập hóa đơn và lập phiếu nhập
        public virtual ICollection<HoaDon> HoaDon { get; set; } = new List<HoaDon>();
        public virtual ICollection<PhieuNhap> PhieuNhap { get; set; } = new List<PhieuNhap>();
    }
}
