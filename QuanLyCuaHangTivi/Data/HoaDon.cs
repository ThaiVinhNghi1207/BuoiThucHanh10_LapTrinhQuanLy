using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyCuaHangTivi.Data
{
    public class HoaDon
    {
        public int ID { get; set; }
        public int NhanVienID { get; set; }
        public int KhachHangID { get; set; }
        public DateTime NgayLap { get; set; } = DateTime.Now;
        public int TongTien { get; set; } // Tổng tiền thanh toán (sau khi tính chi tiết)

        public virtual NhanVien NhanVien { get; set; } = null!;
        public virtual KhachHang KhachHang { get; set; } = null!;

        public virtual ICollection<HoaDon_ChiTiet> HoaDon_ChiTiet { get; set; } = new List<HoaDon_ChiTiet>();
        public virtual ICollection<BaoHanh> BaoHanh { get; set; } = new List<BaoHanh>();
    }
}