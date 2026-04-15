using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangTivi.Data;
using System;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyCuaHangTivi.Forms
{
    public partial class frmDoiTra : Form
    {
        QLBHDbContext context = new QLBHDbContext();
        int sanPhamCuDangChon_ID = 0;
        int donGiaSPCu = 0;

        public frmDoiTra()
        {
            InitializeComponent();
            ThietKeUI.ApDungGiaoDien(this);
        }

        private void frmDoiTra_Load(object sender, EventArgs e)
        {
            // 1. Gọi hàm load danh sách Hóa Đơn (đã được lọc chuẩn)
            LoadDanhSachHoaDonCombo();

            // 2. Load danh sách Sản Phẩm để dành cho lúc chọn Đổi hàng
            cboSanPhamMoi.DataSource = context.SanPham.ToList();
            cboSanPhamMoi.DisplayMember = "TenHienThiCbo"; // Dùng cái tên có gắn ID hôm bữa ông làm
            cboSanPhamMoi.ValueMember = "ID";
            cboSanPhamMoi.SelectedIndex = -1;

            cboSanPhamMoi.Enabled = false; // Mặc định khóa lại vì ban đầu là check Trả Hàng
            radTraHang.Checked = true;
        }

        // ========================================================
        // TỰ ĐỘNG LOAD CHI TIẾT KHI CHỌN HÓA ĐƠN TỪ COMBOBOX
        // ========================================================
        private void cboHoaDon_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboHoaDon.SelectedValue != null && cboHoaDon.SelectedValue is int maHD)
            {
                var listChiTiet = context.HoaDon_ChiTiet
                    .Where(ct => ct.HoaDonID == maHD)
                    .Select(ct => new
                    {
                        ct.SanPhamID,
                        TenSanPham = ct.SanPham.TenSanPham,
                        ct.SoLuongBan,
                        ct.DonGiaBan,
                        ThanhTien = ct.SoLuongBan * ct.DonGiaBan
                    }).ToList();

                if (listChiTiet.Count > 0)
                {
                    dgvChiTietHoaDon.DataSource = listChiTiet;
                    //ThietKeUI.FormatCotTienTe(dgvChiTietHoaDon); // Tái sử dụng hàm format tiền

                    // Reset lại lựa chọn cũ
                    sanPhamCuDangChon_ID = 0;
                    donGiaSPCu = 0;
                    numSoLuong.Value = 0;
                    lblTienChenhLech.Text = "...";
                }
                else
                {
                    dgvChiTietHoaDon.DataSource = null;
                }
            }
        }

        // ========================================================
        // KHI CLICK CHỌN 1 SẢN PHẨM MUỐN ĐỔI/TRẢ TRÊN LƯỚI
        // ========================================================
        private void dgvChiTietHoaDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                sanPhamCuDangChon_ID = (int)dgvChiTietHoaDon.Rows[e.RowIndex].Cells["SanPhamID"].Value;
                donGiaSPCu = (int)dgvChiTietHoaDon.Rows[e.RowIndex].Cells["DonGiaBan"].Value;

                // Giới hạn số lượng đổi trả không được vượt quá số lượng đã mua
                int slMua = (int)dgvChiTietHoaDon.Rows[e.RowIndex].Cells["SoLuongBan"].Value;
                numSoLuong.Maximum = slMua;

                // Tránh lỗi khi Max = 0
                if (slMua > 0) numSoLuong.Value = 1;

                TinhTienChenhLech();
            }
        }

        // ========================================================
        // SỰ KIỆN CHỌN TRẢ HAY ĐỔI
        // ========================================================
        private void radTraHang_CheckedChanged(object sender, EventArgs e)
        {
            cboSanPhamMoi.Enabled = !radTraHang.Checked; // Khóa combobox SP mới nếu chọn Trả
            TinhTienChenhLech();
        }

        private void radDoiHang_CheckedChanged(object sender, EventArgs e)
        {
            cboSanPhamMoi.Enabled = radDoiHang.Checked; // Bật combobox SP mới nếu chọn Đổi
            TinhTienChenhLech();
        }

        private void cboSanPhamMoi_SelectedIndexChanged(object sender, EventArgs e) { TinhTienChenhLech(); }
        private void numSoLuong_ValueChanged(object sender, EventArgs e) { TinhTienChenhLech(); }

        // ========================================================
        // HÀM TÍNH TOÁN TIỀN TỰ ĐỘNG
        // ========================================================
        private void TinhTienChenhLech()
        {
            if (sanPhamCuDangChon_ID == 0 || numSoLuong.Value == 0) return;

            int soLuong = (int)numSoLuong.Value;

            if (radTraHang.Checked)
            {
                int tienHoan = donGiaSPCu * soLuong;
                lblTienChenhLech.Text = $"Cửa hàng hoàn lại: {tienHoan:N0} VNĐ";
                lblTienChenhLech.ForeColor = System.Drawing.Color.Red;
            }
            else if (radDoiHang.Checked && cboSanPhamMoi.SelectedValue != null && cboSanPhamMoi.SelectedValue is int idSPMoi)
            {
                var spMoi = context.SanPham.Find(idSPMoi);
                if (spMoi != null)
                {
                    int tienChenhLech = (int)((spMoi.DonGia - donGiaSPCu) * soLuong);

                    if (tienChenhLech > 0)
                    {
                        lblTienChenhLech.Text = $"Khách hàng BÙ THÊM: {tienChenhLech:N0} VNĐ";
                        lblTienChenhLech.ForeColor = System.Drawing.Color.Blue;
                    }
                    else if (tienChenhLech < 0)
                    {
                        lblTienChenhLech.Text = $"Cửa hàng HOÀN LẠI: {Math.Abs(tienChenhLech):N0} VNĐ";
                        lblTienChenhLech.ForeColor = System.Drawing.Color.Red;
                    }
                    else
                    {
                        lblTienChenhLech.Text = "Đổi ngang giá (0 VNĐ)";
                        lblTienChenhLech.ForeColor = System.Drawing.Color.Green;
                    }
                }
            }
        }

        // ========================================================
        // NÚT CHỐT: LƯU VÀO DATABASE VÀ CẬP NHẬT KHO
        // ========================================================
        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            if (cboHoaDon.SelectedValue == null || sanPhamCuDangChon_ID == 0)
            {
                MessageBox.Show("Vui lòng chọn Hóa đơn và Sản phẩm cần xử lý!", "Thông báo");
                return;
            }

            try
            {
                int maHD = (int)cboHoaDon.SelectedValue;
                var hd = context.HoaDon.Include(h => h.HoaDon_ChiTiet).FirstOrDefault(h => h.ID == maHD);

                if (radTraHang.Checked)
                {
                    if (MessageBox.Show("Xác nhận khách TRẢ HÀNG? Hóa đơn này sẽ bị xóa vĩnh viễn và hoàn hàng về kho.", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        // 1. Hoàn hàng về kho
                        foreach (var ct in hd.HoaDon_ChiTiet)
                        {
                            var sp = context.SanPham.Find(ct.SanPhamID);
                            if (sp != null) sp.SoLuong += ct.SoLuongBan;
                        }

                        // 2. Dọn dẹp dữ liệu liên quan (Trình tự: Con -> Cha)

                        // A. Xóa lịch sử trả góp (nếu có)
                        var dsTraGop = context.TraGop.Include(t => t.ChiTietDongTiens).Where(t => t.HoaDonID == maHD).ToList();
                        foreach (var tg in dsTraGop)
                        {
                            if (tg.ChiTietDongTiens != null)
                            {
                                context.RemoveRange(tg.ChiTietDongTiens); // Xóa các lần đóng tiền lắt nhắt
                            }
                        }
                        context.TraGop.RemoveRange(dsTraGop); // Xóa phiếu trả góp

                        // B. Xóa Bảo hành và Chi tiết hóa đơn
                        var dsBaoHanh = context.BaoHanh.Where(b => b.HoaDonID == maHD).ToList();
                        context.BaoHanh.RemoveRange(dsBaoHanh);
                        context.HoaDon_ChiTiet.RemoveRange(hd.HoaDon_ChiTiet);

                        // C. Xóa các phiếu đổi trả cũ của hóa đơn này (nếu có)
                        var dsDoiTraCu = context.PhieuDoiTra.Where(p => p.HoaDonID == maHD).ToList();
                        context.PhieuDoiTra.RemoveRange(dsDoiTraCu);

                        // 3. Xóa Hóa đơn gốc
                        context.HoaDon.Remove(hd);

                        context.SaveChanges();

                        MessageBox.Show("Đã hoàn kho và xóa hóa đơn trả góp/trả hết thành công!", "Hoàn tất");
                        LoadDanhSachHoaDonCombo();
                        dgvChiTietHoaDon.DataSource = null;
                    }
                }
                else if (radDoiHang.Checked)
                {
                    // Logic đổi hàng: Tạo phiếu đổi mới và cập nhật kho
                    int idSPMoi = (int)cboSanPhamMoi.SelectedValue;
                    var spMoi = context.SanPham.Find(idSPMoi);
                    var spCu = context.SanPham.Find(sanPhamCuDangChon_ID);
                    int soLuong = (int)numSoLuong.Value;

                    if (spMoi.SoLuong < soLuong)
                    {
                        MessageBox.Show("Sản phẩm mới không đủ hàng trong kho!", "Lỗi");
                        return;
                    }

                    // Cập nhật kho
                    spCu.SoLuong += soLuong;
                    spMoi.SoLuong -= soLuong;

                    // Lưu lịch sử đổi trả
                    PhieuDoiTra p = new PhieuDoiTra
                    {
                        HoaDonID = maHD,
                        SanPhamCuID = sanPhamCuDangChon_ID,
                        SanPhamMoiID = idSPMoi,
                        SoLuong = soLuong,
                        LoaiPhieu = "Đổi hàng",
                        TienChenhLech = (spMoi.DonGia - spCu.DonGia) * soLuong,
                        NgayTao = DateTime.Now,
                        NhanVienID = Session.TaiKhoanHienTai.ID
                    };

                    context.PhieuDoiTra.Add(p);
                    context.SaveChanges();

                    MessageBox.Show("Đổi hàng thành công!", "Thông báo");
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Lỗi");
            }
        }

        // Hàm bổ trợ để nạp lại danh sách Hóa đơn vào ComboBox
        private void LoadDanhSachHoaDonCombo()
        {
            // Refresh context để lấy dữ liệu mới nhất
            context = new QLBHDbContext();

            var dsHoaDon = context.HoaDon
                .Where(hd =>
                    // ĐIỀU KIỆN 1: Mua đứt bán đoạn (Không tồn tại ID hóa đơn này trong bảng Trả Góp)
                    !context.TraGop.Any(tg => tg.HoaDonID == hd.ID)
                    ||
                    // ĐIỀU KIỆN 2: Trả góp nhưng đã đóng xong (Có tồn tại trong bảng Trả Góp và Trạng thái là "Đã hoàn tất")
                    context.TraGop.Any(tg => tg.HoaDonID == hd.ID && tg.TrangThai == "Đã hoàn tất")
                )
                .Select(hd => new
                {
                    ID = hd.ID,
                    // Format tên hiển thị cho đẹp
                    HienThi = "HD" + hd.ID + " - " + hd.KhachHang.HoVaTen + " (" + hd.NgayLap.ToString("dd/MM/yyyy") + ")"
                })
                .OrderByDescending(hd => hd.ID) // Xếp mới nhất lên đầu
                .ToList();

            cboHoaDon.DataSource = dsHoaDon;
            cboHoaDon.DisplayMember = "HienThi";
            cboHoaDon.ValueMember = "ID";
            cboHoaDon.SelectedIndex = -1; // Để trống ô tìm kiếm lúc mới mở form
        }
    }
}