using Microsoft.Reporting.WinForms;
using QuanLyCuaHangTivi.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace QuanLyCuaHangTivi.Reports
{
    public partial class frmThongKeDoanhThu : Form
    {
        QLBHDbContext context = new QLBHDbContext();
        public frmThongKeDoanhThu()
        {
            InitializeComponent();
            ThietKeUI.ApDungGiaoDien(this);
        }

        private void frmThongKeDoanhThu_Load(object sender, EventArgs e)
        {
            // Mặc định khi vừa mở Form: Từ ngày đầu tháng -> Đến ngày hiện tại
            dtpTuNgay.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dtpDenNgay.Value = DateTime.Now;

            // Load báo cáo lần đầu tiên
            LoadBaoCaoDoanhThu();
        }
        private void btnXemBaoCao_Click(object sender, EventArgs e)
        {
            // Khi bấm nút thì load lại báo cáo theo ngày đã chọn
            LoadBaoCaoDoanhThu();
        }

        private void LoadBaoCaoDoanhThu()
        {
            try
            {
                // 1. LẤY MỐC THỜI GIAN
                DateTime tuNgay = dtpTuNgay.Value.Date;
                DateTime denNgay = dtpDenNgay.Value.Date.AddDays(1).AddTicks(-1);

                if (tuNgay > denNgay)
                {
                    MessageBox.Show("Từ ngày không được lớn hơn Đến ngày!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                context = new QLBHDbContext();

                // 2. KÉO DỮ LIỆU TỪ DATABASE
                var listData = context.HoaDon
                    .Where(hd => hd.NgayLap >= tuNgay && hd.NgayLap <= denNgay)
                    .Select(hd => new
                    {
                        MaHoaDon = hd.ID,
                        NgayLap = hd.NgayLap,
                        TenNhanVien = hd.NhanVien.HoVaTen,
                        TenKhachHang = hd.KhachHang.HoVaTen,
                        TongTien = hd.HoaDon_ChiTiet.Sum(ct => ct.SoLuongBan * ct.DonGiaBan),
                        // Lấy thông tin phiếu trả góp (nếu có)
                        PhieuTraGop = context.TraGop.FirstOrDefault(tg => tg.HoaDonID == hd.ID)
                    })
                    .ToList();

                // 3. TÍNH TOÁN CỘT "THỰC THU"
                var dsDoanhThu = listData.Select(item => new
                {
                    MaHoaDon = item.MaHoaDon,
                    NgayLap = item.NgayLap,
                    TenNhanVien = item.TenNhanVien,
                    TenKhachHang = item.TenKhachHang,
                    TongTien = item.TongTien,
                    // Tính thực thu: Tổng tiền trừ đi khoản còn nợ
                    ThucThu = item.PhieuTraGop != null ? (item.TongTien - item.PhieuTraGop.ConLai) : item.TongTien
                })
                .OrderBy(hd => hd.NgayLap)
                .ToList();

                // 4. TẠO DATATABLE VÀ ĐỔ DỮ LIỆU
                QLBHDataSet.DoanhThuDataTable dtBaoCao = new QLBHDataSet.DoanhThuDataTable();

                foreach (var row in dsDoanhThu)
                {
                    // BẮT BUỘC PHẢI CÓ ĐỦ 6 THAM SỐ Ở ĐÂY ĐỂ TRÁNH LỖI CS7036
                    dtBaoCao.AddDoanhThuRow(
                        row.MaHoaDon,
                        row.NgayLap,
                        row.TenNhanVien,
                        row.TenKhachHang,
                        row.TongTien,
                        row.ThucThu); // <--- Tham số thứ 6 (Mấu chốt fix lỗi)
                }

                // 5. ĐẨY DỮ LIỆU VÀO REPORT VIEWER
                // Lưu ý: Đảm bảo tên "DanhSachDoanhThu" khớp với tên Dataset trong file .rdlc của ông
                Microsoft.Reporting.WinForms.ReportDataSource rds = new Microsoft.Reporting.WinForms.ReportDataSource("DanhSachDoanhThu", (System.Data.DataTable)dtBaoCao);

                reportViewerDoanhThu.LocalReport.DataSources.Clear();
                reportViewerDoanhThu.LocalReport.DataSources.Add(rds);

                // Cấu hình đường dẫn và hiển thị
                reportViewerDoanhThu.LocalReport.ReportPath = System.IO.Path.Combine(Application.StartupPath, "Reports", "rptThongKeDoanhThu.rdlc");
                reportViewerDoanhThu.SetDisplayMode(Microsoft.Reporting.WinForms.DisplayMode.PrintLayout);
                reportViewerDoanhThu.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất báo cáo: " + ex.Message, "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnChuyenSanPham_Click(object sender, EventArgs e)
        {
            // 1. Dùng tuyệt chiêu Application.OpenForms để tìm lại cái cửa sổ frmMain đang chạy
            frmMain mainForm = System.Windows.Forms.Application.OpenForms.OfType<frmMain>().FirstOrDefault();

            // 2. Nếu tìm thấy, nhờ frmMain mở dùm form Thống Kê Sản Phẩm vào giữa Panel
            if (mainForm != null)
            {
                mainForm.OpenChildForm(new frmThongKeSanPham());
            }
        }

        private void btnXemBaoCao_Click_1(object sender, EventArgs e)
        {
            try
            {
                // 1. LẤY MỐC THỜI GIAN VÀ XỬ LÝ GIỜ PHÚT GIÂY (QUAN TRỌNG)
                DateTime tuNgay = dtpTuNgay.Value.Date; // Lấy mốc 00:00:00 của ngày bắt đầu

                // Cộng thêm 1 ngày rồi lùi lại 1 tick để ra mốc 23:59:59 của ngày kết thúc
                DateTime denNgay = dtpDenNgay.Value.Date.AddDays(1).AddTicks(-1);

                // Kiểm tra logic cơ bản
                if (tuNgay > denNgay)
                {
                    MessageBox.Show("Từ ngày không được lớn hơn Đến ngày!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

               // 2. TRUY VẤN VÀ LỌC DỮ LIỆU
context = new QLBHDbContext(); 

// Bước 2.1: Kéo dữ liệu từ Database lên bộ nhớ trước (Dùng ToList)
var listData = context.HoaDon
    .Where(hd => hd.NgayLap >= tuNgay && hd.NgayLap <= denNgay)
    .Select(hd => new 
    {
        MaHoaDon = hd.ID,
        NgayLap = hd.NgayLap,
        TenNhanVien = hd.NhanVien.HoVaTen,
        TenKhachHang = hd.KhachHang.HoVaTen,
        TongTien = hd.HoaDon_ChiTiet.Sum(ct => (double)ct.SoLuongBan * ct.DonGiaBan),
        // Lấy thông tin phiếu trả góp (nếu có)
        PhieuTraGop = context.TraGop.FirstOrDefault(tg => tg.HoaDonID == hd.ID)
    })
    .ToList();

// Bước 2.2: Tính toán cột "Thực thu" dựa trên dữ liệu đã lấy
var dsDoanhThu = listData.Select(item => new
{
    MaHoaDon = item.MaHoaDon,
    NgayLap = item.NgayLap,
    TenNhanVien = item.TenNhanVien,
    TenKhachHang = item.TenKhachHang,
    TongTien = item.TongTien,
    
    // TÍNH THỰC THU: 
    // Nếu có phiếu trả góp -> Lấy Tổng tiền trừ đi số tiền Còn Lại
    // Nếu trả tiền mặt 100% -> Thực thu = Tổng tiền
    ThucThu = item.PhieuTraGop != null ? (item.TongTien - item.PhieuTraGop.ConLai) : item.TongTien
})
.OrderBy(hd => hd.NgayLap)
.ToList();

                // 3. ĐỔ DỮ LIỆU LÊN REPORT
                reportViewerDoanhThu.LocalReport.DataSources.Clear();

                // ⚠️ LƯU Ý CỰC KỲ QUAN TRỌNG: 
                // Chữ "DataSet1" ở dưới đây phải KHỚP CHÍNH XÁC với tên Dataset mà ông đã đặt trong file .rdlc
                // Nếu ông đặt tên khác (ví dụ: "DoanhThuDS"), hãy sửa lại cho đúng.
                Microsoft.Reporting.WinForms.ReportDataSource rds = new Microsoft.Reporting.WinForms.ReportDataSource("DanhSachDoanhThu", dsDoanhThu);

                reportViewerDoanhThu.LocalReport.DataSources.Add(rds);
                reportViewerDoanhThu.RefreshReport(); // Cập nhật lại khung nhìn

                // 4. Báo cáo nếu trống
                if (dsDoanhThu.Count == 0)
                {
                    MessageBox.Show("Không có doanh thu nào trong khoảng thời gian đã chọn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải báo cáo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}