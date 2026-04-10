using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QLBHTG.QuanLyBanHangTG.Data;

namespace QLBHTG.Forms
{
    public partial class frmThanhToan : Form
    {
        int _maHD, _ky;
        decimal _soTien;
        QLBHTGDbContext context = new QLBHTGDbContext();
        public frmThanhToan(int maHD, int ky, decimal soTien)
        {
            InitializeComponent();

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
        void LoadKy()
        {
            // Kiểm tra nếu chưa chọn hợp đồng thì không làm gì cả
            if (cboHopDong.SelectedValue == null) return;

            try
            {
                int maHD = Convert.ToInt32(cboHopDong.SelectedValue);

                // Lấy danh sách kỳ thứ từ Database qua context
                var dsKy = context.LichThanhToan
                    .Where(l => l.HopDongTraGopID == maHD)
                    .Select(l => new { l.KyThu })
                    .ToList();

                cboKyThu.SelectedIndexChanged -= cboKyThu_SelectedIndexChanged; // Tạm ngắt sự kiện
                cboKyThu.DataSource = dsKy;
                cboKyThu.DisplayMember = "KyThu";
                cboKyThu.ValueMember = "KyThu";
                cboKyThu.SelectedIndex = -1;
                cboKyThu.SelectedIndexChanged += cboKyThu_SelectedIndexChanged; // Gán lại sự kiện
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải kỳ thanh toán: " + ex.Message);
            }

        }
        private void LoadGridLichTheoHopDong(int maHD)
        {
            try
            {
                // Truy vấn danh sách lịch thanh toán của hợp đồng này
                var lich = context.LichThanhToan
                    .Where(l => l.HopDongTraGopID == maHD)
                    .OrderBy(l => l.KyThu)
                    .Select(l => new
                    {
                        l.KyThu,
                        NgayDenHan = l.NgayDenHan.ToString("dd/MM/yyyy"),
                        SoTienPhaiTra = l.SoTienPhaiTra.ToString("N0"),
                        l.TrangThai
                    })
                    .ToList();

                // Gán dữ liệu cho DataGridView (dgvLich hoặc dataGridView tùy tên bạn đặt)
                dataGridView.DataSource = lich;

                // Định dạng tiêu đề cột
                if (dataGridView.Columns.Count > 0)
                {
                    dataGridView.Columns["KyThu"].HeaderText = "Kỳ thứ";
                    dataGridView.Columns["NgayDenHan"].HeaderText = "Ngày đến hạn";
                    dataGridView.Columns["SoTienPhaiTra"].HeaderText = "Số tiền phải trả";
                    dataGridView.Columns["TrangThai"].HeaderText = "Trạng thái";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi hiển thị danh sách lịch: " + ex.Message);
            }
        }
        private void cboHopDong_SelectedIndexChanged(object sender, EventArgs e)
        {
            // 1. Kiểm tra nếu chưa chọn hợp đồng thì thoát
            if (cboHopDong.SelectedValue == null || !(cboHopDong.SelectedValue is int)) return;

            try
            {
                int maHD = (int)cboHopDong.SelectedValue;

                // 2. Lấy danh sách các kỳ "Chưa trả" bằng LINQ
                var dsKyChuaTra = context.LichThanhToan
                    .Where(l => l.HopDongTraGopID == maHD && l.TrangThai == "Chưa trả")
                    .Select(l => new { l.KyThu })
                    .OrderBy(l => l.KyThu)
                    .ToList();

                // 3. Gán dữ liệu cho ComboBox kỳ thanh toán
                cboKyThu.SelectedIndexChanged -= cboKyThu_SelectedIndexChanged; // Tạm ngắt sự kiện để tránh chạy lung tung
                cboKyThu.DataSource = dsKyChuaTra;
                cboKyThu.DisplayMember = "KyThu";
                cboKyThu.ValueMember = "KyThu";
                cboKyThu.SelectedIndex = -1; // Để trống để người dùng tự chọn
                cboKyThu.SelectedIndexChanged += cboKyThu_SelectedIndexChanged;

                // 4. Tiện tay làm mới luôn danh sách hiển thị trên DataGridView bên dưới (nếu có)
                LoadGridLichTheoHopDong(maHD);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load kỳ thanh toán: " + ex.Message);
            }
        }

        private void frmThanhToan_Load(object sender, EventArgs e)
        {
            LoadHopDong();
            LoadKy();
            List<string> dsHinhThuc = new List<string> { "Tiền mặt", "Chuyển khoản", "Thẻ ngân hàng" };

            // Gán vào ComboBox
            cboHinhThuc.DataSource = dsHinhThuc;
        }

        private void cboKyThu_SelectedIndexChanged(object sender, EventArgs e)
        {
            // 1. Kiểm tra điều kiện đầu vào để tránh lỗi NullReferenceException
            if (cboHopDong.SelectedValue == null || cboKyThu.SelectedValue == null)
            {
                txtSoTien.Clear();
                return;
            }

            try
            {
                // 2. Ép kiểu dữ liệu an toàn
                int maHD = Convert.ToInt32(cboHopDong.SelectedValue);
                int kyThu = Convert.ToInt32(cboKyThu.SelectedValue);

                // 3. Truy vấn dữ liệu từ context (Nên khai báo context ở đầu Form)
                var lichThanhToan = context.LichThanhToan
                    .FirstOrDefault(l => l.HopDongTraGopID == maHD && l.KyThu == kyThu);

                if (lichThanhToan != null)
                {
                    // 4. Hiển thị số tiền với định dạng N0 (ví dụ: 1,000,000)
                    txtSoTien.Text = lichThanhToan.SoTienPhaiTra.ToString("N0");

                    // 5. Hiển thị ngày thanh toán là ngày hiện tại
                    txtNgay.Text = DateTime.Now.ToString("dd/MM/yyyy");

                    // Kiểm tra trạng thái nếu cần (Ví dụ: Nếu đã trả thì vô hiệu hóa nút thanh toán)
                    if (lichThanhToan.TrangThai == "Đã trả")
                    {
                        MessageBox.Show("Kỳ này đã được thanh toán!", "Thông báo");
                    }
                }
            }
            catch (Exception ex)
            {
                // Tránh để chương trình bị crash khi gặp lỗi dữ liệu
                MessageBox.Show("Lỗi khi tải thông tin kỳ thanh toán: " + ex.Message);
            }
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra đầu vào
            if (cboHopDong.SelectedValue == null || cboKyThu.SelectedValue == null || string.IsNullOrEmpty(cboHinhThuc.Text))
            {
                MessageBox.Show("Vui lòng chọn đầy đủ Hợp đồng, Kỳ và Hình thức thanh toán!", "Thông báo");
                return;
            }

            try
            {
                int maHD = (int)cboHopDong.SelectedValue;
                int kyThu = (int)cboKyThu.SelectedValue;
                string hinhThuc = cboHinhThuc.Text;

                // 2. Xử lý riêng cho Hình thức Chuyển khoản
                if (hinhThuc == "Chuyển khoản")
                {
                    string thongTinCK = "THÔNG TIN CHUYỂN KHOẢN:\n" +
                                        "Ngân hàng: MBBank\n" +
                                        "Số TK: 102873645xxx\n" +
                                        "Chủ TK: CỬA HÀNG QUẢN LÝ BÁN HÀNG\n" +
                                        "Nội dung: Thanh toan HD " + maHD + " Ky " + kyThu;

                    DialogResult dr = MessageBox.Show(thongTinCK + "\n\nBạn đã xác nhận khách chuyển khoản thành công?",
                                                      "Xác nhận chuyển khoản",
                                                      MessageBoxButtons.YesNo,
                                                      MessageBoxIcon.Information);

                    if (dr == DialogResult.No) return; // Dừng lại nếu chưa chuyển
                }

                // 3. Tiến hành lưu vào Database (Entity Framework)
                var lich = context.LichThanhToan
                    .FirstOrDefault(l => l.HopDongTraGopID == maHD && l.KyThu == kyThu);

                if (lich != null)
                {
                    // Kiểm tra cột tên đúng trong Model của bạn (thay 'LichThanhToanID' nếu cần)
                    var phieu = new ThanhToan
                    {
                        LichThanhToanID = lich.ID, // Chỗ này bạn sửa theo tên cột đúng đã nói ở trước nhé
                        NgayThanhToan = DateTime.Now,
                        SoTienTra = decimal.Parse(txtSoTien.Text.Replace(",", "")),
                        HinhThuc = hinhThuc,
                        GhiChu = txtGhiChu.Text
                    };

                    context.ThanhToan.Add(phieu);
                    lich.TrangThai = "Đã trả";

                    context.SaveChanges();

                    // 4. Thông báo thành công chung
                    MessageBox.Show($"Thanh toán [{hinhThuc}] kỳ {kyThu} thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 5. Load lại dữ liệu
                    LoadGridLichTheoHopDong(maHD);
                    LoadKy();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            // Xóa chọn ở các ComboBox
            cboHopDong.SelectedIndex = -1;
            cboKyThu.DataSource = null; // Xóa danh sách kỳ cũ

            // Xóa trắng các TextBox
            txtSoTien.Clear();
            txtGhiChu.Clear();

            // Đưa ngày về mặc định
            txtNgay.Text = DateTime.Now.ToString("dd/MM/yyyy");

            // Xóa dữ liệu trên Grid
            dataGridView.DataSource = null;

            MessageBox.Show("Đã làm mới thông tin nhập liệu.", "Thông báo");
        }
    }
}
