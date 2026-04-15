using QuanLyCuaHangTivi.Data;
using System;
using System.Linq;
using System.Windows.Forms;
using System.Data;
using ClosedXML.Excel;
namespace QuanLyCuaHangTivi.Forms
{
    public partial class frmNhaCungCap : Form
    {
        // 1. Khai báo biến
        QLBHDbContext context = new QLBHDbContext();
        bool xuLyThem = false;
        int idHienTai = 0;

        public frmNhaCungCap()
        {

            InitializeComponent();
            ThietKeUI.ApDungGiaoDien(this);
        }

        // 2. Hàm bật tắt chức năng (Khóa/Mở ô nhập liệu)
        private void BatTatChucNang(bool trangThai)
        {
            // trangThai = true: Đang nhập liệu -> Mở khóa ô text, Sáng nút Lưu
            btnLuu.Enabled = trangThai;
            btnHuy.Enabled = trangThai;

            txtTenNhaCungCap.Enabled = trangThai;
            txtDienThoai.Enabled = trangThai;
            txtDiaChi.Enabled = trangThai;
            txtEmail.Enabled = trangThai;

            btnThem.Enabled = !trangThai;
            btnSua.Enabled = !trangThai;
            btnXoa.Enabled = !trangThai;
        }

        // 3. Hàm tải dữ liệu lên lưới
        private void LoadDuLieu()
        {
            try
            {
                dataGridView.DataSource = context.NhaCungCap.ToList();
                BatTatChucNang(false); // Về trạng thái ban đầu

                // Xóa trắng các ô
                txtTenNhaCungCap.Clear();
                txtDienThoai.Clear();
                txtDiaChi.Clear();
                txtEmail.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // --- CÁC SỰ KIỆN ---

        private void frmNhaCungCap_Load(object sender, EventArgs e)
        {
            dataGridView.AutoGenerateColumns = false;
            LoadDuLieu();
            btnXoa.Visible = Session.IsAdmin();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);

            // Xóa trắng để nhập mới
            txtTenNhaCungCap.Clear();
            txtDienThoai.Clear();
            txtDiaChi.Clear();
            txtEmail.Clear();
            txtTenNhaCungCap.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (idHienTai == 0)
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp cần sửa!");
                return;
            }
            xuLyThem = false;
            BatTatChucNang(true);
            txtTenNhaCungCap.Focus();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (idHienTai == 0) return;

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa nhà cung cấp này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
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
                    var ncc = context.NhaCungCap.Find(idHienTai);
                    if (ncc != null)
                    {
                        context.NhaCungCap.Remove(ncc);
                        context.SaveChanges();

                        MessageBox.Show("Đã xóa nhà cung cấp thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDuLieu(); // Tải lại lưới sau khi xóa
                    }
                }
                catch (Exception ex)
                {
                    // Cảnh báo lỗi thân thiện nếu Nhà cung cấp này đang có Phiếu nhập liên kết
                    MessageBox.Show("Không thể xóa nhà cung cấp này vì hệ thống đang có dữ liệu (Phiếu nhập / Sản phẩm) liên quan đến họ.\n\nLỗi chi tiết: " + ex.Message, "Lỗi khóa dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenNhaCungCap.Text))
            {
                MessageBox.Show("Tên nhà cung cấp không được để trống!");
                return;
            }

            if (xuLyThem)
            {
                // Thêm mới
                NhaCungCap ncc = new NhaCungCap();
                ncc.TenNhaCungCap = txtTenNhaCungCap.Text;
                ncc.DienThoai = txtDienThoai.Text;
                ncc.DiaChi = txtDiaChi.Text;
                ncc.Email = txtEmail.Text;

                context.NhaCungCap.Add(ncc);
            }
            else
            {
                // Cập nhật
                var ncc = context.NhaCungCap.Find(idHienTai);
                if (ncc != null)
                {
                    ncc.TenNhaCungCap = txtTenNhaCungCap.Text;
                    ncc.DienThoai = txtDienThoai.Text;
                    ncc.DiaChi = txtDiaChi.Text;
                    ncc.Email = txtEmail.Text;

                    context.NhaCungCap.Update(ncc);
                }
            }

            context.SaveChanges();
            LoadDuLieu();
            MessageBox.Show("Đã lưu thành công!");
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            BatTatChucNang(false);

            // Xóa trắng các ô khi hủy
            txtTenNhaCungCap.Clear();
            txtDienThoai.Clear();
            txtDiaChi.Clear();
            txtEmail.Clear();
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

                // Lấy ID để dùng cho Sửa/Xóa
                idHienTai = Convert.ToInt32(row.Cells["ID"].Value);

                // Đổ dữ liệu lên các ô TextBox
                // Lưu ý: Nếu cột nào trong CSDL cho phép null thì phải kiểm tra null
                txtTenNhaCungCap.Text = row.Cells["TenNhaCungCap"].Value?.ToString();
                txtDienThoai.Text = row.Cells["DienThoai"].Value?.ToString();
                txtDiaChi.Text = row.Cells["DiaChi"].Value?.ToString();
                txtEmail.Text = row.Cells["Email"].Value?.ToString();
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất danh sách Nhà Cung Cấp ra tập tin Excel";
            saveFileDialog.Filter = "Tập tin Excel|*.xlsx";
            saveFileDialog.FileName = "DanhSachNhaCungCap_" + DateTime.Now.ToString("dd_MM_yyyy") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // ========================================================
                    // 1. CHUẨN BỊ BẢNG DỮ LIỆU (DATATABLE)
                    // ========================================================
                    DataTable dtNhaCungCap = new DataTable();
                    dtNhaCungCap.Columns.AddRange(new DataColumn[] {
                        new DataColumn("ID", typeof(int)),
                        new DataColumn("Tên Nhà Cung Cấp", typeof(string)),
                        new DataColumn("Điện Thoại", typeof(string)),
                        new DataColumn("Địa Chỉ", typeof(string)),
                        new DataColumn("Email", typeof(string))
                    });

                    // Lấy dữ liệu từ CSDL
                    var dsNhaCungCap = context.NhaCungCap.ToList();

                    // Đổ dữ liệu vào DataTable
                    foreach (var ncc in dsNhaCungCap)
                    {
                        dtNhaCungCap.Rows.Add(
                            ncc.ID,
                            ncc.TenNhaCungCap ?? "",
                            ncc.DienThoai ?? "",
                            ncc.DiaChi ?? "",
                            ncc.Email ?? ""
                        );
                    }

                    // ========================================================
                    // 2. XUẤT RA EXCEL BẰNG CLOSEDXML
                    // ========================================================
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(dtNhaCungCap, "DanhSachNhaCungCap");

                        // Tự động điều chỉnh độ rộng các cột cho vừa nội dung
                        sheet.Columns().AdjustToContents();

                        // Trang trí dòng tiêu đề (Row 1)
                        var headerRow = sheet.Row(1);
                        headerRow.Style.Font.Bold = true;
                        headerRow.Style.Fill.BackgroundColor = XLColor.Teal; // Giữ tone màu Teal đồng bộ với các form khác
                        headerRow.Style.Font.FontColor = XLColor.White;

                        // Lưu file
                        wb.SaveAs(saveFileDialog.FileName);
                        MessageBox.Show("Đã xuất danh sách nhà cung cấp ra Excel thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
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