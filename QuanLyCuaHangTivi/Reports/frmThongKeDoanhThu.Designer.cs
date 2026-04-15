namespace QuanLyCuaHangTivi.Reports
{
    partial class frmThongKeDoanhThu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmThongKeDoanhThu));
            dtpTuNgay = new DateTimePicker();
            dtpDenNgay = new DateTimePicker();
            label1 = new Label();
            label2 = new Label();
            btnXemBaoCao = new Button();
            reportViewerDoanhThu = new Microsoft.Reporting.WinForms.ReportViewer();
            btnChuyenSanPham = new Button();
            SuspendLayout();
            // 
            // dtpTuNgay
            // 
            dtpTuNgay.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dtpTuNgay.Location = new Point(217, 38);
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.Size = new Size(383, 27);
            dtpTuNgay.TabIndex = 0;
            // 
            // dtpDenNgay
            // 
            dtpDenNgay.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dtpDenNgay.Location = new Point(217, 134);
            dtpDenNgay.Name = "dtpDenNgay";
            dtpDenNgay.Size = new Size(383, 27);
            dtpDenNgay.TabIndex = 1;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Location = new Point(93, 45);
            label1.Name = "label1";
            label1.Size = new Size(62, 20);
            label1.TabIndex = 2;
            label1.Text = "Từ ngày";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Location = new Point(93, 141);
            label2.Name = "label2";
            label2.Size = new Size(72, 20);
            label2.TabIndex = 3;
            label2.Text = "Đến ngày";
            // 
            // btnXemBaoCao
            // 
            btnXemBaoCao.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnXemBaoCao.Location = new Point(661, 83);
            btnXemBaoCao.Name = "btnXemBaoCao";
            btnXemBaoCao.Size = new Size(277, 29);
            btnXemBaoCao.TabIndex = 4;
            btnXemBaoCao.Text = "Xem doanh thu";
            btnXemBaoCao.UseVisualStyleBackColor = true;
            btnXemBaoCao.Click += btnXemBaoCao_Click_1;
            // 
            // reportViewerDoanhThu
            // 
            reportViewerDoanhThu.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            reportViewerDoanhThu.Location = new Point(12, 226);
            reportViewerDoanhThu.Name = "reportViewerDoanhThu";
            reportViewerDoanhThu.ServerReport.BearerToken = null;
            reportViewerDoanhThu.Size = new Size(1402, 462);
            reportViewerDoanhThu.TabIndex = 5;
            // 
            // btnChuyenSanPham
            // 
            btnChuyenSanPham.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnChuyenSanPham.Location = new Point(1025, 83);
            btnChuyenSanPham.Name = "btnChuyenSanPham";
            btnChuyenSanPham.Size = new Size(277, 29);
            btnChuyenSanPham.TabIndex = 6;
            btnChuyenSanPham.Text = "Xem thống kê sản phẩm kho";
            btnChuyenSanPham.UseVisualStyleBackColor = true;
            btnChuyenSanPham.Click += btnChuyenSanPham_Click;
            // 
            // frmThongKeDoanhThu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1492, 696);
            Controls.Add(btnChuyenSanPham);
            Controls.Add(reportViewerDoanhThu);
            Controls.Add(btnXemBaoCao);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dtpDenNgay);
            Controls.Add(dtpTuNgay);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmThongKeDoanhThu";
            Text = "Thống kê doanh thu";
            Load += frmThongKeDoanhThu_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DateTimePicker dtpTuNgay;
        private DateTimePicker dtpDenNgay;
        private Label label1;
        private Label label2;
        private Button btnXemBaoCao;
        private Microsoft.Reporting.WinForms.ReportViewer reportViewerDoanhThu;
        private Button btnChuyenSanPham;
    }
}