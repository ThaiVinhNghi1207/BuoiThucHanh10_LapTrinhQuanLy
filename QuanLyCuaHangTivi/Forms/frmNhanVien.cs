using QuanLyCuaHangTivi.Data;
using System;
using System.Linq;
using System.Windows.Forms;
using BCrypt.Net;
using System.Data;
using ClosedXML.Excel;
using System.IO;
using System.Drawing;

namespace QuanLyCuaHangTivi.Forms
{
    public partial class frmNhanVien : Form
    {
        QLBHDbContext context = new QLBHDbContext();
        bool xuLyThem = false;
        int idHienTai = 0;

        string tenFileAnh = "";
        string thuMucAnh = Path.Combine(Application.StartupPath, "Images", "NhanVien");

        public frmNhanVien()
        {
            InitializeComponent();
            txtDienThoai.MaxLength = 10;
            ThietKeUI.ApDungGiaoDien(this);

            if (!Directory.Exists(thuMucAnh))
            {
                Directory.CreateDirectory(thuMucAnh);
            }
        }

        private void BatTatChucNang(bool trangThai)
        {
            btnLuu.Enabled = trangThai;
            btnHuy.Enabled = trangThai;

            txtHoVaTen.Enabled = trangThai;
            dtpNgaySinh.Enabled = trangThai;
            dtpNgayVaoLam.Enabled = trangThai;
            txtDienThoai.Enabled = trangThai;
            txtDiaChi.Enabled = trangThai;
            txtTenDangNhap.Enabled = trangThai;
            txtMatKhau.Enabled = trangThai;
            cboQuyenHan.Enabled = trangThai;
            btnDoiAnh.Enabled = trangThai;

            // --- BẬT TẮT 5 CHECKBOX PHÂN QUYỀN ---
            chkQuyenHoaDon.Enabled = trangThai;
            chkQuyenTraGop.Enabled = trangThai;
            chkQuyenBaoHanh.Enabled = trangThai;
            chkQuyenDoiTra.Enabled = trangThai;
            chkQuyenKho.Enabled = trangThai;

            btnThem.Enabled = !trangThai;
            btnSua.Enabled = !trangThai;
            btnXoa.Enabled = !trangThai;
        }

        private Image LayHinhAnh(string fileName)
        {
            if (string.IsNullOrEmpty(fileName)) return null;
            string duongDanPath = Path.Combine(thuMucAnh, fileName);

            if (File.Exists(duongDanPath))
            {
                using (var ms = new MemoryStream(File.ReadAllBytes(duongDanPath)))
                {
                    return Image.FromStream(ms);
                }
            }
            return null;
        }

