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

        // Quyền quản lý tối cao (Toàn quyền)
        public bool QuyenHan { get; set; }

        public DateTime NgaySinh { get; set; }
        public string? HinhAnh { get; set; }
        public DateTime NgayVaoLam { get; set; } = DateTime.Now;

        // ===============================================
        // MỚI: CÁC CỘT PHÂN QUYỀN CHI TIẾT (Mặc định là false)
        // ===============================================
        public bool QuyenHoaDon { get; set; } = false;
        public bool QuyenTraGop { get; set; } = false;
        public bool QuyenBaoHanh { get; set; } = false;
        public bool QuyenDoiTra { get; set; } = false;
        public bool QuyenKho { get; set; } = false; // Phụ trách kho (Sản phẩm, Loại, Hãng, Nhập hàng)

        // Quan hệ
        public virtual ICollection<HoaDon> HoaDon { get; set; } = new List<HoaDon>();
        public virtual ICollection<PhieuNhap> PhieuNhap { get; set; } = new List<PhieuNhap>();
    }
}