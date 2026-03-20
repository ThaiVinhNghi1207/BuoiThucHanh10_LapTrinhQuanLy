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
            CapNhatDoanhThuHomNay();
            CapNhatTongSanPham();
            CapNhatTongKhachHang();
        }
        private void frmTrangChu_Activated(object sender, EventArgs e)
        {
            CapNhatTongSanPham();
            CapNhatTongKhachHang();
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
        private void CapNhatDoanhThuHomNay()
        {
            // Giả sử bạn đã khai báo QLBHDbContext ở đầu class giống các form khác
            // QLBHDbContext context = new QLBHDbContext();

            try
            {
                // 1. Lấy ngày hôm nay (chỉ lấy phần ngày, bỏ qua giờ phút giây)
                DateTime homNay = DateTime.Today;

                // 2. Tính tổng tiền các hóa đơn lập trong hôm nay
                // Truy cập vào bảng HoaDon_ChiTiet, lọc các hóa đơn có NgayLap là hôm nay
                // Sau đó tính tổng (Số lượng bán * Đơn giá bán)
                var doanhThu = context.HoaDon_ChiTiet
                    .Where(ct => ct.HoaDon.NgayLap.Date == homNay)
                    .Sum(ct => (long)(ct.SoLuongBan * ct.DonGiaBan)); // Ép kiểu (long) để phòng trường hợp số tiền quá lớn bị lỗi

                // 3. Hiển thị lên Label
                // Thay "lblDoanhThuHomNay" bằng tên Control Label thực tế của bạn trên Form
                // ToString("N0") giúp tạo dấu chấm phân cách hàng nghìn (VD: 25.000.000)
                lblDoanhThuHomNay.Text = doanhThu.ToString("N0") + "đ";
            }
            catch (Exception ex)
            {
                // Nếu hôm nay chưa có hóa đơn nào, hoặc có lỗi thì gán bằng 0đ
                lblDoanhThuHomNay.Text = "0đ";
            }
        }
        private void CapNhatTongSanPham()
        {
            try
            {
                // Khởi tạo Context để giao tiếp với CSDL (giống như bên frmSanPham)
                // Dùng từ khóa 'using' để tự động giải phóng kết nối sau khi truy vấn xong
                using (QLBHDbContext context = new QLBHDbContext())
                {
                    // Tính tổng cột SoLuong. 
                    // Ép kiểu (int?) để phòng trường hợp bảng rỗng (không có sản phẩm nào) thì nó trả về 0 chứ không bị lỗi văng app.
                    int tongSoLuong = context.SanPham.Sum(sp => (int?)sp.SoLuong) ?? 0;

                    // Gán kết quả lên Label (thay 'lblTongSanPham' bằng tên Label 150 TV của bạn)
                    lblTongSanPham.Text = tongSoLuong.ToString() + " TV";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật tổng sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void CapNhatTongKhachHang()
        {
            try
            {
                using (QLBHDbContext context = new QLBHDbContext())
                {
                    // Đếm tổng số lượng khách hàng đang có trong bảng KhachHang
                    int tongKhachHang = context.KhachHang.Count();

                    // Gán lên Label tổng khách hàng (bạn nhớ đổi 'lblTongKhachHang' thành tên Label thực tế của bạn nhé)
                    lblTongKhachHang.Text = tongKhachHang.ToString() + " NGƯỜI";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật tổng khách hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}