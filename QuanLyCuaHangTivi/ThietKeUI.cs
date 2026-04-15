using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;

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
        // MÀU SẮC DÀNH RIÊNG CHO MENU (FRM MAIN)
        // ==========================================
        private static Color MauNenMenu = Color.FromArgb(27, 38, 59);
        private static Color MauHoverMenu = Color.FromArgb(65, 90, 119);
        private static Color MauActiveMenu = Color.FromArgb(41, 128, 185);
        private static Color MauChuTieuDe = Color.FromArgb(41, 128, 185);
        private static Color MauChuNhan = Color.FromArgb(45, 52, 54);

        // ==========================================
        // KHAI BÁO FONT DÙNG CHUNG (Tránh rò rỉ bộ nhớ)
        // ==========================================
        private static Font FontChuThuong = new Font("Segoe UI", 10F, FontStyle.Regular);
        private static Font FontTieuDe = new Font("Segoe UI", 18F, FontStyle.Bold);
        private static Font FontNutBam = new Font("Segoe UI", 10F, FontStyle.Bold);
        private static Font FontTieuDeNhom = new Font("Segoe UI", 10F, FontStyle.Bold);
        private static Font FontMenu = new Font("Segoe UI", 11F, FontStyle.Regular);

        // Hàm 1: Áp dụng giao diện chung cho mọi Form
        public static void ApDungGiaoDien(Form frm)
        {
            frm.BackColor = MauNenForm;
            frm.Font = FontChuThuong;
            frm.StartPosition = FormStartPosition.CenterScreen;

            DuyetVaDinhDang(frm);
        }

        // Hàm 2: CHỈ DÙNG CHO THANH MENU CỦA FRM MAIN
        public static void ApDungGiaoDienMenuTrai(Panel pnlMenu)
        {
            pnlMenu.BackColor = MauNenMenu;

            foreach (Control c in pnlMenu.Controls)
            {
                if (c is Button btn)
                {
                    btn.BackColor = MauNenMenu;
                    btn.ForeColor = Color.White;
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;

                    btn.FlatAppearance.MouseOverBackColor = MauHoverMenu;
                    btn.FlatAppearance.MouseDownBackColor = MauActiveMenu;

                    btn.Font = FontMenu;
                    btn.Cursor = Cursors.Hand;
                    btn.Height = 50;

                    btn.TextAlign = ContentAlignment.MiddleLeft;
                    btn.Padding = new Padding(20, 0, 0, 0);
                }
            }
        }

        // Hàm duyệt đệ quy và định dạng
        private static void DuyetVaDinhDang(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                // --- BỎ QUA NẾU LÀ CONTROL TRONG MENU ---
                if (c.Parent != null && c.Parent.Name.ToLower().Contains("menu"))
                {
                    continue;
                }

                // --- PHẦN LÀM ĐẸP GROUPBOX ---
                if (c is GroupBox grp)
                {
                    grp.Font = FontTieuDeNhom;
                    grp.ForeColor = MauChuTieuDe;
                }
                // --- PHẦN LÀM ĐẸP NÚT BẤM (Nút thường) ---
                else if (c is Button btn)
                {
                    btn.BackColor = MauNutBam;
                    btn.ForeColor = MauChuNut;
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.Font = FontNutBam;
                    btn.Cursor = Cursors.Hand;
                    btn.Height = 40;
                    btn.TextAlign = ContentAlignment.MiddleCenter;
                    btn.Padding = new Padding(0);
                }
                // --- PHẦN LÀM ĐẸP DATAGRIDVIEW ---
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
                    dgv.ColumnHeadersDefaultCellStyle.Font = FontNutBam;
                    dgv.ColumnHeadersHeight = 40;
                    dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    dgv.GridColor = Color.LightGray;
                    dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
                    dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240);
                    dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    // ========================================================
                    // TỰ ĐỘNG FORMAT CỘT TIỀN TỆ TRONG DATAGRIDVIEW
                    // ========================================================
                    foreach (DataGridViewColumn col in dgv.Columns)
                    {
                        // Kiểm tra tên cột có chứa các từ khóa về tiền/giá hay không
                        if (col.Name.Contains("Tien") || col.Name.Contains("Gia") || col.Name.Contains("TraTruoc") || col.Name.Contains("ConLai"))
                        {
                            col.DefaultCellStyle.Format = "N0"; // Thêm dấu phân cách
                            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight; // Căn phải số tiền
                        }
                    }
                }
                // --- PHẦN LÀM ĐẸP TEXTBOX ---
                else if (c is TextBox txt)
                {
                    txt.BorderStyle = BorderStyle.FixedSingle;
                    txt.Font = FontChuThuong;
                }
                // --- PHẦN LÀM ĐẸP COMBOBOX ---
                else if (c is ComboBox cmb)
                {
                    cmb.FlatStyle = FlatStyle.Flat;
                    cmb.Font = FontChuThuong;
                }
                // --- PHẦN LÀM ĐẸP DATETIMEPICKER ---
                else if (c is DateTimePicker dtp)
                {
                    dtp.Font = FontChuThuong;
                    dtp.Format = DateTimePickerFormat.Custom;
                    dtp.CustomFormat = "dd/MM/yyyy";
                }
                // --- PHẦN LÀM ĐẸP NUMERICUPDOWN (MỚI THÊM) ---
                else if (c is NumericUpDown num)
                {
                    num.BorderStyle = BorderStyle.FixedSingle;
                    num.Font = FontChuThuong;
                    num.ThousandsSeparator = true; // Tự động bật dấu chấm hàng nghìn
                }
                // --- PHẦN LÀM ĐẸP REPORT VIEWER ---
                else if (c is ReportViewer rv)
                {
                    rv.BorderStyle = BorderStyle.None;
                    rv.BackColor = MauNenForm;

                    rv.ShowBackButton = false;
                    rv.ShowStopButton = false;
                    rv.ShowDocumentMapButton = false;
                    rv.ShowFindControls = false;
                }

                // Gọi đệ quy cho các control con 
                if (c.HasChildren)
                {
                    DuyetVaDinhDang(c);
                }
            }
        }
    }
}