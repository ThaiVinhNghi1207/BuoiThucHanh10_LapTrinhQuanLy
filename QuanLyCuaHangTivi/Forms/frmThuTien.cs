using QuanLyCuaHangTivi.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace QuanLyCuaHangTivi.Forms
{
    public partial class frmThuTien : Form
    {
        QLBHDbContext db = new QLBHDbContext();

        public frmThuTien()
        {
            InitializeComponent();
            ThietKeUI.ApDungGiaoDien(this);

        }

        private void frmThuTien_Load(object sender, EventArgs e)
        {
            LoadDanhSachKhachNo();
        }

        // 1. LẤY DANH SÁCH KHÁCH ĐANG CÒN NỢ
        private void LoadDanhSachKhachNo()
        {
            // Chỉ lấy những phiếu có tiền Còn Lại > 0
            var dsNo = db.TraGop
                         .Where(t => t.ConLai > 0)
                         .Select(t => new
                         {
                             ID = t.ID,
                             // Hiển thị: Tên Khách Hàng - Hóa Đơn (Mã ID)
                             HienThi = t.KhachHang.HoVaTen + " - HD" + t.HoaDonID
                         }).ToList();

            cboPhieuTraGop.DataSource = dsNo;
            cboPhieuTraGop.DisplayMember = "HienThi";
            cboPhieuTraGop.ValueMember = "ID";
            cboPhieuTraGop.SelectedIndex = -1; // Để trống lúc mới mở
        }

        // 2. KHI CHỌN KHÁCH HÀNG -> HIỂN THỊ TIỀN CÒN NỢ VÀ TÍNH TIỀN CẦN THU
        // 2. KHI CHỌN KHÁCH HÀNG -> HIỂN THỊ TIỀN CÒN NỢ VÀ TÍNH TIỀN CẦN THU
        private void cboPhieuTraGop_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboPhieuTraGop.SelectedValue != null && cboPhieuTraGop.SelectedValue is int traGopId)
            {
                var tg = db.TraGop.Find(traGopId);
                if (tg != null)
                {
                    lblConLai.Text = $"Đang nợ: {tg.ConLai:N0} VNĐ";

                    // ====================================================
                    // TÍNH TOÁN TIỀN PHẢI ĐÓNG THÁNG NÀY (CÓ TRỪ TIỀN DƯ)
                    // ====================================================

                    // 1. Tính mức đóng cố định hàng tháng dựa trên tổng nợ BAN ĐẦU
                    int tongNoBanDau = tg.TongTien - tg.TraTruoc;
                    int tienGocMoiThang = tongNoBanDau / tg.SoThang;
                    int tienLaiMoiThang = (int)(tongNoBanDau * (tg.LaiSuat / 100));
                    int tongGopMoiThang = tienGocMoiThang + tienLaiMoiThang;

                    // 2. Trừ đi tiền đã đóng dư từ tháng trước
                    int tienCanThuThangNay = tongGopMoiThang - tg.TienDu;

                    // Nếu tiền dư nhiều hơn cả tiền phải đóng tháng này -> số cần thu là 0
                    if (tienCanThuThangNay < 0)
                    {
                        tienCanThuThangNay = 0;
                    }

                    // Đề phòng trường hợp tháng cuối cùng, số tiền cần thu lớn hơn tổng nợ thực tế
                    if (tienCanThuThangNay > tg.ConLai)
                    {
                        tienCanThuThangNay = tg.ConLai;
                    }

                    // MỚI THÊM: Hiển thị dòng chữ báo số tiền cần đóng lên Label
                    if (tg.TienDu > 0)
                    {
                        // Nếu khách có tiền dư, báo rõ số tiền gốc và số tiền sau khi đã trừ dư
                        lblTienMoiThang.Text = $"Góp mỗi tháng: {tongGopMoiThang:N0} VNĐ\n(Đã trừ {tg.TienDu:N0} VNĐ tiền dư, tháng này chỉ cần đóng: {tienCanThuThangNay:N0} VNĐ)";
                    }
                    else
                    {
                        // Nếu không có tiền dư thì báo bình thường
                        lblTienMoiThang.Text = $"Cần đóng tháng này: {tienCanThuThangNay:N0} VNĐ";
                    }

                    // Gợi ý luôn số tiền lên ô nhập tiền
                    numTienThu.Value = tienCanThuThangNay;
                    // ====================================================
                }
            }
        }

        // 3. XÁC NHẬN THU TIỀN
        private void btnXacNhanThu_Click(object sender, EventArgs e)
        {
            if (cboPhieuTraGop.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần thu tiền!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int traGopId = (int)cboPhieuTraGop.SelectedValue;
            int tienThu = (int)numTienThu.Value;

            if (tienThu <= 0)
            {
                MessageBox.Show("Số tiền thu phải lớn hơn 0!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var tg = db.TraGop.Find(traGopId);
                if (tg == null) return;

                if (tienThu > tg.ConLai)
                {
                    MessageBox.Show($"Khách chỉ còn nợ {tg.ConLai:N0} VNĐ. Không thể thu nhiều hơn!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // ====================================================
                // TÍNH LẠI MỐC TIỀN CẦN THU ĐỂ XÁC ĐỊNH TIỀN DƯ THÁNG NÀY
                // ====================================================
                int tongNoBanDau = tg.TongTien - tg.TraTruoc;
                int tienGocMoiThang = tongNoBanDau / tg.SoThang;
                int tienLaiMoiThang = (int)(tongNoBanDau * (tg.LaiSuat / 100));
                int tongGopMoiThang = tienGocMoiThang + tienLaiMoiThang;
                int tienCanThuThangNay = tongGopMoiThang - tg.TienDu;

                if (tienCanThuThangNay < 0) tienCanThuThangNay = 0;
                if (tienCanThuThangNay > tg.ConLai) tienCanThuThangNay = tg.ConLai;

                // Nếu khách đóng dư so với mốc yêu cầu -> Lưu lại phần dư cho tháng sau
                if (tienThu > tienCanThuThangNay)
                {
                    tg.TienDu = tienThu - tienCanThuThangNay;
                }
                else
                {
                    // Đóng vừa đủ hoặc đóng thiếu -> Không có tiền dư
                    tg.TienDu = 0;
                }
                // ====================================================

                // 3.1. Thêm lịch sử đóng tiền vào bảng ChiTietDongTien
                ChiTietDongTien ct = new ChiTietDongTien();
                ct.TraGopID = tg.ID;
                ct.NgayDong = DateTime.Now;
                ct.SoTienDong = tienThu;
                ct.GhiChu = txtGhiChu.Text;
                db.ChiTietDongTien.Add(ct);

                // 3.2. Cập nhật lại số tiền Còn Lại cho phiếu Trả Góp gốc
                tg.ConLai -= tienThu;

                // 3.3. Nếu khách đóng hết tiền -> Tự động đổi trạng thái
                if (tg.ConLai == 0)
                {
                    tg.TrangThai = "Đã hoàn tất";
                    tg.SoLanNhac = 0; // Xóa nợ xấu luôn (nếu có)
                    tg.TienDu = 0;    // Hết nợ thì tiền dư cũng trả về 0
                    MessageBox.Show("Khách hàng đã thanh toán xong toàn bộ hợp đồng trả góp!", "Chúc mừng", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    // Nếu khách đóng bình thường thì đưa về trạng thái Đang trả góp
                    tg.TrangThai = "Đang trả góp";
                    tg.SoLanNhac = 0; // Reset số lần nhắc nhở
                }

                db.SaveChanges();

                MessageBox.Show($"Thu tiền thành công!\nSố tiền: {tienThu:N0} VNĐ", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Đóng form hoặc reset lại dữ liệu
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}