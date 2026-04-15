using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangTivi.Data;
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Data;
using ClosedXML.Excel;
namespace QuanLyCuaHangTivi.Forms
{
    public partial class frmSanPham : Form
    {
        // 1. Khởi tạo Context và đường dẫn ảnh
        private QLBHDbContext context = new QLBHDbContext();
        private string imagesFolder = Path.Combine(Application.StartupPath, "Images");
        private bool xuLyThem = false;

        public frmSanPham()
        {

            InitializeComponent();
            ThietKeUI.ApDungGiaoDien(this);
        }

        private void frmSanPham_Load(object sender, EventArgs e)
        {
            // Tạo thư mục Images nếu chưa có (để tránh lỗi)
            if (!Directory.Exists(imagesFolder)) Directory.CreateDirectory(imagesFolder);

            // 2. Load dữ liệu cho ComboBox
            try
            {
                cboLoaiSanPham.DataSource = context.LoaiSanPham.ToList();
                cboLoaiSanPham.DisplayMember = "TenLoai"; // Tên hiển thị
                cboLoaiSanPham.ValueMember = "ID";        // Giá trị ngầm

                cboHangSanXuat.DataSource = context.HangSanXuat.ToList();
                cboHangSanXuat.DisplayMember = "TenHangSanXuat";
                cboHangSanXuat.ValueMember = "ID";

                // 3. Load danh sách sản phẩm
                LoadData();
                BatTatChucNang(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối CSDL: " + ex.Message);
            }
            btnXoa.Visible = Session.IsAdmin();
        }

        private void LoadData()
        {
            // Kỹ thuật Select: "Lôi" dữ liệu từ bảng con ra ngoài để lưới hiển thị được
            //[cite_start]// (Giống hệt hướng dẫn trang 8 của tài liệu Buổi 3) [cite: 174-185]
            var listSP = context.SanPham.Select(s => new
            {
                ID = s.ID,
                TenSanPham = s.TenSanPham,

                // Quan trọng: Lấy tên loại từ bảng LoaiSanPham bỏ vào thuộc tính TenLoai
                TenLoai = s.LoaiSanPham.TenLoai,

                // Quan trọng: Lấy tên hãng từ bảng HangSanXuat bỏ vào thuộc tính TenHangSanXuat
                TenHangSanXuat = s.HangSanXuat.TenHangSanXuat,

                DonGia = s.DonGia,
                SoLuong = s.SoLuong,
                HinhAnh = s.HinhAnh,
                MoTa = s.MoTa,

                // Lấy ID để lát bind ngược lại ComboBox
                LoaiSanPhamID = s.LoaiSanPhamID,
                HangSanXuatID = s.HangSanXuatID
            }).ToList();

            // Đổ dữ liệu vào lưới
            BindingSource bs = new BindingSource();
            bs.DataSource = listSP;
            dgvSanPham.AutoGenerateColumns = false;
            dgvSanPham.DataSource = bs;

            // --- XÓA BINDING CŨ ---
            txtID.DataBindings.Clear();
            txtTenSanPham.DataBindings.Clear();
            txtMoTa.DataBindings.Clear();
            numDonGia.DataBindings.Clear();
            numSoLuong.DataBindings.Clear();
            cboLoaiSanPham.DataBindings.Clear();
            cboHangSanXuat.DataBindings.Clear();
            picHinhAnh.DataBindings.Clear();

            // --- TẠO BINDING MỚI ---
            if (listSP.Count > 0)
            {
                txtID.DataBindings.Add("Text", bs, "ID", true, DataSourceUpdateMode.Never);
                txtTenSanPham.DataBindings.Add("Text", bs, "TenSanPham", true, DataSourceUpdateMode.Never);
                txtMoTa.DataBindings.Add("Text", bs, "MoTa", true, DataSourceUpdateMode.Never);
                numDonGia.DataBindings.Add("Value", bs, "DonGia", true, DataSourceUpdateMode.Never);
                numSoLuong.DataBindings.Add("Value", bs, "SoLuong", true, DataSourceUpdateMode.Never);

                // Binding cho ComboBox (Dựa vào ID ẩn)
                cboLoaiSanPham.DataBindings.Add("SelectedValue", bs, "LoaiSanPhamID", true, DataSourceUpdateMode.Never);
                cboHangSanXuat.DataBindings.Add("SelectedValue", bs, "HangSanXuatID", true, DataSourceUpdateMode.Never);

                // Binding hình ảnh
                Binding imgBinding = new Binding("ImageLocation", bs, "HinhAnh", true, DataSourceUpdateMode.Never);
                imgBinding.Format += (s, e) =>
                {
                    if (e.Value != null && !string.IsNullOrEmpty(e.Value.ToString()))
                    {
                        string fullPath = Path.Combine(imagesFolder, e.Value.ToString());
                        e.Value = File.Exists(fullPath) ? fullPath : null;
                    }
                };
                picHinhAnh.DataBindings.Add(imgBinding);
            }

        }

        // --- XỬ LÝ NÚT ĐỔI ẢNH ---
        private void btnDoiAnh_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
            open.Title = "Chọn hình ảnh sản phẩm";

            if (open.ShowDialog() == DialogResult.OK)
            {
                string sourceFile = open.FileName;
                string fileName = Path.GetFileName(sourceFile);
                string destFile = Path.Combine(imagesFolder, fileName);

                try
                {
                    // Copy file ảnh vào thư mục dự án (ghi đè nếu trùng tên)
                    File.Copy(sourceFile, destFile, true);

                    // Hiển thị ngay lên PictureBox
                    picHinhAnh.ImageLocation = destFile;

                    // Lưu tên file vào thuộc tính Tag để lát nữa nút Lưu sử dụng
                    picHinhAnh.Tag = fileName;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể copy ảnh: " + ex.Message);
                }
            }
        }

