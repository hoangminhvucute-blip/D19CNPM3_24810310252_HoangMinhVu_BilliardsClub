using System.Collections.Generic;
using DAL;
using DTO;

namespace BUS
{
    public class BanBidaBUS
    {
        private readonly BanBidaDAL _dal = new BanBidaDAL();
        public List<BanBidaDTO> GetDanhSachBan() => _dal.GetAllBan();
    }
}
