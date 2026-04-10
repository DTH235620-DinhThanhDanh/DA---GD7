namespace QLBHTG.Forms
{
    partial class frmLichThanhToan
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
            label1 = new Label();
            cboHopDong = new ComboBox();
            groupBox1 = new GroupBox();
            dataGridView = new DataGridView();
            KyThu = new DataGridViewTextBoxColumn();
            NgayDenHan = new DataGridViewTextBoxColumn();
            SoTienPhaiTra = new DataGridViewTextBoxColumn();
            TrangThai = new DataGridViewTextBoxColumn();
            btnThanhToan = new Button();
            btnLamMoi = new Button();
            btnXuat = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(64, 39);
            label1.Name = "label1";
            label1.Size = new Size(115, 20);
            label1.TabIndex = 0;
            label1.Text = "Chọn hợp đồng:";
            // 
            // cboHopDong
            // 
            cboHopDong.FormattingEnabled = true;
            cboHopDong.Location = new Point(185, 36);
            cboHopDong.Name = "cboHopDong";
            cboHopDong.Size = new Size(450, 28);
            cboHopDong.TabIndex = 1;
            cboHopDong.SelectedIndexChanged += cboHopDong_SelectedIndexChanged;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dataGridView);
            groupBox1.Location = new Point(2, 96);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(800, 342);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "Lịch thanh toán";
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
            dataGridView.Size = new Size(794, 316);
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
            btnThanhToan.Location = new Point(133, 478);
            btnThanhToan.Name = "btnThanhToan";
            btnThanhToan.Size = new Size(94, 29);
            btnThanhToan.TabIndex = 3;
            btnThanhToan.Text = "Thanh toán";
            btnThanhToan.UseVisualStyleBackColor = true;
            btnThanhToan.Click += btnThanhToan_Click;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(320, 478);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(94, 29);
            btnLamMoi.TabIndex = 4;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnXuat
            // 
            btnXuat.Location = new Point(486, 478);
            btnXuat.Name = "btnXuat";
            btnXuat.Size = new Size(94, 29);
            btnXuat.TabIndex = 5;
            btnXuat.Text = "Xuất Excel...";
            btnXuat.UseVisualStyleBackColor = true;
            // 
            // frmLichThanhToan
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 567);
            Controls.Add(btnXuat);
            Controls.Add(btnLamMoi);
            Controls.Add(btnThanhToan);
            Controls.Add(groupBox1);
            Controls.Add(cboHopDong);
            Controls.Add(label1);
            Name = "frmLichThanhToan";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Lịch thanh toán";
            Load += frmLichThanhToan_Load;
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cboHopDong;
        private GroupBox groupBox1;
        private DataGridView dataGridView;
        private Button btnThanhToan;
        private Button btnLamMoi;
        private Button btnXuat;
        private DataGridViewTextBoxColumn KyThu;
        private DataGridViewTextBoxColumn NgayDenHan;
        private DataGridViewTextBoxColumn SoTienPhaiTra;
        private DataGridViewTextBoxColumn TrangThai;
    }
}