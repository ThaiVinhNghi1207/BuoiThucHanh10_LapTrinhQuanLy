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

            // Ép buộc TextBox chỉ nhận tối đa 10 ký tự ngay từ khi mở Form lên
            txtDienThoai.MaxLength = 10;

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
            btnXoa.Visible = Session.IsAdmin();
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

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa khách hàng này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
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
                    var kh = context.KhachHang.Find(idHienTai);
                    if (kh != null)
                    {
                        context.KhachHang.Remove(kh);
                        context.SaveChanges();

                        MessageBox.Show("Đã xóa khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDuLieu(); // Tải lại lưới sau khi xóa
                    }
                }
                catch (Exception ex)
                {
                    // Cảnh báo lỗi thân thiện nếu khách hàng này đang có Hóa đơn hoặc Trả góp
                    MessageBox.Show("Không thể xóa khách hàng này vì họ đang có giao dịch (Hóa đơn / Trả góp) trên hệ thống.\n\nLỗi chi tiết: " + ex.Message, "Lỗi khóa dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            string hoTen = txtHoVaTen.Text.Trim();
            string dienThoai = txtDienThoai.Text.Trim();
            string diaChi = txtDiaChi.Text.Trim();

            if (string.IsNullOrWhiteSpace(hoTen))
            {
                MessageBox.Show("Tên khách hàng không được để trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoVaTen.Focus();
                return;
            }

            // ==========================================
            // KIỂM TRA SỐ ĐIỆN THOẠI HỢP LỆ
            // ==========================================
            if (dienThoai.Length != 10)
            {
                MessageBox.Show("Số điện thoại phải có đúng 10 chữ số!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDienThoai.Focus();
                return;
            }

            if (!dienThoai.StartsWith("0"))
            {
                MessageBox.Show("Số điện thoại không hợp lệ (phải bắt đầu bằng số 0)!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDienThoai.Focus();
                return;
            }
            // ==========================================

            if (xuLyThem)
            {
                // Thêm mới
                KhachHang kh = new KhachHang();
                kh.HoVaTen = hoTen;
                kh.DienThoai = dienThoai;
                kh.DiaChi = diaChi;

                context.KhachHang.Add(kh);
            }
            else
            {
                // Cập nhật
                var kh = context.KhachHang.Find(idHienTai);
                if (kh != null)
                {
                    kh.HoVaTen = hoTen;
                    kh.DienThoai = dienThoai;
                    kh.DiaChi = diaChi;

                    context.KhachHang.Update(kh);
                }
            }

            context.SaveChanges();
            LoadDuLieu();
            MessageBox.Show("Đã lưu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                // 1. Chỉ lấy duy nhất ID từ lưới (Vì cột ID lúc nào cũng chuẩn)
                DataGridViewRow row = dataGridView.Rows[e.RowIndex];
                idHienTai = Convert.ToInt32(row.Cells["ID"].Value);

                // 2. Dùng ID chui vào Database lấy cục dữ liệu Khách Hàng ra
                var kh = context.KhachHang.Find(idHienTai);

                if (kh != null)
                {
                    // 3. Đổ dữ liệu lên các ô TextBox an toàn tuyệt đối, không bao giờ sợ sai tên cột lưới
                    txtHoVaTen.Text = kh.HoVaTen;
                    txtDienThoai.Text = kh.DienThoai;
                    txtDiaChi.Text = kh.DiaChi;
                }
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

        // ==========================================
        // SỰ KIỆN CHẶN NHẬP CHỮ CHO Ô ĐIỆN THOẠI
        // ==========================================
        private void txtDienThoai_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Chỉ cho phép nhập các chữ số (0-9) và phím xóa (Backspace)
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // Chặn ký tự nếu không phải là số
            }
        }

        private void txtHoVaTen_TextChanged(object sender, EventArgs e)
        {
            // ĐÃ XÓA DÒNG IF CHẶN ĐỂ LÚC NÀO GÕ CŨNG TÌM KIẾM ĐƯỢC

            string tuKhoa = txtHoVaTen.Text.Trim().ToLower();

            // TRƯỜNG HỢP 1: Ô nhập bị xóa trắng -> Load lại toàn bộ khách hàng
            if (string.IsNullOrEmpty(tuKhoa))
            {
                LoadDuLieu(); // Đảm bảo ông có hàm này
                return;
            }

            // TRƯỜNG HỢP 2: Đang gõ chữ -> Lọc tìm người có tên chứa chữ đó
            try
            {
                var listTimKiem = context.KhachHang
                    .Where(kh => kh.HoVaTen.ToLower().Contains(tuKhoa))
                    .Select(kh => new
                    {
                        ID = kh.ID,
                        HoVaTen = kh.HoVaTen,
                        DienThoai = kh.DienThoai,
                        DiaChi = kh.DiaChi
                    }).ToList();

                // Đổ dữ liệu đã lọc lên lưới
                dataGridView.DataSource = listTimKiem;
            }
            catch (Exception ex)
            {
                // Bắt lỗi ngầm để app không bị văng
            }
        }
    }
}