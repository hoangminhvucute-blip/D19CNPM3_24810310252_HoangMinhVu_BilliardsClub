using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAL
{
    public class ThongKeDAL
    {
        public DataTable GetHieuSuatBan(DateTime fromDate, DateTime toDate, string loaiBan)
        {
            var dt = new DataTable();
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                var sql = "SELECT ROW_NUMBER() OVER(ORDER BY SUM(ISNULL(hd.TongTien, 0)) DESC) AS STT, b.TenBan AS [Tên Bàn], b.LoaiBan AS [Loại Bàn], COUNT(hd.MaHD) AS [Số Lượt Chơi], CAST(ISNULL(SUM(DATEDIFF(MINUTE, hd.GioVao, ISNULL(hd.GioRa, hd.GioVao))) / 60.0, 0) AS DECIMAL(10,1)) AS [Tổng Giờ Chơi], ISNULL(SUM(hd.TienGio), 0) AS [Doanh Thu Giờ], ISNULL(SUM(hd.TienDichVu), 0) AS [Doanh Thu Dịch Vụ], ISNULL(SUM(hd.TongTien), 0) AS [Tổng Cộng] FROM BanBida b LEFT JOIN HoaDon hd ON b.MaBan = hd.MaBan AND hd.TrangThai = 1 AND CAST(hd.GioRa AS DATE) BETWEEN @from AND @to WHERE (@loai = N'Tất cả bàn' OR b.LoaiBan = @loai) GROUP BY b.TenBan, b.LoaiBan";
                var da = new SqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@from", fromDate.Date);
                da.SelectCommand.Parameters.AddWithValue("@to", toDate.Date);
                da.SelectCommand.Parameters.AddWithValue("@loai", loaiBan);
                da.Fill(dt);
            }
            return dt;
        }

        public List<MenuDichVuDTO> GetAllMenu()
        {
            var list = new List<MenuDichVuDTO>();
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT MaDV, TenDV, NhomHang, DonGia, TonKho, DinhMucToiThieu FROM MenuDichVu", conn);
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        list.Add(new MenuDichVuDTO
                        {
                            MaDV = rd.GetString(0),
                            TenDV = rd.GetString(1),
                            NhomHang = rd.GetString(2),
                            DonGia = rd.GetDecimal(3),
                            TonKho = rd.GetInt32(4),
                            DinhMucToiThieu = rd.GetInt32(5)
                        });
                    }
                }
            }
            return list;
        }

        public bool SaveMenuItem(MenuDichVuDTO item, bool isNew)
        {
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                string sql = isNew
                    ? "INSERT INTO MenuDichVu VALUES (@ma, @ten, @nhom, @gia, @ton, @dm)"
                    : "UPDATE MenuDichVu SET TenDV=@ten, NhomHang=@nhom, DonGia=@gia, TonKho=@ton, DinhMucToiThieu=@dm WHERE MaDV=@ma";
                var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ma", item.MaDV);
                cmd.Parameters.AddWithValue("@ten", item.TenDV);
                cmd.Parameters.AddWithValue("@nhom", item.NhomHang);
                cmd.Parameters.AddWithValue("@gia", item.DonGia);
                cmd.Parameters.AddWithValue("@ton", item.TonKho);
                cmd.Parameters.AddWithValue("@dm", item.DinhMucToiThieu);
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
