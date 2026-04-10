using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using QLBHTG.QuanLyBanHangTG.Data;

namespace QLBHTG.Forms
{
    public partial class frmHopDong : Form
    {
        QLBHTGDbContext context = new QLBHTGDbContext();
        int _maHD;
        public frmHopDong()
        {
            InitializeComponent();
            if (cboHoaDon.Text == "")
            {
                MessageBox.Show("Chọn hóa đơn!");
                return;
            }

            if (txtTraTruoc.Text == "")
            {
                MessageBox.Show("Nhập tiền trả trước!");
                return;
            }

            if (cboKyHan.Text == "")
            {
                MessageBox.Show("Chọn kỳ hạn!");
                return;
            }
        }

        private void txtTraTruoc_TextChanged(object sender, EventArgs e)
        {
            TinhToanTaiChinh();
            try
            {
                // Xóa dấu phẩy định dạng để parse số
                decimal tongTien = decimal.Parse(txtTongTien.Text.Replace(",", ""), System.Globalization.NumberStyles.AllowThousands);
                decimal traTruoc = 0;
                decimal.TryParse(txtTraTruoc.Text, out traTruoc);

                if (traTruoc > tongTien)
                {
                    txtTienVay.Text = "0";
                    return;
                }

                decimal tienVay = tongTien - traTruoc;
                txtTienVay.Text = tienVay.ToString("N0");

                if (!string.IsNullOrEmpty(cboKyHan.Text) && !string.IsNullOrEmpty(txtLaiSuat.Text))
                {
                    int kyHan = int.Parse(cboKyHan.Text);
                    decimal laiSuat = decimal.Parse(txtLaiSuat.Text) / 100;

                    // Tính tiền mỗi tháng (Gốc + Lãi chia đều)
                    decimal tienThang = (tienVay + (tienVay * laiSuat)) / kyHan;
                    txtTienThang.Text = tienThang.ToString("N0");
                }
            }
            catch { }
        }

