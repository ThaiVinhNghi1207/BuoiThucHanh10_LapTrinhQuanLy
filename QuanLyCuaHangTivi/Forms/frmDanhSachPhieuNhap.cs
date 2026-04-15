using QuanLyCuaHangTivi.Data;
using System;
using System.Linq;
using System.Windows.Forms;
using System.Data;
using ClosedXML.Excel;
namespace QuanLyCuaHangTivi.Forms
{
    public partial class frmDanhSachPhieuNhap : Form
    {
        QLBHDbContext context = new QLBHDbContext();

        public frmDanhSachPhieuNhap()
        {
            InitializeComponent();
            ThietKeUI.ApDungGiaoDien(this);

        }

        // 1. TẠO HÀM LOAD DỮ LIỆU RIÊNG
        private void LoadDuLieu()
        {
            try
            {
                // Reset lại context để cập nhật dữ liệu mới nhất từ SQL Server
                context = new QLBHDbContext();

                var danhSach = context.PhieuNhap
                    .Select(pn => new
                    {
                        ID = pn.ID,
                        NhaCungCap = pn.NhaCungCap.TenNhaCungCap,
                        NgayNhap = pn.NgayNhap,
                        TongTien = pn.TongTien,
                        GhiChu = pn.GhiChu
                    })
                    .OrderByDescending(pn => pn.NgayNhap)
                    .ToList();

                dgvDanhSach.DataSource = danhSach;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 2. KHI MỞ FORM LÊN THÌ GỌI HÀM LOAD
        private void frmDanhSachPhieuNhap_Load(object sender, EventArgs e)
        {
            LoadDuLieu();
            btnXoa.Visible = Session.IsAdmin();
        }

        // 3. SỰ KIỆN KHI BẤM NÚT "THÊM PHIẾU MỚI"
        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            frmPhieuNhap frmThem = new frmPhieuNhap();

            // Code tạm dừng chờ người dùng nhập hàng bên form kia...
            frmThem.ShowDialog();

            // Ngay khi form nhập hàng tắt đi, tự động F5 lại lưới
            LoadDuLieu();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem người dùng đã chọn dòng nào trên lưới chưa
            if (dgvDanhSach.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một phiếu nhập để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lấy ID của phiếu nhập đang được chọn trên lưới
            // Lưu ý: Chữ "ID" phải khớp với tên cột ID bạn định nghĩa trong hàm LoadDuLieu()
            int maPhieuNhap = Convert.ToInt32(dgvDanhSach.CurrentRow.Cells["ID"].Value);

            // 2. Hiển thị hộp thoại xác nhận (Cực kỳ quan trọng để tránh xóa nhầm)
            DialogResult xacNhan = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa Phiếu Nhập #{maPhieuNhap} không?\n\nHệ thống sẽ tự động trừ đi số lượng sản phẩm tương ứng trong kho!",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (xacNhan == DialogResult.Yes)
            {
                // =========================================================
                // THÊM BƯỚC NÀY: XÁC NHẬN MẬT KHẨU ADMIN TRƯỚC KHI XÓA
                // =========================================================
                frmXacNhanMatKhau frmXacNhan = new frmXacNhanMatKhau();
                frmXacNhan.ShowDialog();

                // Nếu nhập sai mật khẩu hoặc bấm nút Hủy thì dừng lại
                if (frmXacNhan.IsThanhCong == false)
                {
                    return;
                }

                // =========================================================
                // NẾU ADMIN NHẬP ĐÚNG PASS -> CHẠY TIẾP CODE CỦA BẠN
                // =========================================================
                try
                {
                    // Tìm phiếu nhập trong Database
                    var pn = context.PhieuNhap.Find(maPhieuNhap);

                    if (pn != null)
                    {
                        // Lấy danh sách chi tiết của phiếu nhập này lên bộ nhớ bằng .ToList()
                        var danhSachChiTiet = context.PhieuNhap_ChiTiet.Where(ct => ct.PhieuNhapID == maPhieuNhap).ToList();

                        // 3. LOGIC TRỪ TRẢ LẠI KHO 
                        foreach (var item in danhSachChiTiet)
                        {
                            var sp = context.SanPham.Find(item.SanPhamID);
                            if (sp != null)
                            {
                                // Trừ đi số lượng hồi trước đã nhập
                                sp.SoLuong -= item.SoLuong;

                                // Tùy chọn: Có thể kiểm tra nếu số lượng < 0 thì set về 0 hoặc cảnh báo
                                if (sp.SoLuong < 0)
                                {
                                    sp.SoLuong = 0;
                                }
                            }
                        }

                        // 4. Xóa toàn bộ chi tiết phiếu nhập trước (Ràng buộc khóa ngoại)
                        context.PhieuNhap_ChiTiet.RemoveRange(danhSachChiTiet);

                        // 5. Xóa phiếu nhập cha
                        context.PhieuNhap.Remove(pn);

                        // Lưu tất cả thay đổi (Trừ kho + Xóa chi tiết + Xóa phiếu) vào Database
                        context.SaveChanges();

                        MessageBox.Show("Đã xóa phiếu nhập và cập nhật lại kho thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // 6. Tải lại dữ liệu lên DataGridView để thấy kết quả mới nhất
                        LoadDuLieu();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Có lỗi xảy ra trong quá trình xóa: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {

        }
    }
}