        // --- NÚT LƯU (THÊM / SỬA) ---
        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra nhập liệu cơ bản
                if (string.IsNullOrWhiteSpace(txtTenSanPham.Text))
                {
                    MessageBox.Show("Vui lòng nhập tên sản phẩm!");
                    return;
                }

                if (xuLyThem)
                {
                    // --- THÊM MỚI ---
                    SanPham sp = new SanPham();
                    sp.TenSanPham = txtTenSanPham.Text;
                    sp.DonGia = (int)numDonGia.Value;
                    sp.SoLuong = (int)numSoLuong.Value;
                    sp.MoTa = txtMoTa.Text;
                    sp.LoaiSanPhamID = (int)cboLoaiSanPham.SelectedValue;
                    sp.HangSanXuatID = (int)cboHangSanXuat.SelectedValue;

                    // Lấy tên file ảnh từ Tag (nếu có chọn ảnh mới)
                    if (picHinhAnh.Tag != null)
                        sp.HinhAnh = picHinhAnh.Tag.ToString();
                    else
                        sp.HinhAnh = ""; // Hoặc null tùy CSDL

                    context.SanPham.Add(sp);
                }
                else
                {
                    // --- CẬP NHẬT ---
                    int id = int.Parse(txtID.Text);
                    var sp = context.SanPham.Find(id);
                    if (sp != null)
                    {
                        sp.TenSanPham = txtTenSanPham.Text;
                        sp.DonGia = (int)numDonGia.Value;
                        sp.SoLuong = (int)numSoLuong.Value;
                        sp.MoTa = txtMoTa.Text;
                        sp.LoaiSanPhamID = (int)cboLoaiSanPham.SelectedValue;
                        sp.HangSanXuatID = (int)cboHangSanXuat.SelectedValue;

                        // Chỉ cập nhật ảnh nếu người dùng có nhấn nút "Đổi ảnh" (Tag != null)
                        if (picHinhAnh.Tag != null)
                        {
                            sp.HinhAnh = picHinhAnh.Tag.ToString();
                        }
                    }
                }

                context.SaveChanges();
                LoadData(); // Load lại lưới
                BatTatChucNang(false); // Khóa form

                // Reset Tag ảnh sau khi lưu xong
                picHinhAnh.Tag = null;