        private void LoadDuLieu()
        {
            try
            {
                context = new QLBHDbContext();

                var listNV = context.NhanVien.ToList().Select(x => new
                {
                    x.ID,
                    x.HoVaTen,
                    x.NgaySinh,
                    x.NgayVaoLam,
                    x.DienThoai,
                    x.DiaChi,
                    x.TenDangNhap,
                    QuyenHanHienThi = x.QuyenHan == true ? "Quản lý" : "Nhân viên",
                    HinhAnh = LayHinhAnh(x.HinhAnh)
                }).ToList();

                dataGridView.DataSource = listNV;

                if (dataGridView.Columns["QuyenHanHienThi"] != null)
                    dataGridView.Columns["QuyenHanHienThi"].HeaderText = "Quyền hạn";

                if (dataGridView.Columns["NgaySinh"] != null)
                {
                    dataGridView.Columns["NgaySinh"].HeaderText = "Ngày Sinh";
                    dataGridView.Columns["NgaySinh"].DefaultCellStyle.Format = "dd/MM/yyyy";
                }

                if (dataGridView.Columns["NgayVaoLam"] != null)
                {
                    dataGridView.Columns["NgayVaoLam"].HeaderText = "Ngày Vào Làm";
                    dataGridView.Columns["NgayVaoLam"].DefaultCellStyle.Format = "dd/MM/yyyy";
                }

                if (dataGridView.Columns["HinhAnh"] != null)
                {
                    dataGridView.Columns["HinhAnh"].HeaderText = "Hình ảnh";
                    var colAnh = (DataGridViewImageColumn)dataGridView.Columns["HinhAnh"];
                    colAnh.ImageLayout = DataGridViewImageCellLayout.Zoom;
                }

                if (dataGridView.Columns["QuyenHan"] != null)
                    dataGridView.Columns["QuyenHan"].Visible = false;

                dataGridView.RowTemplate.Height = 60;

                BatTatChucNang(false);
                XoaTrang();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void XoaTrang()
        {
            txtHoVaTen.Clear();
            dtpNgaySinh.Value = DateTime.Now;
            dtpNgayVaoLam.Value = DateTime.Now;
            txtDienThoai.Clear();
            txtDiaChi.Clear();
            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            cboQuyenHan.SelectedIndex = -1;

            picHinhAnh.Image = null;
            tenFileAnh = "";

            // --- RESET 5 CHECKBOX PHÂN QUYỀN ---
            chkQuyenHoaDon.Checked = false;
            chkQuyenTraGop.Checked = false;
            chkQuyenBaoHanh.Checked = false;
            chkQuyenDoiTra.Checked = false;
            chkQuyenKho.Checked = false;
        }

        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            txtDienThoai.MaxLength = 10;
            LoadDuLieu();
            btnXoa.Visible = Session.IsAdmin();
        }

        private void btnDoiAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files(*.jpg; *.jpeg; *.gif; *.bmp; *.png)|*.jpg; *.jpeg; *.gif; *.bmp; *.png";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                picHinhAnh.Image = Image.FromFile(ofd.FileName);
                string extension = Path.GetExtension(ofd.FileName);
                tenFileAnh = txtTenDangNhap.Text.Trim() != "" ? $"{txtTenDangNhap.Text.Trim()}_{DateTime.Now.Ticks}{extension}" : $"NV_{DateTime.Now.Ticks}{extension}";
                string duongDanCopy = Path.Combine(thuMucAnh, tenFileAnh);
                File.Copy(ofd.FileName, duongDanCopy, true);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            XoaTrang();
            cboQuyenHan.SelectedIndex = 1;
            txtHoVaTen.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (idHienTai == 0)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            xuLyThem = false;
            BatTatChucNang(true);
            txtMatKhau.Clear();
            txtHoVaTen.Focus();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (idHienTai == 0) return;

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa nhân viên này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                frmXacNhanMatKhau frmXacNhan = new frmXacNhanMatKhau();
                frmXacNhan.ShowDialog();

                if (frmXacNhan.IsThanhCong == false) return;

                try
                {
                    if (Session.TaiKhoanHienTai != null && Session.TaiKhoanHienTai.ID == idHienTai)
                    {
                        MessageBox.Show("Bạn không thể tự xóa chính tài khoản đang đăng nhập!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                    }

                    var nv = context.NhanVien.Find(idHienTai);
                    if (nv != null)
                    {
                        if (!string.IsNullOrEmpty(nv.HinhAnh))
                        {
                            string fileXoa = Path.Combine(thuMucAnh, nv.HinhAnh);
                            if (File.Exists(fileXoa)) File.Delete(fileXoa);
                        }

                        context.NhanVien.Remove(nv);
                        context.SaveChanges();

                        MessageBox.Show("Đã xóa nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDuLieu();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể xóa nhân viên này vì họ đã từng lập Hóa đơn hoặc Phiếu nhập trên hệ thống.\n\nLỗi chi tiết: " + ex.Message, "Lỗi khóa dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                string tenDangNhap = txtTenDangNhap.Text.Trim();
                string matKhau = txtMatKhau.Text.Trim();
                string hoTen = txtHoVaTen.Text.Trim();
                string dienThoai = txtDienThoai.Text.Trim();

                if (string.IsNullOrWhiteSpace(hoTen) || string.IsNullOrWhiteSpace(tenDangNhap) || cboQuyenHan.SelectedIndex == -1)
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ Họ tên, Tên đăng nhập và chọn Quyền hạn!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DateTime ngaySinh = dtpNgaySinh.Value.Date;
                DateTime ngayVaoLam = dtpNgayVaoLam.Value.Date;
                DateTime ngayHienTai = DateTime.Now.Date;

                int tuoi = ngayHienTai.Year - ngaySinh.Year;
                if (ngaySinh > ngayHienTai.AddYears(-tuoi)) tuoi--;

                if (tuoi < 18)
                {
                    MessageBox.Show("Nhân viên phải từ đủ 18 tuổi trở lên!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    dtpNgaySinh.Focus();
                    return;
                }

                if (ngayVaoLam < ngaySinh.AddYears(18))
                {
                    MessageBox.Show("Ngày vào làm không hợp lý! Nhân viên phải đủ 18 tuổi mới được nhận vào làm.", "Lỗi logic", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dtpNgayVaoLam.Focus();
                    return;
                }

                if (dienThoai.Length != 10 || !dienThoai.StartsWith("0"))
                {
                    MessageBox.Show("Số điện thoại không hợp lệ (phải đủ 10 số và bắt đầu bằng số 0)!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDienThoai.Focus();
                    return;
                }

                if (xuLyThem)
                {
                    var checkUser = context.NhanVien.FirstOrDefault(x => x.TenDangNhap == tenDangNhap);
                    if (checkUser != null)
                    {
                        MessageBox.Show("Tên đăng nhập này đã có người dùng! Vui lòng chọn tên khác.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtTenDangNhap.Focus();
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(matKhau))
                    {
                        MessageBox.Show("Thêm mới nhân viên BẮT BUỘC phải nhập mật khẩu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtMatKhau.Focus();
                        return;
                    }

                    NhanVien nv = new NhanVien();
                    nv.HoVaTen = hoTen;
                    nv.NgaySinh = ngaySinh;
                    nv.NgayVaoLam = ngayVaoLam;
                    nv.DienThoai = dienThoai;
                    nv.DiaChi = txtDiaChi.Text.Trim();
                    nv.TenDangNhap = tenDangNhap;
                    nv.HinhAnh = tenFileAnh;

                    nv.MatKhau = BCrypt.Net.BCrypt.HashPassword(matKhau);
                    nv.QuyenHan = cboQuyenHan.SelectedIndex == 0 ? true : false;

                    // --- LƯU 5 CHECKBOX PHÂN QUYỀN VÀO DATABASE ---
                    nv.QuyenHoaDon = chkQuyenHoaDon.Checked;
                    nv.QuyenTraGop = chkQuyenTraGop.Checked;
                    nv.QuyenBaoHanh = chkQuyenBaoHanh.Checked;
                    nv.QuyenDoiTra = chkQuyenDoiTra.Checked;
                    nv.QuyenKho = chkQuyenKho.Checked;

                    context.NhanVien.Add(nv);
                }
                else
                {
                    var nv = context.NhanVien.Find(idHienTai);
                    if (nv != null)
                    {
                        var checkUser = context.NhanVien.FirstOrDefault(x => x.TenDangNhap == tenDangNhap && x.ID != idHienTai);
                        if (checkUser != null)
                        {
                            MessageBox.Show("Tên đăng nhập này đã có người dùng! Vui lòng chọn tên khác.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        nv.HoVaTen = hoTen;
                        nv.NgaySinh = ngaySinh;
                        nv.NgayVaoLam = ngayVaoLam;
                        nv.DienThoai = dienThoai;
                        nv.DiaChi = txtDiaChi.Text.Trim();
                        nv.TenDangNhap = tenDangNhap;
                        nv.QuyenHan = cboQuyenHan.SelectedIndex == 0 ? true : false;

                        // --- CẬP NHẬT 5 CHECKBOX PHÂN QUYỀN VÀO DATABASE ---
                        nv.QuyenHoaDon = chkQuyenHoaDon.Checked;
                        nv.QuyenTraGop = chkQuyenTraGop.Checked;
                        nv.QuyenBaoHanh = chkQuyenBaoHanh.Checked;
                        nv.QuyenDoiTra = chkQuyenDoiTra.Checked;
                        nv.QuyenKho = chkQuyenKho.Checked;

                        if (!string.IsNullOrEmpty(tenFileAnh))
                        {
                            nv.HinhAnh = tenFileAnh;
                        }

                        if (!string.IsNullOrWhiteSpace(matKhau))
                        {
                            nv.MatKhau = BCrypt.Net.BCrypt.HashPassword(matKhau);
                        }

                        context.NhanVien.Update(nv);
                    }
                }

                context.SaveChanges();
                LoadDuLieu();
                MessageBox.Show("Đã lưu dữ liệu nhân viên thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu vào CSDL: " + ex.Message, "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            XoaTrang();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int id = Convert.ToInt32(dataGridView.Rows[e.RowIndex].Cells["ID"].Value);
                idHienTai = id;

                var nv = context.NhanVien.Find(id);
                if (nv != null)
                {
                    txtHoVaTen.Text = nv.HoVaTen;
                    dtpNgaySinh.Value = nv.NgaySinh;
                    dtpNgayVaoLam.Value = nv.NgayVaoLam;
                    txtDienThoai.Text = nv.DienThoai;
                    txtDiaChi.Text = nv.DiaChi;
                    txtTenDangNhap.Text = nv.TenDangNhap;

                    cboQuyenHan.SelectedIndex = (nv.QuyenHan == true) ? 0 : 1;
                    txtMatKhau.Clear();

                    tenFileAnh = nv.HinhAnh ?? "";
                    picHinhAnh.Image = LayHinhAnh(tenFileAnh);

                    // --- LOAD 5 CHECKBOX TỪ DATABASE LÊN FORM ---
                    chkQuyenHoaDon.Checked = nv.QuyenHoaDon;
                    chkQuyenTraGop.Checked = nv.QuyenTraGop;
                    chkQuyenBaoHanh.Checked = nv.QuyenBaoHanh;
                    chkQuyenDoiTra.Checked = nv.QuyenDoiTra;
                    chkQuyenKho.Checked = nv.QuyenKho;
                }
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất danh sách Nhân Viên ra tập tin Excel";
            saveFileDialog.Filter = "Tập tin Excel|*.xlsx";
            saveFileDialog.FileName = "DanhSachNhanVien_" + DateTime.Now.ToString("dd_MM_yyyy") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable dtNhanVien = new DataTable();
                    dtNhanVien.Columns.AddRange(new DataColumn[] {
                        new DataColumn("ID", typeof(int)),
                        new DataColumn("Họ và Tên", typeof(string)),
                        new DataColumn("Ngày Sinh", typeof(string)),
                        new DataColumn("Ngày Vào Làm", typeof(string)),
                        new DataColumn("Điện Thoại", typeof(string)),
                        new DataColumn("Địa Chỉ", typeof(string)),
                        new DataColumn("Tên Đăng Nhập", typeof(string)),
                        new DataColumn("Quyền Hạn", typeof(string))
                    });

                    var dsNhanVien = context.NhanVien.Select(x => new
                    {
                        ID = x.ID,
                        HoVaTen = x.HoVaTen,
                        NgaySinh = x.NgaySinh,
                        NgayVaoLam = x.NgayVaoLam,
                        DienThoai = x.DienThoai,
                        DiaChi = x.DiaChi,
                        TenDangNhap = x.TenDangNhap,
                        QuyenHanHienThi = x.QuyenHan == true ? "Quản lý" : "Nhân viên"
                    }).ToList();

                    foreach (var nv in dsNhanVien)
                    {
                        dtNhanVien.Rows.Add(
                            nv.ID,
                            nv.HoVaTen ?? "",
                            nv.NgaySinh.ToString("dd/MM/yyyy"),
                            nv.NgayVaoLam.ToString("dd/MM/yyyy"),
                            nv.DienThoai ?? "",
                            nv.DiaChi ?? "",
                            nv.TenDangNhap ?? "",
                            nv.QuyenHanHienThi
                        );
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(dtNhanVien, "DanhSachNhanVien");
                        sheet.Columns().AdjustToContents();

                        var headerRow = sheet.Row(1);
                        headerRow.Style.Font.Bold = true;
                        headerRow.Style.Fill.BackgroundColor = XLColor.Teal;
                        headerRow.Style.Font.FontColor = XLColor.White;

                        wb.SaveAs(saveFileDialog.FileName);
                        MessageBox.Show("Đã xuất danh sách nhân viên ra Excel thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xuất Excel: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void txtDienThoai_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}