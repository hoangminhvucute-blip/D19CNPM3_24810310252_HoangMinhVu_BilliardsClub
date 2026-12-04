using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using DTO;

namespace DAL
{
    public class HoaDonDAL
    {
        public HoaDonDTO GetHoaDonChuaThanhToanByBan(int maBan)
        {
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                var sql = "SELECT TOP 1 hd.MaHD, hd.MaBan, b.TenBan, hd.GioVao, hd.GioRa, hd.TienGio, hd.TienDichVu, hd.TongTien, hd.TrangThai FROM HoaDon hd JOIN BanBida b ON hd.MaBan = b.MaBan WHERE hd.MaBan = @maBan AND hd.TrangThai = 0";
                var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@maBan", maBan);
                using (var rd = cmd.ExecuteReader())
                {
                    if (rd.Read())
                    {
                        return new HoaDonDTO
                        {
                            MaHD = rd.GetInt32(0),
                            MaBan = rd.GetInt32(1),
                            TenBan = rd.GetString(2),
                            GioVao = rd.GetDateTime(3),
                            GioRa = rd.IsDBNull(4) ? (DateTime?)null : rd.GetDateTime(4),
                            TienGio = rd.GetDecimal(5),
                            TienDichVu = rd.GetDecimal(6),
                            TongTien = rd.GetDecimal(7),
                            TrangThai = rd.GetInt32(8)
                        };
                    }
                }
            }
            return null;
        }

        public List<ChiTietHoaDonDTO> GetChiTietHoaDon(int maHD)
        {
            var list = new List<ChiTietHoaDonDTO>();
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                var sql = "SELECT ct.MaCTHD, ct.MaHD, ct.MaDV, m.TenDV, ct.SoLuong, ct.DonGia FROM ChiTietHoaDon ct JOIN MenuDichVu m ON ct.MaDV = m.MaDV WHERE ct.MaHD = @maHD";
                var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@maHD", maHD);
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        list.Add(new ChiTietHoaDonDTO
                        {
                            MaCTHD = rd.GetInt32(0),
                            MaHD = rd.GetInt32(1),
                            MaDV = rd.GetString(2),
                            TenDV = rd.GetString(3),
                            SoLuong = rd.GetInt32(4),
                            DonGia = rd.GetDecimal(5)
                        });
                    }
                }
            }
            return list;
        }

        public bool MoBanMoi(int maBan)
        {
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    var cmd1 = new SqlCommand("INSERT INTO HoaDon (MaBan, GioVao, TrangThai) VALUES (@maBan, GETDATE(), 0)", conn, tran);
                    cmd1.Parameters.AddWithValue("@maBan", maBan);
                    cmd1.ExecuteNonQuery();

                    var cmd2 = new SqlCommand("UPDATE BanBida SET TrangThai = N'Đang chơi' WHERE MaBan = @maBan", conn, tran);
                    cmd2.Parameters.AddWithValue("@maBan", maBan);
                    cmd2.ExecuteNonQuery();

                    tran.Commit();
                    return true;
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        public bool ThemDichVu(int maHD, string maDV, int soLuong, decimal donGia)
        {
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    var checkCmd = new SqlCommand("SELECT COUNT(*) FROM ChiTietHoaDon WHERE MaHD = @maHD AND MaDV = @maDV", conn, tran);
                    checkCmd.Parameters.AddWithValue("@maHD", maHD);
                    checkCmd.Parameters.AddWithValue("@maDV", maDV);
                    int exists = (int)checkCmd.ExecuteScalar();

                    if (exists > 0)
                    {
                        var upCmd = new SqlCommand("UPDATE ChiTietHoaDon SET SoLuong = SoLuong + @sl WHERE MaHD = @maHD AND MaDV = @maDV", conn, tran);
                        upCmd.Parameters.AddWithValue("@sl", soLuong);
                        upCmd.Parameters.AddWithValue("@maHD", maHD);
                        upCmd.Parameters.AddWithValue("@maDV", maDV);
                        upCmd.ExecuteNonQuery();
                    }
                    else
                    {
                        var insCmd = new SqlCommand("INSERT INTO ChiTietHoaDon (MaHD, MaDV, SoLuong, DonGia) VALUES (@maHD, @maDV, @sl, @dg)", conn, tran);
                        insCmd.Parameters.AddWithValue("@maHD", maHD);
                        insCmd.Parameters.AddWithValue("@maDV", maDV);
                        insCmd.Parameters.AddWithValue("@sl", soLuong);
                        insCmd.Parameters.AddWithValue("@dg", donGia);
                        insCmd.ExecuteNonQuery();
                    }

                    var stockCmd = new SqlCommand("UPDATE MenuDichVu SET TonKho = TonKho - @sl WHERE MaDV = @maDV AND TonKho >= @sl", conn, tran);
                    stockCmd.Parameters.AddWithValue("@sl", soLuong);
                    stockCmd.Parameters.AddWithValue("@maDV", maDV);
                    if (stockCmd.ExecuteNonQuery() == 0)
                        throw new Exception("Số lượng tồn kho không đủ!");

                    tran.Commit();
                    return true;
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        public bool ThanhToanHoaDon(int maHD, int maBan, DateTime gioRa, decimal tienGio, decimal tienDichVu, decimal tongTien)
        {
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    var sqlHd = "UPDATE HoaDon SET GioRa = @gioRa, TienGio = @tienGio, TienDichVu = @tienDv, TongTien = @tong, TrangThai = 1 WHERE MaHD = @maHD";
                    var cmdHd = new SqlCommand(sqlHd, conn, tran);
                    cmdHd.Parameters.AddWithValue("@gioRa", gioRa);
                    cmdHd.Parameters.AddWithValue("@tienGio", tienGio);
                    cmdHd.Parameters.AddWithValue("@tienDv", tienDichVu);
                    cmdHd.Parameters.AddWithValue("@tong", tongTien);
                    cmdHd.Parameters.AddWithValue("@maHD", maHD);
                    cmdHd.ExecuteNonQuery();

                    var cmdBan = new SqlCommand("UPDATE BanBida SET TrangThai = N'Trống' WHERE MaBan = @maBan", conn, tran);
                    cmdBan.Parameters.AddWithValue("@maBan", maBan);
                    cmdBan.ExecuteNonQuery();

                    tran.Commit();
                    return true;
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }
    }
}
