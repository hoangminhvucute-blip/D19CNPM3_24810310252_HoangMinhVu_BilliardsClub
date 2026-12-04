using System;

namespace DTO
{
    public class HoaDonDTO
    {
        public int MaHD { get; set; }
        public int MaBan { get; set; }
        public string TenBan { get; set; }
        public DateTime GioVao { get; set; }
        public DateTime? GioRa { get; set; }
        public decimal TienGio { get; set; }
        public decimal TienDichVu { get; set; }
        public decimal TongTien { get; set; }
        public int TrangThai { get; set; }
    }
}
