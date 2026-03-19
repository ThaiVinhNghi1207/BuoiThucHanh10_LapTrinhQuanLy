using ClosedXML.Excel;
using QuanLyCuaHangTivi.Data;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyCuaHangTivi.Forms
{
    public partial class frmKhachHang : Form
    {
        // 1. Khai báo biến
        QLBHDbContext context = new QLBHDbContext();
        bool xuLyThem = false;
        int idHienTai = 0;

        public frmKhachHang()
        {

            InitializeComponent();
            ThietKeUI.ApDungGiaoDien(this);
        }

        // 2. Hàm bật tắt chức năng
        private void BatTatChucNang(bool trangThai)
        {
            // trangThai = true: Đang nhập liệu
            btnLuu.Enabled = trangThai;
            btnHuy.Enabled = trangThai;

            txtHoVaTen.Enabled = trangThai;
            txtDienThoai.Enabled = trangThai;
            txtDiaChi.Enabled = trangThai;

            btnThem.Enabled = !trangThai;
            btnSua.Enabled = !trangThai;
            btnXoa.Enabled = !trangThai;
        }

        // 3. Hàm tải dữ liệu
        private void LoadDuLieu()
        {
            try
            {
                dataGridView.DataSource = context.KhachHang.ToList();
                BatTatChucNang(false);

                // Xóa trắng các ô
                txtHoVaTen.Clear();
                txtDienThoai.Clear();
                txtDiaChi.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // --- CÁC SỰ KIỆN ---

        private void frmKhachHang_Load(object sender, EventArgs e)
        {
            dataGridView.AutoGenerateColumns = false;
            LoadDuLieu();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);

            // Xóa trắng để nhập mới
            txtHoVaTen.Clear();
            txtDienThoai.Clear();
            txtDiaChi.Clear();
            txtHoVaTen.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (idHienTai == 0)
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần sửa!");
                return;
            }
            xuLyThem = false;
            BatTatChucNang(true);
            txtHoVaTen.Focus();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (idHienTai == 0) return;

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                var kh = context.KhachHang.Find(idHienTai);
                if (kh != null)
                {
                    context.KhachHang.Remove(kh);
                    context.SaveChanges();
                    LoadDuLieu();
                }
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoVaTen.Text))
            {
                MessageBox.Show("Tên khách hàng không được để trống!");
                return;
            }

            if (xuLyThem)
            {
                // Thêm mới
                KhachHang kh = new KhachHang();
                kh.HoVaTen = txtHoVaTen.Text;
                kh.DienThoai = txtDienThoai.Text;
                kh.DiaChi = txtDiaChi.Text;

                context.KhachHang.Add(kh);
            }
            else
            {
                // Cập nhật
                var kh = context.KhachHang.Find(idHienTai);
                if (kh != null)
                {
                    kh.HoVaTen = txtHoVaTen.Text;
                    kh.DienThoai = txtDienThoai.Text;
                    kh.DiaChi = txtDiaChi.Text;

                    context.KhachHang.Update(kh);
                }
            }

            context.SaveChanges();
            LoadDuLieu();
            MessageBox.Show("Đã lưu thành công!");
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            txtHoVaTen.Clear();
            txtDienThoai.Clear();
            txtDiaChi.Clear();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Sự kiện click vào lưới
        private void dataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView.Rows[e.RowIndex];

                // Lấy ID
                idHienTai = Convert.ToInt32(row.Cells["ID"].Value);

                // Đổ dữ liệu lên các ô TextBox
                txtHoVaTen.Text = row.Cells["HoVaTen"].Value?.ToString();
                txtDienThoai.Text = row.Cells["DienThoai"].Value?.ToString();
                txtDiaChi.Text = row.Cells["DiaChi"].Value?.ToString();
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất dữ liệu Khách Hàng ra tập tin Excel";
            saveFileDialog.Filter = "Tập tin Excel|*.xlsx";
            saveFileDialog.FileName = "DanhSachKhachHang_" + DateTime.Now.ToString("dd_MM_yyyy") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // 1. CHUẨN BỊ BẢNG DỮ LIỆU (DATATABLE)
                    DataTable dtKhachHang = new DataTable();
                    dtKhachHang.Columns.AddRange(new DataColumn[] {
                        new DataColumn("ID Khách Hàng", typeof(int)),
                        new DataColumn("Họ và Tên", typeof(string)),
                        new DataColumn("Điện Thoại", typeof(string)),
                        new DataColumn("Địa Chỉ", typeof(string))
                    });

                    // Lấy toàn bộ danh sách khách hàng từ DB
                    var dsKhachHang = context.KhachHang.ToList();

                    // Đổ dữ liệu vào DataTable
                    foreach (var kh in dsKhachHang)
                    {
                        // Thêm "??" để tránh lỗi nếu Điện thoại hoặc Địa chỉ bị Null (bỏ trống)
                        dtKhachHang.Rows.Add(kh.ID, kh.HoVaTen, kh.DienThoai ?? "", kh.DiaChi ?? "");
                    }

                    // 2. XUẤT RA EXCEL BẰNG CLOSEDXML
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(dtKhachHang, "DanhSachKhachHang");

                        // Căn chỉnh tự động độ rộng cột cho vừa nội dung
                        sheet.Columns().AdjustToContents();

                        // (Tùy chọn) In đậm và tô màu nền cho dòng Tiêu đề (Row 1) để nhìn chuyên nghiệp
                        var headerRow = sheet.Row(1);
                        headerRow.Style.Font.Bold = true;
                        headerRow.Style.Fill.BackgroundColor = XLColor.LightBlue;

                        // Lưu file
                        wb.SaveAs(saveFileDialog.FileName);
                        MessageBox.Show("Đã xuất danh sách khách hàng ra Excel thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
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