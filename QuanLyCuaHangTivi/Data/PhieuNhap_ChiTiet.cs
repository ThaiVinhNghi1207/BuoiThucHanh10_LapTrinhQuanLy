using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyCuaHangTivi.Data
{
    public class PhieuNhap_ChiTiet
    {
        public int ID { get; set; }
        public int PhieuNhapID { get; set; }
        public int SanPhamID { get; set; }
        public int SoLuong { get; set; }
        public int DonGiaNhap { get; set; } // Giá vốn nhập vào

        public virtual PhieuNhap PhieuNhap { get; set; } = null!;
        public virtual SanPham SanPham { get; set; } = null!;
    }
}