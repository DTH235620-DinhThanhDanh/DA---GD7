namespace QLBHTG.Forms
{
    partial class frmHopDong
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            groupBox1 = new GroupBox();
            cboPhuongThuc = new ComboBox();
            txtLaiSuat = new TextBox();
            cboKyHan = new ComboBox();
            dtpNgayBatDau = new DateTimePicker();
            txtKhachHang = new TextBox();
            cboHoaDon = new ComboBox();
            lblMaHD = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            txtTienVay = new TextBox();
            txtTienThang = new TextBox();
            txtTraTruoc = new TextBox();
            txtTongTien = new TextBox();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            qlbhtgDataSet1 = new QLBHTG.Reports.QLBHTGDataSet();
            groupBox3 = new GroupBox();
            dataGridView = new DataGridView();
            KyHan = new DataGridViewTextBoxColumn();
            NgayDenHan = new DataGridViewTextBoxColumn();
            TienGoc = new DataGridViewTextBoxColumn();
            TienLai = new DataGridViewTextBoxColumn();
            TongTien = new DataGridViewTextBoxColumn();
            btnTaoLich = new Button();
            btnLuu = new Button();
            btnHuy = new Button();
            btnXuat = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)qlbhtgDataSet1).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cboPhuongThuc);
            groupBox1.Controls.Add(txtLaiSuat);
            groupBox1.Controls.Add(cboKyHan);
            groupBox1.Controls.Add(dtpNgayBatDau);
            groupBox1.Controls.Add(txtKhachHang);
            groupBox1.Controls.Add(cboHoaDon);
            groupBox1.Controls.Add(lblMaHD);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(0, 2);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(799, 160);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = " THÔNG TIN HỢP ĐỒNG";
            // 
            // cboPhuongThuc
            // 
            cboPhuongThuc.FormattingEnabled = true;
            cboPhuongThuc.Location = new Point(547, 117);
            cboPhuongThuc.Name = "cboPhuongThuc";
            cboPhuongThuc.Size = new Size(151, 28);
            cboPhuongThuc.TabIndex = 13;
            // 
            // txtLaiSuat
            // 
            txtLaiSuat.Location = new Point(547, 79);
            txtLaiSuat.Name = "txtLaiSuat";
            txtLaiSuat.ReadOnly = true;
            txtLaiSuat.Size = new Size(151, 27);
            txtLaiSuat.TabIndex = 12;
            txtLaiSuat.TextChanged += txtLaiSuat_TextChanged;
            // 
            // cboKyHan
            // 
            cboKyHan.FormattingEnabled = true;
            cboKyHan.Location = new Point(546, 38);
            cboKyHan.Name = "cboKyHan";
            cboKyHan.Size = new Size(151, 28);
            cboKyHan.TabIndex = 11;
            cboKyHan.SelectedIndexChanged += cboKyHan_SelectedIndexChanged;
            // 
            // dtpNgayBatDau
            // 
            dtpNgayBatDau.Location = new Point(154, 121);
            dtpNgayBatDau.Name = "dtpNgayBatDau";
            dtpNgayBatDau.Size = new Size(190, 27);
            dtpNgayBatDau.TabIndex = 10;
            // 
            // txtKhachHang
            // 
            txtKhachHang.Location = new Point(154, 88);
            txtKhachHang.Name = "txtKhachHang";
            txtKhachHang.ReadOnly = true;
            txtKhachHang.Size = new Size(125, 27);
            txtKhachHang.TabIndex = 9;
            // 
            // cboHoaDon
            // 
            cboHoaDon.FormattingEnabled = true;
            cboHoaDon.Location = new Point(154, 54);
            cboHoaDon.Name = "cboHoaDon";
            cboHoaDon.Size = new Size(151, 28);
            cboHoaDon.TabIndex = 8;
            cboHoaDon.SelectedIndexChanged += cboHoaDon_SelectedIndexChanged;
            // 
            // lblMaHD
            // 
            lblMaHD.AutoSize = true;
            lblMaHD.Location = new Point(154, 27);
            lblMaHD.Name = "lblMaHD";
            lblMaHD.Size = new Size(0, 20);
            lblMaHD.TabIndex = 7;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(431, 121);
            label7.Name = "label7";
            label7.Size = new Size(96, 20);
            label7.TabIndex = 6;
            label7.Text = "Phương thức:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(431, 82);
            label6.Name = "label6";
            label6.Size = new Size(88, 20);
            label6.TabIndex = 5;
            label6.Text = "Lãi suất (%):";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(431, 38);
            label5.Name = "label5";
            label5.Size = new Size(107, 20);
            label5.TabIndex = 4;
            label5.Text = "Kỳ hạn (tháng):";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(43, 128);
            label4.Name = "label4";
            label4.Size = new Size(102, 20);
            label4.TabIndex = 3;
            label4.Text = "Ngày bắt đầu:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(43, 91);
            label3.Name = "label3";
            label3.Size = new Size(89, 20);
            label3.TabIndex = 2;
            label3.Text = "Khách hàng:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(43, 59);
            label2.Name = "label2";
            label2.Size = new Size(92, 20);
            label2.TabIndex = 1;
            label2.Text = "Mã hóa đơn:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(43, 27);
            label1.Name = "label1";
            label1.Size = new Size(102, 20);
            label1.TabIndex = 0;
            label1.Text = "Mã hợp đồng:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(txtTienVay);
            groupBox2.Controls.Add(txtTienThang);
            groupBox2.Controls.Add(txtTraTruoc);
            groupBox2.Controls.Add(txtTongTien);
            groupBox2.Controls.Add(label12);
            groupBox2.Controls.Add(label11);
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(label9);
            groupBox2.Location = new Point(0, 168);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(799, 153);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Thông tin tài chính";
            // 
            // txtTienVay
            // 
            txtTienVay.Location = new Point(546, 37);
            txtTienVay.Name = "txtTienVay";
            txtTienVay.ReadOnly = true;
            txtTienVay.Size = new Size(125, 27);
            txtTienVay.TabIndex = 7;
            // 
            // txtTienThang
            // 
            txtTienThang.Location = new Point(547, 103);
            txtTienThang.Name = "txtTienThang";
            txtTienThang.ReadOnly = true;
            txtTienThang.Size = new Size(125, 27);
            txtTienThang.TabIndex = 6;
            // 
            // txtTraTruoc
            // 
            txtTraTruoc.Location = new Point(154, 99);
            txtTraTruoc.Name = "txtTraTruoc";
            txtTraTruoc.Size = new Size(125, 27);
            txtTraTruoc.TabIndex = 5;
            txtTraTruoc.TextChanged += txtTraTruoc_TextChanged;
            // 
            // txtTongTien
            // 
            txtTongTien.Location = new Point(154, 37);
            txtTongTien.Name = "txtTongTien";
            txtTongTien.Size = new Size(125, 27);
            txtTongTien.TabIndex = 4;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(426, 110);
            label12.Name = "label12";
            label12.Size = new Size(112, 20);
            label12.TabIndex = 3;
            label12.Text = "Tiền mỗi tháng:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(431, 44);
            label11.Name = "label11";
            label11.Size = new Size(59, 20);
            label11.TabIndex = 2;
            label11.Text = "Còn nợ:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(43, 106);
            label10.Name = "label10";
            label10.Size = new Size(71, 20);
            label10.TabIndex = 1;
            label10.Text = "Trả trước:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(43, 37);
            label9.Name = "label9";
            label9.Size = new Size(75, 20);
            label9.TabIndex = 0;
            label9.Text = "Tổng tiền:";
            // 
            // qlbhtgDataSet1
            // 
            qlbhtgDataSet1.DataSetName = "QLBHTGDataSet";
            qlbhtgDataSet1.Namespace = "http://tempuri.org/QLBHTGDataSet.xsd";
            qlbhtgDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(dataGridView);
            groupBox3.Location = new Point(0, 327);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(799, 220);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Lịch thanh toán";
            // 
            // dataGridView
            // 
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Columns.AddRange(new DataGridViewColumn[] { KyHan, NgayDenHan, TienGoc, TienLai, TongTien });
            dataGridView.Dock = DockStyle.Fill;
            dataGridView.Location = new Point(3, 23);
            dataGridView.MultiSelect = false;
            dataGridView.Name = "dataGridView";
            dataGridView.RowHeadersWidth = 51;
            dataGridView.Size = new Size(793, 194);
            dataGridView.TabIndex = 0;
            // 
            // KyHan
            // 
            KyHan.DataPropertyName = "KyHan";
            KyHan.HeaderText = "Kỳ Hạn";
            KyHan.MinimumWidth = 6;
            KyHan.Name = "KyHan";
            // 
            // NgayDenHan
            // 
            NgayDenHan.DataPropertyName = "NgayDenHan";
            NgayDenHan.HeaderText = "Ngày đến hạn";
            NgayDenHan.MinimumWidth = 6;
            NgayDenHan.Name = "NgayDenHan";
            // 
            // TienGoc
            // 
            TienGoc.DataPropertyName = "TienGoc";
            dataGridViewCellStyle1.Format = "\"N0\"";
            TienGoc.DefaultCellStyle = dataGridViewCellStyle1;
            TienGoc.HeaderText = "Tiền góc";
            TienGoc.MinimumWidth = 6;
            TienGoc.Name = "TienGoc";
            // 
            // TienLai
            // 
            TienLai.DataPropertyName = "TienLai";
            dataGridViewCellStyle2.Format = "\"N0\"";
            TienLai.DefaultCellStyle = dataGridViewCellStyle2;
            TienLai.HeaderText = "Tiền lãi";
            TienLai.MinimumWidth = 6;
            TienLai.Name = "TienLai";
            // 
            // TongTien
            // 
            TongTien.DataPropertyName = "TongTien";
            dataGridViewCellStyle3.Format = "\"N0\"";
            TongTien.DefaultCellStyle = dataGridViewCellStyle3;
            TongTien.HeaderText = "Tổng tiền";
            TongTien.MinimumWidth = 6;
            TongTien.Name = "TongTien";
            // 
            // btnTaoLich
            // 
            btnTaoLich.Location = new Point(92, 565);
            btnTaoLich.Name = "btnTaoLich";
            btnTaoLich.Size = new Size(94, 29);
            btnTaoLich.TabIndex = 6;
            btnTaoLich.Text = "Tạo lịch";
            btnTaoLich.UseVisualStyleBackColor = true;
            btnTaoLich.Click += btnTaoLich_Click;
            // 
            // btnLuu
            // 
            btnLuu.Location = new Point(275, 565);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(94, 29);
            btnLuu.TabIndex = 7;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = true;
            btnLuu.Click += btnLuu_Click;
            // 
            // btnHuy
            // 
            btnHuy.Location = new Point(463, 565);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(94, 29);
            btnHuy.TabIndex = 8;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = true;
            // 
            // btnXuat
            // 
            btnXuat.Location = new Point(619, 565);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(94, 29);
            btnXuat.TabIndex = 9;
            btnXuat.Text = "Xuất excel...";
            btnXuat.UseVisualStyleBackColor = true;
            // 
            // frmHopDong
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 642);
            Controls.Add(btnXuat);
            Controls.Add(btnHuy);
            Controls.Add(btnLuu);
            Controls.Add(btnTaoLich);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "frmHopDong";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hợp đồng trả góp";
            Load += frmHopDong_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)qlbhtgDataSet1).EndInit();
            groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private DateTimePicker dtpNgayBatDau;
        private TextBox txtKhachHang;
        private ComboBox cboHoaDon;
        private Label lblMaHD;
        private ComboBox cboPhuongThuc;
        private TextBox txtLaiSuat;
        private ComboBox cboKyHan;
        private GroupBox groupBox2;
        private TextBox txtTraTruoc;
        private TextBox txtTongTien;
        private Label label12;
        private Label label11;
        private Label label10;
        private Label label9;
        private TextBox txtTienVay;
        private TextBox txtTienThang;
        private Reports.QLBHTGDataSet qlbhtgDataSet1;
        private GroupBox groupBox3;
        private DataGridView dataGridView;
        private Button btnTaoLich;
        private Button btnLuu;
        private Button btnHuy;
        private DataGridViewTextBoxColumn KyHan;
        private DataGridViewTextBoxColumn NgayDenHan;
        private DataGridViewTextBoxColumn TienGoc;
        private DataGridViewTextBoxColumn TienLai;
        private DataGridViewTextBoxColumn TongTien;
        private Button btnXuat;
    }
}