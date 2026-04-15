using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangTivi.Data;
using QuanLyCuaHangTivi.Reports; // Thêm thư viện này để gọi Form In
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;
using Microsoft.EntityFrameworkCore;

namespace QuanLyCuaHangTivi.Forms
{
    public partial class frmTraGop : Form
    {
        QLBHDbContext context = new QLBHDbContext();

        // Biến toàn cục để lưu lại ID của phiếu đang được chọn trên lưới (Dùng cho Sửa, Xóa, In)
        int idTraGopHienTai = 0;

        public frmTraGop()
        {
            InitializeComponent();
            ThietKeUI.ApDungGiaoDien(this);
        }

        private void frmTraGop_Load(object sender, EventArgs e)
        {
            LoadCombobox();
            CapNhatNoXauTuDong();
            LoadDuLieuTraGop();

            // Chọn mặc định số tháng
            if (cboSoThang.Items.Count > 0) cboSoThang.SelectedIndex = 1; // Mặc định 6 tháng
            btnXoa.Visible = Session.IsAdmin();
        }

        // 1. Load dữ liệu vào Combobox
        private void LoadCombobox()
        {
            // Lọc ra các hóa đơn có chữ "Trả góp" trong Ghi chú, sau đó lấy thông tin Khách Hàng của hóa đơn đó.
            // Dùng .Distinct() để loại bỏ các khách hàng bị trùng lặp (trường hợp 1 người có nhiều hóa đơn trả góp)
            var dsKhachHangTraGop = context.HoaDon
                .Where(hd => hd.GhiChuHoaDon != null && hd.GhiChuHoaDon.Contains("Trả góp"))
                .Select(hd => hd.KhachHang)
                .Distinct()
                .ToList();

            cboKhachHang.DataSource = dsKhachHangTraGop;
            cboKhachHang.DisplayMember = "HoVaTen";
            cboKhachHang.ValueMember = "ID";
            cboKhachHang.SelectedIndex = -1; // Cho Combobox trống lúc mới mở
        }
        // 2. Load danh sách đã lưu lên DataGridView
        private void LoadDuLieuTraGop()
        {
            // Refresh lại context để luôn có dữ liệu mới nhất
            context = new QLBHDbContext();

            var dsTraGop = context.TraGop
                .Select(t => new TraGop.DanhSachTraGop
                {
                    ID = t.ID,
                    TenKhachHang = t.KhachHang.HoVaTen,
                    MaHoaDon = "HD" + t.HoaDon.ID,
                    TongTien = t.TongTien.ToString("N0") + " VNĐ",
                    TraTruoc = t.TraTruoc.ToString("N0") + " VNĐ",
                    ConLai = t.ConLai.ToString("N0") + " VNĐ",
                    KyHan = t.SoThang + " Tháng",
                    LaiSuat = t.LaiSuat + " %",
                    NgayLap = t.NgayLap.ToString("dd/MM/yyyy"),
                    SoLanNhac = t.SoLanNhac, // BỔ SUNG DÒNG NÀY
                    TrangThai = t.TrangThai
                }).ToList();

            // Đổ dữ liệu vào lưới
            dgvTraGop.DataSource = dsTraGop;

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
                dgvTraGop.Columns["SoLanNhac"].HeaderText = "Lần Nhắc"; // BỔ SUNG DÒNG NÀY
                dgvTraGop.Columns["TrangThai"].HeaderText = "Trạng Thái";
            }
        }

        // --- SỰ KIỆN CLICK VÀO LƯỚI ĐỂ CHỌN PHIẾU ---
        private void dgvTraGop_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                idTraGopHienTai = Convert.ToInt32(dgvTraGop.Rows[e.RowIndex].Cells["ID"].Value);

