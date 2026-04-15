using QuanLyCuaHangTivi.Data;
using System;
using System.Linq;
using System.Windows.Forms;
using System.Data;
using ClosedXML.Excel;

namespace QuanLyCuaHangTivi.Forms
{
    public partial class frmHangSanXuat : Form
    {
        // 1. Khai báo biến toàn cục
        QLBHDbContext context = new QLBHDbContext();
        bool xuLyThem = false; // Cờ kiểm tra: True là Thêm, False là Sửa
        int idHienTai = 0;     // Lưu ID dòng đang chọn trên lưới

        public frmHangSanXuat()
        {

            InitializeComponent();
            ThietKeUI.ApDungGiaoDien(this);

        }

        // 2. Hàm bật tắt trạng thái các nút
        private void BatTatChucNang(bool trangThai)
        {
            // trangThai = true: Đang nhập liệu (Lưu/Hủy sáng)
            btnLuu.Enabled = trangThai;
            btnHuy.Enabled = trangThai;
            txtTenHangSanXuat.Enabled = trangThai;

            // Các nút còn lại mờ đi
            btnThem.Enabled = !trangThai;
            btnSua.Enabled = !trangThai;
            btnXoa.Enabled = !trangThai;
        }

        // 3. Hàm tải dữ liệu lên lưới
        private void LoadDuLieu()
        {
            try
            {
                // Lấy danh sách Hãng sản xuất từ CSDL
                var danhSach = context.HangSanXuat.ToList();

                // Đổ vào DataGridView
                dataGridView.DataSource = danhSach;

                // Reset trạng thái về ban đầu
                BatTatChucNang(false);
                txtTenHangSanXuat.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        // --- CÁC SỰ KIỆN (EVENTS) ---

        private void frmHangSanXuat_Load(object sender, EventArgs e)
        {
            dataGridView.AutoGenerateColumns = false;
            LoadDuLieu();
            btnXoa.Visible = Session.IsAdmin();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            txtTenHangSanXuat.Clear();
            txtTenHangSanXuat.Focus(); // Đặt con trỏ chuột vào ô nhập
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (idHienTai == 0)
            {
                MessageBox.Show("Vui lòng chọn hãng cần sửa!");
                return;
            }
            xuLyThem = false;
            BatTatChucNang(true);
            txtTenHangSanXuat.Focus();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (idHienTai == 0) return;

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa hãng này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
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
                // NẾU ĐÚNG MẬT KHẨU -> TIẾN HÀNH XÓA
                // =========================================================
                try
                {
                    var hang = context.HangSanXuat.Find(idHienTai);
                    if (hang != null)
                    {
                        context.HangSanXuat.Remove(hang);
                        context.SaveChanges();

                        MessageBox.Show("Đã xóa hãng sản xuất thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDuLieu(); // Tải lại lưới sau khi xóa
                    }
                }
                catch (Exception ex)
                {
                    // Báo lỗi thân thiện nếu Hãng này đang có Sản phẩm liên kết
                    MessageBox.Show("Không thể xóa hãng này (có thể do hệ thống đang có sản phẩm thuộc hãng này).\n\nLỗi chi tiết: " + ex.Message, "Lỗi khóa ngoại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            // Kiểm tra dữ liệu rỗng
            if (string.IsNullOrWhiteSpace(txtTenHangSanXuat.Text))
            {
                MessageBox.Show("Tên hãng sản xuất không được để trống!");
                return;
            }

            if (xuLyThem)
            {
                // -- TRƯỜNG HỢP THÊM MỚI --
                HangSanXuat hang = new HangSanXuat();
                hang.TenHangSanXuat = txtTenHangSanXuat.Text;
                context.HangSanXuat.Add(hang);
            }
            else
            {
                // -- TRƯỜNG HỢP CẬP NHẬT --
                var hang = context.HangSanXuat.Find(idHienTai);
                if (hang != null)
                {
                    hang.TenHangSanXuat = txtTenHangSanXuat.Text;
                    context.HangSanXuat.Update(hang);
                }
            }

            // Lưu thay đổi xuống SQL Server
            context.SaveChanges();

            MessageBox.Show("Đã lưu thành công!", "Thông báo");
            LoadDuLieu();
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            txtTenHangSanXuat.Clear();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Sự kiện khi click vào dòng trên lưới -> Đổ dữ liệu lên TextBox
        private void dataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                idHienTai = Convert.ToInt32(dataGridView.Rows[e.RowIndex].Cells["ID"].Value);
                txtTenHangSanXuat.Text = dataGridView.Rows[e.RowIndex].Cells["TenHangSanXuat"].Value.ToString();
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất danh sách Hãng Sản Xuất ra tập tin Excel";
            saveFileDialog.Filter = "Tập tin Excel|*.xlsx";
            saveFileDialog.FileName = "DanhSachHangSanXuat_" + DateTime.Now.ToString("dd_MM_yyyy") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // ========================================================
                    // 1. CHUẨN BỊ BẢNG DỮ LIỆU (DATATABLE)
                    // ========================================================
                    DataTable dtHang = new DataTable();
                    dtHang.Columns.AddRange(new DataColumn[] {
                        new DataColumn("ID", typeof(int)),
                        new DataColumn("Tên Hãng Sản Xuất", typeof(string))
                    });

                    // Lấy dữ liệu từ CSDL
                    var dsHang = context.HangSanXuat.ToList();

                    // Đổ dữ liệu vào DataTable
                    foreach (var hang in dsHang)
                    {
                        dtHang.Rows.Add(
                            hang.ID,
                            hang.TenHangSanXuat ?? ""
                        );
                    }

                    // ========================================================
                    // 2. XUẤT RA EXCEL BẰNG CLOSEDXML
                    // ========================================================
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(dtHang, "DanhSachHangSanXuat");

                        // Tự động điều chỉnh độ rộng các cột cho vừa chữ
                        sheet.Columns().AdjustToContents();

                        // Trang trí dòng tiêu đề (Row 1)
                        var headerRow = sheet.Row(1);
                        headerRow.Style.Font.Bold = true;
                        headerRow.Style.Fill.BackgroundColor = XLColor.Teal; // Giữ nguyên tone màu xanh Teal quen thuộc
                        headerRow.Style.Font.FontColor = XLColor.White;

                        // Lưu file
                        wb.SaveAs(saveFileDialog.FileName);
                        MessageBox.Show("Đã xuất danh sách hãng sản xuất ra Excel thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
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