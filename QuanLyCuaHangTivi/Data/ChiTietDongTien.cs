using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyCuaHangTivi.Data
{
    public class ChiTietDongTien
    {
        [Key]
        public int ID { get; set; }

        // Khóa ngoại liên kết với phiếu Trả Góp gốc
        public int TraGopID { get; set; }
        [ForeignKey("TraGopID")]
        public virtual TraGop TraGop { get; set; }

        public DateTime NgayDong { get; set; } // Ngày khách mang tiền đến đóng
        public int SoTienDong { get; set; }    // Số tiền đóng kỳ này
        public string GhiChu { get; set; }     // Ghi chú thêm (nếu có)
    }
}