-- CSDL thuc hanh tai tao tu de 2611; khong phai file goc.
IF DB_ID(N'QLBanDienThoai') IS NULL CREATE DATABASE QLBanDienThoai;
GO
USE QLBanDienThoai;
GO
CREATE TABLE PhanLoai (MaPhanLoai varchar(10) PRIMARY KEY, PhanLoaiChinh nvarchar(100) NOT NULL);
CREATE TABLE PhanLoaiPhu (MaPhanLoaiPhu varchar(10) PRIMARY KEY, TenPhanLoaiPhu nvarchar(100) NOT NULL, MaPhanLoai varchar(10) REFERENCES PhanLoai(MaPhanLoai));
CREATE TABLE SanPham (MaSanPham varchar(10) PRIMARY KEY, TenSanPham nvarchar(200) NOT NULL, MaPhanLoai varchar(10) REFERENCES PhanLoai(MaPhanLoai), GiaNhap decimal(18,0), DonGiaBanNhoNhat decimal(18,0), DonGiaBanLonNhat decimal(18,0), TrangThai bit, MoTaNgan nvarchar(500), AnhDaiDien nvarchar(255), NoiBat bit, MaPhanLoaiPhu varchar(10) REFERENCES PhanLoaiPhu(MaPhanLoaiPhu));
CREATE TABLE NguoiDung (MaNguoiDung varchar(10) PRIMARY KEY, TenDangNhap nvarchar(100), TenNguoiDung nvarchar(100), SoDienThoai varchar(20), Email varchar(255), MatKhau nvarchar(255), DiaChi nvarchar(255));
CREATE TABLE DonHang (MaDonHang varchar(10) PRIMARY KEY, NgayDatHang datetime, MaNguoiDung varchar(10) REFERENCES NguoiDung(MaNguoiDung), DiaChiGiaoHang nvarchar(255), PTThanhToan nvarchar(100), TinhTrang nvarchar(100), TenNguoiNhanHang nvarchar(100), SoDienThoaiNhanHang varchar(20), TongTien decimal(18,0), GiamGia decimal(18,0), GhiChu nvarchar(500));
CREATE TABLE MauSac (MaMau varchar(10) PRIMARY KEY, TenMau nvarchar(100));
CREATE TABLE SPtheoMau (MaSPTheoMau varchar(10) PRIMARY KEY, MaSanPham varchar(10) REFERENCES SanPham(MaSanPham), MaMau varchar(10) REFERENCES MauSac(MaMau));
CREATE TABLE AnhChiTietSP (MaAnh varchar(10) PRIMARY KEY, MaSPTheoMau varchar(10) REFERENCES SPtheoMau(MaSPTheoMau), TenFileAnh nvarchar(255));
CREATE TABLE ChiTietSPBan (MaChiTietSP varchar(10) PRIMARY KEY, MaSPTheoMau varchar(10) REFERENCES SPtheoMau(MaSPTheoMau), KichCo nvarchar(50), SoLuong int, DonGiaBan decimal(18,0));
CREATE TABLE ChiTietDH (MaDonHang varchar(10) REFERENCES DonHang(MaDonHang), MaChiTietSP varchar(10) REFERENCES ChiTietSPBan(MaChiTietSP), SoLuongMua int, DonGiaBan decimal(18,0), PRIMARY KEY(MaDonHang,MaChiTietSP));
GO
INSERT INTO PhanLoai VALUES ('PL01',N'Apple'),('PL02',N'Samsung'),('PL03',N'Xiaomi'),('PL04',N'OPPO'),('PL05',N'Vivo'),('PL06',N'Realme'),('PL07',N'Huawei'),('PL08',N'Honor');
INSERT INTO PhanLoaiPhu VALUES ('PP01',N'iPhone 15','PL01'),('PP02',N'iPhone 16','PL01'),('PP03',N'Galaxy S','PL02'),('PP04',N'Xiaomi Series','PL03'),('PP05',N'Reno','PL04'),('PP06',N'V Series','PL05'),('PP07',N'C Series','PL06'),('PP08',N'P Series','PL07'),('PP09',N'X Series','PL08');
INSERT INTO SanPham VALUES
('SP01',N'iPhone 15','PL01',16000000,19990000,22990000,1,N'Dien thoai Apple','iphone15.jpg',1,'PP01'),
('SP02',N'iPhone 15 Pro Max','PL01',25000000,29990000,32990000,1,N'Dien thoai Apple','iphone15promax.jpg',1,'PP01'),
('SP03',N'iPhone 16','PL01',19000000,22990000,25990000,1,N'Dien thoai Apple','iphone16.jpg',1,'PP02'),
('SP04',N'iPhone 16 Pro','PL01',24000000,28990000,31990000,1,N'Dien thoai Apple','iphone16pro.jpg',1,'PP02'),
('SP05',N'Samsung Galaxy S24','PL02',14000000,16990000,19990000,1,N'Dien thoai Samsung','s24.jpg',1,'PP03'),
('SP06',N'Galaxy S24+','PL02',16000000,19990000,22990000,1,N'Dien thoai Samsung','s24plus.jpg',0,'PP03'),
('SP07',N'Xiaomi 14','PL03',12000000,14990000,16990000,1,N'Dien thoai Xiaomi','xiaomi14.jpg',0,'PP04'),
('SP08',N'OPPO Reno 12','PL04',8000000,10990000,12990000,1,N'Dien thoai OPPO','reno12.jpg',0,'PP05'),
('SP09',N'Vivo V30','PL05',7000000,9990000,11990000,1,N'Dien thoai Vivo','v30.jpg',0,'PP06'),
('SP10',N'Realme C67','PL06',3000000,4990000,5990000,1,N'Dien thoai Realme','c67.jpg',0,'PP07'),
('SP11',N'Huawei P60','PL07',10000000,13990000,15990000,1,N'Dien thoai Huawei','p60.jpg',0,'PP08'),
('SP12',N'Honor X9','PL08',5000000,6990000,8990000,1,N'Dien thoai Honor','x9.jpg',0,'PP09');
INSERT INTO MauSac VALUES ('M01',N'Đen'),('M02',N'Trắng');
INSERT INTO SPtheoMau VALUES ('SM01','SP01','M01');
INSERT INTO ChiTietSPBan VALUES ('CT01','SM01',N'128GB',10,19990000);
INSERT INTO AnhChiTietSP VALUES ('A01','SM01','iphone15.jpg');
GO
SELECT * FROM PhanLoai;
SELECT * FROM SanPham;
