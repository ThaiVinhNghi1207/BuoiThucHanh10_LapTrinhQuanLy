using QuanLyCuaHangTivi.Data;
using System.ComponentModel.DataAnnotations.Schema;
using System;
using System.Linq;
using System.Windows.Forms;
using BCrypt.Net; // Thư viện mã hóa

namespace QuanLyCuaHangTivi.Forms
{
    public partial class frmNhanVien : Form
    {
        QLBHDbContext context = new QLBHDbContext();
        bool xuLyThem = false;
        int idHienTai = 0;

        public frmNhanVien()
        {
            // 1. Lệnh này BẮT BUỘC phải nằm đầu tiên để vẽ Form
            InitializeComponent();

            // 2. Lệnh làm đẹp giao diện phải nằm SAU InitializeComponent
            // (Nếu bạn đang dùng tên Class khác thì nhớ đổi lại cho đúng nhé)
            ThietKeUI.ApDungGiaoDien(this); 
           
        }

        private void BatTatChucNang(bool trangThai)
        {
            btnLuu.Enabled = trangThai;
            btnHuy.Enabled = trangThai;

            txtHoVaTen.Enabled = trangThai;
            txtDienThoai.Enabled = trangThai;
            txtDiaChi.Enabled = trangThai;
            txtTenDangNhap.Enabled = trangThai;
            txtMatKhau.Enabled = trangThai;
            cboQuyenHan.Enabled = trangThai;

            btnThem.Enabled = !trangThai;
            btnSua.Enabled = !trangThai;
            btnXoa.Enabled = !trangThai;
        }

        private void LoadDuLieu()
        {
            try
            {
                // Chọn các cột cần thiết để hiện lên lưới (tránh hiện mật khẩu)
                var listNV = context.NhanVien.Select(x => new
                {
                    x.ID,
                    x.HoVaTen,
                    x.DienThoai,
                    x.DiaChi,
                    x.TenDangNhap,
                    QuyenHanHienThi = x.QuyenHan == true ? "Quản lý" : "Nhân viên" // Chuyển true/false thành chữ
                }).ToList();

                dataGridView.DataSource = listNV;

                // ==========================================
                // FIX LỖI HIỂN THỊ CỘT QUYỀN HẠN TRÊN GRID
                // ==========================================
                // Đổi tên cột chữ thành "Quyền hạn" cho đẹp
                if (dataGridView.Columns["QuyenHanHienThi"] != null)
                {
                    dataGridView.Columns["QuyenHanHienThi"].HeaderText = "Quyền hạn";
                }

                // Giấu cái cột gốc (nếu nó lỡ được tạo ra từ màn hình Design)
                if (dataGridView.Columns["QuyenHan"] != null)
                {
                    dataGridView.Columns["QuyenHan"].Visible = false;
                }
                // ==========================================

                BatTatChucNang(false);
                XoaTrang();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void XoaTrang()
        {
            txtHoVaTen.Clear();
            txtDienThoai.Clear();
            txtDiaChi.Clear();
            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            cboQuyenHan.SelectedIndex = -1;
        }

        // --- CÁC SỰ KIỆN ---

        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            LoadDuLieu();
        }


        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            XoaTrang();
            cboQuyenHan.SelectedIndex = 1; // Mặc định chọn Nhân viên
            txtHoVaTen.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (idHienTai == 0)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa!");
                return;
            }
            xuLyThem = false;
            BatTatChucNang(true);
            // Khi sửa, ta xóa ô mật khẩu đi để ngầm hiểu: 
            // "Nếu nhập thì đổi pass mới, không nhập thì giữ pass cũ"
            txtMatKhau.Clear();
            txtHoVaTen.Focus();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (idHienTai == 0) return;

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                var nv = context.NhanVien.Find(idHienTai);
                if (nv != null)
                {
                    context.NhanVien.Remove(nv);
                    context.SaveChanges();
                    LoadDuLieu();
                }
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            // Kiểm tra nhập thiếu
            if (string.IsNullOrWhiteSpace(txtHoVaTen.Text) || string.IsNullOrWhiteSpace(txtTenDangNhap.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            if (xuLyThem)
            {
                // --- THÊM MỚI ---
                // Kiểm tra tên đăng nhập đã tồn tại chưa
                var checkUser = context.NhanVien.FirstOrDefault(x => x.TenDangNhap == txtTenDangNhap.Text);
                if (checkUser != null)
                {
                    MessageBox.Show("Tên đăng nhập này đã có người dùng!");
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtMatKhau.Text))
                {
                    MessageBox.Show("Thêm mới phải nhập mật khẩu!");
                    return;
                }

                NhanVien nv = new NhanVien();
                nv.HoVaTen = txtHoVaTen.Text;
                nv.DienThoai = txtDienThoai.Text;
                nv.DiaChi = txtDiaChi.Text;
                nv.TenDangNhap = txtTenDangNhap.Text;

                // Mã hóa mật khẩu
                nv.MatKhau = BCrypt.Net.BCrypt.HashPassword(txtMatKhau.Text);

                // Quy đổi: Chọn dòng 0 (Quản lý) -> true, ngược lại false
                nv.QuyenHan = cboQuyenHan.SelectedIndex == 0 ? true : false;

                context.NhanVien.Add(nv);
            }
            else
            {
                // --- CẬP NHẬT ---
                var nv = context.NhanVien.Find(idHienTai);
                if (nv != null)
                {
                    nv.HoVaTen = txtHoVaTen.Text;
                    nv.DienThoai = txtDienThoai.Text;
                    nv.DiaChi = txtDiaChi.Text;
                    // Không cho sửa Tên đăng nhập (thường là vậy)

                    nv.QuyenHan = cboQuyenHan.SelectedIndex == 0 ? true : false;

                    // Chỉ đổi mật khẩu nếu người dùng có nhập vào ô Text
                    if (!string.IsNullOrWhiteSpace(txtMatKhau.Text))
                    {
                        nv.MatKhau = BCrypt.Net.BCrypt.HashPassword(txtMatKhau.Text);
                    }

                    context.NhanVien.Update(nv);
                }
            }

            context.SaveChanges();
            LoadDuLieu();
            MessageBox.Show("Đã lưu thành công!");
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
                // Vì ta dùng Select new {} ở hàm Load, nên không dùng e.RowIndex lấy trực tiếp được
                // Ta phải lấy ID từ lưới, sau đó query lại DB để lấy thông tin đầy đủ
                int id = Convert.ToInt32(dataGridView.Rows[e.RowIndex].Cells["ID"].Value);
                idHienTai = id;

                var nv = context.NhanVien.Find(id);
                if (nv != null)
                {
                    txtHoVaTen.Text = nv.HoVaTen;
                    txtDienThoai.Text = nv.DienThoai;
                    txtDiaChi.Text = nv.DiaChi;
                    txtTenDangNhap.Text = nv.TenDangNhap;

                    // Set ComboBox: True -> Chọn index 0 (Quản lý), False -> Chọn index 1
                    cboQuyenHan.SelectedIndex = (nv.QuyenHan == true) ? 0 : 1;

                    // KHÔNG hiển thị mật khẩu đã mã hóa lên textbox
                    txtMatKhau.Clear();
                }
            }
        }
    }
}