namespace QuanLyCuaHangTivi.Forms
{
    partial class frmTraGop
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
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            numTraTruoc = new NumericUpDown();
            label1 = new Label();
            numTongTien = new NumericUpDown();
            cboHoaDon = new ComboBox();
            cboKhachHang = new ComboBox();
            groupBox2 = new GroupBox();
            lblKetQua = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            numLaiSuat = new NumericUpDown();
            cboSoThang = new ComboBox();
            txtConLai = new TextBox();
            groupBox3 = new GroupBox();
            dgvTraGop = new DataGridView();
            btnTinhToan = new Button();
            btnLuu = new Button();
            lblTieuDe = new Label();
            btnInPhieu = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnXuatExcel = new Button();
            btnNhacNho = new Button();
            btnMoFormThuTien = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numTraTruoc).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numTongTien).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numLaiSuat).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTraGop).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(numTraTruoc);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(numTongTien);
            groupBox1.Controls.Add(cboHoaDon);
            groupBox1.Controls.Add(cboKhachHang);
            groupBox1.Location = new Point(12, 76);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(660, 225);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Nhập dữ liệu";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(99, 186);
            label4.Name = "label4";
            label4.Size = new Size(68, 20);
            label4.TabIndex = 5;
            label4.Text = "Trả trước";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(99, 140);
            label3.Name = "label3";
            label3.Size = new Size(72, 20);
            label3.TabIndex = 4;
            label3.Text = "Tổng tiền";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(99, 91);
            label2.Name = "label2";
            label2.Size = new Size(67, 20);
            label2.TabIndex = 2;
            label2.Text = "Hoá đơn";
            // 
            // numTraTruoc
            // 
            numTraTruoc.Location = new Point(287, 184);
            numTraTruoc.Maximum = new decimal(new int[] { 1215752192, 23, 0, 0 });
            numTraTruoc.Name = "numTraTruoc";
            numTraTruoc.Size = new Size(215, 27);
            numTraTruoc.TabIndex = 3;
            numTraTruoc.ValueChanged += numTraTruoc_ValueChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(99, 43);
            label1.Name = "label1";
            label1.Size = new Size(86, 20);
            label1.TabIndex = 1;
            label1.Text = "Khách hàng";
            // 
            // numTongTien
            // 
            numTongTien.Location = new Point(287, 138);
            numTongTien.Maximum = new decimal(new int[] { 1215752192, 23, 0, 0 });
            numTongTien.Name = "numTongTien";
            numTongTien.ReadOnly = true;
            numTongTien.Size = new Size(215, 27);
            numTongTien.TabIndex = 2;
            numTongTien.ValueChanged += cboHoaDon_SelectedIndexChanged;
            // 
            // cboHoaDon
            // 
            cboHoaDon.FormattingEnabled = true;
            cboHoaDon.Location = new Point(287, 88);
            cboHoaDon.Name = "cboHoaDon";
            cboHoaDon.Size = new Size(215, 28);
            cboHoaDon.TabIndex = 1;
            cboHoaDon.SelectedIndexChanged += cboHoaDon_SelectedIndexChanged;
            // 
            // cboKhachHang
            // 
            cboKhachHang.FormattingEnabled = true;
            cboKhachHang.Location = new Point(287, 40);
            cboKhachHang.Name = "cboKhachHang";
            cboKhachHang.Size = new Size(215, 28);
            cboKhachHang.TabIndex = 0;
            cboKhachHang.SelectedIndexChanged += cboKhachHang_SelectedIndexChanged;
            // 
            // groupBox2
            // 
            groupBox2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            groupBox2.Controls.Add(lblKetQua);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(numLaiSuat);
            groupBox2.Controls.Add(cboSoThang);
            groupBox2.Controls.Add(txtConLai);
            groupBox2.Location = new Point(716, 76);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(589, 225);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Kì hạn và lãi suất";
            // 
            // lblKetQua
            // 
            lblKetQua.AutoSize = true;
            lblKetQua.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblKetQua.ForeColor = Color.Red;
            lblKetQua.Location = new Point(149, 177);
            lblKetQua.Name = "lblKetQua";
            lblKetQua.Size = new Size(403, 31);
            lblKetQua.TabIndex = 10;
            lblKetQua.Text = "Số tiền phải đóng mỗi tháng: 0 VNĐ";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(149, 140);
            label7.Name = "label7";
            label7.Size = new Size(59, 20);
            label7.TabIndex = 9;
            label7.Text = "Lãi suất";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(149, 91);
            label6.Name = "label6";
            label6.Size = new Size(90, 20);
            label6.TabIndex = 8;
            label6.Text = "Số tháng trả";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(149, 43);
            label5.Name = "label5";
            label5.Size = new Size(103, 20);
            label5.TabIndex = 7;
            label5.Text = "Số tiền còn lại";
            // 
            // numLaiSuat
            // 
            numLaiSuat.DecimalPlaces = 1;
            numLaiSuat.Location = new Point(333, 138);
            numLaiSuat.Name = "numLaiSuat";
            numLaiSuat.ReadOnly = true;
            numLaiSuat.Size = new Size(166, 27);
            numLaiSuat.TabIndex = 6;
            numLaiSuat.ValueChanged += numLaiSuat_ValueChanged;
            // 
            // cboSoThang
            // 
            cboSoThang.FormattingEnabled = true;
            cboSoThang.Items.AddRange(new object[] { "3", "6", "9", "12", "18", "24" });
            cboSoThang.Location = new Point(333, 88);
            cboSoThang.Name = "cboSoThang";
            cboSoThang.Size = new Size(166, 28);
            cboSoThang.TabIndex = 6;
            cboSoThang.SelectedIndexChanged += cboSoThang_SelectedIndexChanged;
            // 
            // txtConLai
            // 
            txtConLai.Location = new Point(333, 40);
            txtConLai.Name = "txtConLai";
            txtConLai.Size = new Size(166, 27);
            txtConLai.TabIndex = 0;
            // 
            // groupBox3
            // 
            groupBox3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox3.Controls.Add(dgvTraGop);
            groupBox3.Location = new Point(12, 317);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(1293, 254);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Hiển thị kết quả";
            // 
            // dgvTraGop
            // 
            dgvTraGop.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvTraGop.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTraGop.Location = new Point(0, 26);
            dgvTraGop.Name = "dgvTraGop";
            dgvTraGop.RowHeadersWidth = 51;
            dgvTraGop.Size = new Size(1287, 192);
            dgvTraGop.TabIndex = 0;
            dgvTraGop.CellClick += dgvTraGop_CellClick;
            dgvTraGop.CellFormatting += dgvTraGop_CellFormatting;
            // 
            // btnTinhToan
            // 
            btnTinhToan.Location = new Point(491, 577);
            btnTinhToan.Name = "btnTinhToan";
            btnTinhToan.Size = new Size(94, 29);
            btnTinhToan.TabIndex = 3;
            btnTinhToan.Text = "Tính";
            btnTinhToan.UseVisualStyleBackColor = true;
            btnTinhToan.Click += btnTinhToan_Click;
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(812, 577);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(94, 29);
            btnLuu.TabIndex = 4;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTieuDe.ForeColor = Color.FromArgb(52, 73, 94);
            lblTieuDe.Location = new Point(598, 9);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(432, 46);
            lblTieuDe.TabIndex = 5;
            lblTieuDe.Text = "QUẢN LÝ PHIẾU TRẢ GÓP";
            // 
            // btnInPhieu
            // 
            btnInPhieu.Location = new Point(657, 577);
            btnInPhieu.Name = "btnInPhieu";
            btnInPhieu.Size = new Size(94, 29);
            btnInPhieu.TabIndex = 6;
            btnInPhieu.Text = "In phiếu";
            btnInPhieu.UseVisualStyleBackColor = true;
            btnInPhieu.Click += btnInPhieu_Click;
            // 
            // btnSua
            // 
            btnSua.Location = new Point(948, 577);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(94, 29);
            btnSua.TabIndex = 7;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(1094, 577);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(94, 29);
            btnXoa.TabIndex = 8;
            btnXoa.Text = "Xoá";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnXuatExcel
            // 
            btnXuatExcel.Location = new Point(1237, 577);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Size = new Size(94, 29);
            btnXuatExcel.TabIndex = 9;
            btnXuatExcel.Text = "Xuất";
            btnXuatExcel.UseVisualStyleBackColor = true;
            btnXuatExcel.Click += btnXuatExcel_Click;
            // 
            // btnNhacNho
            // 
            btnNhacNho.Location = new Point(282, 577);
            btnNhacNho.Name = "btnNhacNho";
            btnNhacNho.Size = new Size(94, 29);
            btnNhacNho.TabIndex = 10;
            btnNhacNho.Text = "Nhắc nhở";
            btnNhacNho.UseVisualStyleBackColor = true;
            btnNhacNho.Click += btnNhacNho_Click;
            // 
            // btnMoFormThuTien
            // 
            btnMoFormThuTien.Location = new Point(103, 577);
            btnMoFormThuTien.Name = "btnMoFormThuTien";
            btnMoFormThuTien.Size = new Size(94, 29);
            btnMoFormThuTien.TabIndex = 11;
            btnMoFormThuTien.Text = "Thu tiền";
            btnMoFormThuTien.UseVisualStyleBackColor = true;
            btnMoFormThuTien.Click += btnMoFormThuTien_Click;
            // 
            // frmTraGop
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1378, 618);
            Controls.Add(btnMoFormThuTien);
            Controls.Add(btnNhacNho);
            Controls.Add(btnXuatExcel);
            Controls.Add(btnXoa);
            Controls.Add(btnSua);
            Controls.Add(btnInPhieu);
            Controls.Add(lblTieuDe);
            Controls.Add(btnLuu);
            Controls.Add(btnTinhToan);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "frmTraGop";
            Text = "Trả góp";
            Load += frmTraGop_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numTraTruoc).EndInit();
            ((System.ComponentModel.ISupportInitialize)numTongTien).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numLaiSuat).EndInit();
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTraGop).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Label label4;
        private Label label3;
        private Label label2;
        private NumericUpDown numTraTruoc;
        private Label label1;
        private NumericUpDown numTongTien;
        private ComboBox cboHoaDon;
        private ComboBox cboKhachHang;
        private GroupBox groupBox2;
        private Label label7;
        private Label label6;
        private Label label5;
        private NumericUpDown numLaiSuat;
        private ComboBox cboSoThang;
        private TextBox txtConLai;
        private Label lblKetQua;
        private GroupBox groupBox3;
        private DataGridView dgvTraGop;
        private Button btnTinhToan;
        private Button btnLuu;
        private Label lblTieuDe;
        private Button btnInPhieu;
        private Button btnSua;
        private Button btnXoa;
        private Button btnXuatExcel;
        private Button btnNhacNho;
        private Button btnMoFormThuTien;
    }
}