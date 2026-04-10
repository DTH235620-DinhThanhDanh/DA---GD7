using QLBHTG.QuanLyBanHangTG.Data;
using BC = BCrypt.Net.BCrypt;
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
    public partial class frmNhanVien : Form
    {
        QLBHTGDbContext context = new QLBHTGDbContext();
        bool xuLyThem = false;
        int id;
        public frmNhanVien()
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
            txtTenDangNhap.Enabled = giaTri;
            txtMatKhau.Enabled = giaTri;
            cboQuyenHan.Enabled = giaTri;
            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
            btnTimKiem.Enabled = !giaTri;
            btnNhap.Enabled = !giaTri;
            btnXuat.Enabled = !giaTri;
        }
        // Khai báo biến toàn cục (nằm ngoài các hàm)
        BindingSource binNhanVien = new BindingSource();

        private void frmNhanVien_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            dataGridView.AutoGenerateColumns = false;

            // 1. Lấy dữ liệu
            var danhSachNV = context.NhanVien.ToList();
            binNhanVien.DataSource = danhSachNV;

            // 2. Binding cho các TextBox (Xóa cũ - Thêm mới)
            txtHoVaTen.DataBindings.Clear();
            txtHoVaTen.DataBindings.Add("Text", binNhanVien, "HoVaTen", true, DataSourceUpdateMode.Never);

            txtDienThoai.DataBindings.Clear();
            txtDienThoai.DataBindings.Add("Text", binNhanVien, "DienThoai", true, DataSourceUpdateMode.Never);

            txtDiaChi.DataBindings.Clear();
            txtDiaChi.DataBindings.Add("Text", binNhanVien, "DiaChi", true, DataSourceUpdateMode.Never);

            txtTenDangNhap.DataBindings.Clear();
            txtTenDangNhap.DataBindings.Add("Text", binNhanVien, "TenDangNhap", true, DataSourceUpdateMode.Never);

            // 3. Xử lý riêng cho Quyền hạn (Nếu lưu Boolean: True = Quản lý, False = Nhân viên)
            cboQuyenHan.DataBindings.Clear();
            Binding bQuyen = new Binding("SelectedIndex", binNhanVien, "QuyenHan", true, DataSourceUpdateMode.Never);
            // Ép kiểu đảm bảo máy hiểu là số nguyên
            binNhanVien.CurrentChanged += (s, args) => {
                if (binNhanVien.Current is NhanVien nv)
                {
                    // Ép kiểu an toàn tuyệt đối: 
                    // Nếu nv.QuyenHan là 1 (hoặc true) -> Chọn Index 0 (Quản lý)
                    // Ngược lại -> Chọn Index 1 (Nhân viên)
                    try
                    {
                        int qhValue = Convert.ToInt32(nv.QuyenHan);
                        cboQuyenHan.SelectedIndex = (qhValue == 1) ? 0 : 1;
                    }
                    catch
                    {
                        cboQuyenHan.SelectedIndex = 1; // Mặc định nếu lỗi
                    }
                }
            };

            dataGridView.DataSource = binNhanVien;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            txtHoVaTen.Clear();
            txtDienThoai.Clear();
            txtDiaChi.Clear();
            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            cboQuyenHan.Text = "";
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem có nhân viên nào đang được chọn không
            if (dataGridView.CurrentRow == null || dataGridView.Rows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa!", "Thông báo");
                return;
            }

            xuLyThem = false;
            BatTatChucNang(true);

            // 2. KHÓA ô Tên đăng nhập (Không cho sửa Username)
            txtTenDangNhap.Enabled = false;

            // 3. Lấy ID để chuẩn bị lưu
            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());

            // 4. Tập trung vào ô Họ tên để bắt đầu chỉnh sửa
            txtHoVaTen.Focus();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa!", "Thông báo");
                return;
            }

            int idXoa = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value.ToString());
            if (MessageBox.Show("Xác nhận xóa nhân viên " + txtHoVaTen.Text + "?", "Xác nhận",
        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    // 4. KIỂM TRA RÀNG BUỘC: Nhân viên đã lập hóa đơn chưa?
                    bool daLapHoaDon = context.HoaDon.Any(hd => hd.NhanVienID == idXoa);
                    if (daLapHoaDon)
                    {
                        MessageBox.Show("Không thể xóa nhân viên này vì đã có lịch sử lập hóa đơn trả góp!",
                                        "Thông báo lỗi", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                    }

                    NhanVien nv = context.NhanVien.Find(idXoa);
                    if (nv != null)
                    {
                        context.NhanVien.Remove(nv);
                        context.SaveChanges();
                        MessageBox.Show("Đã xóa nhân viên thành công!", "Thông báo");
                        frmNhanVien_Load(sender, e);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi hệ thống: " + ex.Message);
                }
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra rỗng (Validation) - Giữ nguyên của bạn
            if (string.IsNullOrWhiteSpace(txtHoVaTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ và tên nhân viên?", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập?", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                if (xuLyThem)
                {
                    // 2. BỔ SUNG: Kiểm tra trùng tên đăng nhập trước khi thêm
                    bool trungTen = context.NhanVien.Any(x => x.TenDangNhap == txtTenDangNhap.Text);
                    if (trungTen)
                    {
                        MessageBox.Show("Tên đăng nhập này đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (string.IsNullOrWhiteSpace(txtMatKhau.Text))
                    {
                        MessageBox.Show("Vui lòng nhập mật khẩu cho nhân viên mới?", "Lỗi");
                        return;
                    }

                    NhanVien nv = new NhanVien();
                    nv.HoVaTen = txtHoVaTen.Text;
                    nv.DienThoai = txtDienThoai.Text;
                    nv.DiaChi = txtDiaChi.Text;
                    nv.TenDangNhap = txtTenDangNhap.Text;
                    nv.MatKhau = BC.HashPassword(txtMatKhau.Text);
                    // Cẩn thận: Index 0 thường là Quản lý, 1 là Nhân viên
                    nv.QuyenHan = (cboQuyenHan.SelectedIndex == 0) ? 1 : 0;

                    context.NhanVien.Add(nv);
                }
                else
                {
                    // CHẾ ĐỘ SỬA
                    NhanVien nv = context.NhanVien.Find(id);
                    if (nv != null)
                    {
                        nv.HoVaTen = txtHoVaTen.Text;
                        nv.DienThoai = txtDienThoai.Text;
                        nv.DiaChi = txtDiaChi.Text;
                        // Lưu ý: Thường không cho sửa TenDangNhap để đảm bảo an toàn hệ thống
                        nv.QuyenHan = (cboQuyenHan.SelectedIndex == 0) ? 1 : 0;

                        if (!string.IsNullOrWhiteSpace(txtMatKhau.Text))
                        {
                            nv.MatKhau = BC.HashPassword(txtMatKhau.Text);
                        }
                        else
                        {
                            // Nếu để trống mật khẩu khi sửa, EF sẽ không cập nhật cột này
                            context.Entry(nv).Property(x => x.MatKhau).IsModified = false;
                        }
                        context.NhanVien.Update(nv);
                    }
                }

                context.SaveChanges();
                MessageBox.Show("Đã lưu thông tin nhân viên thành công!", "Thông báo");
                frmNhanVien_Load(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu dữ liệu: " + ex.Message, "Lỗi hệ thống");
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmNhanVien_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            // Hiện hộp thoại nhập liệu
            string tuKhoa = Interaction.InputBox("Nhập tên, số điện thoại hoặc tên đăng nhập cần tìm:", "Tìm kiếm nhân viên", "");

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                tuKhoa = tuKhoa.Trim().ToLower();

                // Lọc dữ liệu từ context
                var ketQua = context.NhanVien
                    .Where(nv => nv.HoVaTen.ToLower().Contains(tuKhoa) ||
                                 nv.TenDangNhap.ToLower().Contains(tuKhoa) ||
                                 nv.DienThoai.Contains(tuKhoa))
                    .ToList();

                // Hiển thị lên DataGridView
                binNhanVien.DataSource = ketQua;

                if (ketQua.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy kết quả nào!", "Thông báo");
                    // Load lại toàn bộ danh sách nếu muốn
                    binNhanVien.DataSource = context.NhanVien.ToList();
                }
            }
            else
            {
                // Nếu người dùng nhấn Cancel hoặc để trống thì hiện lại tất cả
                binNhanVien.DataSource = context.NhanVien.ToList();
            }
        }

        private void btnNhap_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Nhập dữ liệu Nhân viên từ Excel";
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
                                NhanVien nv = new NhanVien();
                                nv.HoVaTen = r["HoVaTen"].ToString();
                                nv.DienThoai = r["DienThoai"].ToString();
                                nv.DiaChi = r["DiaChi"].ToString();
                                nv.TenDangNhap = r["TenDangNhap"].ToString();

                                // Mật khẩu mặc định là 123456 và được mã hóa
                                nv.MatKhau = BC.HashPassword("123");

                                // Xử lý quyền hạn: Excel để "Quản trị" hoặc "1" là true
                                string qh = r["QuyenHan"].ToString();
                                nv.QuyenHan = (qh == "Quản trị" || qh == "1") ? 1 : 0;

                                context.NhanVien.Add(nv);
                            }
                            context.SaveChanges();
                            MessageBox.Show("Đã nhập thành công " + table.Rows.Count + " nhân viên. Mật khẩu mặc định là 123456.", "Thông báo");
                            frmNhanVien_Load(sender, e);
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
            saveFileDialog.Title = "Xuất dữ liệu Nhân viên ra Excel";
            saveFileDialog.Filter = "Tập tin Excel|*.xlsx";
            saveFileDialog.FileName = "NhanVien_" + DateTime.Now.ToString("ddMMyyyy") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();
                    table.Columns.AddRange(new DataColumn[] {
                new DataColumn("ID", typeof(int)),
                new DataColumn("HoVaTen", typeof(string)),
                new DataColumn("DienThoai", typeof(string)),
                new DataColumn("DiaChi", typeof(string)),
                new DataColumn("TenDangNhap", typeof(string)),
                new DataColumn("QuyenHan", typeof(string))
            });

                    var dsNhanVien = context.NhanVien.ToList();
                    foreach (var nv in dsNhanVien)
                    {
                        table.Rows.Add(
                            nv.ID,
                            nv.HoVaTen,
                            nv.DienThoai,
                            nv.DiaChi,
                            nv.TenDangNhap,
                            nv.QuyenHan == 1 ? "Quản trị" : "Nhân viên"
                        );
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "DanhSachNhanVien");
                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDialog.FileName);
                        MessageBox.Show("Xuất dữ liệu thành công!", "Thông báo");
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
