using QuanLyCuaHangTivi.Data;
using System;
using System.Linq;
using System.Windows.Forms;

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
                var hang = context.HangSanXuat.Find(idHienTai);
                if (hang != null)
                {
                    context.HangSanXuat.Remove(hang);
                    context.SaveChanges();
                    LoadDuLieu(); // Tải lại lưới sau khi xóa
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
    }
}