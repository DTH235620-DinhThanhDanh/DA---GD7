using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using QLBHTG.Forms;
using QLBHTG.QuanLyBanHangTG.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLBHTG
{
    public partial class frmHoaDon : Form
    {
        QLBHTGDbContext context = new QLBHTGDbContext();
        int id;
        public frmHoaDon()
        {
            InitializeComponent();
        }
        private void frmHoaDon_Load(object sender, EventArgs e)
        {
            dataGridView.AutoGenerateColumns = false;

            List<DanhSachHoaDon> hd = new List<DanhSachHoaDon>();
            hd = context.HoaDon.Select(r => new DanhSachHoaDon
            {
                ID = r.ID,
                NhanVienID = r.NhanVienID,
                HoVaTenNhanVien = r.NhanVien.HoVaTen,
                KhachHangID = r.KhachHangID,
                HoVaTenKhachHang = r.KhachHang.HoVaTen,
                NgayLap = r.NgayLap,
                GhiChuHoaDon = r.GhiChuHoaDon,
                TongTienHoaDon = r.HoaDon_ChiTiet.Sum(r => r.SoLuongBan * r.DonGiaBan),
                HinhThucThanhToan = r.HinhThucThanhToan,
                XemChiTiet = "Xem chi tiết"
            }).ToList();
            dataGridView.DataSource = hd;
        }

        private void btnLapHoaDon_Click(object sender, EventArgs e)
        {
            using (frmHoaDon_ChiTiet f = new frmHoaDon_ChiTiet())
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    frmHoaDon_Load(sender, e); // Load lại dữ liệu sau khi thêm
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["colID"].Value.ToString());
            using (frmHoaDon_ChiTiet chiTiet = new frmHoaDon_ChiTiet(id))
            {
                chiTiet.ShowDialog();
            }
        }

        private void btnInHoaDon_Click(object sender, EventArgs e)
        {

        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất danh sách Hóa đơn Trả góp ra Excel";
            saveFileDialog.Filter = "Tập tin Excel|*.xlsx";
            saveFileDialog.FileName = "HoaDonTraGop_" + DateTime.Now.ToString("ddMMyyyy") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();
                    // 1. Khai báo đầy đủ các cột tương ứng với dữ liệu trả góp
                    table.Columns.AddRange(new DataColumn[] {
                new DataColumn("Mã HĐ", typeof(int)),
                new DataColumn("Nhân viên lập", typeof(string)),
                new DataColumn("Tên Khách hàng", typeof(string)),
                new DataColumn("Ngày lập", typeof(DateTime)),
                new DataColumn("Tổng tiền", typeof(decimal)),
                new DataColumn("Hình thức thanh toán", typeof(string)),
                new DataColumn("Ghi chú", typeof(string))
            });

                    // 2. Lấy dữ liệu từ Context (đảm bảo đã Include NhanVien và KhachHang)
                    var dsHoaDon = context.HoaDon.ToList();

                    foreach (var r in dsHoaDon)
                    {
                        table.Rows.Add(
                            r.ID,
                            r.NhanVien?.HoVaTen,
                            r.KhachHang?.HoVaTen,
                            r.NgayLap,
                            r.HinhThucThanhToan,
                            r.GhiChuHoaDon
                        );
                    }

                    // 3. Xuất file bằng ClosedXML
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "HoaDon");

                        // Định dạng tiêu đề cho chuyên nghiệp
                        var headerRow = sheet.FirstRow();
                        headerRow.Style.Font.Bold = true;
                        headerRow.Style.Fill.BackgroundColor = XLColor.LightBlue;

                        // Định dạng tiền tệ cho các cột số tiền
                        sheet.Column(5).Style.NumberFormat.Format = "#,##0"; // Tổng tiền
                        sheet.Column(6).Style.NumberFormat.Format = "#,##0"; // Trả trước

                        sheet.Columns().AdjustToContents(); // Tự động căn độ rộng

                        wb.SaveAs(saveFileDialog.FileName);
                        MessageBox.Show("Xuất danh sách hóa đơn trả góp thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xuất: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = Microsoft.VisualBasic.Interaction.InputBox("Nhập tên khách hàng cần tìm:", "Tìm kiếm");
            if (!string.IsNullOrEmpty(tuKhoa))
            {
                var context = new QLBHTGDbContext();
                var ketQua = context.HoaDon
                    .Where(r => r.KhachHang.HoVaTen.Contains(tuKhoa))
                    .Select(r => new DanhSachHoaDon
                    {
                        ID = r.ID,
                        HoVaTenKhachHang = r.KhachHang.HoVaTen,
                        // ... copy y hệt phần Select trong hàm Load ...
                    }).ToList();
                dataGridView.DataSource = ketQua;
            }
        }

        private void dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Kiểm tra nếu người dùng bấm đúng vào cột "Chi tiết"
            if (dataGridView.Columns[e.ColumnIndex].Name == "XemChiTiet" && e.RowIndex >= 0)
            {
                // 1. Lấy ID hóa đơn của dòng đang chọn
                int maHD = (int)dataGridView.Rows[e.RowIndex].Cells["colID"].Value;

                // 2. Khởi tạo Form Chi tiết và truyền mã hóa đơn sang
                frmHoaDon_ChiTiet f = new frmHoaDon_ChiTiet(maHD);
                f.ShowDialog(); // Hiển thị dưới dạng cửa sổ con
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem người dùng có chọn dòng nào trên Grid không
            if (dataGridView.CurrentRow == null) return;

            // 2. Lấy ID từ Grid (Lưu ý: Tên cột phải khớp với tên trong Grid của bạn)
            int maHD = Convert.ToInt32(dataGridView.CurrentRow.Cells["colID"].Value);

            // 3. Hỏi xác nhận
            if (MessageBox.Show($"Bạn có chắc chắn muốn xóa hóa đơn số {maHD}?\nLưu ý: Hành động này sẽ xóa tất cả chi tiết và hợp đồng liên quan!",
                "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                using (var db = new QLBHTGDbContext())
                {
                    // Tìm hóa đơn kèm theo các bảng con để xóa sạch một lần (Cascade Delete)
                    var hd = db.HoaDon
                               .Include(h => h.HoaDon_ChiTiet)
                               .Include(h => h.HopDongTraGop)
                               .FirstOrDefault(h => h.ID == maHD);

                    if (hd != null)
                    {
                        try
                        {
                            // Xóa hóa đơn (Nếu SQL Server được cấu hình Cascade, nó sẽ tự xóa con)
                            db.HoaDon.Remove(hd);
                            db.SaveChanges();

                            MessageBox.Show("Xóa hóa đơn thành công!", "Thông báo");
                            frmHoaDon_Load(sender, e); // Gọi lại hàm load lại Grid của bạn
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Không thể xóa hóa đơn này vì đã có dữ liệu thanh toán liên quan!\nLỗi: " + ex.Message);
                        }
                    }
                }
            }
        }

        private void btnTaoHopDong_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem người dùng đã chọn hóa đơn nào trên lưới chưa
            if (dataGridView.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn để tạo hợp đồng!", "Thông báo");
                return;
            }

            // 2. Lấy ID hóa đơn từ dòng đang chọn (Đảm bảo tên cột là "ID" hoặc index đúng)
            int maHD = (int)dataGridView.CurrentRow.Cells["colID"].Value;

            // 3. Kiểm tra xem hình thức của hóa đơn này có phải là "Trả góp" không
            string hinhThuc = dataGridView.CurrentRow.Cells["HinhThucThanhToan"].Value.ToString();
            if (hinhThuc != "Trả góp")
            {
                MessageBox.Show("Chỉ hóa đơn trả góp mới cần tạo hợp đồng!", "Thông báo");
                return;
            }

            // 4. Mở form Hợp đồng và truyền mã hóa đơn sang
            frmHopDong f = new frmHopDong();
            f.ShowDialog();
        }
    }
}
