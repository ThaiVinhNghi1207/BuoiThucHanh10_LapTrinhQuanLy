namespace QuanLyCuaHangTivi.Forms
{
    partial class frmDoiTra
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
            groupBox1 = new GroupBox();
            label2 = new Label();
            dgvChiTietHoaDon = new DataGridView();
            cboHoaDon = new ComboBox();
            label1 = new Label();
            groupBox2 = new GroupBox();
            radDoiHang = new RadioButton();
            radTraHang = new RadioButton();
            groupBox3 = new GroupBox();
            label4 = new Label();
            numSoLuong = new NumericUpDown();
            label3 = new Label();
            cboSanPhamMoi = new ComboBox();
            groupBox4 = new GroupBox();
            btnXacNhan = new Button();
            lblTienChenhLech = new Label();
            label5 = new Label();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTietHoaDon).BeginInit();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).BeginInit();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(dgvChiTietHoaDon);
            groupBox1.Controls.Add(cboHoaDon);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(34, 144);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(659, 326);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin khách hàng";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 93);
            label2.Name = "label2";
            label2.Size = new Size(129, 20);
            label2.TabIndex = 4;
            label2.Text = "Sản phẩm đã mua";
            // 
            // dgvChiTietHoaDon
            // 
            dgvChiTietHoaDon.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvChiTietHoaDon.Location = new Point(0, 142);
            dgvChiTietHoaDon.Name = "dgvChiTietHoaDon";
            dgvChiTietHoaDon.RowHeadersWidth = 51;
            dgvChiTietHoaDon.Size = new Size(655, 178);
            dgvChiTietHoaDon.TabIndex = 3;
            dgvChiTietHoaDon.CellContentClick += dgvChiTietHoaDon_CellClick;
            // 
            // cboHoaDon
            // 
            cboHoaDon.FormattingEnabled = true;
            cboHoaDon.Location = new Point(206, 35);
            cboHoaDon.Name = "cboHoaDon";
            cboHoaDon.Size = new Size(151, 28);
            cboHoaDon.TabIndex = 2;
            cboHoaDon.SelectedIndexChanged += cboHoaDon_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(45, 38);
            label1.Name = "label1";
            label1.Size = new Size(89, 20);
            label1.TabIndex = 1;
            label1.Text = "Mã hoá đơn";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(radDoiHang);
            groupBox2.Controls.Add(radTraHang);
            groupBox2.Location = new Point(741, 144);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(223, 148);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Nghiệp vụ";
            // 
            // radDoiHang
            // 
            radDoiHang.AutoSize = true;
            radDoiHang.Location = new Point(75, 91);
            radDoiHang.Name = "radDoiHang";
            radDoiHang.Size = new Size(91, 24);
            radDoiHang.TabIndex = 1;
            radDoiHang.TabStop = true;
            radDoiHang.Text = "Đổi hàng";
            radDoiHang.UseVisualStyleBackColor = true;
            radDoiHang.CheckedChanged += radDoiHang_CheckedChanged;
            // 
            // radTraHang
            // 
            radTraHang.AutoSize = true;
            radTraHang.Location = new Point(75, 39);
            radTraHang.Name = "radTraHang";
            radTraHang.Size = new Size(87, 24);
            radTraHang.TabIndex = 0;
            radTraHang.TabStop = true;
            radTraHang.Text = "Trả hàng";
            radTraHang.UseVisualStyleBackColor = true;
            radTraHang.CheckedChanged += radTraHang_CheckedChanged;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(label4);
            groupBox3.Controls.Add(numSoLuong);
            groupBox3.Controls.Add(label3);
            groupBox3.Controls.Add(cboSanPhamMoi);
            groupBox3.Location = new Point(1097, 144);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(369, 148);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Thông tin đổi";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(36, 99);
            label4.Name = "label4";
            label4.Size = new Size(69, 20);
            label4.TabIndex = 7;
            label4.Text = "Số lượng";
            // 
            // numSoLuong
            // 
            numSoLuong.Location = new Point(194, 97);
            numSoLuong.Name = "numSoLuong";
            numSoLuong.Size = new Size(150, 27);
            numSoLuong.TabIndex = 6;
            numSoLuong.ValueChanged += numSoLuong_ValueChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(36, 43);
            label3.Name = "label3";
            label3.Size = new Size(75, 20);
            label3.TabIndex = 5;
            label3.Text = "Sản phẩm";
            // 
            // cboSanPhamMoi
            // 
            cboSanPhamMoi.FormattingEnabled = true;
            cboSanPhamMoi.Location = new Point(194, 39);
            cboSanPhamMoi.Name = "cboSanPhamMoi";
            cboSanPhamMoi.Size = new Size(151, 28);
            cboSanPhamMoi.TabIndex = 5;
            cboSanPhamMoi.SelectedIndexChanged += cboSanPhamMoi_SelectedIndexChanged;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(btnXacNhan);
            groupBox4.Controls.Add(lblTienChenhLech);
            groupBox4.Location = new Point(741, 322);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(725, 148);
            groupBox4.TabIndex = 2;
            groupBox4.TabStop = false;
            groupBox4.Text = "Tổng kết";
            // 
            // btnXacNhan
            // 
            btnXacNhan.Location = new Point(314, 99);
            btnXacNhan.Name = "btnXacNhan";
            btnXacNhan.Size = new Size(94, 29);
            btnXacNhan.TabIndex = 1;
            btnXacNhan.Text = "Xác nhận";
            btnXacNhan.UseVisualStyleBackColor = true;
            btnXacNhan.Click += btnXacNhan_Click;
            // 
            // lblTienChenhLech
            // 
            lblTienChenhLech.AutoSize = true;
            lblTienChenhLech.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTienChenhLech.Location = new Point(75, 39);
            lblTienChenhLech.Name = "lblTienChenhLech";
            lblTienChenhLech.Size = new Size(219, 31);
            lblTienChenhLech.TabIndex = 0;
            lblTienChenhLech.Text = "Số tiền cần bù/thối :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.FromArgb(52, 73, 94);
            label5.Location = new Point(649, 23);
            label5.Name = "label5";
            label5.Size = new Size(439, 46);
            label5.TabIndex = 5;
            label5.Text = "DỊCH VỤ ĐỔI - TRẢ HÀNG";
            // 
            // frmDoiTra
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1479, 587);
            Controls.Add(label5);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "frmDoiTra";
            Text = "frmDoiTra";
            Load += frmDoiTra_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTietHoaDon).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).EndInit();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private DataGridView dgvChiTietHoaDon;
        private ComboBox cboHoaDon;
        private Label label1;
        private GroupBox groupBox2;
        private Label label2;
        private RadioButton radDoiHang;
        private RadioButton radTraHang;
        private GroupBox groupBox3;
        private Label label4;
        private NumericUpDown numSoLuong;
        private Label label3;
        private ComboBox cboSanPhamMoi;
        private GroupBox groupBox4;
        private Button btnXacNhan;
        private Label lblTienChenhLech;
        private Label label5;
    }
}