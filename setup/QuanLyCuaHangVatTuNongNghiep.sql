
USE master;
GO
IF DB_ID(N'QLCuaHangVatTuNongNghiep') IS NOT NULL
BEGIN
    ALTER DATABASE QLCuaHangVatTuNongNghiep SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QLCuaHangVatTuNongNghiep;
END
GO
CREATE DATABASE QLCuaHangVatTuNongNghiep COLLATE Vietnamese_CI_AS;
GO
USE QLCuaHangVatTuNongNghiep;
GO



CREATE TABLE KhachHang (
    MaKH            VARCHAR(10)   NOT NULL,
    TenKH           NVARCHAR(100) NOT NULL,
    SoDienThoaiKH   VARCHAR(15)   NOT NULL,
    EmailKH         VARCHAR(100)  NULL,
    DiaChiKH        NVARCHAR(200) NOT NULL,
    CONSTRAINT PK_KhachHang PRIMARY KEY (MaKH)
);
GO

CREATE TABLE NhanVien (
    MaNV            VARCHAR(10)   NOT NULL,
    HoTenNV         NVARCHAR(100) NOT NULL,
    GioiTinhNV      NVARCHAR(5)   NOT NULL,
    NgaySinhNV      DATE          NOT NULL,
    SoDienThoaiNV   VARCHAR(15)   NOT NULL,
    ChucVuNV        NVARCHAR(50)  NOT NULL,
    TenDangNhapNV   VARCHAR(50)   NOT NULL,
    MatKhauNV       NVARCHAR(100) NOT NULL,
    CONSTRAINT PK_NhanVien PRIMARY KEY (MaNV),
    CONSTRAINT UQ_NhanVien_TenDangNhap UNIQUE (TenDangNhapNV),
    CONSTRAINT CK_NhanVien_GioiTinh CHECK (GioiTinhNV IN (N'Nam', N'Nữ', N'Khác'))
);
GO

CREATE TABLE NhomSanPham (
    MaNhom          VARCHAR(10)   NOT NULL,
    TenNhom         NVARCHAR(100) NOT NULL,
    MoTa            NVARCHAR(500) NULL,
    CONSTRAINT PK_NhomSanPham PRIMARY KEY (MaNhom)
);
GO

CREATE TABLE NhaSanXuat (
    MaNSX           VARCHAR(10)   NOT NULL,
    TenNSX          NVARCHAR(100) NOT NULL,
    QuocGia         NVARCHAR(50)  NOT NULL,
    DiaChiNSX       NVARCHAR(200) NOT NULL,
    SoDienThoaiNSX  VARCHAR(15)   NOT NULL,
    EmailNSX        VARCHAR(100)  NULL,
    CONSTRAINT PK_NhaSanXuat PRIMARY KEY (MaNSX),
    CONSTRAINT CK_NhaSanXuat_QuocGia CHECK (QuocGia IN (N'Việt Nam', N'Nhật Bản', N'Hàn Quốc', N'Trung Quốc', N'Thái Lan', N'Đức', N'Hoa Kỳ', N'Pháp', N'Ấn Độ', N'Israel')),
    CONSTRAINT CK_NhaSanXuat_Email CHECK (EmailNSX IS NULL OR EmailNSX LIKE '%_@_%._%')
);
GO

CREATE TABLE ThanhPhan (
    MaTP            VARCHAR(10)   NOT NULL,
    TenThanhPhan    NVARCHAR(100) NOT NULL,
    MoTaTP          NVARCHAR(500) NULL,
    CONSTRAINT PK_ThanhPhan PRIMARY KEY (MaTP)
);
GO

CREATE TABLE CayTrong (
    MaCT            VARCHAR(10)   NOT NULL,
    TenCayTrong     NVARCHAR(100) NOT NULL,
    LoaiCayTrong    NVARCHAR(100) NOT NULL,
    MoTaCT          NVARCHAR(500) NULL,
    CONSTRAINT PK_CayTrong PRIMARY KEY (MaCT)
);
GO


