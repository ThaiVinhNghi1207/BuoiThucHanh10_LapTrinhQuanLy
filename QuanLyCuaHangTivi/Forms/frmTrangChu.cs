using QuanLyCuaHangTivi.Data;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyCuaHangTivi.Forms
{
    public partial class frmTrangChu : Form
    {
        QLBHDbContext context = new QLBHDbContext();

        public frmTrangChu()
        {
            InitializeComponent();
            ThietKeUI.ApDungGiaoDien(this); // Tạm ẩn hoặc giữ lại tùy hàm dùng chung của bạn
        }

        private void frmTrangChu_Load(object sender, EventArgs e)
        {
            TuyChinhGiaoDienLuoi(); // Gọi hàm làm đẹp Grid
            LoadTinNhanh();
            CapNhatDoanhThuHomNay();
            CapNhatTongSanPham();
            CapNhatTongKhachHang();
            CapNhatSanPhamSapHetHang(); // Hàm mới: Quét hàng sắp hết
        }

        private void frmTrangChu_Activated(object sender, EventArgs e)
        {
            CapNhatTongSanPham();
            CapNhatTongKhachHang();
            CapNhatSanPhamSapHetHang();
            LoadTinNhanh();
            CapNhatDoanhThuHomNay();
        }

        // --- LÀM ĐẸP BẢNG DỮ LIỆU ---
        private void TuyChinhGiaoDienLuoi()
        {
            dgvTinNhanh.BackgroundColor = Color.White;
            dgvTinNhanh.BorderStyle = BorderStyle.None;
            dgvTinNhanh.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvTinNhanh.DefaultCellStyle.SelectionBackColor = Color.FromArgb(231, 229, 255);
            dgvTinNhanh.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgvTinNhanh.DefaultCellStyle.BackColor = Color.White;
            dgvTinNhanh.DefaultCellStyle.Font = new Font("Segoe UI", 10.5F);
            dgvTinNhanh.DefaultCellStyle.Padding = new Padding(5);
            dgvTinNhanh.RowTemplate.Height = 40; // Tăng chiều cao dòng cho thoáng

            dgvTinNhanh.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245); // Màu xám nhạt dòng chẵn lẻ

            dgvTinNhanh.EnableHeadersVisualStyles = false;
            dgvTinNhanh.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvTinNhanh.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94); // Xanh đen
            dgvTinNhanh.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvTinNhanh.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dgvTinNhanh.ColumnHeadersHeight = 45;
        }

        private void LoadTinNhanh()
        {
            try
            {
                var dsHoaDonMoi = context.HoaDon
                    .OrderByDescending(hd => hd.NgayLap)
                    .Take(5)
                    .Select(hd => new
                    {
                        MaHD = "HĐ" + hd.ID,
                        KhachHang = hd.KhachHang.HoVaTen,
                        NhanVien = hd.NhanVien.HoVaTen,
                        NgayBan = hd.NgayLap.ToString("dd/MM/yyyy HH:mm")
                    }).ToList();

                dgvTinNhanh.DataSource = dsHoaDonMoi;

                if (dgvTinNhanh.Columns.Count > 0)
                {
                    dgvTinNhanh.Columns["MaHD"].HeaderText = "Mã HĐ";
                    dgvTinNhanh.Columns["KhachHang"].HeaderText = "Khách Hàng";
                    dgvTinNhanh.Columns["NhanVien"].HeaderText = "Người Bán";
                    dgvTinNhanh.Columns["NgayBan"].HeaderText = "Thời Gian";

                    dgvTinNhanh.Columns["MaHD"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    dgvTinNhanh.Columns["NgayBan"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải tin nhanh: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CapNhatDoanhThuHomNay()
        {
            try
            {
                DateTime homNay = DateTime.Today;
                var doanhThu = context.HoaDon_ChiTiet
                    .Where(ct => ct.HoaDon.NgayLap.Date == homNay)
                    .Sum(ct => (long?)(ct.SoLuongBan * ct.DonGiaBan)) ?? 0;

                lblDoanhThuHomNay.Text = doanhThu.ToString("N0") + " đ";
            }
            catch (Exception)
            {
                lblDoanhThuHomNay.Text = "0 đ";
            }
        }

        private void CapNhatTongSanPham()
        {
            try
            {
                int tongSoLuong = context.SanPham.Sum(sp => (int?)sp.SoLuong) ?? 0;
                lblTongSanPham.Text = tongSoLuong.ToString("N0") + " TV";
            }
            catch { lblTongSanPham.Text = "0 TV"; }
        }

        private void CapNhatTongKhachHang()
        {
            try
            {
                int tongKhachHang = context.KhachHang.Count();
                lblTongKhachHang.Text = tongKhachHang.ToString("N0") + " KHÁCH";
            }
            catch { lblTongKhachHang.Text = "0 KHÁCH"; }
        }

        // --- HÀM MỚI: TỰ ĐỘNG TÌM HÀNG SẮP HẾT ---
        private void CapNhatSanPhamSapHetHang()
        {
            try
            {
                // Lấy 3 sản phẩm có số lượng ít nhất (và > 0 để phân biệt với đã hết hẳn)
                var dsSapHet = context.SanPham
                                      .Where(sp => sp.SoLuong > 0 && sp.SoLuong <= 5) // Tồn kho <= 5
                                      .OrderBy(sp => sp.SoLuong)
                                      .Take(3)
                                      .ToList();

                // Đặt mặc định là trống
                label8.Text = "Đang kiểm tra...";
                label9.Text = "";
                label10.Text = "";

                if (dsSapHet.Count == 0)
                {
                    label8.Text = "✅ Kho hàng đang đầy đủ!";
                }
                else
                {
                    if (dsSapHet.Count >= 1) label8.Text = $"• {dsSapHet[0].TenSanPham} (Còn {dsSapHet[0].SoLuong})";
                    if (dsSapHet.Count >= 2) label9.Text = $"• {dsSapHet[1].TenSanPham} (Còn {dsSapHet[1].SoLuong})";
                    if (dsSapHet.Count >= 3) label10.Text = $"• {dsSapHet[2].TenSanPham} (Còn {dsSapHet[2].SoLuong})";
                }
            }
            catch { }
        }
    }
}