namespace QuanLyCuaHangTivi.Reports
{
    partial class frmThongKeSanPham
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmThongKeSanPham));
            reportViewer = new Microsoft.Reporting.WinForms.ReportViewer();
            btnChuyenDoanhThu = new Button();
            SuspendLayout();
            // 
            // reportViewer
            // 
            reportViewer.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            reportViewer.Location = new Point(0, 88);
            reportViewer.Name = "reportViewer";
            reportViewer.ServerReport.BearerToken = null;
            reportViewer.Size = new Size(1440, 559);
            reportViewer.TabIndex = 0;
            // 
            // btnChuyenDoanhThu
            // 
            btnChuyenDoanhThu.Location = new Point(724, 27);
            btnChuyenDoanhThu.Name = "btnChuyenDoanhThu";
            btnChuyenDoanhThu.Size = new Size(296, 29);
            btnChuyenDoanhThu.TabIndex = 1;
            btnChuyenDoanhThu.Text = "Xem Thống Kê Doanh Thu";
            btnChuyenDoanhThu.UseVisualStyleBackColor = true;
            btnChuyenDoanhThu.Click += btnChuyenDoanhThu_Click;
            // 
            // frmThongKeSanPham
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1440, 647);
            Controls.Add(btnChuyenDoanhThu);
            Controls.Add(reportViewer);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmThongKeSanPham";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Thống kê sản phẩm";
            Load += frmThongKeSanPham_Load;
            ResumeLayout(false);
        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewer;
        private Button btnChuyenDoanhThu;
    }
}