using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangTivi.Data;
using System;
using System.Linq;
using System.Windows.Forms;
using System.Data;
using ClosedXML.Excel;
namespace QuanLyCuaHangTivi.Forms
{
    public partial class frmLoaiSanPham : Form
    {
        // 1. Khai báo biến toàn cục
        QLBHDbContext context = new QLBHDbContext();
        bool xuLyThem = false; // Cờ kiểm tra đang Thêm hay Sửa
        int idHienTai = 0;     // Lưu ID dòng đang chọn

        public frmLoaiSanPham()
        {

            InitializeComponent();
            ThietKeUI.ApDungGiaoDien(this);
        }

        // 2. Hàm bật tắt các nút
        private void BatTatChucNang(bool trangThai)
        {
            // trangThai = true nghĩa là ĐANG NHẬP LIỆU (Lưu/Hủy sáng)
            btnLuu.Enabled = trangThai;
            btnHuy.Enabled = trangThai;
            txtTenLoai.Enabled = trangThai;

            btnThem.Enabled = !trangThai;
            btnSua.Enabled = !trangThai;
            btnXoa.Enabled = !trangThai;
        }

        // 3. Hàm tải dữ liệu
        private void LoadDuLieu()
        {
            // Lấy dữ liệu từ CSDL
            var danhSach = context.LoaiSanPham.ToList();

            // Đổ vào lưới
            dataGridView.DataSource = danhSach;

            // Reset trạng thái
            BatTatChucNang(false);
            txtTenLoai.Clear();
        }

        // --- CÁC SỰ KIỆN ---

        private void frmLoaiSanPham_Load(object sender, EventArgs e)
        {
            dataGridView.AutoGenerateColumns = false;
            LoadDuLieu();
            btnXoa.Visible = Session.IsAdmin();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            txtTenLoai.Clear();
            txtTenLoai.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (idHienTai == 0)
            {
                MessageBox.Show("Chưa chọn dòng nào để sửa!");
                return;
            }
            xuLyThem = false;
            BatTatChucNang(true);
            txtTenLoai.Focus();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (idHienTai == 0) return;

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa loại sản phẩm này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                // =========================================================
                // GỌI FORM XÁC NHẬN MẬT KHẨU ADMIN
                // =========================================================
                frmXacNhanMatKhau frmXacNhan = new frmXacNhanMatKhau();
                frmXacNhan.ShowDialog();

                // Nếu nhập sai mật khẩu hoặc bấm Hủy thì dừng lại
                if (frmXacNhan.IsThanhCong == false)
                {
                    return;
                }

                // =========================================================
                // NẾU ADMIN NHẬP ĐÚNG PASS -> TIẾN HÀNH XÓA
                // =========================================================
                try
                {
                    var loai = context.LoaiSanPham.Find(idHienTai);
                    if (loai != null)
                    {
                        context.LoaiSanPham.Remove(loai);
                        context.SaveChanges();

                        MessageBox.Show("Đã xóa loại sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDuLieu(); // Tải lại lưới sau khi xóa
                    }
                }
                catch (Exception ex)
                {
                    // Cảnh báo lỗi thân thiện nếu Loại này đang có Sản phẩm liên kết
                    MessageBox.Show("Không thể xóa loại sản phẩm này vì hệ thống đang có sản phẩm thuộc loại này.\n\nLỗi chi tiết: " + ex.Message, "Lỗi khóa dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenLoai.Text))
            {
                MessageBox.Show("Vui lòng nhập tên loại!");
                return;
            }

            if (xuLyThem)
            {
                // Thêm mới
                LoaiSanPham loai = new LoaiSanPham();
                loai.TenLoai = txtTenLoai.Text;
                context.LoaiSanPham.Add(loai);
            }
            else
            {
                // Cập nhật
                var loai = context.LoaiSanPham.Find(idHienTai);
                if (loai != null)
                {
                    loai.TenLoai = txtTenLoai.Text;
                    context.LoaiSanPham.Update(loai);
                }
            }

            context.SaveChanges(); // Lưu xuống SQL
            LoadDuLieu(); // Tải lại lưới
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            txtTenLoai.Clear();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Lấy ID và hiển thị tên lên TextBox
                idHienTai = Convert.ToInt32(dataGridView.Rows[e.RowIndex].Cells["ID"].Value);
                txtTenLoai.Text = dataGridView.Rows[e.RowIndex].Cells["TenLoai"].Value.ToString();
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất danh sách Loại Sản Phẩm ra tập tin Excel";
            saveFileDialog.Filter = "Tập tin Excel|*.xlsx";
            saveFileDialog.FileName = "DanhSachLoaiSanPham_" + DateTime.Now.ToString("dd_MM_yyyy") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // ========================================================
                    // 1. CHUẨN BỊ BẢNG DỮ LIỆU (DATATABLE)
                    // ========================================================
                    DataTable dtLoai = new DataTable();
                    dtLoai.Columns.AddRange(new DataColumn[] {
                        new DataColumn("ID", typeof(int)),
                        new DataColumn("Tên Loại Sản Phẩm", typeof(string))
                    });

                    // Lấy dữ liệu từ CSDL
                    var dsLoai = context.LoaiSanPham.ToList();

                    // Đổ dữ liệu vào DataTable
                    foreach (var loai in dsLoai)
                    {
                        dtLoai.Rows.Add(
                            loai.ID,
                            loai.TenLoai ?? ""
                        );
                    }

                    // ========================================================
                    // 2. XUẤT RA EXCEL BẰNG CLOSEDXML
                    // ========================================================
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(dtLoai, "DanhSachLoaiSanPham");

                        // Tự động điều chỉnh độ rộng các cột cho vừa chữ
                        sheet.Columns().AdjustToContents();

                        // Trang trí dòng tiêu đề (Row 1)
                        var headerRow = sheet.Row(1);
                        headerRow.Style.Font.Bold = true;
                        headerRow.Style.Fill.BackgroundColor = XLColor.Teal; // Giữ tone màu Teal đồng bộ
                        headerRow.Style.Font.FontColor = XLColor.White;

                        // Lưu file
                        wb.SaveAs(saveFileDialog.FileName);
                        MessageBox.Show("Đã xuất danh sách loại sản phẩm ra Excel thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xuất Excel: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}