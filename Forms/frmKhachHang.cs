using Microsoft.VisualBasic;
using QLBHTG.QuanLyBanHangTG.Data;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClosedXML.Excel;

namespace QLBHTG
{
    public partial class frmKhachHang : Form
    {
        QLBHTGDbContext context = new QLBHTGDbContext();
        bool xuLyThem = false;
        int id;
        public frmKhachHang()
        {
            InitializeComponent();
        }
        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            txtHoVaTen.Enabled = giaTri;
            txtDienThoai.Enabled = giaTri;
            txtDiaChi.Enabled = giaTri;
            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
            btnTimKiem.Enabled = !giaTri;
            btnNhap.Enabled = !giaTri;
            btnXuat.Enabled = !giaTri;
        }
        BindingSource bindingSource = new BindingSource();
        private void frmKhachHang_Load(object sender, EventArgs e)
        {
            
            BatTatChucNang(false);
            List<KhachHang> kh = new List<KhachHang>();
            kh = context.KhachHang.ToList();
            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = kh;
            txtHoVaTen.DataBindings.Clear();
            txtHoVaTen.DataBindings.Add("Text", bindingSource, "HoVaTen", false, DataSourceUpdateMode.Never);
            txtDienThoai.DataBindings.Clear();
            txtDienThoai.DataBindings.Add("Text", bindingSource, "DienThoai", false, DataSourceUpdateMode.Never);
            txtDiaChi.DataBindings.Clear();
            txtDiaChi.DataBindings.Add("Text", bindingSource, "DiaChi", false, DataSourceUpdateMode.Never);
            txtSoCCCD.DataBindings.Clear();
            txtSoCCCD.DataBindings.Add("Text", bindingSource, "SoCCCD", false, DataSourceUpdateMode.Never);
            dataGridView.DataSource = bindingSource;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            txtHoVaTen.Clear();
            txtDienThoai.Clear();
            txtDiaChi.Clear();
            txtSoCCCD.Clear();
            txtHoVaTen.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem có dòng nào đang được chọn không
            if (dataGridView.CurrentRow == null || dataGridView.Rows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần sửa!", "Thông báo");
                return;
            }

            xuLyThem = false; // Xác định đây là chế độ Sửa (Update)
            BatTatChucNang(true); // Mở khóa các ô TextBox và nút Lưu/Hủy

            // 2. Lấy ID của dòng đang chọn (Dùng TryParse sẽ an toàn hơn)
            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());

