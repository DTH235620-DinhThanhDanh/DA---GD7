using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DocumentFormat.OpenXml.InkML;
using Microsoft.EntityFrameworkCore;
using QLBHTG.QuanLyBanHangTG.Data;
namespace QLBHTG.Forms
{
    public partial class frmLichThanhToan : Form
    {
        QLBHTGDbContext context = new QLBHTGDbContext();
        public frmLichThanhToan()
        {
            InitializeComponent();
        }

        private void frmLichThanhToan_Load(object sender, EventArgs e)
        {
            LoadHopDong();
        }
        private void LoadHopDong()
        {
            try
            {
                // Lấy danh sách hợp đồng, có thể lọc thêm trạng thái 'Đang nợ' nếu cần
                var dsHopDong = context.HopDongTraGop
                    .Select(hd => new { hd.ID })
                    .ToList();

                cboHopDong.SelectedIndexChanged -= cboHopDong_SelectedIndexChanged; // Tạm hủy sự kiện để tránh lỗi khi gán DataSource
                cboHopDong.DataSource = dsHopDong;
                cboHopDong.DisplayMember = "ID";
                cboHopDong.ValueMember = "ID";
                cboHopDong.SelectedIndex = -1; // Để trống lúc mới load
                cboHopDong.SelectedIndexChanged += cboHopDong_SelectedIndexChanged;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách hợp đồng: " + ex.Message);
            }
        }

        private void cboHopDong_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Kiểm tra giá trị hợp lệ
            if (cboHopDong.SelectedValue == null || !(cboHopDong.SelectedValue is int))
            {
                dataGridView.DataSource = null;
                return;
            }

            try
            {
                int maHD = (int)cboHopDong.SelectedValue;

                // Truy vấn lịch thanh toán từ context EF
                var lichThanhToan = context.LichThanhToan
                    .Where(l => l.HopDongTraGopID == maHD)
                    .OrderBy(l => l.KyThu)
                    .Select(l => new
                    {
                        l.KyThu,
                        NgayDenHan = l.NgayDenHan.ToString("dd/MM/yyyy"), // Định dạng ngày cho dễ nhìn
                        SoTienPhaiTra = l.SoTienPhaiTra.ToString("N0"),  // Định dạng số có dấu phẩy
                        l.TrangThai
                    })
                    .ToList();

                dataGridView.DataSource = lichThanhToan;

                // Thiết lập tiêu đề cột cho đẹp
                if (dataGridView.Columns.Count > 0)
                {
                    dataGridView.Columns["KyThu"].HeaderText = "Kỳ thứ";
                    dataGridView.Columns["NgayDenHan"].HeaderText = "Ngày đến hạn";
                    dataGridView.Columns["SoTienPhaiTra"].HeaderText = "Số tiền phải trả";
                    dataGridView.Columns["TrangThai"].HeaderText = "Trạng thái";
                    foreach (DataGridViewRow row in dataGridView.Rows)
                    {
                        if (row.Cells["TrangThai"].Value.ToString() == "Đã trả")
                            row.DefaultCellStyle.BackColor = Color.LightGreen;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải lịch thanh toán: " + ex.Message);
            }
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem đã chọn dòng nào trên Grid chưa
            if (dataGridView.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một kỳ thanh toán!", "Thông báo");
                return;
            }

            // 2. Lấy thông tin từ dòng đang chọn
            int maHD = (int)cboHopDong.SelectedValue;
            int kyThu = Convert.ToInt32(dataGridView.CurrentRow.Cells["KyThu"].Value);
            decimal soTien = Convert.ToDecimal(dataGridView.CurrentRow.Cells["SoTienPhaiTra"].Value.ToString().Replace(",", ""));
            string trangThai = dataGridView.CurrentRow.Cells["TrangThai"].Value.ToString();

            if (trangThai == "Đã trả")
            {
                MessageBox.Show("Kỳ này đã thanh toán rồi!");
                return;
            }

            // 3. Khởi tạo và hiện Form thanh toán mới
            // Truyền mã hợp đồng, kỳ thứ và số tiền sang form mới nếu cần
            frmThanhToan f = new frmThanhToan(maHD, kyThu, soTien);

            // Hiển thị form dưới dạng hội thoại (Modal)
            if (f.ShowDialog() == DialogResult.OK)
            {
                // Nếu bên Form kia bấm "Xác nhận" và lưu thành công
                // Thì load lại dữ liệu trên Grid này
                cboHopDong_SelectedIndexChanged(sender, e);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            cboHopDong_SelectedIndexChanged(null, null);
        }
    }
}
