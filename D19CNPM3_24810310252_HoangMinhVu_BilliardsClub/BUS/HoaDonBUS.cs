using System;
using System.Collections.Generic;
using System.Linq;
using DAL;
using DTO;

namespace BUS
{
    public class HoaDonBUS
    {
        private readonly HoaDonDAL _dal = new HoaDonDAL();

        public HoaDonDTO GetHoaDonDangChoi(int maBan) => _dal.GetHoaDonChuaThanhToanByBan(maBan);
        public List<ChiTietHoaDonDTO> GetChiTiet(int maHD) => _dal.GetChiTietHoaDon(maHD);
        public bool MoBan(int maBan) => _dal.MoBanMoi(maBan);

        public bool GoiDichVu(int maHD, string maDV, int soLuong, decimal donGia)
        {
            if (soLuong <= 0)
                throw new ArgumentException("Số lượng phải lớn hơn 0.");
            return _dal.ThemDichVu(maHD, maDV, soLuong, donGia);
        }

        public decimal TinhTienGio(DateTime gioVao, DateTime gioRa, decimal giaGio)
        {
            double totalHours = (gioRa - gioVao).TotalHours;
            if (totalHours < 0.25) totalHours = 0.25;
            return Math.Round((decimal)totalHours * giaGio / 1000m, 0) * 1000m;
        }

        public bool ThanhToan(int maHD, int maBan, DateTime gioVao, DateTime gioRa, decimal giaGio)
        {
            decimal tienGio = TinhTienGio(gioVao, gioRa, giaGio);
            decimal tienDv = GetChiTiet(maHD).Sum(x => x.ThanhTien);
            decimal tongTien = tienGio + tienDv;
            return _dal.ThanhToanHoaDon(maHD, maBan, gioRa, tienGio, tienDv, tongTien);
        }
    }
}
