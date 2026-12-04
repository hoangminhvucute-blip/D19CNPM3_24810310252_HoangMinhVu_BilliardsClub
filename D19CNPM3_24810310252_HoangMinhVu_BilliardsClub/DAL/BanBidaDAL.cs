using System.Collections.Generic;
using System.Data.SqlClient;
using DTO;

namespace DAL
{
    public class BanBidaDAL
    {
        public List<BanBidaDTO> GetAllBan()
        {
            var list = new List<BanBidaDTO>();
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT MaBan, TenBan, LoaiBan, GiaGio, TrangThai FROM BanBida", conn);
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        list.Add(new BanBidaDTO
                        {
                            MaBan = rd.GetInt32(0),
                            TenBan = rd.GetString(1),
                            LoaiBan = rd.GetString(2),
                            GiaGio = rd.GetDecimal(3),
                            TrangThai = rd.GetString(4)
                        });
                    }
                }
            }
            return list;
        }
    }
}
