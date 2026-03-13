using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangTivi.Data;
using System;
using System.Linq;
using System.Windows.Forms;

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

            if (MessageBox.Show("Bạn có chắc muốn xóa?", "Thông báo", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                var loai = context.LoaiSanPham.Find(idHienTai);
                if (loai != null)
                {
                    context.LoaiSanPham.Remove(loai);
                    context.SaveChanges();
                    LoadDuLieu();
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
    }
}