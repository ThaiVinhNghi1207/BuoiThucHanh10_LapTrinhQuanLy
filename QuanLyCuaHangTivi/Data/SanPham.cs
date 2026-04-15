using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace QuanLyCuaHangTivi.Data
{
    public class SanPham
    {
        public int ID { get; set; }
        public int HangSanXuatID { get; set; }
        public int LoaiSanPhamID { get; set; }

        // TRẢ LẠI ĐÚNG TÊN CỘT TRONG DATABASE
        public string TenSanPham { get; set; }

        public int DonGia { get; set; } // Giá bán hiện tại
        public int SoLuong { get; set; } // Số lượng tồn kho
        public string? HinhAnh { get; set; }
        public string? MoTa { get; set; }

        // Khóa ngoại
        public virtual LoaiSanPham LoaiSanPham { get; set; } = null!;
        public virtual HangSanXuat HangSanXuat { get; set; } = null!;

        // Quan hệ: Liên kết với chi tiết hóa đơn, chi tiết nhập và bảo hành
        public virtual ICollection<HoaDon_ChiTiet> HoaDon_ChiTiet { get; set; } = new List<HoaDon_ChiTiet>();
        public virtual ICollection<PhieuNhap_ChiTiet> PhieuNhap_ChiTiet { get; set; } = new List<PhieuNhap_ChiTiet>();
        public virtual ICollection<BaoHanh> BaoHanh { get; set; } = new List<BaoHanh>();

        // CỘT ẢO DÙNG RIÊNG CHO COMBOBOX
        [NotMapped]
        public string TenHienThiCbo => $"[{ID}] - {TenSanPham}";
    }
}