using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyCuaHangTivi.Data
{
    public class PhieuNhap
    {
        public int ID { get; set; }
        public int NhanVienID { get; set; }
        public int NhaCungCapID { get; set; }
        public DateTime NgayNhap { get; set; } = DateTime.Now;
        public int TongTien { get; set; }
        public string? GhiChu { get; set; }

        public virtual NhanVien NhanVien { get; set; } = null!;
        public virtual NhaCungCap NhaCungCap { get; set; } = null!;

        public virtual ICollection<PhieuNhap_ChiTiet> PhieuNhap_ChiTiet { get; set; } = new List<PhieuNhap_ChiTiet>();
    }
}