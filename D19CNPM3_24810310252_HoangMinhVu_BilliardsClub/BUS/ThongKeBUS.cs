using System;
using System.Collections.Generic;
using System.Data;
using DAL;
using DTO;

namespace BUS
{
    public class ThongKeBUS
    {
        private readonly ThongKeDAL _dal = new ThongKeDAL();

        public DataTable GetHieuSuatBan(DateTime fromDate, DateTime toDate, string loaiBan)
        {
            if (fromDate > toDate)
                throw new ArgumentException("Từ ngày không được lớn hơn Đến ngày.");
            return _dal.GetHieuSuatBan(fromDate, toDate, loaiBan);
        }

        public List<MenuDichVuDTO> GetDanhSachMenu() => _dal.GetAllMenu();

        public bool LuuDichVu(MenuDichVuDTO item, bool isNew)
        {
            if (string.IsNullOrWhiteSpace(item.MaDV) || string.IsNullOrWhiteSpace(item.TenDV))
                throw new ArgumentException("Mã và tên dịch vụ không được để trống.");
            if (item.DonGia < 0 || item.TonKho < 0)
                throw new ArgumentException("Đơn giá và tồn kho không được âm.");
            return _dal.SaveMenuItem(item, isNew);
        }
    }
}