CREATE TABLE SanPham (
    MaSP            VARCHAR(10)   NOT NULL,
    TenSP           NVARCHAR(150) NOT NULL,
    DonViTinh       NVARCHAR(30)  NOT NULL,
    QuyCach         NVARCHAR(100) NOT NULL,
    DonGia          DECIMAL(18,0) NOT NULL,
    SoLuongTon      INT           NOT NULL CONSTRAINT DF_SanPham_SoLuongTon DEFAULT 0,
    NgaySanXuat     DATE          NOT NULL,
    HanSuDung       DATE          NOT NULL,
    MoTaSP          NVARCHAR(500) NULL,
    MaNhom          VARCHAR(10)   NOT NULL,
    MaNSX           VARCHAR(10)   NOT NULL,
    CONSTRAINT PK_SanPham PRIMARY KEY (MaSP),
    CONSTRAINT FK_SanPham_Nhom FOREIGN KEY (MaNhom) REFERENCES NhomSanPham(MaNhom),
    CONSTRAINT FK_SanPham_NSX  FOREIGN KEY (MaNSX)  REFERENCES NhaSanXuat(MaNSX),
    CONSTRAINT CK_SanPham_DonViTinh CHECK (DonViTinh IN (N'Bao', N'Chai', N'Gói', N'Túi', N'Hộp', N'Thùng', N'Lọ', N'Can', N'Kg', N'Lít')),
    CONSTRAINT CK_SanPham_QuyCach CHECK (QuyCach IN (N'20g', N'50g', N'100g', N'250g', N'500g', N'1kg', N'5kg', N'10kg', N'25kg', N'50kg', N'100ml', N'250ml', N'500ml', N'1 lít', N'5 lít')),
    CONSTRAINT CK_SanPham_DonGia CHECK (DonGia >= 0),
    CONSTRAINT CK_SanPham_SoLuongTon CHECK (SoLuongTon >= 0),
    CONSTRAINT CK_SanPham_HanSuDung CHECK (HanSuDung > NgaySanXuat)
);
GO

CREATE TABLE DonHang (
    MaDH                 VARCHAR(10)   NOT NULL,
    NgayLap              DATETIME      NOT NULL CONSTRAINT DF_DonHang_NgayLap DEFAULT GETDATE(),
    TongTien             DECIMAL(18,0) NOT NULL CONSTRAINT DF_DonHang_TongTien DEFAULT 0,
    GiamGia              DECIMAL(5,2)  NOT NULL CONSTRAINT DF_DonHang_GiamGia DEFAULT 0,  
    HinhThucThanhToan    NVARCHAR(30)  NOT NULL,
    TrangThaiThanhToan   NVARCHAR(30)  NOT NULL CONSTRAINT DF_DonHang_TTTT DEFAULT N'Chưa thanh toán',
    TrangThaiGiaoHang    NVARCHAR(30)  NOT NULL CONSTRAINT DF_DonHang_TTGH DEFAULT N'Chờ xử lý',
    DiaChiGiao           NVARCHAR(200) NOT NULL,
    NgayGiao             DATE          NULL,
    MaNV                 VARCHAR(10)   NOT NULL,
    CONSTRAINT PK_DonHang PRIMARY KEY (MaDH),
    CONSTRAINT FK_DonHang_NhanVien FOREIGN KEY (MaNV) REFERENCES NhanVien(MaNV),
    CONSTRAINT CK_DonHang_TongTien CHECK (TongTien >= 0),
    CONSTRAINT CK_DonHang_GiamGia CHECK (GiamGia BETWEEN 0 AND 100),
    CONSTRAINT CK_DonHang_HinhThuc CHECK (HinhThucThanhToan IN (N'Tiền mặt', N'Chuyển khoản', N'Thẻ', N'COD')),
    CONSTRAINT CK_DonHang_TTTT CHECK (TrangThaiThanhToan IN (N'Chưa thanh toán', N'Đã thanh toán')),
    CONSTRAINT CK_DonHang_TTGH CHECK (TrangThaiGiaoHang IN (N'Chờ xử lý', N'Đang giao', N'Đã giao', N'Đã hủy'))
);
GO


