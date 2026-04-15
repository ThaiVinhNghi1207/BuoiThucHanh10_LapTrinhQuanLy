using Microsoft.EntityFrameworkCore;
using Microsoft.Reporting.WinForms;
using QuanLyCuaHangTivi.Data;
using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyCuaHangTivi.Reports // Hoặc .Forms tùy theo thư mục bạn đang để
{
    public partial class frmInBaoHanh : Form
    {
        QLBHDbContext context = new QLBHDbContext();
        // Giữ nguyên logic lấy đường dẫn thư mục Reports của bạn
        string reportsFolder = Application.StartupPath.Replace("bin\\Debug\\net10.0-windows", "Reports");
        int id; // Mã phiếu bảo hành

        public frmInBaoHanh(int maPhieu = 0)
        {
            InitializeComponent();
            id = maPhieu;
        }

        private void frmInBaoHanh_Load(object sender, EventArgs e)
        {
            // 1. Lấy thông tin phiếu bảo hành kèm dữ liệu Khách Hàng (thông qua Hóa Đơn) và Sản Phẩm
            var phieuBaoHanh = context.BaoHanh
                .Include(bh => bh.HoaDon).ThenInclude(hd => hd.KhachHang)
                .Include(bh => bh.SanPham)
                .Where(bh => bh.ID == id)
                .SingleOrDefault();

            if (phieuBaoHanh != null)
            {
                // 2. Tạo 1 bảng dữ liệu (DataTable) chứa các thông tin cần in ra giấy
                DataTable dt = new DataTable();
                dt.Columns.Add("MaBaoHanh");
                dt.Columns.Add("TenKhachHang");
                dt.Columns.Add("SoDienThoai");
                dt.Columns.Add("TenSanPham");
                dt.Columns.Add("SoSerial");
                dt.Columns.Add("NgayKichHoat");
                dt.Columns.Add("NgayHetHan");
                dt.Columns.Add("TrangThai");

                // 3. Đổ dữ liệu vào bảng đó
                dt.Rows.Add(
                    "BH" + phieuBaoHanh.ID.ToString("D3"),
                    phieuBaoHanh.HoaDon.KhachHang.HoVaTen,
                    phieuBaoHanh.HoaDon.KhachHang.DienThoai,
                    phieuBaoHanh.SanPham.TenSanPham,
                    phieuBaoHanh.SoSerial,
                    phieuBaoHanh.NgayKichHoat.ToString("dd/MM/yyyy"),
                    phieuBaoHanh.NgayHetHan.ToString("dd/MM/yyyy"),
                    phieuBaoHanh.TrangThai
                );

                // 4. Cấu hình ReportViewer nạp cái bảng dữ liệu ở trên vào
                ReportDataSource reportDataSource = new ReportDataSource();

                // LƯU Ý 🌟: Tên "DataSetBaoHanh" dưới đây phải điền ĐÚNG y chang tên Dataset trong file rdlc của bạn
                reportDataSource.Name = "BaoHanh";
                reportDataSource.Value = dt;

                reportViewer1.LocalReport.DataSources.Clear();
                reportViewer1.LocalReport.DataSources.Add(reportDataSource);

                // Trỏ tới file thiết kế rptInBaoHanh.rdlc
                reportViewer1.LocalReport.ReportPath = Path.Combine(reportsFolder, "rptInBaoHanh.rdlc");

                // 5. Cấu hình hiển thị và Refresh
                reportViewer1.SetDisplayMode(DisplayMode.PrintLayout);
                reportViewer1.ZoomMode = ZoomMode.Percent;
                reportViewer1.ZoomPercent = 100;
                reportViewer1.RefreshReport();
            }
            else
            {
                MessageBox.Show("Không tìm thấy thông tin phiếu bảo hành này!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }
    }
}