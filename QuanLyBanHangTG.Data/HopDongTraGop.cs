using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace QLBHTG.QuanLyBanHangTG.Data
{
    public class HopDongTraGop
    {
        public int ID { get; set; }

        public int HoaDonID { get; set; }
        public DateTime NgayBatDau { get; set; }
        public int KyHan { get; set; } // Số tháng
        public decimal TienTraTruoc { get; set; }
        public decimal SoTienVay { get; set; }
        public string PhuongThucTinhLai { get; set; }
        public string TrangThai { get; set; }
        public virtual HoaDon HoaDon { get; set; }
        public virtual ObservableCollectionListSource<HoaDon_ChiTiet> LichThanhToan { get; set; } = new();
    }
}