CREATE TABLE Dat (
    MaDH    VARCHAR(10) NOT NULL,
    MaKH    VARCHAR(10) NOT NULL,
    SLD     INT         NOT NULL CONSTRAINT DF_Dat_SLD DEFAULT 0,
    CONSTRAINT PK_Dat PRIMARY KEY (MaDH),
    CONSTRAINT FK_Dat_DonHang  FOREIGN KEY (MaDH) REFERENCES DonHang(MaDH) ON DELETE CASCADE,
    CONSTRAINT FK_Dat_KhachHang FOREIGN KEY (MaKH) REFERENCES KhachHang(MaKH),
    CONSTRAINT CK_Dat_SLD CHECK (SLD >= 0)
);
GO

CREATE TABLE ChiTietDonHang (
    MaDH        VARCHAR(10) NOT NULL,
    MaSP        VARCHAR(10) NOT NULL,
    SLSanPham   INT         NOT NULL,
    CONSTRAINT PK_ChiTietDonHang PRIMARY KEY (MaDH, MaSP),
    CONSTRAINT FK_CTDH_DonHang FOREIGN KEY (MaDH) REFERENCES DonHang(MaDH) ON DELETE CASCADE,
    CONSTRAINT FK_CTDH_SanPham FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP),
    CONSTRAINT CK_CTDH_SL CHECK (SLSanPham > 0)
);
GO


CREATE TABLE SanPham_ThanhPhan (
    MaSP    VARCHAR(10)  NOT NULL,
    MaTP    VARCHAR(10)  NOT NULL,
    TLTP    DECIMAL(5,2) NOT NULL,
    CONSTRAINT PK_SanPham_ThanhPhan PRIMARY KEY (MaSP, MaTP),
    CONSTRAINT FK_SPTP_SanPham  FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP) ON DELETE CASCADE,
    CONSTRAINT FK_SPTP_ThanhPhan FOREIGN KEY (MaTP) REFERENCES ThanhPhan(MaTP),
    CONSTRAINT CK_SPTP_TLTP CHECK (TLTP > 0 AND TLTP <= 100)
);
GO

CREATE TABLE SanPham_CayTrong (
    MaSP    VARCHAR(10) NOT NULL,
    MaCT    VARCHAR(10) NOT NULL,
    SLCT    INT         NOT NULL,
    CONSTRAINT PK_SanPham_CayTrong PRIMARY KEY (MaSP, MaCT),
    CONSTRAINT FK_SPCT_SanPham FOREIGN KEY (MaSP) REFERENCES SanPham(MaSP) ON DELETE CASCADE,
    CONSTRAINT FK_SPCT_CayTrong FOREIGN KEY (MaCT) REFERENCES CayTrong(MaCT),
    CONSTRAINT CK_SPCT_SLCT CHECK (SLCT > 0)
);
GO

CREATE TRIGGER trg_ChiTietDonHang_TruKho
ON ChiTietDonHang
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE sp
    SET sp.SoLuongTon = sp.SoLuongTon - x.SL
    FROM SanPham sp
    INNER JOIN (SELECT MaSP, SUM(SLSanPham) AS SL FROM inserted GROUP BY MaSP) x
            ON sp.MaSP = x.MaSP;
END
GO