                MessageBox.Show("Đã lưu dữ liệu thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu: " + ex.Message);
            }
        }

        // --- HIỂN THỊ ẢNH NHỎ TRÊN GRID (CellFormatting) ---
        private void dgvSanPham_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // Kiểm tra nếu đang xử lý cột "HinhAnh" và giá trị không rỗng
            if (dgvSanPham.Columns[e.ColumnIndex].Name == "HinhAnh" && e.Value != null)
            {
                try
                {
                    // Lấy tên file ảnh từ CSDL
                    string fileName = e.Value.ToString();

                    // Tạo đường dẫn đầy đủ tới thư mục Images
                    string folderPath = Path.Combine(Application.StartupPath, "Images");
                    string fullPath = Path.Combine(folderPath, fileName);

                    // Kiểm tra xem file có tồn tại không
                    if (File.Exists(fullPath))
                    {
                        // Load ảnh lên và gán lại vào ô lưới
                        // Dùng Image.FromFile như hướng dẫn, resize lại cho nhỏ gọn (24x24 hoặc to hơn tùy bạn)
                        using (Image img = Image.FromFile(fullPath))
                        {
                            e.Value = new Bitmap(img, 50, 50); // Resize ảnh về 50x50 để hiện trên lưới
                        }
                    }
                    else
                    {
                        e.Value = null; // Không thấy file thì để trống
                    }
                }
                catch
                {
                    e.Value = null; // Lỗi thì bỏ qua
                }
            }
        }

        // Bổ sung thêm hàm này để chặn cái bảng lỗi khó chịu kia hiện ra nếu ảnh bị lỗi
        private void dataGridView_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.Cancel = true; // Bỏ qua lỗi, không hiện thông báo
        }

        // --- CÁC HÀM HỖ TRỢ KHÁC ---
        private void BatTatChucNang(bool v)
        {
            btnLuu.Enabled = v; btnHuy.Enabled = v;
            btnThem.Enabled = !v; btnSua.Enabled = !v; btnXoa.Enabled = !v;

            txtTenSanPham.Enabled = v; txtMoTa.Enabled = v;
            numDonGia.Enabled = v; numSoLuong.Enabled = v;
            cboLoaiSanPham.Enabled = v; cboHangSanXuat.Enabled = v;
            btnDoiAnh.Enabled = v;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);

            // Xóa trắng form
            txtID.Text = ""; txtTenSanPham.Text = ""; txtMoTa.Text = "";
            numDonGia.Value = 0; numSoLuong.Value = 0;

            // Reset ảnh
            picHinhAnh.Image = null;
            picHinhAnh.Tag = null;

            txtTenSanPham.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần sửa!");
                return;
            }

            xuLyThem = false;
            BatTatChucNang(true); // Bật sáng các ô nhập liệu

            // Lúc này txtID, txtTen... đã có dữ liệu do Binding hoặc CellClick
            // picHinhAnh.Tag cũng đã có dữ liệu do CellClick gán
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem đã chọn sản phẩm chưa
            if (string.IsNullOrEmpty(txtID.Text))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // 2. Hỏi xác nhận lần đầu
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa sản phẩm này?\nThao tác này không thể hoàn tác!", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                // =========================================================
                // 3. GỌI FORM XÁC NHẬN MẬT KHẨU ADMIN
                // =========================================================
                frmXacNhanMatKhau frmXacNhan = new frmXacNhanMatKhau();
                frmXacNhan.ShowDialog();

                // Nếu nhập sai mật khẩu hoặc bấm nút Hủy thì dừng lại ngay
                if (frmXacNhan.IsThanhCong == false)
                {
                    return;
                }

                // =========================================================
                // 4. NẾU ĐÚNG MẬT KHẨU -> TIẾN HÀNH XÓA
                // =========================================================
                try
                {
                    int id = int.Parse(txtID.Text);
                    var sp = context.SanPham.Find(id);

                    if (sp != null)
                    {
                        context.SanPham.Remove(sp);
                        context.SaveChanges();

                        MessageBox.Show("Đã xóa sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData(); // Tải lại danh sách sau khi xóa
                    }
                }
                catch (Exception)
                {
                    // Lỗi này xảy ra khi sản phẩm đã có trong HoaDon_ChiTiet hoặc PhieuNhap_ChiTiet
                    MessageBox.Show("Không thể xóa sản phẩm này vì đã có dữ liệu phát sinh (Hóa đơn hoặc Phiếu nhập) liên quan!", "Lỗi ràng buộc dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnHuy_Click(object sender, EventArgs e) { BatTatChucNang(false); LoadData(); }
        private void btnThoat_Click(object sender, EventArgs e) { this.Close(); }

        private void dgvSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // 1. Nếu click vào tiêu đề cột (header) thì bỏ qua
            if (e.RowIndex == -1) return;

            // 2. Lấy đối tượng SanPham từ dòng được chọn
            // (Vì chúng ta đã bind DataSource là List<SanPham>)
            if (dgvSanPham.CurrentRow != null && dgvSanPham.CurrentRow.DataBoundItem is SanPham sp)
            {
                // --- XỬ LÝ HÌNH ẢNH ---
                // Quan trọng: Gán tên file ảnh vào thuộc tính Tag của PictureBox.
                // Mục đích: Để khi nhấn nút "Sửa" -> "Lưu", ta biết được tên file gốc là gì 
                // nếu người dùng không chọn ảnh mới.
                picHinhAnh.Tag = sp.HinhAnh;

                // (Tùy chọn) Nếu ảnh không hiện do binding lỗi, ta có thể force load lại ở đây
                // string fullPath = Path.Combine(imagesFolder, sp.HinhAnh ?? "");
                // if (File.Exists(fullPath)) picHinhAnh.ImageLocation = fullPath;
                // else picHinhAnh.Image = null;
            }

            // 3. Mở khóa các nút chức năng (nếu cần)
            // Ví dụ: Chỉ cho phép nhấn Sửa/Xóa khi đã chọn dòng
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
        }
        private void DinhDangLuoi()
        {
            // 1. Chỉnh font chữ chung cho lưới to rõ hơn
            dgvSanPham.Font = new Font("Segoe UI", 10);

            // 2. Chỉnh tiêu đề cột (Header)
            dgvSanPham.EnableHeadersVisualStyles = false; // Bắt buộc false mới chỉnh màu được
            dgvSanPham.ColumnHeadersDefaultCellStyle.BackColor = Color.Teal; // Màu nền xanh cổ vịt (hoặc màu bạn thích)
            dgvSanPham.ColumnHeadersDefaultCellStyle.ForeColor = Color.White; // Chữ màu trắng
            dgvSanPham.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold); // Chữ đậm
            dgvSanPham.ColumnHeadersHeight = 40; // Tiêu đề cao hơn cho thoáng

            // 3. Chỉnh màu xen kẽ cho các dòng (Zebra style) giúp dễ nhìn
            dgvSanPham.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240); // Màu xám rất nhạt

            // 4. Chỉnh chiều cao dòng dữ liệu
            dgvSanPham.RowTemplate.Height = 40; // Dòng cao 40 để chứa hình ảnh đẹp hơn

            // 5. Bỏ viền xấu xí mặc định
            dgvSanPham.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvSanPham.BackgroundColor = Color.White; // Nền lưới màu trắng thay vì xám
            dgvSanPham.RowHeadersVisible = false; // Ẩn cái cột mũi tên thừa bên trái ngoài cùng
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất dữ liệu Sản Phẩm ra tập tin Excel";
            saveFileDialog.Filter = "Tập tin Excel|*.xlsx";
            saveFileDialog.FileName = "DanhSachSanPham_" + DateTime.Now.ToString("dd_MM_yyyy") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // ========================================================
                    // 1. CHUẨN BỊ BẢNG DỮ LIỆU (DATATABLE)
                    // ========================================================
                    DataTable dtSanPham = new DataTable();
                    dtSanPham.Columns.AddRange(new DataColumn[] {
                        new DataColumn("ID", typeof(int)),
                        new DataColumn("Tên Sản Phẩm", typeof(string)),
                        new DataColumn("Loại Sản Phẩm", typeof(string)),
                        new DataColumn("Hãng Sản Xuất", typeof(string)),
                        new DataColumn("Đơn Giá", typeof(double)), // Để double định dạng tiền tệ cho dễ
                        new DataColumn("Số Lượng", typeof(int)),
                        new DataColumn("Mô Tả", typeof(string))
                    });

                    // Lôi dữ liệu từ CSDL (tương tự như cách bạn làm ở LoadData)
                    var dsSanPham = context.SanPham.Select(s => new
                    {
                        ID = s.ID,
                        TenSanPham = s.TenSanPham,
                        TenLoai = s.LoaiSanPham.TenLoai,
                        TenHangSanXuat = s.HangSanXuat.TenHangSanXuat,
                        DonGia = s.DonGia,
                        SoLuong = s.SoLuong,
                        MoTa = s.MoTa
                    }).ToList();

                    // Đổ dữ liệu vào DataTable
                    foreach (var sp in dsSanPham)
                    {
                        dtSanPham.Rows.Add(
                            sp.ID,
                            sp.TenSanPham ?? "",
                            sp.TenLoai ?? "",
                            sp.TenHangSanXuat ?? "",
                            sp.DonGia ,
                            sp.SoLuong ,
                            sp.MoTa ?? ""
                        );
                    }

                    // ========================================================
                    // 2. XUẤT RA EXCEL BẰNG CLOSEDXML
                    // ========================================================
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(dtSanPham, "DanhSachSanPham");

                        // Định dạng cột Đơn Giá (Cột 5) hiển thị dấu phẩy phân cách hàng nghìn
                        sheet.Column(5).Style.NumberFormat.Format = "#,##0";

                        // Căn chỉnh tự động độ rộng các cột cho vừa vặn nội dung
                        sheet.Columns().AdjustToContents();

                        // Trang trí dòng Tiêu đề (Row 1): In đậm, nền xanh dương nhạt cho hợp với giao diện
                        var headerRow = sheet.Row(1);
                        headerRow.Style.Font.Bold = true;
                        headerRow.Style.Fill.BackgroundColor = XLColor.LightBlue;

                        // Lưu file
                        wb.SaveAs(saveFileDialog.FileName);
                        MessageBox.Show("Đã xuất danh sách sản phẩm ra Excel thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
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