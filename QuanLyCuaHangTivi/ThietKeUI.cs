using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms; // BẮT BUỘC THÊM DÒNG NÀY CHO REPORT VIEWER

namespace QuanLyCuaHangTivi
{
    public static class ThietKeUI
    {
        // ==========================================
        // MÀU SẮC CHUNG CHO CÁC FORM
        // ==========================================
        private static Color MauNenForm = Color.FromArgb(245, 246, 250);
        private static Color MauNutBam = Color.FromArgb(41, 128, 185);
        private static Color MauChuNut = Color.White;

        // ==========================================
        // MÀU SẮC DÀNH RIÊNG CHO MENU BÊN TRÁI (FRM MAIN)
        // ==========================================
        // Giả sử thanh menu của bạn có màu xanh đen (Dark Navy). Bạn có thể đổi mã màu này cho khớp.
        private static Color MauNenMenu = Color.FromArgb(27, 38, 59);
        private static Color MauHoverMenu = Color.FromArgb(65, 90, 119); // Màu sáng hơn khi di chuột vào
        private static Color MauActiveMenu = Color.FromArgb(41, 128, 185); // Màu khi bấm chuột (Xanh dương)

        // Hàm 1: Áp dụng giao diện chung cho mọi Form (Giữ nguyên của bạn)
        public static void ApDungGiaoDien(Form frm)
        {
            frm.BackColor = MauNenForm;
            frm.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            frm.StartPosition = FormStartPosition.CenterScreen;

            DuyetVaDinhDang(frm);
        }

        // Hàm 2: HÀM MỚI - CHỈ DÙNG CHO THANH MENU BÊN TRÁI CỦA FRM MAIN
        public static void ApDungGiaoDienMenuTrai(Panel pnlMenu)
        {
            // Đổi màu nền của cả cái Panel chứa nút
            pnlMenu.BackColor = MauNenMenu;

            foreach (Control c in pnlMenu.Controls)
            {
                if (c is Button btn)
                {
                    btn.BackColor = MauNenMenu;
                    btn.ForeColor = Color.White;
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0; // Bỏ viền

                    // Hiệu ứng Hover (Di chuột) và MouseDown (Click)
                    btn.FlatAppearance.MouseOverBackColor = MauHoverMenu;
                    btn.FlatAppearance.MouseDownBackColor = MauActiveMenu;

                    // Thiết kế chữ và kích thước
                    btn.Font = new Font("Segoe UI", 11F, FontStyle.Regular); // Chữ to hơn xíu, ko cần in đậm
                    btn.Cursor = Cursors.Hand;
                    btn.Height = 50; // Nút cao lên 50px nhìn sẽ thoáng hơn

                    // Căn chữ sang trái và đẩy lề vào 20px cho đẹp
                    btn.TextAlign = ContentAlignment.MiddleLeft;
                    btn.Padding = new Padding(20, 0, 0, 0);
                }
            }
        }

        // Hàm duyệt đệ quy (Giữ nguyên của bạn + Bổ sung ReportViewer)
        private static void DuyetVaDinhDang(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is Button btn)
                {
                    btn.BackColor = MauNutBam;
                    btn.ForeColor = MauChuNut;
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                    btn.Cursor = Cursors.Hand;
                    btn.Height = 40;
                    // Đảm bảo nút thường căn giữa
                    btn.TextAlign = ContentAlignment.MiddleCenter;
                    btn.Padding = new Padding(0);
                }
                else if (c is DataGridView dgv)
                {
                    dgv.BackgroundColor = Color.White;
                    dgv.BorderStyle = BorderStyle.None;
                    dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    dgv.ReadOnly = true;
                    dgv.AllowUserToAddRows = false;
                    dgv.RowHeadersVisible = false;

                    dgv.EnableHeadersVisualStyles = false;
                    dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
                    dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                    dgv.ColumnHeadersHeight = 40;
                    dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    dgv.GridColor = Color.LightGray;
                    dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
                    dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
                    dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
                else if (c is TextBox txt)
                {
                    txt.BorderStyle = BorderStyle.FixedSingle;
                }
                // ========================================================
                // ĐÃ THÊM: CHỈNH LẠI GIAO DIỆN CHO KHUNG REPORT VIEWER
                // ========================================================
                else if (c is ReportViewer rv)
                {
                    rv.BorderStyle = BorderStyle.None;     // Bỏ cái viền 3D thụt lùi xấu xí mặc định
                    rv.BackColor = MauNenForm;             // Đồng bộ màu nền bên ngoài khung giấy

                    // Tùy chọn: Ẩn bớt một số nút không cần thiết trên thanh công cụ để nhìn gọn gàng và "pro" hơn
                    rv.ShowBackButton = false;
                    rv.ShowStopButton = false;
                    rv.ShowDocumentMapButton = false;
                    rv.ShowFindControls = false;
                    // Giữ lại các nút quan trọng như In (Print), Xuất file (Export), Phóng to (Zoom)
                }

                if (c.HasChildren)
                {
                    DuyetVaDinhDang(c);
                }
            }
        }
    }
}