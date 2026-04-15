using ClosedXML.Excel;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.EntityFrameworkCore;
using QuanLyCuaHangTivi.Data;
using QuanLyCuaHangTivi.Reports;
using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyCuaHangTivi.Forms
{
    public partial class frmHoaDon : Form
    {
        // Đã giữ đúng QLBHDbContext của bạn
        QLBHDbContext context = new QLBHDbContext();

        public frmHoaDon()
        {
            InitializeComponent();
            ThietKeUI.ApDungGiaoDien(this);
        }

        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            LoadData();
            btnXoa.Visible = Session.IsAdmin();
        }

        public void LoadData()
        {
            context = new QLBHDbContext();
            dataGridView.AutoGenerateColumns = false;

            var listHD = context.HoaDon.Select(r => new DanhSachHoaDon
            {
                ID = r.ID,
                NhanVienID = r.NhanVienID,
                HoVaTenNhanVien = r.NhanVien.HoVaTen,
                KhachHangID = r.KhachHangID,
                HoVaTenKhachHang = r.KhachHang.HoVaTen,
                NgayLap = r.NgayLap,
                GhiChuHoaDon = r.GhiChuHoaDon,
                // Ép kiểu double để tránh lỗi System.Int16
                TongTienHoaDon = r.HoaDon_ChiTiet.Sum(ct => (double)ct.SoLuongBan * ct.DonGiaBan)
            }).ToList();

            dataGridView.DataSource = listHD;

            // Định dạng cột tiền tệ
            if (dataGridView.Columns.Contains("TongTienHoaDon"))
            {
                dataGridView.Columns["TongTienHoaDon"].DefaultCellStyle.Format = "N0";
            }
        }

        private void btnLapHoaDon_Click(object sender, EventArgs e)
        {
            // Truyền 0 vào nghĩa là Lập hóa đơn MỚI
            using (frmHoaDon_ChiTiet f = new frmHoaDon_ChiTiet(0))
            {
                f.ShowDialog();
            }
            LoadData(); // Cập nhật lại lưới sau khi đóng form chi tiết
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow != null)
            {
                // Lấy ID hóa đơn đang chọn
                int id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value);

                // Mở form chi tiết và truyền ID vào để SỬA
                frmHoaDon_ChiTiet f = new frmHoaDon_ChiTiet(id);
                f.ShowDialog();
                LoadData();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn để xem/sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow != null)
            {
                if (MessageBox.Show("Bạn có chắc muốn xóa hóa đơn này cùng toàn bộ chi tiết, bảo hành, trả góp liên quan?\n\n(Số lượng sản phẩm sẽ được cộng lại vào kho)", "Cảnh báo nghiêm trọng", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    // =========================================================
                    // GỌI FORM XÁC NHẬN MẬT KHẨU ADMIN TRƯỚC KHI XÓA
                    // =========================================================
                    frmXacNhanMatKhau frmXacNhan = new frmXacNhanMatKhau();
                    frmXacNhan.ShowDialog();

                    // Nếu nhập sai mật khẩu hoặc bấm Hủy thì dừng lại
                    if (frmXacNhan.IsThanhCong == false)
                    {
                        return;
                    }

                    // =========================================================
                    // NẾU ADMIN NHẬP ĐÚNG PASS -> TIẾN HÀNH DỌN DẸP VÀ XÓA
                    // =========================================================
                    try
                    {
                        int id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value);

                        // Dùng Include để lấy Hóa Đơn kèm theo toàn bộ Chi Tiết Hóa Đơn của nó
                        var hd = context.HoaDon.Include(h => h.HoaDon_ChiTiet).FirstOrDefault(h => h.ID == id);

                        if (hd != null)
                        {
                            // 1. TRẢ LẠI KHO VÀ XÓA CHI TIẾT HÓA ĐƠN
                            var chiTietList = hd.HoaDon_ChiTiet.ToList();
                            foreach (var chiTiet in chiTietList)
                            {
                                var sanPham = context.SanPham.Find(chiTiet.SanPhamID);
                                if (sanPham != null)
                                {
                                    sanPham.SoLuong += chiTiet.SoLuongBan; // Trả lại kho
                                }
                                context.HoaDon_ChiTiet.Remove(chiTiet);
                            }

                            // 2. CÀN QUÉT DỮ LIỆU LIÊN QUAN (BẢO HÀNH, ĐỔI TRẢ, TRẢ GÓP)

                            // A. Xóa Bảo hành
                            var dsBaoHanh = context.BaoHanh.Where(b => b.HoaDonID == id).ToList();
                            if (dsBaoHanh.Any()) context.BaoHanh.RemoveRange(dsBaoHanh);

                            // B. Xóa Phiếu đổi trả cũ
                            var dsPhieuDoiTra = context.PhieuDoiTra.Where(p => p.HoaDonID == id).ToList();
                            if (dsPhieuDoiTra.Any()) context.PhieuDoiTra.RemoveRange(dsPhieuDoiTra);

                            // C. Xóa Trả Góp & Lịch sử đóng tiền
                            var dsTraGop = context.TraGop.Include(t => t.ChiTietDongTiens).Where(t => t.HoaDonID == id).ToList();
                            foreach (var tg in dsTraGop)
                            {
                                if (tg.ChiTietDongTiens != null && tg.ChiTietDongTiens.Any())
                                {
                                    context.RemoveRange(tg.ChiTietDongTiens); // Xóa lịch sử đóng tiền
                                }
                            }
                            if (dsTraGop.Any()) context.TraGop.RemoveRange(dsTraGop); // Xóa phiếu trả góp

                            // 3. XÓA CHÍNH HÓA ĐƠN ĐÓ
                            context.HoaDon.Remove(hd);

                            // 4. LƯU THAY ĐỔI
                            context.SaveChanges();

                            MessageBox.Show("Xóa hóa đơn, dọn dẹp dữ liệu liên quan và cập nhật lại kho thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadData(); // Cập nhật lại lưới
                        }
                    }
                    catch (Exception ex)
                    {
                        // Bắt lỗi hệ thống chung
                        MessageBox.Show("Có lỗi xảy ra khi xóa hóa đơn: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            // Kiểm tra TextBox rỗng
            string tuKhoa = txtTimKiem.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(tuKhoa))
            {
                LoadData(); // Nếu không nhập gì thì load lại toàn bộ danh sách
                return;
            }

            dataGridView.AutoGenerateColumns = false;

            // Truy vấn LINQ: Lọc ra các hóa đơn có tên NV hoặc tên KH chứa từ khóa
            var listHD = context.HoaDon.Where(r =>
                    r.KhachHang.HoVaTen.ToLower().Contains(tuKhoa) ||
                    r.NhanVien.HoVaTen.ToLower().Contains(tuKhoa)
                ).Select(r => new DanhSachHoaDon
                {
                    ID = r.ID,
                    NhanVienID = r.NhanVienID,
                    HoVaTenNhanVien = r.NhanVien.HoVaTen,
                    KhachHangID = r.KhachHangID,
                    HoVaTenKhachHang = r.KhachHang.HoVaTen,
                    NgayLap = r.NgayLap,
                    GhiChuHoaDon = r.GhiChuHoaDon,
                    TongTienHoaDon = r.HoaDon_ChiTiet.Sum(ct => (double)ct.SoLuongBan * ct.DonGiaBan)
                }).ToList();

            dataGridView.DataSource = listHD;

            if (listHD.Count == 0)
            {
                MessageBox.Show("Không tìm thấy hóa đơn nào phù hợp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnInHoaDon_Click(object sender, EventArgs e)
        {
            // Thêm chữ 'int' vào để khai báo biến
            int id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
            using (frmInHoaDon inHoaDon = new frmInHoaDon(id))
            {
                inHoaDon.ShowDialog();
            }
        }

        private void dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Nếu người dùng click vào cột có tên là "ChiTiet" (Cột Link "Xem chi tiết")
            if (dataGridView.Columns[e.ColumnIndex].Name == "ChiTiet")
            {
                // Lấy ID hóa đơn của dòng vừa click
                int id = Convert.ToInt32(dataGridView.Rows[e.RowIndex].Cells["ID"].Value);

                // Mở form chi tiết và truyền ID vào để xem/SỬA giống hệt nút Sửa
                frmHoaDon_ChiTiet f = new frmHoaDon_ChiTiet(id);
                f.ShowDialog();
                LoadData();
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất dữ liệu Hóa Đơn ra tập tin Excel";
            saveFileDialog.Filter = "Tập tin Excel|*.xlsx";
            saveFileDialog.FileName = "HoaDon_ChiTiet_" + DateTime.Now.ToString("dd_MM_yyyy") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // ========================================================
                    // 1. CHUẨN BỊ BẢNG 1: DANH SÁCH HÓA ĐƠN
                    // ========================================================
                    DataTable dtHoaDon = new DataTable();
                    dtHoaDon.Columns.AddRange(new DataColumn[] {
                new DataColumn("ID Hóa Đơn", typeof(int)),
                new DataColumn("ID Nhân Viên", typeof(int)),
                new DataColumn("Tên Nhân Viên", typeof(string)),
                new DataColumn("ID Khách Hàng", typeof(int)),
                new DataColumn("Tên Khách Hàng", typeof(string)),
                new DataColumn("Ngày Lập", typeof(DateTime)),
                new DataColumn("Ghi Chú", typeof(string)),
                new DataColumn("Tổng Tiền", typeof(double)) // Khớp với double? trong model của bạn
            });

                    // Lấy dữ liệu từ DB và map sang class DanhSachHoaDon
                    var dsHoaDon = context.HoaDon.Select(h => new DanhSachHoaDon
                    {
                        ID = h.ID,
                        NhanVienID = h.NhanVienID,
                        HoVaTenNhanVien = h.NhanVien.HoVaTen,
                        KhachHangID = h.KhachHangID,
                        HoVaTenKhachHang = h.KhachHang.HoVaTen,
                        NgayLap = h.NgayLap,
                        GhiChuHoaDon = h.GhiChuHoaDon,
                        // Tính tổng tiền: SoLuongBan (int) * DonGiaBan (int) -> ép sang double
                        TongTienHoaDon = h.HoaDon_ChiTiet.Sum(ct => (double)(ct.SoLuongBan * ct.DonGiaBan))
                    }).ToList();

                    // Đổ danh sách vào DataTable 1
                    foreach (var hd in dsHoaDon)
                    {
                        dtHoaDon.Rows.Add(hd.ID, hd.NhanVienID, hd.HoVaTenNhanVien, hd.KhachHangID, hd.HoVaTenKhachHang, hd.NgayLap, hd.GhiChuHoaDon ?? "", hd.TongTienHoaDon ?? 0);
                    }


                    // ========================================================
                    // 2. CHUẨN BỊ BẢNG 2: CHI TIẾT HÓA ĐƠN
                    // ========================================================
                    DataTable dtChiTiet = new DataTable();
                    dtChiTiet.Columns.AddRange(new DataColumn[] {
                new DataColumn("ID Chi Tiết", typeof(int)),
                new DataColumn("ID Hóa Đơn", typeof(int)),
                new DataColumn("ID Sản Phẩm", typeof(int)),
                new DataColumn("Tên Sản Phẩm", typeof(string)),
                new DataColumn("Số Lượng Bán", typeof(int)), // Đã đổi sang int theo model mới
                new DataColumn("Đơn Giá Bán", typeof(int)),
                new DataColumn("Thành Tiền", typeof(int)) // Thành tiền = int * int
            });

                    // Lấy dữ liệu từ DB và map sang class DanhSachHoaDon_ChiTiet
                    var dsChiTiet = context.HoaDon_ChiTiet.Select(ct => new DanhSachHoaDon_ChiTiet
                    {
                        ID = ct.ID,
                        HoaDonID = ct.HoaDonID,
                        SanPhamID = ct.SanPhamID,
                        TenSanPham = ct.SanPham.TenSanPham,
                        SoLuongBan = ct.SoLuongBan,
                        DonGiaBan = ct.DonGiaBan,
                        ThanhTien = ct.SoLuongBan * ct.DonGiaBan
                    }).ToList();

                    // Đổ danh sách vào DataTable 2
                    foreach (var ct in dsChiTiet)
                    {
                        dtChiTiet.Rows.Add(ct.ID, ct.HoaDonID, ct.SanPhamID, ct.TenSanPham, ct.SoLuongBan, ct.DonGiaBan, ct.ThanhTien);
                    }


                    // ========================================================
                    // 3. XUẤT RA EXCEL BẰNG CLOSEDXML
                    // ========================================================
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        // Thêm bảng 1 vào Sheet 1 ("HoaDon")
                        var sheet1 = wb.Worksheets.Add(dtHoaDon, "HoaDon");
                        sheet1.Columns().AdjustToContents();

                        // Thêm bảng 2 vào Sheet 2 ("ChiTietHoaDon")
                        var sheet2 = wb.Worksheets.Add(dtChiTiet, "ChiTietHoaDon");
                        sheet2.Columns().AdjustToContents();

                        wb.SaveAs(saveFileDialog.FileName);
                        MessageBox.Show("Đã xuất thành công 2 sheet ra tập tin Excel.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xuất Excel: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}