        private void btnTaoLich_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtTienVay.Text) || cboKyHan.SelectedIndex == -1) return;

            dataGridView.Rows.Clear();
            int kyHan = int.Parse(cboKyHan.Text);
            decimal tienVay = decimal.Parse(txtTienVay.Text.Replace(",", ""));
            decimal laiSuat = decimal.Parse(txtLaiSuat.Text) / 100;

            decimal gocThang = tienVay / kyHan;

            for (int i = 1; i <= kyHan; i++)
            {
                decimal laiThang = (cboPhuongThuc.Text == "Cố định")
                                   ? (tienVay * laiSuat)
                                   : ((tienVay - gocThang * (i - 1)) * laiSuat);

                dataGridView.Rows.Add(
                    i,
                    DateTime.Now.AddMonths(i).ToString("dd/MM/yyyy"),
                    gocThang.ToString("N0"),
                    laiThang.ToString("N0"),
                    (gocThang + laiThang).ToString("N0")
                );
            }
        }

        private void frmHopDong_Load(object sender, EventArgs e)
        {
            CaiDatGiaoDien();
            LoadDanhSachHoaDon();
                
        }
        private void CaiDatGiaoDien()
        {
            txtKhachHang.ReadOnly = true;
            txtTongTien.ReadOnly = true;
            txtTienVay.ReadOnly = true;
            txtTienThang.ReadOnly = true;

            cboKyHan.Items.Clear();
            cboKyHan.Items.AddRange(new string[] { "6", "12", "24" });

            cboPhuongThuc.Items.Clear();
            cboPhuongThuc.Items.AddRange(new string[] { "Dư nợ giảm dần", "Cố định" });
            cboPhuongThuc.SelectedIndex = 1; // Mặc định cố định

            // Cấu hình DataGridView
            dataGridView.Rows.Clear();
            dataGridView.ColumnCount = 5;
            dataGridView.Columns[0].Name = "Kỳ Hạn";
            dataGridView.Columns[1].Name = "Ngày đến hạn";
            dataGridView.Columns[2].Name = "Tiền gốc";
            dataGridView.Columns[3].Name = "Tiền lãi";
            dataGridView.Columns[4].Name = "Tổng tiền";
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        private void LoadDanhSachHoaDon()
        {
            try
            {
                // Thử lấy TẤT CẢ hóa đơn để kiểm tra xem ComboBox có hiện gì không
                var dsHoaDon = context.HoaDon.ToList();

                cboHoaDon.SelectedIndexChanged -= cboHoaDon_SelectedIndexChanged;
                cboHoaDon.DataSource = dsHoaDon;
                cboHoaDon.DisplayMember = "ID";
                cboHoaDon.ValueMember = "ID";
                cboHoaDon.SelectedIndex = -1;
                cboHoaDon.SelectedIndexChanged += cboHoaDon_SelectedIndexChanged;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
        private void TinhToanTaiChinh()
        {
            try
            {
                if (string.IsNullOrEmpty(txtTongTien.Text)) return;

                decimal tongTien = decimal.Parse(txtTongTien.Text.Replace(",", ""));
                decimal traTruoc = 0;
                decimal.TryParse(txtTraTruoc.Text.Replace(",", ""), out traTruoc);

                decimal tienVay = tongTien - traTruoc;
                txtTienVay.Text = tienVay.ToString("N0");

                if (cboKyHan.SelectedIndex != -1 && !string.IsNullOrEmpty(txtLaiSuat.Text))
                {
                    int kyHan = int.Parse(cboKyHan.Text);
                    decimal laiSuatThang = decimal.Parse(txtLaiSuat.Text) / 100;
                    decimal tienMoiThang = (tienVay / kyHan) + (tienVay * laiSuatThang);
                    txtTienThang.Text = tienMoiThang.ToString("N0");
                }
            }
            catch { }
        }
        private bool KiemTraDuLieu()
        {
            if (cboHoaDon.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn Mã hóa đơn!");
                return false;
            }
            if (string.IsNullOrEmpty(txtLaiSuat.Text) || !decimal.TryParse(txtLaiSuat.Text, out _))
            {
                MessageBox.Show("Lãi suất không hợp lệ!");
                return false;
            }
            if (cboKyHan.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn kỳ hạn thanh toán!");
                return false;
            }
            return true;
        }
        void ResetForm()
        {
            txtTraTruoc.Clear();
            txtTienVay.Clear();
            txtTienThang.Clear();
            dataGridView.Rows.Clear();
        }
        private void txtTraTruoc_Leave(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtTraTruoc.Text, out decimal value))
            {
                txtTraTruoc.Text = value.ToString("N0");
            }
        }

        private void txtTraTruoc_Enter(object sender, EventArgs e)
        {
            // Khi người dùng click vào để sửa thì xóa dấu phẩy đi cho dễ gõ
            txtTraTruoc.Text = txtTraTruoc.Text.Replace(",", "");
        }
        private void cboHoaDon_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Kiểm tra kỹ xem SelectedValue có null không
            if (cboHoaDon.SelectedValue == null) return;

            try
            {
                // 1. KHAI BÁO TRƯỚC (Đặt dòng này lên đầu)
                int maHD = Convert.ToInt32(cboHoaDon.SelectedValue);

                // 2. SỬ DỤNG SAU (Dùng biến maHD đã khai báo ở trên)
                lblMaHD.Text = "HD-" + maHD;

                // Tiếp tục dùng maHD để tìm hóa đơn
                var hd = context.HoaDon
                            .Include(x => x.KhachHang)
                            .Include(x => x.HoaDon_ChiTiet)
                            .AsNoTracking()
                            .FirstOrDefault(x => x.ID == maHD); // Sử dụng maHD ở đây nữa

                if (hd != null)
                {
                    txtKhachHang.Text = hd.KhachHang?.HoVaTen ?? "Không có tên";
                    decimal tongTien = hd.HoaDon_ChiTiet.Sum(ct => (decimal)(ct.SoLuongBan * ct.DonGiaBan));
                    txtTongTien.Text = tongTien.ToString("N0");
                    TinhToanTaiChinh();
                }
            }
            catch { }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem đã tạo lịch trên Grid chưa
            if (dataGridView.Rows.Count == 0 || (dataGridView.Rows.Count == 1 && dataGridView.Rows[0].IsNewRow))
            {
                MessageBox.Show("Hãy tạo lịch trước!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Kiểm tra xem đã chọn Hóa đơn chưa
            if (cboHoaDon.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Tạo đối tượng Hợp đồng
                var hdTragop = new HopDongTraGop
                {
                    HoaDonID = Convert.ToInt32(cboHoaDon.SelectedValue),
                    NgayBatDau = dtpNgayBatDau.Value,
                    KyHan = int.Parse(cboKyHan.Text),
                    // Sử dụng hàm xử lý chuỗi số an toàn
                    TienTraTruoc = ChuyenDoiSo(txtTraTruoc.Text),
                    SoTienVay = ChuyenDoiSo(txtTienVay.Text),
                    PhuongThucTinhLai = cboPhuongThuc.Text,
                    TrangThai = "Đang nợ",
                };

                context.HopDongTraGop.Add(hdTragop);
                context.SaveChanges(); // Lưu lần 1 để lấy hdTragop.ID

                // 3. Lưu chi tiết lịch thanh toán
                foreach (DataGridViewRow row in dataGridView.Rows)
                {
                    if (row.IsNewRow) continue;

                    var lich = new LichThanhToan
                    {
                        HopDongTraGopID = hdTragop.ID, // ID vừa sinh ra ở trên
                        KyThu = Convert.ToInt32(row.Cells[0].Value),
                        // Xử lý ngày tháng an toàn
                        NgayDenHan = DateTime.ParseExact(row.Cells[1].Value.ToString(), "dd/MM/yyyy", null),
                        TienGoc = ChuyenDoiSo(row.Cells[2].Value.ToString()),
                        TienLai = ChuyenDoiSo(row.Cells[3].Value.ToString()),
                        SoTienPhaiTra = ChuyenDoiSo(row.Cells[4].Value.ToString()),
                        TrangThai = "Chưa trả"
                    };
                    context.LichThanhToan.Add(lich);
                }

                context.SaveChanges(); // Lưu lần 2 cho bảng lịch
                MessageBox.Show("Lưu hợp đồng và lịch thanh toán thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                // Hiện lỗi chi tiết để debug (InnerException thường chứa lỗi thực sự từ SQL)
                string errorMsg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                MessageBox.Show("Lỗi lưu hợp đồng: " + errorMsg, "Lỗi Hệ Thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Hàm bổ trợ để tránh lỗi parse dấu phẩy/chấm tùy theo cài đặt máy tính
        private decimal ChuyenDoiSo(string text)
        {
            if (string.IsNullOrEmpty(text)) return 0;
            // Loại bỏ dấu phẩy phân cách hàng nghìn và khoảng trắng
            string cleanValue = text.Replace(",", "").Replace(".", "").Trim();
            decimal.TryParse(cleanValue, out decimal result);
            return result;
        }

        private void txtLaiSuat_TextChanged(object sender, EventArgs e)
        {
            TinhToanTaiChinh();
        }

        private void cboKyHan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboKyHan.SelectedIndex == -1) return;

            // Gán lãi suất tương ứng TRƯỚC khi tính toán
            switch (cboKyHan.Text)
            {
                case "6": txtLaiSuat.Text = "0.001"; break;
                case "12": txtLaiSuat.Text = "0.002"; break;
                case "24": txtLaiSuat.Text = "0.004"; break;
                default: txtLaiSuat.Text = "0"; break;
            }

            TinhToanTaiChinh();
        }
    }
}