CREATE TRIGGER trg_DonHang_Huy
ON DonHang
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF UPDATE(TrangThaiGiaoHang)
    BEGIN
        IF EXISTS (SELECT 1 FROM inserted i INNER JOIN deleted d ON i.MaDH = d.MaDH
                   WHERE d.TrangThaiGiaoHang = N'Đã hủy' AND i.TrangThaiGiaoHang <> N'Đã hủy')
        BEGIN
            ROLLBACK TRANSACTION;
            THROW 50001, N'Đơn hàng đã hủy không thể khôi phục!', 1;
        END

        UPDATE sp
        SET sp.SoLuongTon = sp.SoLuongTon + x.SL
        FROM SanPham sp
        INNER JOIN (SELECT ct.MaSP, SUM(ct.SLSanPham) AS SL
                    FROM ChiTietDonHang ct
                    INNER JOIN inserted i ON ct.MaDH = i.MaDH
                    INNER JOIN deleted  d ON ct.MaDH = d.MaDH
                    WHERE i.TrangThaiGiaoHang = N'Đã hủy' AND d.TrangThaiGiaoHang <> N'Đã hủy'
                    GROUP BY ct.MaSP) x
                ON sp.MaSP = x.MaSP;
    END
END
GO


CREATE VIEW vw_DonHangTongHop AS
SELECT dh.MaDH, dh.NgayLap, dh.TongTien, ISNULL(SUM(ct.SLSanPham), 0) AS SoLuong
FROM DonHang dh
LEFT JOIN ChiTietDonHang ct ON dh.MaDH = ct.MaDH
WHERE dh.TrangThaiGiaoHang <> N'Đã hủy'
GROUP BY dh.MaDH, dh.NgayLap, dh.TongTien;
GO

CREATE VIEW vw_BaoCaoTheoQuy AS
SELECT YEAR(NgayLap)            AS Nam,
       DATEPART(QUARTER, NgayLap) AS Quy,
       COUNT(*)                 AS SoDonHang,
       SUM(SoLuong)             AS TongSoLuongBan,
       SUM(TongTien)            AS TongDoanhThu
FROM vw_DonHangTongHop
GROUP BY YEAR(NgayLap), DATEPART(QUARTER, NgayLap);
GO

CREATE VIEW vw_BaoCaoTheoNam AS
SELECT YEAR(NgayLap)  AS Nam,
       COUNT(*)       AS SoDonHang,
       SUM(SoLuong)   AS TongSoLuongBan,
       SUM(TongTien)  AS TongDoanhThu
FROM vw_DonHangTongHop
GROUP BY YEAR(NgayLap);
GO



INSERT INTO NhanVien (MaNV, HoTenNV, GioiTinhNV, NgaySinhNV, SoDienThoaiNV, ChucVuNV, TenDangNhapNV, MatKhauNV) VALUES
('NV001', N'Lê Tấn Được',   N'Nam', '2006-05-12', '0901000001', N'Quản lý',            'qlduoc',     N'111'),
('NV002', N'Nguyễn Trường Hưng',   N'Nam',  '2006-08-20', '0901000002', N'Nhân viên bán hàng chính', 'nvchung', N'222'),
('NV003', N'Nguyễn Đức Thọ',   N'Nam', '2006-01-15', '0901000003', N'Nhân viên bán hàng phụ',      'nvp',     N'333');

INSERT INTO KhachHang (MaKH, TenKH, SoDienThoaiKH, EmailKH, DiaChiKH) VALUES
('KH001', N'Nguyễn Tấn Lộc',  '0912000001', 'tanloc1685@gmail.com',                   N'Đường Sơn Thông, Trà Vinh'),
('KH002', N'Nguyễn Quốc Thái',     '0912000002', 'thainguyen123@gmail.com', N'Gần trung tâm Trà Vinh');


INSERT INTO NhomSanPham (MaNhom, TenNhom, MoTa) VALUES
('NSP001', N'Phân bón',               N'Phân bón gốc và phân bón lá cho cây trồng'),
('NSP002', N'Thuốc trừ sâu',          N'Thuốc trừ sâu bệnh gây hại cho cây trồng'),
('NSP003', N'Thuốc bảo vệ thực vật',         N'Chế phẩm có nguồn gốc từ hóa chất tổng hợp, tự nhiên hoặc vi sinh vật');


