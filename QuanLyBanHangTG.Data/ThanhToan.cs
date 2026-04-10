using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLBHTG.QuanLyBanHangTG.Data
{
    public class ThanhToan
    {
        public int ID { get; set; }
        public int LichThanhToanID { get; set; }
        public DateTime NgayThanhToan { get; set; }
        public decimal SoTienTra { get; set; }
        public string HinhThuc { get; set; }
        public string GhiChu { get; set; }
        public virtual LichThanhToan LichThanhToan { get; set; }
    }
}
