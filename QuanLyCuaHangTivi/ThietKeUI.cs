using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLyCuaHangTivi // LƯU Ý: Đổi lại namespace cho khớp với dự án của bạn
{
    public static class ThietKeUI
    {
        // Màu sắc chủ đạo (Bạn có thể đổi mã màu RGB tùy thích)
        private static Color MauNenForm = Color.FromArgb(245, 246, 250); // Xám nhạt
        private static Color MauNutBam = Color.FromArgb(41, 128, 185);   // Xanh dương nhạt
        private static Color MauChuNut = Color.White;

        // Hàm chính: Nhận vào một Form và tự động làm đẹp mọi thứ bên trong
        public static void ApDungGiaoDien(Form frm)
        {
            // 1. Chỉnh màu nền và font chữ chung cho cả Form
            frm.BackColor = MauNenForm;
            frm.Font = new Font("Segoe UI", 10F, FontStyle.Regular); // Font chữ hiện đại của Windows
            frm.StartPosition = FormStartPosition.CenterScreen; // Luôn mở form ở giữa màn hình

            // 2. Gọi hàm quét đệ quy để định dạng từng thành phần
            DuyetVaDinhDang(frm);
        }

        // Hàm quét đệ quy (Tự động tìm vào tận các Panel, GroupBox để đổi màu)
        private static void DuyetVaDinhDang(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                // Nếu là Nút bấm (Button)
                if (c is Button btn)
                {
                    btn.BackColor = MauNutBam;
                    btn.ForeColor = MauChuNut;
                    btn.FlatStyle = FlatStyle.Flat; // Bỏ viền 3D cũ kỹ
                    btn.FlatAppearance.BorderSize = 0;
                    btn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                    btn.Cursor = Cursors.Hand; // Đổi con trỏ chuột thành hình bàn tay khi rà vào
                    btn.Height = 40; // Nút to ra một chút cho dễ bấm
                }
                // Nếu là Bảng dữ liệu (DataGridView)
                else if (c is DataGridView dgv)
                {
                    dgv.BackgroundColor = Color.White;
                    dgv.BorderStyle = BorderStyle.None;
                    dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                    dgv.ReadOnly = true;
                    dgv.AllowUserToAddRows = false;
                    dgv.RowHeadersVisible = false;

                    // Header của bảng (Tiêu đề cột)
                    dgv.EnableHeadersVisualStyles = false;
                    dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94); // Xám đậm
                    dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                    dgv.ColumnHeadersHeight = 40;

                    // Dòng kẻ và màu dòng chẵn lẻ
                    dgv.GridColor = Color.LightGray;
                    dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
                    dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
                }
                // Nếu là Ô nhập liệu (TextBox)
                else if (c is TextBox txt)
                {
                    txt.BorderStyle = BorderStyle.FixedSingle;
                }

                // Nếu Control này có chứa các Control con khác (Panel, GroupBox...) thì quét tiếp vào trong
                if (c.HasChildren)
                {
                    DuyetVaDinhDang(c);
                }
            }
        }
    }
}