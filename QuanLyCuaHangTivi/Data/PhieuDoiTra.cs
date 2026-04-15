using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyCuaHangTivi.Data
{
    [Table("PhieuDoiTra")]
    public class PhieuDoiTra
    {
        [Key]
        public int ID { get; set; }

        public int HoaDonID { get; set; }

        public int SanPhamCuID { get; set; }

        // Dấu ? nghĩa là có thể Null (Dành cho trường hợp khách chỉ Trả chứ không Đổi)
        public int? SanPhamMoiID { get; set; }

        public int SoLuong { get; set; }

        [StringLength(50)]
        public string LoaiPhieu { get; set; } // "Trả hàng" hoặc "Đổi hàng"

        public double TienChenhLech { get; set; } // Dấu âm (-) là mình trả tiền khách, dấu dương (+) là khách bù thêm

        public DateTime NgayTao { get; set; } = DateTime.Now;

        public int NhanVienID { get; set; } // Mã nhân viên thực hiện đổi trả

        [StringLength(255)]
        // THÊM DẤU ? VÀO SAU CHỮ STRING Ở ĐÂY ĐỂ CHO PHÉP GHI CHÚ BỊ TRỐNG
        public string? GhiChu { get; set; }

        // --- Khai báo khóa ngoại để Entity Framework tự map ---
        [ForeignKey("HoaDonID")]
        public virtual HoaDon HoaDon { get; set; }

        [ForeignKey("SanPhamCuID")]
        public virtual SanPham SanPhamCu { get; set; }

        [ForeignKey("SanPhamMoiID")]
        public virtual SanPham SanPhamMoi { get; set; }

        [ForeignKey("NhanVienID")]
        public virtual NhanVien NhanVien { get; set; }
    }
}