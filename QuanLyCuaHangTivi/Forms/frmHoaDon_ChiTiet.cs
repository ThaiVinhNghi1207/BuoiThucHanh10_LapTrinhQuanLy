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

        private void LoadDanhSachKhachHang()
        {
            // Tạo mới context hoặc refresh để lấy dữ liệu mới nhất từ DB
            context = new QLBHDbContext();
            var dsKhachHang = context.KhachHang.ToList();

            cboKhachHang.DataSource = dsKhachHang;
            cboKhachHang.ValueMember = "ID";
            cboKhachHang.DisplayMember = "HoVaTen";
        }

        private void frmHoaDon_ChiTiet_Load(object sender, EventArgs e)
        {
            // 1. Nạp danh sách Nhân viên
            cboNhanVien.DataSource = context.NhanVien.ToList();
            cboNhanVien.ValueMember = "ID";
            cboNhanVien.DisplayMember = "HoVaTen";

            // 2. Nạp danh sách Khách hàng (Sử dụng hàm vừa tách)
            LoadDanhSachKhachHang();

            // 3. Nạp danh sách Sản phẩm
            cboSanPham.DataSource = context.SanPham.ToList();
            cboSanPham.ValueMember = "ID";
            cboSanPham.DisplayMember = "TenHienThiCbo";

            dgvHoaDonChiTiet.AutoGenerateColumns = false;

            if (id != 0) // TRƯỜNG HỢP CHỈNH SỬA
            {
                this.Text = "Chỉnh sửa Hóa Đơn #" + id;
                var hd = context.HoaDon.Find(id);
                if (hd != null)
                {
                    cboNhanVien.SelectedValue = hd.NhanVienID;
                    cboKhachHang.SelectedValue = hd.KhachHangID;
                    txtGhiChuHoaDon.Text = hd.GhiChuHoaDon;

                    // --- LOGIC ĐỌC HÌNH THỨC THANH TOÁN ---
                    if (!string.IsNullOrEmpty(hd.GhiChuHoaDon))
                    {
                        // Kiểm tra loại
                        if (hd.GhiChuHoaDon.Contains("Trả góp")) radTraGop.Checked = true;
                        else radTraHet.Checked = true;

                        // Kiểm tra phương thức
                        if (hd.GhiChuHoaDon.Contains("Chuyển khoản")) radChuyenKhoan.Checked = true;
                        else if (hd.GhiChuHoaDon.Contains("Quẹt thẻ")) radQuetThe.Checked = true;
                        else radTienMat.Checked = true;
                    }
                }

                // Load chi tiết hóa đơn (Đã fix lỗi ép kiểu short)
                var ct = context.HoaDon_ChiTiet.Where(r => r.HoaDonID == id).Select(r => new DanhSachHoaDon_ChiTiet
                {
                    ID = r.ID,
                    HoaDonID = r.HoaDonID,
                    SanPhamID = r.SanPhamID,
                    TenSanPham = r.SanPham.TenSanPham,
                    SoLuongBan = r.SoLuongBan,
                    DonGiaBan = r.DonGiaBan,
                    ThanhTien = r.SoLuongBan * r.DonGiaBan
                }).ToList();

                hoaDonChiTiet = new BindingList<DanhSachHoaDon_ChiTiet>(ct);
            }
            else // TRƯỜNG HỢP LẬP MỚI
            {
                this.Text = "Lập Hóa Đơn Mới";
                cboNhanVien.SelectedIndex = -1;
                cboKhachHang.SelectedIndex = -1;
                cboSanPham.SelectedIndex = -1;

                // Khởi tạo list rỗng cho hóa đơn mới
                hoaDonChiTiet = new BindingList<DanhSachHoaDon_ChiTiet>();
            }

            // Gán nguồn dữ liệu cho lưới
            dgvHoaDonChiTiet.DataSource = hoaDonChiTiet;

            // Kiểm tra quyền xóa (chỉ Admin mới thấy)
            btnXoa.Visible = Session.IsAdmin();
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

            // Refresh lại mã QR nếu đang chọn Chuyển khoản (vì tổng tiền đã thay đổi)
            if (radChuyenKhoan.Checked)
            {
                HienThiMaQR();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvHoaDonChiTiet.CurrentRow != null)
            {
                if (MessageBox.Show("Bạn có chắc chắn muốn xóa sản phẩm này khỏi hóa đơn?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    frmXacNhanMatKhau frmXacNhan = new frmXacNhanMatKhau();
                    frmXacNhan.ShowDialog();

                    if (frmXacNhan.IsThanhCong == false)
                    {
                        return;
                    }

                    try
                    {
                        var item = (DanhSachHoaDon_ChiTiet)dgvHoaDonChiTiet.CurrentRow.DataBoundItem;
                        hoaDonChiTiet.Remove(item);

                        // Refresh lại mã QR nếu đang chọn Chuyển khoản
                        if (radChuyenKhoan.Checked)
                        {
                            HienThiMaQR();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Có lỗi xảy ra khi xóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnLuuHoaDon_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra đầu vào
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
                // 2. Xác định chuỗi Hình thức thanh toán (Đã thêm trường hợp Quẹt thẻ)
                string loaiTT = radTraHet.Checked ? "Trả hết" : "Trả góp";
                string phuongThuc = "Tiền mặt";
                if (radChuyenKhoan.Checked) phuongThuc = "Chuyển khoản";
                else if (radQuetThe.Checked) phuongThuc = "Quẹt thẻ";

                string chuoiThanhToan = $"{loaiTT} - {phuongThuc}";

                HoaDon hd;
                if (id == 0) // LẬP MỚI
                {
                    hd = new HoaDon { NgayLap = DateTime.Now };
                    context.HoaDon.Add(hd);
                }
                else // SỬA
                {
                    hd = context.HoaDon.Find(id);
                    // Hoàn kho chi tiết cũ
                    var chiTietCu = context.HoaDon_ChiTiet.Where(x => x.HoaDonID == id).ToList();
                    foreach (var ct in chiTietCu)
                    {
                        var spCu = context.SanPham.Find(ct.SanPhamID);
                        if (spCu != null) spCu.SoLuong += ct.SoLuongBan;
                    }
                    context.HoaDon_ChiTiet.RemoveRange(chiTietCu);
                }

                // 3. Gán thông tin chung
                hd.NhanVienID = (int)cboNhanVien.SelectedValue;
                hd.KhachHangID = (int)cboKhachHang.SelectedValue;

                // Lưu hình thức thanh toán vào Ghi chú
                // Xóa chuỗi [Trả góp - ...] cũ đi (nếu đang sửa) để tránh bị lặp chuỗi
                string ghiChuCu = txtGhiChuHoaDon.Text;
                if (ghiChuCu.StartsWith("["))
                {
                    int indexEndBracket = ghiChuCu.IndexOf("]");
                    if (indexEndBracket != -1)
                    {
                        ghiChuCu = ghiChuCu.Substring(indexEndBracket + 1).Trim();
                    }
                }
                hd.GhiChuHoaDon = $"[{chuoiThanhToan}] {ghiChuCu}".Trim();

                context.SaveChanges(); // Lưu HD để lấy ID

                // 4. Lưu chi tiết và trừ kho
                foreach (var item in hoaDonChiTiet)
                {
                    var sp = context.SanPham.Find(item.SanPhamID);
                    if (sp != null)
                    {
                        if (sp.SoLuong < item.SoLuongBan)
                        {
                            MessageBox.Show($"Sản phẩm '{sp.TenSanPham}' không đủ kho!", "Lỗi");
                            return;
                        }
                        sp.SoLuong -= item.SoLuongBan;
                    }

                    context.HoaDon_ChiTiet.Add(new HoaDon_ChiTiet
                    {
                        HoaDonID = hd.ID,
                        SanPhamID = item.SanPhamID,
                        SoLuongBan = item.SoLuongBan,
                        DonGiaBan = item.DonGiaBan
                    });
                }

                context.SaveChanges();
                MessageBox.Show($"Lưu thành công!\nHình thức: {chuoiThanhToan}", "Thông báo");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        // ========================================================
        // CÁC HÀM XỬ LÝ MÃ QR & THANH TOÁN MỚI THÊM
        // ========================================================

        private decimal TinhTongTienHoaDon()
        {
            decimal tongTien = 0;
            foreach (var item in hoaDonChiTiet)
            {
                tongTien += item.ThanhTien;
            }
            return tongTien;
        }

        private void HienThiMaQR()
        {
            decimal tongTien = TinhTongTienHoaDon();
            if (tongTien == 0)
            {
                XoaAnhQR();
                return;
            }

            string noiDungChuyenKhoan = id == 0 ? "Thanh toan mua Tivi" : $"Thanh toan HD {id}";
            TaoMaVietQR(tongTien, noiDungChuyenKhoan);
        }

        private void TaoMaVietQR(decimal amount, string content)
        {
            // THAY ĐỔI THÔNG TIN TÀI KHOẢN NGÂN HÀNG Ở ĐÂY
            string bankId = "970436"; // Mã BIN (VD: Vietcombank = 970436)
            string accountNo = "0123456789";
            string accountName = "CUA HANG TIVI";
            string template = "compact2";

            string formattedContent = Uri.EscapeDataString(content);
            string apiUrl = $"https://img.vietqr.io/image/{bankId}-{accountNo}-{template}.png?amount={amount}&addInfo={formattedContent}&accountName={accountName}";

            try
            {
                picQRCode.LoadAsync(apiUrl);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải mã QR.\nChi tiết: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void XoaAnhQR()
        {
            if (picQRCode.Image != null)
            {
                picQRCode.Image.Dispose();
                picQRCode.Image = null;
            }
        }

        // ========================================================
        // SỰ KIỆN RADIO BUTTONS
        // ========================================================

        private void radChuyenKhoan_CheckedChanged(object sender, EventArgs e)
        {
            picQRCode.Visible = radChuyenKhoan.Checked;
            if (radChuyenKhoan.Checked)
            {
                HienThiMaQR();
            }
            else
            {
                XoaAnhQR();
            }
        }

        private void radTienMat_CheckedChanged(object sender, EventArgs e)
        {
            if (radTienMat.Checked) picQRCode.Visible = false;
        }

        private void radQuetThe_CheckedChanged(object sender, EventArgs e)
        {
            if (radQuetThe.Checked) picQRCode.Visible = false;
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnThemNhanhKhachHang_Click(object sender, EventArgs e)
        {
            frmKhachHang frm = new frmKhachHang();
            frm.ShowDialog();
            LoadDanhSachKhachHang();

            var khachHangMoiNhat = context.KhachHang.OrderByDescending(kh => kh.ID).FirstOrDefault();
            if (khachHangMoiNhat != null)
            {
                cboKhachHang.SelectedValue = khachHangMoiNhat.ID;
            }
        }
    }
}