using QLBHTG.QuanLyBanHangTG.Data;
using Microsoft.VisualBasic;
using System.IO;
using ExcelDataReader;
using Microsoft.EntityFrameworkCore.ChangeTracking;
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
    public partial class frmSanPham : Form
    {
        QLBHTGDbContext context = new QLBHTGDbContext();
        bool xuLyThem = false;
        int id;
        string imagesFolder = Application.StartupPath.Replace("bin\\Debug\\net8.0-windows", "Images\\");
        public frmSanPham()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            cboHangSanXuat.Enabled = giaTri;
            cboLoaiSanPham.Enabled = giaTri;
            txtTenSanPham.Enabled = giaTri;
            numSoLuong.Enabled = giaTri;
            numDonGia.Enabled = giaTri;
            txtMoTa.Enabled = giaTri;
            picHinhAnh.Enabled = giaTri;
            btnThem.Enabled = !giaTri;
            btnDoiAnh.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
            btnTimKiem.Enabled = !giaTri;
            btnNhap.Enabled = !giaTri;
            btnXuat.Enabled = !giaTri;
        }
        public void LayLoaiSanPhamVaoComboBox()
        {
            try
            {
                cboLoaiSanPham.DataSource = context.LoaiSanPham.ToList();
                cboLoaiSanPham.ValueMember = "ID";
                cboLoaiSanPham.DisplayMember = "TenLoai";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải loại sản phẩm: " + ex.Message);
            }
        }
        public void LayHangSanXuatVaoComboBox()
        {
            try
            {
                cboHangSanXuat.DataSource = context.HangSanXuat.ToList();
                cboHangSanXuat.ValueMember = "ID";
                cboHangSanXuat.DisplayMember = "TenHangSanXuat";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách hãng sản xuất: " + ex.Message, "Thông báo");
            }
        }
        // ĐƯA BIẾN NÀY RA NGOÀI HÀM LOAD (Dưới dòng public partial class...)
        BindingSource bindingSource = new BindingSource();
        private void frmSanPham_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);
            LayLoaiSanPhamVaoComboBox();
            LayHangSanXuatVaoComboBox();

            dataGridView.AutoGenerateColumns = false;

            // Lấy dữ liệu thông qua lớp trung gian để hiển thị tên thay vì ID
            List<DanhSachSanPham> sp = new List<DanhSachSanPham>();
            sp = context.SanPham.Select(r => new DanhSachSanPham
            {
                ID = r.ID,
                LoaiSanPhamID = r.LoaiSanPhamID,
                TenLoai = r.LoaiSanPham.TenLoai,
                HangSanXuatID = r.HangSanXuatID,
                TenHangSanXuat = r.HangSanXuat.TenHangSanXuat,
                TenSanPham = r.TenSanPham,
                SoLuong = r.SoLuong,
                DonGia = r.DonGia,
                HinhAnh = r.HinhAnh,
                MoTa = r.MoTa // Nhớ thêm Mô tả nếu có dùng
            }).ToList();

            bindingSource.DataSource = sp;

            // 1. Binding ComboBox
            cboLoaiSanPham.DataBindings.Clear();
            cboLoaiSanPham.DataBindings.Add("SelectedValue", bindingSource, "LoaiSanPhamID", true, DataSourceUpdateMode.Never);

            cboHangSanXuat.DataBindings.Clear();
            cboHangSanXuat.DataBindings.Add("SelectedValue", bindingSource, "HangSanXuatID", true, DataSourceUpdateMode.Never);

            // 2. Binding TextBox
            txtTenSanPham.DataBindings.Clear();
            txtTenSanPham.DataBindings.Add("Text", bindingSource, "TenSanPham", true, DataSourceUpdateMode.Never);

            txtMoTa.DataBindings.Clear();
            txtMoTa.DataBindings.Add("Text", bindingSource, "MoTa", true, DataSourceUpdateMode.Never);

            // 3. Binding NumericUpDown (Số lượng và Đơn giá)
            numSoLuong.DataBindings.Clear();
            numSoLuong.DataBindings.Add("Value", bindingSource, "SoLuong", true, DataSourceUpdateMode.Never);

            numDonGia.DataBindings.Clear();
            numDonGia.DataBindings.Add("Value", bindingSource, "DonGia", true, DataSourceUpdateMode.Never);

            // 4. Binding Hình ảnh (Sửa lại logic đường dẫn)
            picHinhAnh.DataBindings.Clear();
            Binding hinhAnh = new Binding("ImageLocation", bindingSource, "HinhAnh", true);
            hinhAnh.Format += (s, ev) =>
            {
                if (ev.Value != null)
                {
                    string fileName = ev.Value.ToString();
                    ev.Value = Path.Combine(imagesFolder, fileName);
                }
            };
            picHinhAnh.DataBindings.Add(hinhAnh);

            // 5. Gán nguồn cho Grid
            dataGridView.DataSource = bindingSource;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);
            cboLoaiSanPham.Text = "";
            cboHangSanXuat.Text = "";
            txtTenSanPham.Clear();
            txtMoTa.Clear();
            numSoLuong.Value = 0;
            numDonGia.Value = 0;
            picHinhAnh.Image = null;
            txtTenSanPham.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow != null)
            {
                xuLyThem = false; // Đánh dấu đây là hành động Sửa, không phải Thêm
                BatTatChucNang(true);

                // 2. Lấy ID của sản phẩm đang chọn trên DataGridView
                // Lưu ý: Cột "ID" phải được thiết lập DataPropertyName trong thiết kế Grid
                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["colID"].Value);

                // 3. Đưa con trỏ vào ô Tên sản phẩm để bắt đầu chỉnh sửa
                txtTenSanPham.Focus();

                // Mẹo: Bạn có thể hiện thông báo nhỏ ở thanh trạng thái (nếu có)
                // để nhắc người dùng đang sửa sản phẩm ID: ...
            }
            else
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần sửa từ danh sách!", "Thông báo");
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (cboLoaiSanPham.SelectedValue == null)
                MessageBox.Show("Vui lòng chọn loại sản phẩm (Gaming, Văn phòng...).", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (cboHangSanXuat.SelectedValue == null)
                MessageBox.Show("Vui lòng chọn hãng sản xuất (Dell, ASUS...).", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (string.IsNullOrWhiteSpace(txtTenSanPham.Text))
                MessageBox.Show("Vui lòng nhập tên laptop.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (numSoLuong.Value < 0) // Laptop có thể bằng 0 nếu hết hàng, nhưng không được âm
                MessageBox.Show("Số lượng không được nhỏ hơn 0.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else if (numDonGia.Value <= 0)
                MessageBox.Show("Đơn giá laptop phải lớn hơn 0.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
            {
                try
                {
                    if (xuLyThem) // TRƯỜNG HỢP THÊM MỚI
                    {
                        SanPham sp = new SanPham();
                        sp.LoaiSanPhamID = Convert.ToInt32(cboLoaiSanPham.SelectedValue);
                        sp.HangSanXuatID = Convert.ToInt32(cboHangSanXuat.SelectedValue);
                        sp.TenSanPham = txtTenSanPham.Text.Trim();
                        sp.SoLuong = Convert.ToInt32(numSoLuong.Value);
                        sp.DonGia = Convert.ToInt32(numDonGia.Value);
                        sp.MoTa = txtMoTa.Text.Trim();

                        // Lưu tên file ảnh từ Tag của PictureBox (đã gán ở nút Đổi ảnh)
                        sp.HinhAnh = picHinhAnh.Tag != null ? picHinhAnh.Tag.ToString() : "no-image.png";

                        context.SanPham.Add(sp);
                        MessageBox.Show("Thêm mới laptop thành công!", "Thông báo");
                    }
                    else // TRƯỜNG HỢP SỬA
                    {
                        SanPham sp = context.SanPham.Find(id); // 'id' lấy từ nút btnSua
                        if (sp != null)
                        {
                            sp.LoaiSanPhamID = Convert.ToInt32(cboLoaiSanPham.SelectedValue);
                            sp.HangSanXuatID = Convert.ToInt32(cboHangSanXuat.SelectedValue);
                            sp.TenSanPham = txtTenSanPham.Text.Trim();
                            sp.SoLuong = Convert.ToInt32(numSoLuong.Value);
                            sp.DonGia = Convert.ToInt32(numDonGia.Value);
                            sp.MoTa = txtMoTa.Text.Trim();

                            // Chỉ cập nhật ảnh nếu người dùng có nhấn nút "Đổi ảnh"
                            if (picHinhAnh.Tag != null)
                            {
                                sp.HinhAnh = picHinhAnh.Tag.ToString();
                            }
                        }
                        MessageBox.Show("Cập nhật thông tin laptop thành công!", "Thông báo");
                    }

                    // Lưu thay đổi xuống CSDL SQL Server
                    context.SaveChanges();

                    // Tải lại dữ liệu lên Grid và khóa các ô nhập liệu
                    frmSanPham_Load(sender, e);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi lưu dữ liệu: " + ex.Message, "Lỗi hệ thống");
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xác nhận xóa sản phẩm " + txtTenSanPham.Text + "?", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) ==
DialogResult.Yes)
            {
                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["colID"].Value.ToString());
                SanPham sp = context.SanPham.Find(id);
                if (sp != null)
                {
                    context.SanPham.Remove(sp);
                }
                context.SaveChanges();
                frmSanPham_Load(sender, e);
            }
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmSanPham_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnDoiAnh_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra xem có đang chọn sản phẩm nào không
            if (dataGridView.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một sản phẩm trước khi đổi ảnh!", "Thông báo");
                return;
            }

            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Cập nhật hình ảnh sản phẩm";
            openFileDialog.Filter = "Tập tin hình ảnh|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog.Multiselect = false;

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // 2. Lấy ID sản phẩm
                    int id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value);

                    string ext = Path.GetExtension(openFileDialog.FileName);
                    string newFileName = $"sp_{id}{ext}";
                    string fileSavePath = Path.Combine(imagesFolder, newFileName);

                    // 3. Tạo thư mục Images nếu chưa có
                    if (!Directory.Exists(imagesFolder)) Directory.CreateDirectory(imagesFolder);

                    // 4. Giải phóng ảnh cũ trong PictureBox để không bị khóa file
                    if (picHinhAnh.Image != null)
                    {
                        picHinhAnh.Image.Dispose();
                        picHinhAnh.Image = null;
                    }

                    // 5. Load ảnh lên giao diện (Sử dụng bộ nhớ đệm để không khóa file gốc)
                    using (var tempImage = Image.FromFile(openFileDialog.FileName))
                    {
                        picHinhAnh.Image = new Bitmap(tempImage);
                    }

                    // 6. Copy ảnh vào thư mục project (Ghi đè nếu đã có)
                    File.Copy(openFileDialog.FileName, fileSavePath, true);

                    // 7. Cập nhật vào CSDL (Dành cho Quản lý bán hàng trả góp Laptop)
                    var sp = context.SanPham.Find(id);
                    if (sp != null)
                    {
                        sp.HinhAnh = newFileName;
                        // context.SanPham.Update(sp); // Tùy phiên bản EF, đôi khi chỉ cần Find và gán giá trị
                        context.SaveChanges();
                    }

                    // 8. Tải lại danh sách để cập nhật ảnh trên DataGridView
                    frmSanPham_Load(sender, e);
                    MessageBox.Show("Cập nhật ảnh thành công!", "Thông báo");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi đổi ảnh: " + ex.Message);
                }
            }
        }

        private void dataGridView_CellFormatting_1(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // 1. Kiểm tra có đúng cột HinhAnh và ô có dữ liệu không
            if (dataGridView.Columns[e.ColumnIndex].Name == "HinhAnh" && e.Value != null)
            {
                try
                {
                    string fileName = e.Value.ToString();
                    string fullPath = Path.Combine(imagesFolder, fileName);

                    // 2. Kiểm tra file thực sự tồn tại trên ổ cứng mới đọc
                    if (File.Exists(fullPath))
                    {
                        // 3. Dùng 'using' để giải phóng bộ nhớ sau khi tạo Bitmap xong
                        using (Image originalImage = Image.FromFile(fullPath))
                        {
                            // Resize ảnh (nên để khoảng 60x60 cho dễ nhìn, 24x24 hơi nhỏ)
                            e.Value = new Bitmap(originalImage, 60, 60);
                        }
                    }
                    else
                    {
                        e.Value = null; // Hoặc gán 1 ảnh mặc định "no-image.png"
                    }
                }
                catch
                {
                    e.Value = null;
                }
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            // 1. Hiện hộp thoại nhập liệu (InputBox)
            string tuKhoa = Interaction.InputBox("Nhập tên máy, tên hãng hoặc loại sản phẩm cần tìm:", "Tìm kiếm sản phẩm", "");

            if (!string.IsNullOrWhiteSpace(tuKhoa))
            {
                tuKhoa = tuKhoa.Trim().ToLower();

                // 2. Lọc dữ liệu từ context (Lưu ý: dùng Select để khớp với class DanhSachSanPham)
                var ketQua = context.SanPham
                    .Where(p => p.TenSanPham.ToLower().Contains(tuKhoa) ||
                                p.LoaiSanPham.TenLoai.ToLower().Contains(tuKhoa) ||
                                p.HangSanXuat.TenHangSanXuat.ToLower().Contains(tuKhoa))
                    .Select(r => new DanhSachSanPham
                    {
                        ID = r.ID,
                        LoaiSanPhamID = r.LoaiSanPhamID,
                        TenLoai = r.LoaiSanPham.TenLoai,
                        HangSanXuatID = r.HangSanXuatID,
                        TenHangSanXuat = r.HangSanXuat.TenHangSanXuat,
                        TenSanPham = r.TenSanPham,
                        SoLuong = r.SoLuong,
                        DonGia = r.DonGia,
                        HinhAnh = r.HinhAnh,
                        MoTa = r.MoTa
                    })
                    .ToList();

                // 3. Hiển thị lên DataGridView
                bindingSource.DataSource = ketQua;

                if (ketQua.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy sản phẩm nào khớp!", "Thông báo");
                    // Load lại toàn bộ danh sách nếu không tìm thấy gì
                    frmSanPham_Load(sender, e);
                }
            }
            else
            {
                // Nếu nhấn Cancel hoặc để trống thì hiện lại tất cả
                frmSanPham_Load(sender, e);
            }
        }

        private void btnNhap_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Nhập dữ liệu Sản phẩm từ Excel";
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
                                SanPham sp = new SanPham();
                                sp.TenSanPham = r["TenSanPham"].ToString();
                                sp.SoLuong = Convert.ToInt32(r["SoLuong"]);
                                sp.DonGia = Convert.ToInt32(r["DonGia"]);
                                sp.MoTa = r["MoTa"].ToString();

                                // Tìm ID dựa vào tên trong Excel
                                string tenLoai = r["TenLoai"].ToString();
                                var loai = context.LoaiSanPham.FirstOrDefault(x => x.TenLoai == tenLoai);
                                if (loai != null) sp.LoaiSanPhamID = loai.ID;

                                string tenHang = r["TenHangSanXuat"].ToString();
                                var hang = context.HangSanXuat.FirstOrDefault(x => x.TenHangSanXuat == tenHang);
                                if (hang != null) sp.HangSanXuatID = hang.ID;

                                context.SanPham.Add(sp);
                            }
                            context.SaveChanges();
                            MessageBox.Show("Đã nhập thành công " + table.Rows.Count + " sản phẩm.", "Thành công");
                            frmSanPham_Load(sender, e);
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
            saveFileDialog.Title = "Xuất danh sách sản phẩm ra Excel";
            saveFileDialog.Filter = "Tập tin Excel|*.xlsx";
            saveFileDialog.FileName = "SanPham_" + DateTime.Now.ToString("ddMMyyyy") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();
                    table.Columns.AddRange(new DataColumn[] {
                new DataColumn("ID", typeof(int)),
                new DataColumn("TenSanPham", typeof(string)),
                new DataColumn("TenLoai", typeof(string)),
                new DataColumn("TenHangSanXuat", typeof(string)),
                new DataColumn("SoLuong", typeof(int)),
                new DataColumn("DonGia", typeof(int)),
                new DataColumn("MoTa", typeof(string))
            });

                    // Lấy dữ liệu bao gồm cả thông tin từ bảng liên kết
                    var dsSanPham = context.SanPham.Select(s => new {
                        s.ID,
                        s.TenSanPham,
                        TenLoai = s.LoaiSanPham.TenLoai,
                        TenHang = s.HangSanXuat.TenHangSanXuat,
                        s.SoLuong,
                        s.DonGia,
                        s.MoTa
                    }).ToList();

                    foreach (var sp in dsSanPham)
                    {
                        table.Rows.Add(sp.ID, sp.TenSanPham, sp.TenLoai, sp.TenHang, sp.SoLuong, sp.DonGia, sp.MoTa);
                    }

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "DanhSachSanPham");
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
