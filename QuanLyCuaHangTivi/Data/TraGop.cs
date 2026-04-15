using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyCuaHangTivi.Data
{
    public class TraGop
    {
        public int ID { get; set; }

        // Khóa ngoại
        public int KhachHangID { get; set; }    // Ai là người mua trả góp?
        public int HoaDonID { get; set; }       // Trả góp cho hóa đơn (lô hàng) nào?

        // Thông tin tiền bạc (dùng int nếu bạn lưu tiền VNĐ không có số lẻ)
        public int TongTien { get; set; }       // Tổng giá trị của hóa đơn
        public int TraTruoc { get; set; }       // Số tiền khách đã trả trước
        public int ConLai { get; set; }         // Số tiền còn nợ lại (TongTien - TraTruoc)

        // Thông tin kỳ hạn
        public int SoThang { get; set; }        // Số tháng trả góp (Ví dụ: 3, 6, 9, 12...)
        public double LaiSuat { get; set; }     // Lãi suất % mỗi tháng (Ví dụ: 0, 1.5, 2...)

        public DateTime NgayLap { get; set; }   // Ngày lập hợp đồng trả góp
        public string TrangThai { get; set; }   // Ví dụ: "Đang trả góp", "Đã hoàn tất", "Đang trễ hạn"

        public int SoLanNhac { get; set; } = 0;

        public int TienDu { get; set; } = 0;

        // Liên kết với các bảng khác (Navigation properties)
        public virtual KhachHang KhachHang { get; set; } = null!;
        public virtual HoaDon HoaDon { get; set; } = null!;

        public virtual ICollection<ChiTietDongTien> ChiTietDongTiens { get; set; }


        // Lớp ảo này dùng để lôi dữ liệu hiển thị lên DataGridView cho đẹp
        // [NotMapped] giúp Entity Framework hiểu là KHÔNG tạo bảng này trong SQL
        [NotMapped]
        public class DanhSachTraGop
        {
            public int ID { get; set; }
            public string TenKhachHang { get; set; } // Lấy tên từ bảng KhachHang
            public string MaHoaDon { get; set; }     // Hiển thị kiểu HĐ01

            // Đổi các cột tiền thành string để lúc load lên lưới format thành "10,000,000 VNĐ" cho đẹp
            public string TongTien { get; set; }
            public string TraTruoc { get; set; }
            public string ConLai { get; set; }

            
            public string KyHan { get; set; }        // Hiển thị chữ kiểu "6 Tháng"
            public string LaiSuat { get; set; }      // Hiển thị "1.5 %"

            public string NgayLap { get; set; }      // Format thành ngày tháng (dd/MM/yyyy)
            public string TrangThai { get; set; }
            public int SoLanNhac { get; set; } // Thêm dòng này
        }
    }
}