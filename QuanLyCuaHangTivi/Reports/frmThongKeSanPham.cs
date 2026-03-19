using DocumentFormat.OpenXml.InkML;
using Microsoft.Reporting.WinForms;
using QuanLyCuaHangTivi.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq; // Bắt buộc để dùng được chữ OfType<>
using QuanLyCuaHangTivi.Reports; // Để nó hiểu frmThongKeDoanhThu nằm ở đâu

namespace QuanLyCuaHangTivi.Reports
{
    public partial class frmThongKeSanPham : Form
    {

        QLBHDbContext context = new QLBHDbContext();

        // Nhớ tạo DataSet có tên QLBHDataSet giống hệt file PDF nhé
        QLBHDataSet.DanhSachSanPhamDataTable dtDanhSach = new QLBHDataSet.DanhSachSanPhamDataTable();
        public frmThongKeSanPham()
        {
            InitializeComponent();
            ThietKeUI.ApDungGiaoDien(this);
        }

        private void frmThongKeSanPham_Load(object sender, EventArgs e)
        {
            try
            {
                // 1. Kéo dữ liệu từ Entity Framework (Y hệt PDF)
                var dsSanPham = context.SanPham.Select(r => new
                {
                    ID = r.ID,
                    HangSanXuatID = r.HangSanXuatID,
                    TenHangSanXuat = r.HangSanXuat.TenHangSanXuat,
                    LoaiSanPhamID = r.LoaiSanPhamID,
                    TenLoai = r.LoaiSanPham.TenLoai,
                    TenSanPham = r.TenSanPham,
                    DonGia = r.DonGia,
                    SoLuong = r.SoLuong,
                    HinhAnh = r.HinhAnh,
                    MoTa = r.MoTa
                }).ToList();

                dtDanhSach.Clear();

                // 2. Đẩy dữ liệu vào DataTable ảo của Report
                foreach (var row in dsSanPham)
                {
                    dtDanhSach.AddDanhSachSanPhamRow(
                        row.ID, row.HangSanXuatID, row.TenHangSanXuat,
                        row.LoaiSanPhamID, row.TenLoai, row.TenSanPham,
                        row.DonGia, row.SoLuong, row.HinhAnh, row.MoTa);
                }

                // 3. Setup ReportViewer
                ReportDataSource rds = new ReportDataSource("DanhSachSanPham", (DataTable)dtDanhSach);
                reportViewer.LocalReport.DataSources.Clear();
                reportViewer.LocalReport.DataSources.Add(rds);

                // Xóa các dòng tìm projectFolder loằng ngoằng cũ đi, chỉ giữ lại đúng 1 dòng này:
                reportViewer.LocalReport.ReportPath = Path.Combine(Application.StartupPath, "Reports", "rptThongKeSanPham.rdlc");
                // --------------------------------------------

                reportViewer.SetDisplayMode(DisplayMode.PrintLayout);
                reportViewer.ZoomMode = ZoomMode.Percent;
                reportViewer.ZoomPercent = 100;
                reportViewer.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị báo cáo: " + ex.Message);
            }
        }

        private void btnChuyenDoanhThu_Click(object sender, EventArgs e)
        {
            // 1. Tìm lại form chính (frmMain) đang chứa cái khung Panel
            frmMain mainForm = System.Windows.Forms.Application.OpenForms.OfType<frmMain>().FirstOrDefault();

            // 2. Nhờ frmMain mở giùm form Doanh Thu
            if (mainForm != null)
            {
                mainForm.OpenChildForm(new frmThongKeDoanhThu());
            }
        }
    }
}
