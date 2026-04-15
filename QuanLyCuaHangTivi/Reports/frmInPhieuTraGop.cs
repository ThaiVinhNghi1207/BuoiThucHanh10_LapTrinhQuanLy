using Microsoft.EntityFrameworkCore;
using Microsoft.Reporting.WinForms;
using QuanLyCuaHangTivi.Data;
using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyCuaHangTivi.Reports
{
    public partial class frmInPhieuTraGop : Form
    {
        QLBHDbContext context = new QLBHDbContext();
        string reportsFolder = Application.StartupPath.Replace("bin\\Debug\\net10.0-windows", "Reports");
        int id; // Mã phiếu trả góp

        public frmInPhieuTraGop(int maPhieu = 0)
        {
            InitializeComponent();
            id = maPhieu;
        }

        private void frmInPhieuTraGop_Load(object sender, EventArgs e)
        {
            // 1. Lấy thông tin phiếu trả góp kèm dữ liệu Khách Hàng
            var phieuTraGop = context.TraGop
                .Include(r => r.KhachHang)
                .Where(r => r.ID == id).SingleOrDefault();

            if (phieuTraGop != null)
            {
                // 2. Tính toán tiền đóng mỗi tháng
                int tienGoc = phieuTraGop.ConLai / phieuTraGop.SoThang;
                int tienLai = (int)(phieuTraGop.ConLai * (phieuTraGop.LaiSuat / 100));
                int moiThang = tienGoc + tienLai;

                // 3. Tạo 1 bảng dữ liệu (DataTable) chứa các thông tin cần in ra giấy
                DataTable dt = new DataTable();
                dt.Columns.Add("TenKhachHang");
                dt.Columns.Add("DiaChi");
                dt.Columns.Add("MaHoaDon");
                dt.Columns.Add("NgayLap");
                dt.Columns.Add("TongTien");
                dt.Columns.Add("TraTruoc");
                dt.Columns.Add("ConLai");
                dt.Columns.Add("KyHan");
                dt.Columns.Add("LaiSuat");
                dt.Columns.Add("MoiThangDong");

                // Đổ dữ liệu vào bảng đó
                dt.Rows.Add(
                    phieuTraGop.KhachHang.HoVaTen,
                    phieuTraGop.KhachHang.DiaChi,
                    "HD" + phieuTraGop.HoaDonID,
                    phieuTraGop.NgayLap.ToString("dd/MM/yyyy"),
                    phieuTraGop.TongTien.ToString("N0") + " VNĐ",
                    phieuTraGop.TraTruoc.ToString("N0") + " VNĐ",
                    phieuTraGop.ConLai.ToString("N0") + " VNĐ",
                    phieuTraGop.SoThang + " Tháng",
                    phieuTraGop.LaiSuat + " %",
                    moiThang.ToString("N0") + " VNĐ"
                );

                // 4. Cấu hình ReportViewer nạp cái bảng dữ liệu ở trên vào
                ReportDataSource reportDataSource = new ReportDataSource();
                // LƯU Ý: Tên "DataSetPhieuTraGop" dưới đây phải điền ĐÚNG y chang tên Dataset trong file rdlc của bạn
                reportDataSource.Name = "PhieuTraGop";
                reportDataSource.Value = dt;

                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(reportDataSource);
                reportViewer1.LocalReport.ReportPath = Path.Combine(reportsFolder, "rptInPhieuTraGop.rdlc");

                // 5. Cấu hình hiển thị và Refresh
                reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
                reportViewer1.ZoomMode = ZoomMode.Percent;
                reportViewer1.ZoomPercent = 100;
                reportViewer1.RefreshReport();
            }
        }
    }
}