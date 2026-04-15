namespace QuanLyCuaHangTivi.Forms
{
    partial class frmThuTien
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmThuTien));
            cboPhieuTraGop = new ComboBox();
            lblConLai = new Label();
            numTienThu = new NumericUpDown();
            txtGhiChu = new TextBox();
            btnXacNhanThu = new Button();
            lblTieuDe = new Label();
            label3 = new Label();
            label1 = new Label();
            label4 = new Label();
            lblTienMoiThang = new Label();
            ((System.ComponentModel.ISupportInitialize)numTienThu).BeginInit();
            SuspendLayout();
            // 
            // cboPhieuTraGop
            // 
            cboPhieuTraGop.FormattingEnabled = true;
            cboPhieuTraGop.Location = new Point(429, 81);
            cboPhieuTraGop.Name = "cboPhieuTraGop";
            cboPhieuTraGop.Size = new Size(151, 28);
            cboPhieuTraGop.TabIndex = 0;
            cboPhieuTraGop.SelectedIndexChanged += cboPhieuTraGop_SelectedIndexChanged;
            // 
            // lblConLai
            // 
            lblConLai.AutoSize = true;
            lblConLai.Location = new Point(771, 173);
            lblConLai.Name = "lblConLai";
            lblConLai.Size = new Size(131, 20);
            lblConLai.TabIndex = 1;
            lblConLai.Text = "Số tiền còn lại : 0đ";
            // 
            // numTienThu
            // 
            numTienThu.Location = new Point(430, 140);
            numTienThu.Maximum = new decimal(new int[] { 276447232, 23283, 0, 0 });
            numTienThu.Name = "numTienThu";
            numTienThu.Size = new Size(150, 27);
            numTienThu.TabIndex = 2;
            // 
            // txtGhiChu
            // 
            txtGhiChu.Location = new Point(441, 190);
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(125, 27);
            txtGhiChu.TabIndex = 3;
            // 
            // btnXacNhanThu
            // 
            btnXacNhanThu.Location = new Point(602, 275);
            btnXacNhanThu.Name = "btnXacNhanThu";
            btnXacNhanThu.Size = new Size(113, 29);
            btnXacNhanThu.TabIndex = 4;
            btnXacNhanThu.Text = "Xác nhận thu";
            btnXacNhanThu.UseVisualStyleBackColor = true;
            btnXacNhanThu.Click += btnXacNhanThu_Click;
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDe.ForeColor = Color.FromArgb(52, 73, 94);
            lblTieuDe.Location = new Point(503, 9);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(332, 46);
            lblTieuDe.TabIndex = 5;
            lblTieuDe.Text = "QUẢN LÝ THU TIỀN";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(272, 81);
            label3.Name = "label3";
            label3.Size = new Size(98, 20);
            label3.TabIndex = 6;
            label3.Text = "Phiếu trả góp";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(285, 133);
            label1.Name = "label1";
            label1.Size = new Size(62, 20);
            label1.TabIndex = 7;
            label1.Text = "Tiền thu";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(285, 190);
            label4.Name = "label4";
            label4.Size = new Size(58, 20);
            label4.TabIndex = 8;
            label4.Text = "Ghi chú";
            // 
            // lblTienMoiThang
            // 
            lblTienMoiThang.AutoSize = true;
            lblTienMoiThang.Location = new Point(760, 98);
            lblTienMoiThang.Name = "lblTienMoiThang";
            lblTienMoiThang.Size = new Size(155, 20);
            lblTienMoiThang.TabIndex = 10;
            lblTienMoiThang.Text = "Số tiền phải đóng : 0đ";
            // 
            // frmThuTien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1326, 450);
            Controls.Add(lblTienMoiThang);
            Controls.Add(label4);
            Controls.Add(label1);
            Controls.Add(label3);
            Controls.Add(lblTieuDe);
            Controls.Add(btnXacNhanThu);
            Controls.Add(txtGhiChu);
            Controls.Add(numTienThu);
            Controls.Add(lblConLai);
            Controls.Add(cboPhieuTraGop);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "frmThuTien";
            Text = "Thu tiền ";
            Load += frmThuTien_Load;
            ((System.ComponentModel.ISupportInitialize)numTienThu).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cboPhieuTraGop;
        private Label lblConLai;
        private NumericUpDown numTienThu;
        private TextBox txtGhiChu;
        private Button btnXacNhanThu;
        private Label lblTieuDe;
        private Label label3;
        private Label label1;
        private Label label4;
        private Label lblTienMoiThang;
    }
}