                var tg = context.TraGop.Find(idTraGopHienTai);
                if (tg != null)
                {
                    cboKhachHang.SelectedValue = tg.KhachHangID;
                    cboHoaDon.SelectedValue = tg.HoaDonID;
                    numTongTien.Value = tg.TongTien;
                    numTraTruoc.Value = tg.TraTruoc;
                    cboSoThang.Text = tg.SoThang.ToString();
                    numLaiSuat.Value = (decimal)tg.LaiSuat;

                    btnTinhToan_Click(null, null);
                }
            }
        }

        // 3. HÀM TÍNH TOÁN TIỀN
        private void btnTinhToan_Click(object sender, EventArgs e)
        {
            int tongTien = (int)numTongTien.Value;
            int traTruoc = (int)numTraTruoc.Value;

            if (traTruoc > tongTien)
            {
                MessageBox.Show("Tiền trả trước không được lớn hơn tổng tiền!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3.1. Tính tiền còn nợ
            int conLai = tongTien - traTruoc;
            txtConLai.Text = conLai.ToString("N0") + " VNĐ";

            // ======================================================
            // TÍNH NĂNG MỚI: TỰ ĐỘNG CHỌN LÃI SUẤT THEO SỐ TIỀN NỢ
            // ======================================================
            if (conLai >= 20000000)
            {
                numLaiSuat.Value = 0; // Từ 20tr trở lên: 0%
            }
            else if (conLai >= 10000000)
            {
                numLaiSuat.Value = 1; // Từ 10tr đến dưới 20tr: 1%
            }
            else if (conLai > 0)
            {
                
                numLaiSuat.Value = 2;
            }
            // ======================================================

            // Kiểm tra tránh lỗi khi chưa chọn số tháng
            if (string.IsNullOrEmpty(cboSoThang.Text)) return;

            // 3.2. Lấy số tháng và lãi suất
            int soThang = int.Parse(cboSoThang.Text);
            double laiSuat = (double)numLaiSuat.Value;

            if (conLai <= 0)
            {
                lblKetQua.Text = "MỖI THÁNG ĐÓNG: 0 VNĐ";
                return;
            }

            // 3.3. Tính toán (Tiền gốc + Tiền lãi)
            int tienGocMoiThang = conLai / soThang;
            int tienLaiMoiThang = (int)(conLai * (laiSuat / 100));
            int tongGopMoiThang = tienGocMoiThang + tienLaiMoiThang;

            // 3.4. In ra màn hình
            lblKetQua.Text = $"MỖI THÁNG ĐÓNG: {tongGopMoiThang:N0} VNĐ";
        }

        // 4. LƯU THÊM MỚI PHIẾU TRẢ GÓP XUỐNG CSDL
        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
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

                context.TraGop.Add(tg);
                context.SaveChanges();

                MessageBox.Show("Lập phiếu trả góp thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadDuLieuTraGop();
                ResetForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 5. CẬP NHẬT (SỬA) PHIẾU TRẢ GÓP
        private void btnSua_Click(object sender, EventArgs e)
        {
            if (idTraGopHienTai == 0)
            {
                MessageBox.Show("Vui lòng chọn một phiếu trên lưới để Sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var tg = context.TraGop.Find(idTraGopHienTai);
                if (tg != null)
                {
                    tg.KhachHangID = (int)cboKhachHang.SelectedValue;
                    tg.HoaDonID = (int)cboHoaDon.SelectedValue;
                    tg.TongTien = (int)numTongTien.Value;
                    tg.TraTruoc = (int)numTraTruoc.Value;
                    tg.ConLai = tg.TongTien - tg.TraTruoc;
                    tg.SoThang = int.Parse(cboSoThang.Text);
                    tg.LaiSuat = (double)numLaiSuat.Value;

                    context.SaveChanges();
                    MessageBox.Show("Cập nhật phiếu trả góp thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadDuLieuTraGop();
                    ResetForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 6. XÓA PHIẾU TRẢ GÓP
        private void btnXoa_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem đã chọn phiếu nào chưa
            if (idTraGopHienTai == 0)
            {
                MessageBox.Show("Vui lòng chọn phiếu cần xóa trên lưới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Hỏi xác nhận cơ bản
            if (MessageBox.Show("Bạn có chắc chắn muốn xóa phiếu trả góp này?\nMọi dữ liệu liên quan đến phiếu này sẽ bị mất!", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                // =========================================================
                // 3. GỌI FORM XÁC NHẬN MẬT KHẨU ADMIN
                // =========================================================
                frmXacNhanMatKhau frmXacNhan = new frmXacNhanMatKhau();
                frmXacNhan.ShowDialog();

                // Nếu nhập sai mật khẩu hoặc bấm Hủy thì dừng lại ngay
                if (frmXacNhan.IsThanhCong == false)
                {
                    return;
                }

                // =========================================================
                // 4. NẾU ĐÚNG MẬT KHẨU -> TIẾN HÀNH XÓA TRONG TRY-CATCH
                // =========================================================
                try
                {
                    var tg = context.TraGop.Find(idTraGopHienTai);
                    if (tg != null)
                    {
                        context.TraGop.Remove(tg);
                        context.SaveChanges();

                        MessageBox.Show("Đã xóa phiếu trả góp thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // Tải lại lưới và xóa trắng các ô nhập liệu
                        LoadDuLieuTraGop();
                        ResetForm();
                    }
                }
                catch (Exception ex)
                {
                    // Trường hợp phiếu trả góp này đã có các lần đóng tiền (lịch sử đóng tiền)
                    // Nếu DB không để Cascade Delete thì sẽ báo lỗi khóa ngoại ở đây
                    MessageBox.Show("Lỗi khi xóa: Phiếu này có thể đang chứa lịch sử đóng tiền, không thể xóa trực tiếp!\n\nChi tiết: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // 7. IN PHIẾU TRẢ GÓP
        private void btnInPhieu_Click(object sender, EventArgs e)
        {
            if (idTraGopHienTai == 0)
            {
                MessageBox.Show("Vui lòng click chọn một phiếu trên lưới trước khi In!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Gọi Form In (frmInPhieuTraGop trong thư mục Reports)
            using (frmInPhieuTraGop f = new frmInPhieuTraGop(idTraGopHienTai))
            {
                f.ShowDialog();
            }
        }

        // Các sự kiện thay đổi dữ liệu (tự động tính toán lại)
        private void cboKhachHang_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboKhachHang.SelectedValue != null && cboKhachHang.SelectedValue is int khachHangId)
            {
                // Lọc hóa đơn của khách hàng đang chọn VÀ có chứa chữ "Trả góp"
                var listHoaDon = context.HoaDon
                    .Where(hd => hd.KhachHangID == khachHangId && hd.GhiChuHoaDon != null && hd.GhiChuHoaDon.Contains("Trả góp"))
                    .Select(hd => new
                    {
                        ID = hd.ID,
                        HienThi = "HD" + hd.ID + " (" + hd.NgayLap.ToString("dd/MM/yyyy") + ")"
                    }).ToList();

                cboHoaDon.DataSource = listHoaDon;
                cboHoaDon.DisplayMember = "HienThi";
                cboHoaDon.ValueMember = "ID";
                cboHoaDon.SelectedIndex = -1;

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
                if (cboHoaDon.SelectedValue != null && int.TryParse(cboHoaDon.SelectedValue.ToString(), out int hoaDonId))
                {
                    var tongTien = context.HoaDon_ChiTiet
                        .Where(ct => ct.HoaDonID == hoaDonId)
                        .Sum(ct => (double?)(ct.SoLuongBan * ct.DonGiaBan)) ?? 0;

                    numTongTien.Value = (decimal)tongTien;
                    btnTinhToan_Click(null, null);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi load tổng tiền hóa đơn: " + ex.Message, "Lỗi báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void numTraTruoc_ValueChanged(object sender, EventArgs e) { btnTinhToan_Click(null, null); }
        private void cboSoThang_SelectedIndexChanged(object sender, EventArgs e) { btnTinhToan_Click(null, null); }
        private void numLaiSuat_ValueChanged(object sender, EventArgs e) { btnTinhToan_Click(null, null); }

        // Hàm dọn dẹp Form sau khi Thêm/Sửa/Xóa xong
        private void ResetForm()
        {
            idTraGopHienTai = 0;
            cboKhachHang.SelectedIndex = -1;
            cboHoaDon.DataSource = null;
            numTongTien.Value = 0;
            numTraTruoc.Value = 0;
            txtConLai.Clear();
            lblKetQua.Text = "MỖI THÁNG ĐÓNG: 0 VNĐ";
        }


        // 11. HÀM TỰ ĐỘNG QUÉT NỢ XẤU DỰA TRÊN LỊCH SỬ ĐÓNG TIỀN
        private void CapNhatNoXauTuDong()
        {
            using (var db = new QLBHDbContext())
            {
                // Lấy các phiếu chưa hoàn tất và kèm theo (Include) lịch sử đóng tiền của chúng
                var dsTraGop = db.TraGop
                                 .Include(t => t.ChiTietDongTiens)
                                 .Where(t => t.ConLai > 0 && t.TrangThai != "Đã hoàn tất")
                                 .ToList();

                bool coThayDoi = false;

                foreach (var tg in dsTraGop)
                {
                    // 1. Tính số tháng đã trôi qua kể từ ngày mua (Làm tròn xuống)
                    int soNgayDaQua = (DateTime.Now - tg.NgayLap).Days;
                    int soThangDaQua = soNgayDaQua / 30;

                    // 2. Tính số tháng khách đã đóng tiền thực tế
                    int soThangDaDong = tg.ChiTietDongTiens != null ? tg.ChiTietDongTiens.Count : 0;

                    // 3. Tính số tháng bị trễ (Nợ)
                    int soThangTre = soThangDaQua - soThangDaDong;

                    // Nếu số tháng trễ > 0, bắt đầu tính là vi phạm
                    if (soThangTre > 0)
                    {
                        // Cập nhật số lần nhắc nhở bằng chính số tháng trễ
                        if (tg.SoLanNhac != soThangTre)
                        {
                            tg.SoLanNhac = soThangTre;
                            coThayDoi = true;
                        }

                        // Phân loại trạng thái
                        if (soThangTre >= 3 && tg.TrangThai != "Nợ xấu")
                        {
                            tg.TrangThai = "Nợ xấu";
                            coThayDoi = true;
                        }
                        else if (soThangTre > 0 && soThangTre < 3 && tg.TrangThai != "Đang nhắc nợ")
                        {
                            tg.TrangThai = "Đang nhắc nợ";
                            coThayDoi = true;
                        }
                    }
                    else
                    {
                        // Nếu khách đóng đủ hoặc đóng trước hạn, trả về trạng thái bình thường
                        if (tg.TrangThai != "Đang trả góp")
                        {
                            tg.TrangThai = "Đang trả góp";
                            tg.SoLanNhac = 0;
                            coThayDoi = true;
                        }
                    }
                }

                // Lưu toàn bộ thay đổi xuống CSDL
                if (coThayDoi)
                {
                    db.SaveChanges();
                }
            }
        }

        // 8. XUẤT EXCEL DANH SÁCH TRẢ GÓP
        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            // Kiểm tra xem DataGridView có dữ liệu không
            if (dgvTraGop.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Mở hộp thoại chọn nơi lưu file
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Excel Files (*.xlsx)|*.xlsx|All files (*.*)|*.*";
            saveFileDialog.Title = "Lưu danh sách trả góp ra Excel";
            saveFileDialog.FileName = "DanhSachTraGop_" + DateTime.Now.ToString("ddMMyyyy"); // Đặt tên file mặc định

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Khởi tạo các đối tượng Excel
                    Excel.Application excelApp = new Excel.Application();
                    excelApp.Application.Workbooks.Add(Type.Missing);
                    Excel.Workbook workbook = excelApp.Workbooks[1];
                    Excel.Worksheet worksheet = workbook.Sheets[1];
                    worksheet.Name = "DS_TraGop";

                    // 1. Xuất dòng Tiêu đề (Header) từ DataGridView sang Excel
                    for (int i = 0; i < dgvTraGop.Columns.Count; i++)
                    {
                        worksheet.Cells[1, i + 1] = dgvTraGop.Columns[i].HeaderText;
                        // Bôi đậm tiêu đề
                        worksheet.Cells[1, i + 1].Font.Bold = true;
                    }

                    // 2. Xuất nội dung các dòng dữ liệu
                    for (int i = 0; i < dgvTraGop.Rows.Count; i++)
                    {
                        for (int j = 0; j < dgvTraGop.Columns.Count; j++)
                        {
                            if (dgvTraGop.Rows[i].Cells[j].Value != null)
                            {
                                worksheet.Cells[i + 2, j + 1] = dgvTraGop.Rows[i].Cells[j].Value.ToString();
                            }
                        }
                    }

                    // Tự động căn chỉnh độ rộng cột cho đẹp
                    worksheet.Columns.AutoFit();

                    // Lưu file lại
                    workbook.SaveAs(saveFileDialog.FileName);
                    workbook.Close();
                    excelApp.Quit();

                    // Dọn dẹp bộ nhớ RAM
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(worksheet);
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(workbook);
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(excelApp);

                    MessageBox.Show("Xuất file Excel thành công!\nĐường dẫn: " + saveFileDialog.FileName,
                                    "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Có lỗi khi xuất Excel: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // 9. CHỨC NĂNG NHẮC NHỞ KHÁCH HÀNG (CẬP NHẬT TRẠNG THÁI NỢ XẤU)
        private void btnNhacNho_Click(object sender, EventArgs e)
        {
            if (idTraGopHienTai == 0)
            {
                MessageBox.Show("Vui lòng click chọn phiếu trả góp trên lưới để nhắc nhở!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var tg = context.TraGop.Find(idTraGopHienTai);
                if (tg != null)
                {
                    // Nếu đã là nợ xấu rồi thì báo cho người dùng biết
                    if (tg.TrangThai == "Nợ xấu")
                    {
                        MessageBox.Show("Khách hàng này đã nằm trong danh sách Nợ Xấu rồi!", "Lưu ý", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    // Nếu đã hoàn tất thì không nhắc nữa
                    if (tg.TrangThai == "Đã hoàn tất")
                    {
                        MessageBox.Show("Phiếu trả góp này đã hoàn tất, không cần nhắc nhở!", "Lưu ý", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    // Tăng số lần nhắc lên 1
                    tg.SoLanNhac += 1;

                    // Kiểm tra điều kiện nợ xấu
                    if (tg.SoLanNhac >= 3)
                    {
                        tg.TrangThai = "Nợ xấu";
                        MessageBox.Show($"Khách hàng đã bị nhắc nhở {tg.SoLanNhac} lần. Chuyển trạng thái sang: NỢ XẤU!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        tg.TrangThai = "Đang nhắc nợ";
                        MessageBox.Show($"Đã ghi nhận nhắc nhở! Số lần nhắc hiện tại: {tg.SoLanNhac}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    // Lưu xuống CSDL và Load lại lưới
                    context.SaveChanges();
                    LoadDuLieuTraGop();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật nhắc nhở: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 10. TỰ ĐỘNG TÔ MÀU PHÂN LOẠI TRẠNG THÁI TRẢ GÓP
        private void dgvTraGop_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // Kiểm tra xem có đang ở dòng dữ liệu hợp lệ không (tránh dòng tiêu đề)
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvTraGop.Rows[e.RowIndex];

                // Lấy giá trị của cột TrangThai
                if (row.Cells["TrangThai"].Value != null)
                {
                    string trangThai = row.Cells["TrangThai"].Value.ToString();

                    // Nếu là nợ xấu -> Tô nền ĐỎ, chữ TRẮNG
                    if (trangThai == "Nợ xấu")
                    {
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.Red;
                        row.DefaultCellStyle.ForeColor = System.Drawing.Color.White;
                    }
                    // Nếu đang nhắc nợ (nhắc 1-2 lần) -> Tô nền CAM, chữ TRẮNG
                    else if (trangThai == "Đang nhắc nợ")
                    {
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.Orange;
                        row.DefaultCellStyle.ForeColor = System.Drawing.Color.White;
                    }
                    // Các trạng thái bình thường khác -> Trả về màu mặc định
                    else
                    {
                        row.DefaultCellStyle.BackColor = System.Drawing.Color.White;
                        row.DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
                    }
                }
            }
        }

        private void btnMoFormThuTien_Click(object sender, EventArgs e)
        {
            // Mở form thu tiền lên (ShowDialog để bắt người dùng xử lý xong mới quay lại form cũ)
            frmThuTien f = new frmThuTien();
            f.ShowDialog();

            // Sau khi thu tiền xong và đóng form frmThuTien, 
            // lưới dữ liệu ở frmTraGop cần được làm mới lại ngay lập tức để thấy tiền nợ giảm xuống
            LoadDuLieuTraGop();
        }
    }
}