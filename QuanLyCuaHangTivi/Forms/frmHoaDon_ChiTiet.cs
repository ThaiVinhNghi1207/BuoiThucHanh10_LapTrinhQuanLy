using QuanLyCuaHangTivi.Data;
using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyCuaHangTivi.Forms
{
    public partial class frmHoaDon_ChiTiet : Form
    {
        QLBHDbContext context = new QLBHDbContext();
        int id;
        BindingList<DanhSachHoaDon_ChiTiet> hoaDonChiTiet = new BindingList<DanhSachHoaDon_ChiTiet>();

        public frmHoaDon_ChiTiet(int maHoaDon = 0)
        {
            
            InitializeComponent();
            id = maHoaDon;
            ThietKeUI.ApDungGiaoDien(this);
        }

        private void frmHoaDon_ChiTiet_Load(object sender, EventArgs e)
        {
            cboNhanVien.DataSource = context.NhanVien.ToList();
            cboNhanVien.ValueMember = "ID";
            cboNhanVien.DisplayMember = "HoVaTen";

            cboKhachHang.DataSource = context.KhachHang.ToList();
            cboKhachHang.ValueMember = "ID";
            cboKhachHang.DisplayMember = "HoVaTen";

            cboSanPham.DataSource = context.SanPham.ToList();
            cboSanPham.ValueMember = "ID";
            cboSanPham.DisplayMember = "TenSanPham";

            dgvHoaDonChiTiet.AutoGenerateColumns = false;

            if (id != 0)
            {
                this.Text = "Chỉnh sửa Hóa Đơn #" + id;
                var hd = context.HoaDon.Find(id);
                if (hd != null)
                {
                    cboNhanVien.SelectedValue = hd.NhanVienID;
                    cboKhachHang.SelectedValue = hd.KhachHangID;
                    txtGhiChuHoaDon.Text = hd.GhiChuHoaDon;
                }

                // FIX: Loại bỏ ép kiểu (short)
                var ct = context.HoaDon_ChiTiet.Where(r => r.HoaDonID == id).Select(r => new DanhSachHoaDon_ChiTiet
                {
                    ID = r.ID,
                    HoaDonID = r.HoaDonID,
                    SanPhamID = r.SanPhamID,
                    TenSanPham = r.SanPham.TenSanPham,
                    SoLuongBan = r.SoLuongBan, // Đã là int
                    DonGiaBan = r.DonGiaBan,
                    ThanhTien = r.SoLuongBan * r.DonGiaBan // Nhân trực tiếp int với int
                }).ToList();
                hoaDonChiTiet = new BindingList<DanhSachHoaDon_ChiTiet>(ct);
            }
            else
            {
                this.Text = "Lập Hóa Đơn Mới";
                cboNhanVien.SelectedIndex = -1;
                cboKhachHang.SelectedIndex = -1;
                cboSanPham.SelectedIndex = -1;
            }

            dgvHoaDonChiTiet.DataSource = hoaDonChiTiet;
        }

        private void cboSanPham_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (cboSanPham.SelectedValue != null)
            {
                int maSP = (int)cboSanPham.SelectedValue;
                var sp = context.SanPham.Find(maSP);
                if (sp != null)
                {
                    numDonGiaBan.Value = sp.DonGia;
                    numSoLuongBan.Value = 1;
                }
            }
        }

        private void btnXacNhanBan_Click(object sender, EventArgs e)
        {
            if (cboSanPham.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int maSanPham = (int)cboSanPham.SelectedValue;
            var itemTonTai = hoaDonChiTiet.FirstOrDefault(x => x.SanPhamID == maSanPham);

            if (itemTonTai != null)
            {
                // FIX: Ép kiểu decimal từ Numeric sang int trực tiếp
                itemTonTai.SoLuongBan += (int)numSoLuongBan.Value;
                itemTonTai.DonGiaBan = (int)numDonGiaBan.Value;
                itemTonTai.ThanhTien = itemTonTai.SoLuongBan * itemTonTai.DonGiaBan;
                hoaDonChiTiet.ResetBindings();
            }
            else
            {
                hoaDonChiTiet.Add(new DanhSachHoaDon_ChiTiet
                {
                    SanPhamID = maSanPham,
                    TenSanPham = cboSanPham.Text,
                    SoLuongBan = (int)numSoLuongBan.Value, // FIX: int
                    DonGiaBan = (int)numDonGiaBan.Value,   // FIX: int
                    ThanhTien = (int)numSoLuongBan.Value * (int)numDonGiaBan.Value
                });
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvHoaDonChiTiet.CurrentRow != null)
            {
                var item = (DanhSachHoaDon_ChiTiet)dgvHoaDonChiTiet.CurrentRow.DataBoundItem;
                hoaDonChiTiet.Remove(item);
            }
        }

        private void btnLuuHoaDon_Click(object sender, EventArgs e)
        {
            if (cboNhanVien.SelectedValue == null || cboKhachHang.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn Nhân viên và Khách hàng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (hoaDonChiTiet.Count == 0)
            {
                MessageBox.Show("Hóa đơn phải có ít nhất 1 sản phẩm!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                HoaDon hd;
                if (id == 0)
                {
                    hd = new HoaDon();
                    hd.NgayLap = DateTime.Now;
                    context.HoaDon.Add(hd);
                }
                else
                {
                    hd = context.HoaDon.Find(id);
                    var chiTietCu = context.HoaDon_ChiTiet.Where(x => x.HoaDonID == id);
                    context.HoaDon_ChiTiet.RemoveRange(chiTietCu);
                }

                hd.NhanVienID = (int)cboNhanVien.SelectedValue;
                hd.KhachHangID = (int)cboKhachHang.SelectedValue;
                hd.GhiChuHoaDon = txtGhiChuHoaDon.Text;

                context.SaveChanges();

                foreach (var item in hoaDonChiTiet)
                {
                    context.HoaDon_ChiTiet.Add(new HoaDon_ChiTiet
                    {
                        HoaDonID = hd.ID,
                        SanPhamID = item.SanPhamID,
                       SoLuongBan = item.SoLuongBan, // Gán trực tiếp int
                        DonGiaBan = item.DonGiaBan
                    });
                }

                context.SaveChanges();

                MessageBox.Show("Lưu hóa đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}