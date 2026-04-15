using QuanLyCuaHangTivi.Data;
using System;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyCuaHangTivi.Forms
{
    public partial class frmPhieuNhap : Form
    {
        QLBHDbContext context = new QLBHDbContext();

        public frmPhieuNhap()
        {
            InitializeComponent();
            ThietKeUI.ApDungGiaoDien(this);
        }

        private void frmPhieuNhap_Load(object sender, EventArgs e)
        {
            // Load danh sách Nhà Cung Cấp
            cboNhaCungCap.DataSource = context.NhaCungCap.ToList();
            cboNhaCungCap.DisplayMember = "TenNhaCungCap";
            cboNhaCungCap.ValueMember = "ID";

            // Load danh sách Sản phẩm
            cboSanPham.DataSource = context.SanPham.ToList();
            cboSanPham.DisplayMember = "TenHienThiCbo";
            cboSanPham.ValueMember = "ID";
        }

        // =========================================================
        // CODE MỚI: XỬ LÝ KHI BẤM NÚT "THÊM SẢN PHẨM"
        // =========================================================
        private void btnThem_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem đã nhập số lượng và đơn giá chưa
            if (string.IsNullOrEmpty(txtSoLuong.Text) || string.IsNullOrEmpty(txtDonGiaNhap.Text))
            {
                MessageBox.Show("Vui lòng nhập số lượng và đơn giá!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Lấy thông tin từ các ô nhập liệu
            int spID = (int)cboSanPham.SelectedValue;
            string tenSP = cboSanPham.Text;
            int sl = Convert.ToInt32(txtSoLuong.Text);
            int donGia = Convert.ToInt32(txtDonGiaNhap.Text);

            // 2. Kiểm tra xem sản phẩm này đã có trong lưới chưa
            bool daTonTai = false;
            foreach (DataGridViewRow row in dgvChiTiet.Rows)
            {
                if (!row.IsNewRow)
                {
                    int rowSpID = Convert.ToInt32(row.Cells["colSanPhamID"].Value ?? 0);
                    if (rowSpID == spID)
                    {
                        // Nếu có rồi thì cộng dồn số lượng
                        int slCu = Convert.ToInt32(row.Cells["colSoLuong"].Value ?? 0);
                        row.Cells["colSoLuong"].Value = slCu + sl;

                        // Cập nhật lại luôn cột Thành Tiền trên lưới (nếu bạn có tạo cột này)
                        if (dgvChiTiet.Columns.Contains("colThanhTien"))
                        {
                            row.Cells["colThanhTien"].Value = (slCu + sl) * donGia;
                        }
                        daTonTai = true;
                        break;
                    }
                }
            }

            // 3. Nếu chưa có thì tạo dòng mới ném vào lưới
            if (!daTonTai)
            {
                int rowIndex = dgvChiTiet.Rows.Add(); // Tạo 1 dòng trống và lấy vị trí của nó
                DataGridViewRow newRow = dgvChiTiet.Rows[rowIndex];

                // Nhét dữ liệu vào từng cột tương ứng (BẠN NHỚ CHECK LẠI TÊN CỘT NHÉ)
                newRow.Cells["colSanPhamID"].Value = spID;
                newRow.Cells["colTenSanPham"].Value = tenSP;
                newRow.Cells["colSoLuong"].Value = sl;
                newRow.Cells["colDonGia"].Value = donGia;

                if (dgvChiTiet.Columns.Contains("colThanhTien"))
                {
                    newRow.Cells["colThanhTien"].Value = sl * donGia;
                }
            }

            // 4. Cập nhật lại tổng tiền ở Label
            TinhTongTien();
        }

        // =========================================================
        // CÁC HÀM CŨ BẠN ĐÃ VIẾT (Giữ nguyên)
        // =========================================================

        private void TinhTongTien()
        {
            int tong = 0;
            foreach (DataGridViewRow row in dgvChiTiet.Rows)
            {
                if (!row.IsNewRow)
                {
                    int soLuong = Convert.ToInt32(row.Cells["colSoLuong"].Value ?? 0);
                    int donGia = Convert.ToInt32(row.Cells["colDonGia"].Value ?? 0);
                    tong += (soLuong * donGia);

                    // Sẵn tiện update luôn cột thành tiền nếu người dùng sửa tay trên lưới
                    if (dgvChiTiet.Columns.Contains("colThanhTien"))
                    {
                        row.Cells["colThanhTien"].Value = soLuong * donGia;
                    }
                }
            }
            lblTongTien.Text = "Tổng tiền: " + tong.ToString("N0") + " VNĐ";
        }

        private void dgvChiTiet_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            TinhTongTien();
        }

        private void btnLuuPhieuNhap_Click(object sender, EventArgs e)
        {
            if (dgvChiTiet.Rows.Count == 0 || (dgvChiTiet.Rows.Count == 1 && dgvChiTiet.Rows[0].IsNewRow))
            {
                MessageBox.Show("Phiếu nhập chưa có sản phẩm nào!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                PhieuNhap pn = new PhieuNhap();
                pn.NhaCungCapID = (int)cboNhaCungCap.SelectedValue;

                // Lưu ý: NhanVienID hiện tại bạn đang gán cứng là 1. 
                // Nếu sau này có chức năng đăng nhập, nhớ thay bằng ID của nhân viên đang login nhé!
                pn.NhanVienID = 1;

                pn.NgayNhap = dtpNgayNhap.Value;
                pn.GhiChu = txtGhiChu.Text;

                int tongTienPhieu = 0;

                foreach (DataGridViewRow row in dgvChiTiet.Rows)
                {
                    if (row.IsNewRow) continue;

                    int spID = Convert.ToInt32(row.Cells["colSanPhamID"].Value ?? 0);
                    int soLuong = Convert.ToInt32(row.Cells["colSoLuong"].Value ?? 0);
                    int donGiaNhap = Convert.ToInt32(row.Cells["colDonGia"].Value ?? 0);

                    if (spID == 0 || soLuong == 0) continue;

                    // 1. Thêm chi tiết vào phiếu nhập
                    pn.PhieuNhap_ChiTiet.Add(new PhieuNhap_ChiTiet
                    {
                        SanPhamID = spID,
                        SoLuong = soLuong,
                        DonGiaNhap = donGiaNhap
                    });

                    // =========================================================
                    // 2. LOGIC MỚI: TĂNG SỐ LƯỢNG TỒN KHO CỦA SẢN PHẨM
                    // =========================================================
                    var sp = context.SanPham.Find(spID);
                    if (sp != null)
                    {
                        sp.SoLuong += soLuong; // Cộng thêm số lượng nhập vào kho
                    }

                    // 3. Cộng dồn tổng tiền phiếu
                    tongTienPhieu += (soLuong * donGiaNhap);
                }

                pn.TongTien = tongTienPhieu;

                // Thêm phiếu nhập vào context
                context.PhieuNhap.Add(pn);

                // Lưu toàn bộ (Phiếu Nhập + Chi Tiết + Cập nhật Kho) vào Database cùng 1 lúc
                context.SaveChanges();

                MessageBox.Show("Lưu phiếu nhập và cập nhật kho thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Đóng form nhập sau khi lưu thành công (form Danh Sách sẽ tự động reload nhờ code cũ của bạn)
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXemDanhSach_Click(object sender, EventArgs e)
        {
            // Mở form Danh sách lên
            frmDanhSachPhieuNhap frmDanhSach = new frmDanhSachPhieuNhap();
            frmDanhSach.ShowDialog(); // Dùng ShowDialog để nó hiện lên trên cùng
        }
    }
}