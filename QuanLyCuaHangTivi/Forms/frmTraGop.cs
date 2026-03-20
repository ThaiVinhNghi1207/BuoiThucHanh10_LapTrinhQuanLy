using QuanLyCuaHangTivi.Data;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyCuaHangTivi.Forms
{
    public partial class frmTraGop : Form
    {
        QLBHDbContext context = new QLBHDbContext();

        public frmTraGop()
        {
            InitializeComponent();
            ThietKeUI.ApDungGiaoDien(this);
        }

        private void frmTraGop_Load(object sender, EventArgs e)
        {
            LoadCombobox();
            LoadDuLieuTraGop();

            // Chọn mặc định số tháng
            if (cboSoThang.Items.Count > 0) cboSoThang.SelectedIndex = 1; // Mặc định 6 tháng
        }

        // 1. Load dữ liệu vào Combobox
        private void LoadCombobox()
        {
            // Chỉ load Khách Hàng ban đầu
            cboKhachHang.DataSource = context.KhachHang.ToList();
            cboKhachHang.DisplayMember = "HoVaTen";
            cboKhachHang.ValueMember = "ID";
        }

        // 2. Load danh sách đã lưu lên DataGridView
        private void LoadDuLieuTraGop()
        {
            var dsTraGop = context.TraGop
                .Select(t => new TraGop.DanhSachTraGop
                {
                    ID = t.ID,
                    TenKhachHang = t.KhachHang.HoVaTen,
                    // Xóa dòng bị lỗi đi và thay bằng dòng này:
                    MaHoaDon = "HD" + t.HoaDon.ID,
                    TongTien = t.TongTien.ToString("N0") + " VNĐ",
                    TraTruoc = t.TraTruoc.ToString("N0") + " VNĐ",
                    ConLai = t.ConLai.ToString("N0") + " VNĐ",
                    KyHan = t.SoThang + " Tháng",
                    LaiSuat = t.LaiSuat + " %",
                    NgayLap = t.NgayLap.ToString("dd/MM/yyyy"),
                    TrangThai = t.TrangThai
                }).ToList();

            // Đổ dữ liệu vào lưới (Dòng này bạn đang có sẵn)
            dgvTraGop.DataSource = dsTraGop;

            // --- DÁN ĐOẠN NÀY VÀO NGAY BÊN DƯỚI ---
            // Đổi tên tiêu đề các cột sang tiếng Việt có dấu
            if (dgvTraGop.Columns.Count > 0)
            {
                dgvTraGop.Columns["ID"].HeaderText = "Mã";
                dgvTraGop.Columns["TenKhachHang"].HeaderText = "Tên Khách Hàng";
                dgvTraGop.Columns["MaHoaDon"].HeaderText = "Mã Hóa Đơn";
                dgvTraGop.Columns["TongTien"].HeaderText = "Tổng Tiền";
                dgvTraGop.Columns["TraTruoc"].HeaderText = "Trả Trước";
                dgvTraGop.Columns["ConLai"].HeaderText = "Còn Lại";
                dgvTraGop.Columns["KyHan"].HeaderText = "Kỳ Hạn";
                dgvTraGop.Columns["LaiSuat"].HeaderText = "Lãi Suất";
                dgvTraGop.Columns["NgayLap"].HeaderText = "Ngày Lập";
                dgvTraGop.Columns["TrangThai"].HeaderText = "Trạng Thái";
            }
        }

        // 3. HÀM TÍNH TOÁN TIỀN (Quan trọng nhất)
        private void btnTinhToan_Click(object sender, EventArgs e)
        {
            // Lấy dữ liệu từ giao diện
            int tongTien = (int)numTongTien.Value;
            int traTruoc = (int)numTraTruoc.Value;

            if (traTruoc > tongTien)
            {
                MessageBox.Show("Tiền trả trước không được lớn hơn tổng tiền!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3.1. Tính tiền còn nợ
            int conLai = tongTien - traTruoc;
            txtConLai.Text = conLai.ToString("N0") + " VNĐ"; // N0 để tự thêm dấu phẩy (vd: 7,000,000)

            // 3.2. Lấy số tháng và lãi suất
            int soThang = int.Parse(cboSoThang.Text);
            double laiSuat = (double)numLaiSuat.Value;

            // 3.3. Tính toán (Tiền gốc + Tiền lãi)
            int tienGocMoiThang = conLai / soThang;
            int tienLaiMoiThang = (int)(conLai * (laiSuat / 100)); // Lãi phẳng dựa trên số nợ ban đầu

            int tongGopMoiThang = tienGocMoiThang + tienLaiMoiThang;

            // 3.4. In ra màn hình
            lblKetQua.Text = $"MỖI THÁNG ĐÓNG: {tongGopMoiThang:N0} VNĐ";
        }

        // 4. LƯU PHIẾU TRẢ GÓP XUỐNG CSDL
        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra xem đã bấm Tính toán chưa
                if (string.IsNullOrEmpty(txtConLai.Text))
                {
                    MessageBox.Show("Vui lòng bấm 'Tính Toán' trước khi lưu!", "Thông báo");
                    return;
                }

                TraGop tg = new TraGop();
                tg.KhachHangID = (int)cboKhachHang.SelectedValue;
                tg.HoaDonID = (int)cboHoaDon.SelectedValue;
                tg.TongTien = (int)numTongTien.Value;
                tg.TraTruoc = (int)numTraTruoc.Value;
                tg.ConLai = tg.TongTien - tg.TraTruoc;

                tg.SoThang = int.Parse(cboSoThang.Text);
                tg.LaiSuat = (double)numLaiSuat.Value;
                tg.NgayLap = DateTime.Now;
                tg.TrangThai = "Đang trả góp";

                // Thêm vào Database và lưu lại
                context.TraGop.Add(tg);
                context.SaveChanges();

                MessageBox.Show("Lập phiếu trả góp thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Cập nhật lại lưới
                LoadDuLieuTraGop();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cboKhachHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Kiểm tra xem đã chọn được Khách Hàng (có ID) chưa
            if (cboKhachHang.SelectedValue != null && cboKhachHang.SelectedValue is int khachHangId)
            {
                // Lấy danh sách hóa đơn CHỈ CỦA KHÁCH HÀNG ĐÓ
                var listHoaDon = context.HoaDon
                    .Where(hd => hd.KhachHangID == khachHangId)
                    .Select(hd => new
                    {
                        ID = hd.ID,
                        HienThi = "HD" + hd.ID + " (" + hd.NgayLap.ToString("dd/MM/yyyy") + ")" // Hiện thêm ngày lập cho dễ chọn
                    }).ToList();

                // Đổ dữ liệu vào ComboBox Hóa Đơn
                cboHoaDon.DataSource = listHoaDon;
                cboHoaDon.DisplayMember = "HienThi";
                cboHoaDon.ValueMember = "ID";

                // Nếu khách hàng này chưa mua gì (không có hóa đơn), thì cho Tổng tiền về 0
                if (listHoaDon.Count == 0)
                {
                    cboHoaDon.DataSource = null;
                    numTongTien.Value = 0;
                }
            }
        }

        private void cboHoaDon_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                // 1. Ép kiểu an toàn (Convert sang chuỗi rồi mới TryParse ra số)
                if (cboHoaDon.SelectedValue != null && int.TryParse(cboHoaDon.SelectedValue.ToString(), out int hoaDonId))
                {
                    // 2. Dùng (double?) để lỡ hóa đơn đó chưa có chi tiết sản phẩm nào thì trả về 0 chứ không bị lỗi
                    var tongTien = context.HoaDon_ChiTiet
                        .Where(ct => ct.HoaDonID == hoaDonId)
                        .Sum(ct => (double?)(ct.SoLuongBan * ct.DonGiaBan)) ?? 0;

                    // 3. Gán giá trị vào ô
                    numTongTien.Value = (decimal)tongTien;

                    // 4. Gọi hàm tính tiền mỗi tháng
                    btnTinhToan_Click(null, null);
                }
            }
            catch (Exception ex)
            {
                // Nếu có lỗi ngầm, nó sẽ hiện thông báo ở đây
                MessageBox.Show("Lỗi khi load tổng tiền hóa đơn: " + ex.Message, "Lỗi báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void numTraTruoc_ValueChanged(object sender, EventArgs e)
        {
            // Gọi hàm tính toán để nó tự động trừ tiền và cập nhật số tiền mỗi tháng
            btnTinhToan_Click(null, null);
        }

        private void cboSoThang_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnTinhToan_Click(null, null);
        }

        private void numLaiSuat_ValueChanged(object sender, EventArgs e)
        {
            btnTinhToan_Click(null, null);
        }
    }
}