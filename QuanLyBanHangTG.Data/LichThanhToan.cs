using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.ChangeTracking;
namespace QLBHTG.QuanLyBanHangTG.Data
{
    public class LichThanhToan
    {

        public int ID { get; set; }
        public int HopDongTraGopID { get; set; }
        public int KyThu { get; set; }
        public DateTime NgayDenHan { get; set; }
        public decimal TienGoc { get; set; }
        public decimal TienLai { get; set; }
        public decimal SoTienPhaiTra { get; set; }
        public string TrangThai { get; set; }
        public virtual HopDongTraGop HopDongTraGop { get; set; }
        public virtual ObservableCollectionListSource<HoaDon_ChiTiet> ThanhToan { get; set; } = new();
    }
}
