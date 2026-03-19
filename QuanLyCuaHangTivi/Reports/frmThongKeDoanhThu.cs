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
                // Lấy mốc thời gian (Đến cuối ngày của dtpDenNgay để lấy trọn vẹn hóa đơn trong ngày)
                DateTime tuNgay = dtpTuNgay.Value.Date;
                DateTime denNgay = dtpDenNgay.Value.Date.AddDays(1).AddTicks(-1);

                // 1. Dùng Entity Framework LỌC TỪ NGÀY - ĐẾN NGÀY VÀ TÍNH TỔNG TIỀN
                var dsDoanhThu = context.HoaDon
                    .Where(hd => hd.NgayLap >= tuNgay && hd.NgayLap <= denNgay)
                    .Select(hd => new
                    {
                        MaHoaDon = hd.ID,
                        NgayLap = hd.NgayLap,
                        TenNhanVien = hd.NhanVien.HoVaTen,
                        TenKhachHang = hd.KhachHang.HoVaTen,
                        // TÍNH TỔNG TIỀN TRỰC TIẾP TRONG LINQ: Bằng Số lượng * Đơn giá của các chi tiết
                        TongTien = hd.HoaDon_ChiTiet.Sum(ct => ct.SoLuongBan * ct.DonGiaBan)
                    })
                    .OrderBy(hd => hd.NgayLap)
                    .ToList();

                // 2. Tạo đối tượng DataTable giống trong file QLBHDataSet.xsd
                QLBHDataSet.DoanhThuDataTable dtBaoCao = new QLBHDataSet.DoanhThuDataTable();

                // Đổ dữ liệu từ mảng LINQ vào DataTable
                foreach (var row in dsDoanhThu)
                {
                    dtBaoCao.AddDoanhThuRow(
                        row.MaHoaDon,
                        row.NgayLap,
                        row.TenNhanVien,
                        row.TenKhachHang,
                        row.TongTien);
                }

                // 3. Đẩy dữ liệu vào ReportViewer
                // [ĐÃ SỬA]: Chữ "DanhSachDoanhThu" phải khớp 100% với tên báo lỗi trên màn hình của bạn
                ReportDataSource rds = new ReportDataSource("DanhSachDoanhThu", (DataTable)dtBaoCao);
                reportViewerDoanhThu.LocalReport.DataSources.Clear();
                reportViewerDoanhThu.LocalReport.DataSources.Add(rds);

                // 4. Đường dẫn file
                reportViewerDoanhThu.LocalReport.ReportPath = Path.Combine(Application.StartupPath, "Reports", "rptThongKeDoanhThu.rdlc");

                // 5. Làm mới và hiển thị
                reportViewerDoanhThu.SetDisplayMode(DisplayMode.PrintLayout);

                // [ĐÃ SỬA]: Tự động dàn trang ra cho phủ đầy chiều ngang màn hình
                reportViewerDoanhThu.ZoomMode = ZoomMode.PageWidth;

                reportViewerDoanhThu.RefreshReport();

                // (Tùy chọn) Hiện thông báo nếu không có dữ liệu
                if (dsDoanhThu.Count == 0)
                {
                    MessageBox.Show("Không có hóa đơn nào trong khoảng thời gian này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị báo cáo doanh thu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
    }
}