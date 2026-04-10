using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using QLBHTG.QuanLyBanHangTG.Data;
using System.IO;
namespace QLBHTG.Reports
{
    public partial class ThongKeDoanhThuTG : Form
    {
        QLBHTGDbContext context = new QLBHTGDbContext();
        QLBHTGDataSet.ThongKeDoanhThuTGDataTable thongKeDoanhThuTGDataTable = new QLBHTGDataSet.ThongKeDoanhThuTGDataTable();
        string reportsFolder = Application.StartupPath.Replace("bin\\Debug\\net8.0-windows", "Reports");
        public ThongKeDoanhThuTG()
        {
            InitializeComponent();
        }

        private void ThongKeDoanhThuTG_Load(object sender, EventArgs e)
        {
           

        }

        private void btnLocKetQua_Click(object sender, EventArgs e)
        {
          
        }

        private void btnHienTatCa_Click(object sender, EventArgs e)
        {
            ThongKeDoanhThuTG_Load(sender, e);
        }
    }

}