INSERT INTO NhaSanXuat (MaNSX, TenNSX, QuocGia, DiaChiNSX, SoDienThoaiNSX, EmailNSX) VALUES
('NSX001', N'UNIFARM – Công ty Cổ phần Nông nghiệp U&I',        N'Việt Nam', N'158 Ngô Gia Tự, phường Thủ Dầu Một, TP. Hồ Chí Minh', '0274 3889887', 'info@unifarm.com.vn'),
('NSX002', N'Phân bón Phú Mỹ (PVFCCo)',     N'Việt Nam', N'43 Mạc Đĩnh Chi, TP.HCM',           '02838256258', 'info@dpm.vn'),
('NSX003', N'Phân bón Hàn-Việt (KVF)', N'Việt Nam', N'Lô D10b, đường D3, KCN Hiệp Phước, TP.HCM',         '02837819281', 'kvf.sales@kvf.vn');

INSERT INTO ThanhPhan (MaTP, TenThanhPhan, MoTaTP) VALUES
('TP001', N'Đạm (N)',            N'Thúc đẩy sinh trưởng thân lá'),
('TP002', N'Lân (P2O5)',         N'Kích thích phát triển rễ, ra hoa'),
('TP003', N'Kali (K2O)',         N'Tăng chất lượng hạt, quả và sức chống chịu'),
('TP004', N'Humic acid',         N'Cải tạo đất, kích thích rễ'),
('TP005', N'Abamectin',          N'Hoạt chất trừ sâu, nhện hại'),
('TP006', N'Hexaconazole',       N'Hoạt chất trừ nấm bệnh');

INSERT INTO CayTrong (MaCT, TenCayTrong, LoaiCayTrong, MoTaCT) VALUES
('CT001', N'Lúa nước',       N'Cây lương thực',     N'Trồng ở đồng bằng sông Cửu Long, sông Hồng'),
('CT002', N'Cà phê',         N'Cây công nghiệp',    N'Trồng chủ yếu ở Tây Nguyên'),
('CT003', N'Hồ tiêu',        N'Cây công nghiệp',    N'Trồng ở Đông Nam Bộ, Tây Nguyên'),
('CT004', N'Rau cải',        N'Rau màu',            N'Rau ăn lá ngắn ngày'),
('CT005', N'Sầu riêng',      N'Cây ăn quả',         N'Cây ăn quả lâu năm'),
('CT006', N'Bắp',            N'Cây lương thực',     N'Trồng theo mùa vụ');

INSERT INTO SanPham (MaSP, TenSP, DonViTinh, QuyCach, DonGia, SoLuongTon, NgaySanXuat, HanSuDung, MoTaSP, MaNhom, MaNSX) VALUES
('SP001', N'Phân NPK 16-16-8',          N'Bao',  N'50kg',   750000, 120, '2026-03-01', '2029-03-01', N'Phân bón gốc cho lúa, cây công nghiệp',   'NSP001', 'NSX001'),
('SP002', N'Phân urê',                  N'Bao',  N'50kg',   520000, 150, '2026-02-10', '2029-02-10', N'Phân đạm bón thúc',                      'NSP001', 'NSX001'),
('SP003', N'Phân hữu cơ vi sinh',       N'Bao',  N'25kg',   180000, 200, '2026-04-05', '2028-04-05', N'Cải tạo đất, tăng độ tơi xốp',          'NSP001', 'NSX001'),
('SP004', N'Thuốc trừ sâu Abamectin 1.8EC', N'Chai', N'100ml', 45000, 300, '2026-05-20', '2028-05-20', N'Trừ sâu vẽ bùa, nhện đỏ',          'NSP002', 'NSX002'),
('SP005', N'Thuốc trừ bệnh Hexaconazole 5SC', N'Chai', N'100ml', 65000, 250, '2026-01-15', '2028-01-15', N'Phòng trừ đạo ôn, khô vằn',      'NSP003', 'NSX002'),
('SP006', N'Hạt giống lúa thơm',        N'Túi',  N'5kg',    135000, 100, '2026-06-01', '2027-06-01', N'Giống lúa thơm năng suất cao',          'NSP004', 'NSX003'),
('SP007', N'Hạt giống rau cải ngọt',    N'Gói',  N'20g',     15000, 400, '2026-07-12', '2027-07-12', N'Dễ trồng, thu hoạch sau 25-30 ngày',    'NSP004', 'NSX003'),
('SP008', N'Phân bón lá Humic',         N'Chai', N'500ml',   95000, 160, '2026-04-18', '2028-04-18', N'Kích rễ, tăng đậu trái',               'NSP001', 'NSX004');

