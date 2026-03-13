using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace QuanLyCuaHangTivi.Data
{
    public class BaoHanh
    {
        public int ID { get; set; }
        public int HoaDonID { get; set; }       // Mua ở đơn hàng nào
        public int SanPhamID { get; set; }      // Sản phẩm nào
        public string SoSerial { get; set; }    // Số Serial cụ thể của Tivi
        public DateTime NgayKichHoat { get; set; }
        public DateTime NgayHetHan { get; set; }
        public string TrangThai { get; set; }   // Ví dụ: Đang bảo hành

        public virtual HoaDon HoaDon { get; set; } = null!;
        public virtual SanPham SanPham { get; set; } = null!;


        [NotMapped]
        public class DanhSachBaoHanh
        {
            public int ID { get; set; }
            public string MaHoaDon { get; set; } // Hiển thị kiểu HĐ01
            public string TenSanPham { get; set; } // Tên tivi
            public string SoSerial { get; set; }
            public string NgayKichHoat { get; set; } // Đổi thành string để format ngày cho đẹp
            public string NgayHetHan { get; set; }
            public string TrangThai { get; set; }
        }
    }
}