            // 3. Đưa con trỏ vào ô Họ tên để bắt đầu sửa
            txtHoVaTen.Focus();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra các trường bắt buộc (Validation)
            if (string.IsNullOrWhiteSpace(txtHoVaTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ và tên khách hàng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtHoVaTen.Focus();
                return;
            }

            // BỔ SUNG: Kiểm tra CCCD cho đồ án trả góp
            if (string.IsNullOrWhiteSpace(txtSoCCCD.Text))
            {
                MessageBox.Show("Số CCCD là bắt buộc để làm hồ sơ trả góp!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSoCCCD.Focus();
                return;
            }

            try
            {
                if (xuLyThem)
                {
                    // CHẾ ĐỘ THÊM MỚI
                    KhachHang kh = new KhachHang();
                    kh.HoVaTen = txtHoVaTen.Text;
                    kh.DienThoai = txtDienThoai.Text;
                    kh.DiaChi = txtDiaChi.Text;
                    kh.SoCCCD = txtSoCCCD.Text; // Bổ sung lưu CCCD

                    context.KhachHang.Add(kh);
                }
                else
                {
                    // CHẾ ĐỘ SỬA
                    KhachHang kh = context.KhachHang.Find(id);
                    if (kh != null)
                    {
                        kh.HoVaTen = txtHoVaTen.Text;
                        kh.DienThoai = txtDienThoai.Text;
                        kh.DiaChi = txtDiaChi.Text;
                        kh.SoCCCD = txtSoCCCD.Text; // Bổ sung cập nhật CCCD

                        context.KhachHang.Update(kh);
                    }
                }

                // 2. Lưu thay đổi xuống CSDL
                context.SaveChanges();

                MessageBox.Show("Đã lưu dữ liệu khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 3. Load lại Form và khóa các ô nhập liệu
                frmKhachHang_Load(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu dữ liệu: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem có dòng nào để xóa không
            if (dataGridView.CurrentRow == null || dataGridView.Rows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa!", "Thông báo");
                return;
            }

            // 2. Xác nhận xóa
            if (MessageBox.Show("Xác nhận xóa khách hàng " + txtHoVaTen.Text + "?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());

                    // 3. Kiểm tra xem khách hàng này đã có hóa đơn chưa (Ràng buộc dữ liệu)
                    bool daCoHoaDon = context.HoaDon.Any(hd => hd.KhachHangID == id);
                    if (daCoHoaDon)
                    {
                        MessageBox.Show("Không thể xóa khách hàng này vì đã có lịch sử hóa đơn trả góp!",
                                        "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // 4. Thực hiện xóa nếu không vướng hóa đơn
                    KhachHang kh = context.KhachHang.Find(id);
                    if (kh != null)
                    {
                        context.KhachHang.Remove(kh);
                        context.SaveChanges();

                        MessageBox.Show("Đã xóa khách hàng thành công!", "Thông báo");
                        frmKhachHang_Load(sender, e);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi hệ thống");
                }
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmKhachHang_Load(sender, e);
            dataGridView.Focus();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {// 1. Hiện hộp thoại nhập liệu (Yêu cầu thêm using Microsoft.VisualBasic;)
            string tuKhoa = Interaction.InputBox("Nhập tên, số điện thoại hoặc số CCCD cần tìm:", "Tìm kiếm khách hàng", "");

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                tuKhoa = tuKhoa.Trim().ToLower();

                // 2. Lọc dữ liệu từ context
                // (Đây là ví dụ cho Khách hàng, nếu dùng cho Nhân viên bạn đổi context.KhachHang thành context.NhanVien)
                var ketQua = context.KhachHang
                    .Where(kh => kh.HoVaTen.ToLower().Contains(tuKhoa) ||
                                 kh.DienThoai.Contains(tuKhoa) ||
                                 kh.SoCCCD.Contains(tuKhoa))
                    .ToList();

                // 3. Hiển thị lên DataGridView thông qua bindingSource của bạn
                bindingSource.DataSource = ketQua;

                if (ketQua.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy kết quả nào khớp với từ khóa!", "Thông báo");
                    // Load lại toàn bộ danh sách để bảng không bị trống
                    bindingSource.DataSource = context.KhachHang.ToList();
                }
            }
            else
            {
                // Nếu người dùng nhấn Cancel hoặc xóa hết chữ thì hiện lại tất cả
                bindingSource.DataSource = context.KhachHang.ToList();
            }
        }

        private void btnNhap_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Nhập dữ liệu Khách hàng từ Excel";
            openFileDialog.Filter = "Tập tin Excel|*.xls;*.xlsx";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();
                    using (XLWorkbook workbook = new XLWorkbook(openFileDialog.FileName))
                    {
                        IXLWorksheet worksheet = workbook.Worksheet(1);
                        bool firstRow = true;
                        string readRange = "1:1";
                        foreach (IXLRow row in worksheet.RowsUsed())
                        {
                            if (firstRow)
                            {
                                readRange = string.Format("{0}:{1}", 1, row.LastCellUsed().Address.ColumnNumber);
                                foreach (IXLCell cell in row.Cells(readRange))
                                    table.Columns.Add(cell.Value.ToString());
                                firstRow = false;
                            }
                            else
                            {
                                table.Rows.Add();
                                int cellIndex = 0;
                                foreach (IXLCell cell in row.Cells(readRange))
                                {
                                    table.Rows[table.Rows.Count - 1][cellIndex] = cell.Value.ToString();
                                    cellIndex++;
                                }
                            }
                        }
                        if (table.Rows.Count > 0)
                        {
                            foreach (DataRow r in table.Rows)
                            {
                                KhachHang kh = new KhachHang();
                                // Gán giá trị cho 3 thuộc tính của khách hàng
                                kh.HoVaTen = r["HoVaTen"].ToString();
                                kh.DienThoai = r["DienThoai"].ToString();
                                kh.DiaChi = r["DiaChi"].ToString();
                                context.KhachHang.Add(kh);
                            }
                            context.SaveChanges();
                            MessageBox.Show("Đã nhập thành công " + table.Rows.Count + " khách hàng.", "Thành công");
                            frmKhachHang_Load(sender, e);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất dữ liệu Khách hàng ra Excel";
            saveFileDialog.Filter = "Tập tin Excel|*.xlsx";
            saveFileDialog.FileName = "KhachHang_" + DateTime.Now.ToString("ddMMyyyy") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();
                    // Khai báo 4 cột để xuất
                    table.Columns.AddRange(new DataColumn[4] {
                new DataColumn("ID", typeof(int)),
                new DataColumn("HoVaTen", typeof(string)),
                new DataColumn("DienThoai", typeof(string)),
                new DataColumn("DiaChi", typeof(string))
            });

                    var dsKhachHang = context.KhachHang.ToList();
                    foreach (var kh in dsKhachHang)
                    {
                        table.Rows.Add(kh.ID, kh.HoVaTen, kh.DienThoai, kh.DiaChi);
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "KhachHang");
                        sheet.Columns().AdjustToContents(); // Tự căn chỉnh độ rộng cột
                        wb.SaveAs(saveFileDialog.FileName);
                        MessageBox.Show("Xuất dữ liệu khách hàng thành công!", "Thông báo");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
