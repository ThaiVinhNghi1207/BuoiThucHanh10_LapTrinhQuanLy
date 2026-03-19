using QuanLyCuaHangTivi.Data;
using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace QuanLyCuaHangTivi.Forms
{
    public partial class frmDangNhap : Form
    {
        QLBHDbContext context = new QLBHDbContext();

        public frmDangNhap()
        {
            InitializeComponent();
            ThietKeUI.ApDungGiaoDien(this);
        }

        // =======================================================
        // KÉO FORM KHI KHÔNG CÓ VIỀN
        // =======================================================
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);

        private void frmDangNhap_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }
        // =======================================================

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string taiKhoan = txtTaiKhoan.Text.Trim();
            string matKhau = txtMatKhau.Text.Trim();

            if (string.IsNullOrEmpty(taiKhoan) || string.IsNullOrEmpty(matKhau))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var user = context.NhanVien.FirstOrDefault(nv => nv.TenDangNhap == taiKhoan && nv.MatKhau == matKhau);

                if (user != null)
                {
                    // Lấy thẳng giá trị bool (True/False) từ Database
                    bool quyen = user.QuyenHan;

                    this.Hide();

                    // =========================================================
                    // ĐÃ FIX LỖI: TRUYỀN THÊM TÊN NHÂN VIÊN VÀO FORM MAIN Ở ĐÂY
                    // =========================================================
                    frmMain frm = new frmMain(quyen, user.HoVaTen);
                    frm.ShowDialog();

                    this.Close();
                }
                else
                {
                    MessageBox.Show("Tài khoản hoặc mật khẩu không chính xác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối CSDL: " + ex.Message);
            }
        }

        private void txtMatKhau_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnDangNhap.PerformClick();
            }
        }
    }
}