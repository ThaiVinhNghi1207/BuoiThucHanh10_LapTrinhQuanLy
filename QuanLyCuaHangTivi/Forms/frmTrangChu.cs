using QuanLyCuaHangTivi.Data;
using System;
using System.Data;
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
            ThietKeUI.ApDungGiaoDien(this);
        }

        private void frmTrangChu_Load(object sender, EventArgs e)
        {
            LoadTinNhanh();
        }

        // Hàm lấy 5 hóa đơn mới nhất đổ lên DataGridView
        private void LoadTinNhanh()
        {
            try
            {
                // Truy vấn dựa chính xác vào cấu trúc bảng HoaDon của bạn
                var dsHoaDonMoi = context.HoaDon
                    .OrderByDescending(hd => hd.NgayLap) // Sắp xếp ngày lập mới nhất lên đầu
                    .Take(5) // Chỉ lấy 5 dòng
                    .Select(hd => new
                    {
                        MaHD = "HĐ" + hd.ID,

                        // Lấy tên khách hàng từ bảng KhachHang (liên kết khóa ngoại)
                        // Giả định bảng KhachHang của bạn có cột HoVaTen
                        KhachHang = hd.KhachHang.HoVaTen,

                        // Lấy tên nhân viên lập hóa đơn
                        NhanVien = hd.NhanVien.HoVaTen,

                        NgayBan = hd.NgayLap.ToString("dd/MM/yyyy HH:mm") // Format ngày giờ cho đẹp

                        // LƯU Ý: Nếu bảng HoaDon_ChiTiet của bạn có cột ThanhTien hoặc (SoLuong * DonGia), 
                        // bạn có thể mở comment dòng dưới đây để tính Tổng tiền luôn:
                        // TongTien = hd.HoaDon_ChiTiet.Sum(ct => ct.SoLuong * ct.DonGiaBan) 
                    })
                    .ToList();

                // Đổ dữ liệu vào DataGridView
                dgvTinNhanh.DataSource = dsHoaDonMoi;

                // Tùy chỉnh tên cột hiển thị tiếng Việt
                if (dgvTinNhanh.Columns.Count > 0)
                {
                    dgvTinNhanh.Columns["MaHD"].HeaderText = "Mã HĐ";
                    dgvTinNhanh.Columns["KhachHang"].HeaderText = "Khách Hàng";
                    dgvTinNhanh.Columns["NhanVien"].HeaderText = "Người Bán";
                    dgvTinNhanh.Columns["NgayBan"].HeaderText = "Thời Gian";

                    // Căn giữa cho cột Mã HĐ và Ngày Bán
                    dgvTinNhanh.Columns["MaHD"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    dgvTinNhanh.Columns["NgayBan"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải tin nhanh: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}