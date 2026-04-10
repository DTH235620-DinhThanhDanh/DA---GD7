namespace QLBHTG.Forms
{
    partial class frmThanhToan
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
            cboKyThu = new ComboBox();
            cboHopDong = new ComboBox();
            label2 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            txtGhiChu = new TextBox();
            cboHinhThuc = new ComboBox();
            txtSoTien = new TextBox();
            txtNgay = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            groupBox3 = new GroupBox();
            dataGridView = new DataGridView();
            KyThu = new DataGridViewTextBoxColumn();
            NgayDenHan = new DataGridViewTextBoxColumn();
            SoTienPhaiTra = new DataGridViewTextBoxColumn();
            TrangThai = new DataGridViewTextBoxColumn();
            btnThanhToan = new Button();
            btnHuy = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cboKyThu);
            groupBox1.Controls.Add(cboHopDong);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(1, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(799, 72);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Chọn hợp đồng & kỳ thanh toán";
            // 
            // cboKyThu
            // 
            cboKyThu.FormattingEnabled = true;
            cboKyThu.Location = new Point(533, 26);
            cboKyThu.Name = "cboKyThu";
            cboKyThu.Size = new Size(151, 28);
            cboKyThu.TabIndex = 3;
            cboKyThu.SelectedIndexChanged += cboKyThu_SelectedIndexChanged;
            // 
            // cboHopDong
            // 
            cboHopDong.FormattingEnabled = true;
            cboHopDong.Location = new Point(167, 26);
            cboHopDong.Name = "cboHopDong";
            cboHopDong.Size = new Size(151, 28);
            cboHopDong.TabIndex = 2;
            cboHopDong.SelectedIndexChanged += cboHopDong_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(425, 29);
            label2.Name = "label2";
            label2.Size = new Size(102, 20);
            label2.TabIndex = 1;
            label2.Text = "Kỳ thanh toán:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(81, 29);
            label1.Name = "label1";
            label1.Size = new Size(80, 20);
            label1.TabIndex = 0;
            label1.Text = "Hợp đồng:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txtGhiChu);
            groupBox2.Controls.Add(cboHinhThuc);
            groupBox2.Controls.Add(txtSoTien);
            groupBox2.Controls.Add(txtNgay);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(label3);
            groupBox2.Location = new Point(1, 80);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(799, 139);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Thông tin thanh toán";
            // 
            // txtGhiChu
            // 
            txtGhiChu.Location = new Point(533, 99);
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(151, 27);
            txtGhiChu.TabIndex = 7;
            // 
            // cboHinhThuc
            // 
            cboHinhThuc.FormattingEnabled = true;
            cboHinhThuc.Location = new Point(209, 98);
            cboHinhThuc.Name = "cboHinhThuc";
            cboHinhThuc.Size = new Size(163, 28);
            cboHinhThuc.TabIndex = 6;
            // 
            // txtSoTien
            // 
            txtSoTien.Location = new Point(533, 34);
            txtSoTien.Name = "txtSoTien";
            txtSoTien.Size = new Size(151, 27);
            txtSoTien.TabIndex = 5;
            // 
            // txtNgay
            // 
            txtNgay.Location = new Point(209, 34);
            txtNgay.Name = "txtNgay";
            txtNgay.Size = new Size(163, 27);
            txtNgay.TabIndex = 4;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(425, 102);
            label6.Name = "label6";
            label6.Size = new Size(61, 20);
            label6.TabIndex = 3;
            label6.Text = "Ghi chú:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(81, 102);
            label5.Name = "label5";
            label5.Size = new Size(80, 20);
            label5.TabIndex = 2;
            label5.Text = "Hình thức: ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(425, 37);
            label4.Name = "label4";
            label4.Size = new Size(58, 20);
            label4.TabIndex = 1;
            label4.Text = "Số tiền:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(81, 37);
            label3.Name = "label3";
            label3.Size = new Size(122, 20);
            label3.TabIndex = 0;
            label3.Text = "Ngày thanh toán:";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dataGridView);
            groupBox3.Location = new Point(1, 225);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(799, 179);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Danh sách lịch thanh toán";
            // 
            // dataGridView
            // 
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Columns.AddRange(new DataGridViewColumn[] { KyThu, NgayDenHan, SoTienPhaiTra, TrangThai });
            dataGridView.Dock = DockStyle.Fill;
            dataGridView.Location = new Point(3, 23);
            dataGridView.MultiSelect = false;
            dataGridView.Name = "dataGridView";
            dataGridView.RowHeadersWidth = 51;
            dataGridView.Size = new Size(793, 153);
            dataGridView.TabIndex = 0;
            // 
            // KyThu
            // 
            KyThu.DataPropertyName = "KyThu";
            KyThu.HeaderText = "Kỳ thứ";
            KyThu.MinimumWidth = 6;
            KyThu.Name = "KyThu";
            // 
            // NgayDenHan
            // 
            NgayDenHan.DataPropertyName = "NgayDenHan";
            NgayDenHan.HeaderText = "Ngày đến hạn";
            NgayDenHan.MinimumWidth = 6;
            NgayDenHan.Name = "NgayDenHan";
            // 
            // SoTienPhaiTra
            // 
            SoTienPhaiTra.DataPropertyName = "SoTienPhaiTra";
            SoTienPhaiTra.HeaderText = "Số tiền phải trả";
            SoTienPhaiTra.MinimumWidth = 6;
            SoTienPhaiTra.Name = "SoTienPhaiTra";
            // 
            // TrangThai
            // 
            TrangThai.DataPropertyName = "TrangThai";
            TrangThai.HeaderText = "Trạng thái";
            TrangThai.MinimumWidth = 6;
            TrangThai.Name = "TrangThai";
            // 
            // btnThanhToan
            // 
            btnThanhToan.Location = new Point(190, 409);
            btnThanhToan.Name = "btnThanhToan";
            btnThanhToan.Size = new Size(94, 29);
            btnThanhToan.TabIndex = 3;
            btnThanhToan.Text = "Thanh toán";
            btnThanhToan.UseVisualStyleBackColor = true;
            btnThanhToan.Click += btnThanhToan_Click;
            // 
            // btnHuy
            // 
            btnHuy.Location = new Point(467, 410);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(94, 29);
            btnHuy.TabIndex = 4;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = true;
            btnHuy.Click += btnHuy_Click;
            // 
            // frmThanhToan
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnHuy);
            Controls.Add(btnThanhToan);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "frmThanhToan";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Thanh toán";
            Load += frmThanhToan_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label2;
        private Label label1;
        private GroupBox groupBox2;
        private ComboBox cboKyThu;
        private ComboBox cboHopDong;
        private TextBox txtSoTien;
        private TextBox txtNgay;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private TextBox txtGhiChu;
        private ComboBox cboHinhThuc;
        private GroupBox groupBox3;
        private DataGridView dataGridView;
        private DataGridViewTextBoxColumn KyThu;
        private DataGridViewTextBoxColumn NgayDenHan;
        private DataGridViewTextBoxColumn SoTienPhaiTra;
        private DataGridViewTextBoxColumn TrangThai;
        private Button btnThanhToan;
        private Button btnHuy;
    }
}