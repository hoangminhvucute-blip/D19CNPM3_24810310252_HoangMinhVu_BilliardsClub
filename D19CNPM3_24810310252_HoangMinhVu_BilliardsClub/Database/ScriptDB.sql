CREATE DATABASE BilliardsDB;
GO
USE BilliardsDB;
GO

CREATE TABLE BanBida (
    MaBan INT IDENTITY(1,1) PRIMARY KEY,
    TenBan NVARCHAR(50) NOT NULL UNIQUE,
    LoaiBan NVARCHAR(30) NOT NULL CHECK (LoaiBan IN (N'Pool 9 bi', N'Carom (Phăng)', N'Snooker')),
    GiaGio DECIMAL(18,0) NOT NULL CHECK (GiaGio > 0),
    TrangThai NVARCHAR(20) NOT NULL DEFAULT N'Trống' CHECK (TrangThai IN (N'Trống', N'Đang chơi', N'Bảo trì'))
);
GO

CREATE TABLE MenuDichVu (
    MaDV VARCHAR(10) PRIMARY KEY,
    TenDV NVARCHAR(100) NOT NULL,
    NhomHang NVARCHAR(50) NOT NULL,
    DonGia DECIMAL(18,0) NOT NULL CHECK (DonGia >= 0),
    TonKho INT NOT NULL DEFAULT 0 CHECK (TonKho >= 0),
    DinhMucToiThieu INT NOT NULL DEFAULT 10 CHECK (DinhMucToiThieu >= 0)
);
GO

CREATE TABLE HoaDon (
    MaHD INT IDENTITY(1,1) PRIMARY KEY,
    MaBan INT NOT NULL FOREIGN KEY REFERENCES BanBida(MaBan),
    GioVao DATETIME NOT NULL DEFAULT GETDATE(),
    GioRa DATETIME NULL,
    TienGio DECIMAL(18,0) NOT NULL DEFAULT 0,
    TienDichVu DECIMAL(18,0) NOT NULL DEFAULT 0,
    TongTien DECIMAL(18,0) NOT NULL DEFAULT 0,
    TrangThai INT NOT NULL DEFAULT 0
);
GO

CREATE TABLE ChiTietHoaDon (
    MaCTHD INT IDENTITY(1,1) PRIMARY KEY,
    MaHD INT NOT NULL FOREIGN KEY REFERENCES HoaDon(MaHD),
    MaDV VARCHAR(10) NOT NULL FOREIGN KEY REFERENCES MenuDichVu(MaDV),
    SoLuong INT NOT NULL CHECK (SoLuong > 0),
    DonGia DECIMAL(18,0) NOT NULL,
    ThanhTien AS (SoLuong * DonGia)
);
GO

INSERT INTO BanBida (TenBan, LoaiBan, GiaGio, TrangThai) VALUES
(N'Bàn Pool 01', N'Pool 9 bi', 60000, N'Trống'),
(N'Bàn Pool 02', N'Pool 9 bi', 60000, N'Đang chơi'),
(N'Bàn Pool 03', N'Pool 9 bi', 60000, N'Trống'),
(N'Bàn Carom 01', N'Carom (Phăng)', 70000, N'Trống'),
(N'Bàn Carom 02', N'Carom (Phăng)', 70000, N'Trống'),
(N'Bàn Snooker VIP 01', N'Snooker', 90000, N'Trống');
GO

INSERT INTO MenuDichVu (MaDV, TenDV, NhomHang, DonGia, TonKho, DinhMucToiThieu) VALUES
('DV01', N'Nước tăng lực Redbull Thái', N'Đồ uống', 18000, 4, 15),
('DV02', N'Trà đào cam sả lon', N'Đồ uống', 16000, 7, 20),
('DV03', N'Mì xào bò trứng', N'Đồ ăn', 35000, 3, 10),
('DV04', N'Cà phê sữa đá pha máy', N'Đồ uống', 22000, 5, 20),
('DV05', N'Thuê gậy Carbon Pro', N'Phụ kiện', 30000, 12, 8),
('DV06', N'Nước suối Aquafina', N'Đồ uống', 10000, 45, 20);
GO

INSERT INTO HoaDon (MaBan, GioVao, GioRa, TienGio, TienDichVu, TongTien, TrangThai) VALUES
(1, '2026-12-01 19:00:00', '2026-12-01 21:30:00', 150000, 86000, 236000, 1),
(2, '2026-12-02 20:00:00', '2026-12-02 22:00:00', 120000, 72000, 192000, 1),
(4, '2026-12-03 14:00:00', '2026-12-03 16:30:00', 175000, 95000, 270000, 1),
(6, '2026-12-04 20:15:00', '2026-12-04 23:15:00', 270000, 140000, 410000, 1),
(2, DATEADD(MINUTE, -75, GETDATE()), NULL, 0, 0, 0, 0);
GO

INSERT INTO ChiTietHoaDon (MaHD, MaDV, SoLuong, DonGia) VALUES
(1, 'DV01', 2, 18000),
(1, 'DV03', 1, 35000),
(2, 'DV02', 3, 16000),
(3, 'DV04', 2, 22000),
(5, 'DV01', 2, 18000),
(5, 'DV02', 1, 16000);
GO
