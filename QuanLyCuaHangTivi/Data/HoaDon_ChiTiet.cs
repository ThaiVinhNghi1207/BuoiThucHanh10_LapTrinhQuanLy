using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyCuaHangTivi.Data
{
    public class HoaDon_ChiTiet
    {
        public int ID { get; set; }
        public int HoaDonID { get; set; }
        public int SanPhamID { get; set; }
        public int SoLuong { get; set; }
        public int DonGia { get; set; } // Giá tại thời điểm bán

        public virtual HoaDon HoaDon { get; set; } = null!;
        public virtual SanPham SanPham { get; set; } = null!;
    }
}