INSERT INTO SanPham_ThanhPhan (MaSP, MaTP, TLTP) VALUES
('SP001','TP001',16.00), ('SP001','TP002',16.00), ('SP001','TP003',8.00),
('SP002','TP001',46.00),
('SP003','TP004',15.00),
('SP004','TP005',1.80),
('SP005','TP006',5.00),
('SP008','TP004',12.00), ('SP008','TP003',3.00);

INSERT INTO SanPham_CayTrong (MaSP, MaCT, SLCT) VALUES
('SP001','CT001',300), ('SP001','CT002',500), ('SP002','CT001',150), ('SP002','CT006',200),
('SP003','CT005',1000), ('SP004','CT004',2), ('SP005','CT001',3), ('SP006','CT001',100),
('SP007','CT004',3), ('SP008','CT002',2);

INSERT INTO DonHang (MaDH, NgayLap, GiamGia, HinhThucThanhToan, TrangThaiThanhToan, TrangThaiGiaoHang, DiaChiGiao, NgayGiao, MaNV) VALUES
('DH001', '2026-01-15', 0,  N'Tiền mặt',     N'Đã thanh toán',   N'Đã giao',   N'Suối Tiên',      '2026-01-17', 'NV002'),
('DH002', '2026-04-10', 5,  N'Chuyển khoản', N'Đã thanh toán',   N'Không biết',N'Campuchia',      NULL,         'NV002'),
('DH003', '2026-07-21', 0,  N'Tiền mặt',     N'Chưa thanh toán', N'Đang giao', N'Biển Ba Động',   NULL,         'NV003'),
('DH004', '2026-10-05', 10, N'Chuyển khoản', N'Đã thanh toán',   N'Đã giao',   N'Ao Bà Om',       '2026-10-07', 'NV003'),
('DH005', '2026-11-28', 0,  N'Tiền mặt',     N'Mua thiếu',       N'Chờ xử lý', N'Trà Vinh',       NULL,         'NV002');

INSERT INTO Dat (MaDH, MaKH, SLD) VALUES
('DH001','KH001',0), ('DH002','KH002',0), ('DH003','KH003',0), ('DH004','KH004',0), ('DH005','KH001',0);

INSERT INTO ChiTietDonHang (MaDH, MaSP, SLSanPham) VALUES
('DH001','SP001',4), ('DH001','SP002',2),
('DH002','SP004',10), ('DH002','SP005',8),
('DH003','SP006',6), ('DH003','SP007',20),
('DH004','SP001',20), ('DH004','SP003',30), ('DH004','SP008',5),
('DH005','SP002',3);
GO

UPDATE dh
SET dh.TongTien = ROUND(x.Tong * (1 - dh.GiamGia / 100.0), 0)
FROM DonHang dh
INNER JOIN (SELECT ct.MaDH, SUM(ct.SLSanPham * sp.DonGia) AS Tong
            FROM ChiTietDonHang ct INNER JOIN SanPham sp ON ct.MaSP = sp.MaSP
            GROUP BY ct.MaDH) x ON dh.MaDH = x.MaDH;

UPDATE d
SET d.SLD = x.SL
FROM Dat d
INNER JOIN (SELECT MaDH, SUM(SLSanPham) AS SL FROM ChiTietDonHang GROUP BY MaDH) x ON d.MaDH = x.MaDH;
GO

SELECT * FROM vw_BaoCaoTheoQuy ORDER BY Nam, Quy;
SELECT * FROM vw_BaoCaoTheoNam;
GO
