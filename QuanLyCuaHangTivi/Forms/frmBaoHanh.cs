using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangTivi.Data;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyCuaHangTivi.Forms
{
    public partial class frmBaoHanh : Form
    {
        // 1. Khởi tạo Context và biến trạng thái
        private QLBHDbContext context = new QLBHDbContext();
        private bool xuLyThem = false; // Biến cờ phân biệt Thêm hay Sửa

        public frmBaoHanh()
        {
            InitializeComponent();
        }

        private void frmBaoHanh_Load(object sender, EventArgs e)
        {
            ThietKeUI.ApDungGiaoDien(this);

            try
            {
                // 2. Load dữ liệu cho ComboBox
                var dsHoaDon = context.HoaDon.Select(hd => new {
                    ID = hd.ID,
                    TenHienThi = "HĐ" + hd.ID + " - " + hd.KhachHang.HoVaTen
                }).ToList();

                cmbHoaDon.DataSource = dsHoaDon;
                cmbHoaDon.DisplayMember = "TenHienThi";
                cmbHoaDon.ValueMember = "ID";

                cmbSanPham.DataSource = context.SanPham.ToList();
                cmbSanPham.DisplayMember = "TenSanPham";
                cmbSanPham.ValueMember = "ID";

                cmbTrangThai.Items.Clear();
                cmbTrangThai.Items.AddRange(new string[] { "Đang bảo hành", "Đã hết hạn", "Đang sửa chữa" });

                // 3. Load danh sách và khóa form lại
                LoadData();
                BatTatChucNang(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối CSDL: " + ex.Message);
            }
        }

        private void LoadData()
        {
            // Kỹ thuật Select giống form Sản Phẩm
            var listBH = context.BaoHanh
                .OrderByDescending(bh => bh.ID)
                .Select(bh => new
                {
                    ID = bh.ID,
                    MaHoaDon = "HĐ" + bh.HoaDonID,
                    TenSanPham = bh.SanPham.TenSanPham,
                    SoSerial = bh.SoSerial,
                    NgayKichHoat = bh.NgayKichHoat,
                    NgayHetHan = bh.NgayHetHan,
                    TrangThai = bh.TrangThai,

                    // Lấy ID ẩn để lát bind ngược lại ComboBox
                    HoaDonID = bh.HoaDonID,
                    SanPhamID = bh.SanPhamID
                }).ToList();

            // Đổ dữ liệu vào lưới thông qua BindingSource
            BindingSource bs = new BindingSource();
            bs.DataSource = listBH;
            dgvBaoHanh.DataSource = bs;

            // Chỉnh lại định dạng ngày tháng cho lưới
            if (dgvBaoHanh.Columns.Count > 0)
            {
                dgvBaoHanh.Columns["NgayKichHoat"].DefaultCellStyle.Format = "dd/MM/yyyy";
                dgvBaoHanh.Columns["NgayHetHan"].DefaultCellStyle.Format = "dd/MM/yyyy";

                // Ẩn 2 cột ID ẩn đi cho đẹp
                dgvBaoHanh.Columns["HoaDonID"].Visible = false;
                dgvBaoHanh.Columns["SanPhamID"].Visible = false;
            }

            // --- XÓA BINDING CŨ ---
            txtSoSerial.DataBindings.Clear();
            cmbHoaDon.DataBindings.Clear();
            cmbSanPham.DataBindings.Clear();
            dtpNgayKichHoat.DataBindings.Clear();
            dtpNgayHetHan.DataBindings.Clear();
            cmbTrangThai.DataBindings.Clear();

            // --- TẠO BINDING MỚI ---
            if (listBH.Count > 0)
            {
                txtSoSerial.DataBindings.Add("Text", bs, "SoSerial", true, DataSourceUpdateMode.Never);
                cmbHoaDon.DataBindings.Add("SelectedValue", bs, "HoaDonID", true, DataSourceUpdateMode.Never);
                cmbSanPham.DataBindings.Add("SelectedValue", bs, "SanPhamID", true, DataSourceUpdateMode.Never);
                dtpNgayKichHoat.DataBindings.Add("Value", bs, "NgayKichHoat", true, DataSourceUpdateMode.Never);
                dtpNgayHetHan.DataBindings.Add("Value", bs, "NgayHetHan", true, DataSourceUpdateMode.Never);
                cmbTrangThai.DataBindings.Add("Text", bs, "TrangThai", true, DataSourceUpdateMode.Never);
            }
        }

        // --- HÀM BẬT/TẮT CHỨC NĂNG ---
        private void BatTatChucNang(bool v)
        {
            // Các nút lưu/hủy sẽ ngược trạng thái với thêm/sửa/xóa
            btnLuu.Enabled = v;
            btnHuy.Enabled = v;

            btnThem.Enabled = !v;
            btnSua.Enabled = !v;
            btnXoa.Enabled = !v;

            // Khóa/Mở các ô nhập liệu
            cmbHoaDon.Enabled = v;
            cmbSanPham.Enabled = v;
            txtSoSerial.Enabled = v;
            dtpNgayKichHoat.Enabled = v;
            dtpNgayHetHan.Enabled = v;
            cmbTrangThai.Enabled = v;
        }

        // --- NÚT THÊM ---
        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true; // Bật cờ Thêm
            BatTatChucNang(true); // Mở form để nhập

            // Xóa trắng các ô nhập
            txtSoSerial.Text = "";
            dtpNgayKichHoat.Value = DateTime.Now;
            dtpNgayHetHan.Value = DateTime.Now.AddYears(2); // Gợi ý cộng sẵn 2 năm
            if (cmbTrangThai.Items.Count > 0) cmbTrangThai.SelectedIndex = 0;

            txtSoSerial.Focus();
        }

        // --- NÚT SỬA ---
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvBaoHanh.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một phiếu bảo hành trên lưới để sửa!");
                return;
            }

            xuLyThem = false; // Bật cờ Sửa
            BatTatChucNang(true); // Mở form để sửa (dữ liệu đã tự động nhảy lên do có Binding)
            txtSoSerial.Focus();
        }

        // --- NÚT XÓA ---
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvBaoHanh.CurrentRow == null) return;

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa phiếu bảo hành này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    // Lấy ID trực tiếp từ dòng đang chọn trên lưới
                    int id = Convert.ToInt32(dgvBaoHanh.CurrentRow.Cells["ID"].Value);
                    var bh = context.BaoHanh.Find(id);

                    if (bh != null)
                    {
                        context.BaoHanh.Remove(bh);
                        context.SaveChanges();
                        MessageBox.Show("Đã xóa thành công!");
                        LoadData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message);
                }
            }
        }

        // --- NÚT LƯU (GỘP CHUNG THÊM / SỬA) ---
        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtSoSerial.Text))
                {
                    MessageBox.Show("Vui lòng nhập Số Serial!");
                    txtSoSerial.Focus();
                    return;
                }

                if (xuLyThem)
                {
                    // --- XỬ LÝ LƯU THÊM MỚI ---
                    BaoHanh bhMoi = new BaoHanh();
                    bhMoi.HoaDonID = (int)cmbHoaDon.SelectedValue;
                    bhMoi.SanPhamID = (int)cmbSanPham.SelectedValue;
                    bhMoi.SoSerial = txtSoSerial.Text.Trim();
                    bhMoi.NgayKichHoat = dtpNgayKichHoat.Value;
                    bhMoi.NgayHetHan = dtpNgayHetHan.Value;
                    bhMoi.TrangThai = cmbTrangThai.Text;

                    context.BaoHanh.Add(bhMoi);
                }
                else
                {
                    // --- XỬ LÝ LƯU CẬP NHẬT ---
                    int id = Convert.ToInt32(dgvBaoHanh.CurrentRow.Cells["ID"].Value);
                    var bhSua = context.BaoHanh.Find(id);

                    if (bhSua != null)
                    {
                        bhSua.HoaDonID = (int)cmbHoaDon.SelectedValue;
                        bhSua.SanPhamID = (int)cmbSanPham.SelectedValue;
                        bhSua.SoSerial = txtSoSerial.Text.Trim();
                        bhSua.NgayKichHoat = dtpNgayKichHoat.Value;
                        bhSua.NgayHetHan = dtpNgayHetHan.Value;
                        bhSua.TrangThai = cmbTrangThai.Text;
                    }
                }

                context.SaveChanges();
                MessageBox.Show("Đã lưu dữ liệu thành công!");
                LoadData(); // Tải lại lưới
                BatTatChucNang(false); // Khóa lại form
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu: " + ex.Message);
            }
        }

        // --- NÚT HỦY ---
        private void btnHuy_Click(object sender, EventArgs e)
        {
            BatTatChucNang(false); // Khóa lại form
            LoadData(); // Tải lại binding gốc để ghi đè các lỗi gõ dở
        }

        // --- NÚT THOÁT ---
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // --- TỰ ĐỘNG CỘNG THÊM 2 NĂM KHI CHỌN NGÀY KÍCH HOẠT ---
        private void dtpNgayKichHoat_ValueChanged(object sender, EventArgs e)
        {
            // Chỉ tự động tính khi người dùng đang ở chế độ Thêm mới
            if (xuLyThem)
            {
                dtpNgayHetHan.Value = dtpNgayKichHoat.Value.AddYears(2);
            }
        }
    }
}