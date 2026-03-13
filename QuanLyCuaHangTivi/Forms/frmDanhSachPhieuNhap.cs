using QuanLyCuaHangTivi.Data;
using System;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyCuaHangTivi.Forms
{
    public partial class frmDanhSachPhieuNhap : Form
    {
        QLBHDbContext context = new QLBHDbContext();

        public frmDanhSachPhieuNhap()
        {
            InitializeComponent();
            ThietKeUI.ApDungGiaoDien(this);

        }

        // 1. TẠO HÀM LOAD DỮ LIỆU RIÊNG
        private void LoadDuLieu()
        {
            try
            {
                // Reset lại context để cập nhật dữ liệu mới nhất từ SQL Server
                context = new QLBHDbContext();

                var danhSach = context.PhieuNhap
                    .Select(pn => new
                    {
                        ID = pn.ID,
                        NhaCungCap = pn.NhaCungCap.TenNhaCungCap,
                        NgayNhap = pn.NgayNhap,
                        TongTien = pn.TongTien,
                        GhiChu = pn.GhiChu
                    })
                    .OrderByDescending(pn => pn.NgayNhap)
                    .ToList();

                dgvDanhSach.DataSource = danhSach;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 2. KHI MỞ FORM LÊN THÌ GỌI HÀM LOAD
        private void frmDanhSachPhieuNhap_Load(object sender, EventArgs e)
        {
            LoadDuLieu();
        }

        // 3. SỰ KIỆN KHI BẤM NÚT "THÊM PHIẾU MỚI"
        private void btnThemMoi_Click(object sender, EventArgs e)
        {
            frmPhieuNhap frmThem = new frmPhieuNhap();

            // Code tạm dừng chờ người dùng nhập hàng bên form kia...
            frmThem.ShowDialog();

            // Ngay khi form nhập hàng tắt đi, tự động F5 lại lưới
            LoadDuLieu();
        }

        
        
        }
    }
