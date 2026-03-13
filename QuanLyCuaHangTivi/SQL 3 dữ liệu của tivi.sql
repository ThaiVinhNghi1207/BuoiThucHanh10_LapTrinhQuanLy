USE QuanLyCuaHangTivi;
GO

-- =========================================================================
-- PHẦN 1: XÓA SẠCH DỮ LIỆU CŨ VÀ RESET BỘ ĐẾM ID
-- Lưu ý: Xóa bảng con trước, bảng cha sau để không lỗi khóa ngoại
-- =========================================================================
DELETE FROM HoaDon_ChiTiet;
DELETE FROM HoaDon;
DELETE FROM PhieuNhap_ChiTiet; 
DELETE FROM PhieuNhap; -- Đã bổ sung xóa bảng cha Phiếu Nhập
DELETE FROM BaoHanh; 
DELETE FROM SanPham;
DELETE FROM LoaiSanPham;
DELETE FROM HangSanXuat;
DELETE FROM NhaCungCap;
DELETE FROM KhachHang;
DELETE FROM NhanVien;

-- Reset lại bộ đếm ID về 0 cho tất cả các bảng
DBCC CHECKIDENT('HoaDon_ChiTiet', RESEED, 0);
DBCC CHECKIDENT('HoaDon', RESEED, 0);
DBCC CHECKIDENT('PhieuNhap_ChiTiet', RESEED, 0); -- Đã bổ sung
DBCC CHECKIDENT('PhieuNhap', RESEED, 0);         -- Đã bổ sung
DBCC CHECKIDENT('SanPham', RESEED, 0);
DBCC CHECKIDENT('LoaiSanPham', RESEED, 0);
DBCC CHECKIDENT('HangSanXuat', RESEED, 0);
DBCC CHECKIDENT('NhaCungCap', RESEED, 0);
DBCC CHECKIDENT('KhachHang', RESEED, 0);
DBCC CHECKIDENT('NhanVien', RESEED, 0);
GO

-- =========================================================================
-- PHẦN 2: THÊM DỮ LIỆU CÁC BẢNG DANH MỤC (NHÂN VIÊN, KHÁCH, NCC, HÃNG, LOẠI)
-- =========================================================================

-- 2.1 BẢNG NHÂN VIÊN (ĐÂY CHÍNH LÀ TÀI KHOẢN ĐĂNG NHẬP CỦA BẠN NÈ)
SET IDENTITY_INSERT NhanVien ON;
INSERT INTO NhanVien (ID, HoVaTen, DienThoai, DiaChi, TenDangNhap, MatKhau, QuyenHan) VALUES 
(1, N'Nguyễn Văn An', '0901234567', N'Quận 1, TP. Hồ Chí Minh', 'admin', '123456', 1),
(2, N'Hoàng Thảo My', '0912345678', N'Quận 3, TP. Hồ Chí Minh', 'thaomy', '123456', 0),
(3, N'Trần Trung Kiên', '0923456789', N'Hải Châu, TP. Đà Nẵng', 'kiencute', '123', 0),
(4, N'Lê Tấn Phát', '0934567890', N'Ninh Kiều, TP. Cần Thơ', 'phatle', '123', 0),
(5, N'Đặng Phương Nam', '0945678901', N'Gò Vấp, TP. Hồ Chí Minh', 'namdang', '123', 0),
(6, N'Lý Nhã Kỳ', '0956789012', N'Bình Thạnh, TP. Hồ Chí Minh', 'kyly', '123', 1);
SET IDENTITY_INSERT NhanVien OFF;
GO

-- 2.2 BẢNG KHÁCH HÀNG
SET IDENTITY_INSERT KhachHang ON;
INSERT INTO KhachHang (ID, HoVaTen, DienThoai, DiaChi) VALUES 
(1, N'Lê Thị Kim Yến', '0987654321', N'TP. Thủ Đức, TP. Hồ Chí Minh'),
(2, N'Nguyễn Huỳnh Minh Trí', '0976543210', N'Dĩ An, Bình Dương'),
(3, N'Phạm Thị Mai', '0965432109', N'Biên Hòa, Đồng Nai'),
(4, N'Vương Nhật Nam', '0954321098', N'Quận 10, TP. Hồ Chí Minh'),
(5, N'Hoàng Trọng Nghĩa', '0945678123', N'KĐT Bán đảo Linh Đàm, Hoàng Mai, Hà Nội'),
(6, N'Đinh Tuấn Tài', '0978123456', N'22 Lê Duẩn, Hải Châu, Đà Nẵng'),
(7, N'Vũ Bích Ngọc', '0909888777', N'Tòa nhà Landmark 81, Bình Thạnh, TP. HCM'),
(8, N'Ngô Thanh Hùng', '0988666555', N'45 Lý Tự Trọng, Ninh Kiều, Cần Thơ'),
(9, N'Bùi Phương Linh', '0911222333', N'Chung cư Ehome, Bình Tân, TP. HCM'),
(10, N'Đỗ Thái Sơn', '0933444555', N'112 Quang Trung, Gò Vấp, TP. HCM'),
(11, N'Trương Mỹ Lan', '0922333444', N'Biệt thự Chateau, Quận 7, TP. HCM'),
(12, N'Lý Hải Yến', '0966777888', N'KĐT Ecopark, Văn Giang, Hưng Yên'),
(13, N'Vương Đình Khang', '0955666777', N'Hẻm 304 Hoàng Diệu, Q4, TP. HCM'),
(14, N'Châu Tấn Phát', '0999888111', N'89 Võ Văn Ngân, Thủ Đức, TP. HCM'),
(15, N'Hồ Bảo Trâm', '0908111222', N'Tòa nhà The Manor, Nam Từ Liêm, Hà Nội');
SET IDENTITY_INSERT KhachHang OFF;
GO

-- 2.3 BẢNG NHÀ CUNG CẤP
SET IDENTITY_INSERT NhaCungCap ON;
INSERT INTO NhaCungCap (ID, TenNhaCungCap, DienThoai, Email, DiaChi) VALUES
(1, N'Công ty TNHH Điện tử Samsung Vina', '02831234567', 'contact@samsung.com.vn', N'Số 2 Hải Triều, Q1, TP. HCM'),
(2, N'Sony Electronics Việt Nam', '1800588885', 'info@sony.com.vn', N'Lầu 6, President Place, TP. HCM'),
(3, N'LG Electronics Việt Nam', '18001503', 'support.lg@lge.com', N'KCN Tràng Duệ, An Dương, Hải Phòng'),
(4, N'TCL Việt Nam', '1800588880', 'cskh@tcl.com', N'Phú Cường, Thủ Dầu Một, Bình Dương'),
(5, N'Panasonic Việt Nam', '18001593', 'customer@panasonic.com.vn', N'KCN Thăng Long, Đông Anh, Hà Nội'),
(6, N'Toshiba Việt Nam', '18001529', 'contact@toshiba.com.vn', N'Lầu 10, Tòa nhà Bitexco, Q1, TP. HCM'),
(7, N'Casper Việt Nam', '18006644', 'cskh@casper-electric.com', N'Tòa nhà Capital Place, Ba Đình, Hà Nội'),
(8, N'Xiaomi Việt Nam', '19005656', 'service.vn@xiaomi.com', N'KĐT Sala, Thủ Thiêm, TP. Thủ Đức'),
(9, N'Sharp Việt Nam', '18001599', 'info@sharp.vn', N'Tòa nhà Etown, Tân Bình, TP. HCM'),
(10, N'Hisense Việt Nam', '18008888', 'support@hisense.vn', N'Đường Nguyễn Thị Minh Khai, Q3, TP. HCM'),
(11, N'Tập đoàn Asanzo', '19006369', 'cskh@asanzo.vn', N'KCN Vĩnh Lộc, Bình Tân, TP. HCM'),
(12, N'Skyworth Việt Nam', '18001180', 'contact@skyworth.vn', N'KCN Sóng Thần, Dĩ An, Bình Dương'),
(13, N'Aqua Việt Nam', '1800585832', 'cskh@aquavietnam.vn', N'KCN Biên Hòa 2, Đồng Nai'),
(14, N'FFalcon Việt Nam', '19001234', 'info@ffalcon.com.vn', N'Tòa nhà Centre Point, Phú Nhuận, TP. HCM'),
(15, N'Coocaa Việt Nam', '18001190', 'support@coocaa.vn', N'Quận 7, TP. HCM');
SET IDENTITY_INSERT NhaCungCap OFF;
GO

-- 2.4 BẢNG HÃNG SẢN XUẤT
SET IDENTITY_INSERT HangSanXuat ON;
INSERT INTO HangSanXuat (ID, TenHangSanXuat) VALUES 
(1, N'Sony'), (2, N'Samsung'), (3, N'LG'), (4, N'TCL'), (5, N'Casper'), 
(6, N'Xiaomi'), (7, N'Sharp'), (8, N'Toshiba'), (9, N'Coocaa');
SET IDENTITY_INSERT HangSanXuat OFF;
GO

-- 2.5 BẢNG LOẠI SẢN PHẨM
SET IDENTITY_INSERT LoaiSanPham ON;
INSERT INTO LoaiSanPham (ID, TenLoai) VALUES 
(1, N'Smart TV 4K'), (2, N'Android TV'), (3, N'Google TV'), (4, N'TV OLED'), (5, N'TV QLED'), (6, N'TV Mini LED'),
(7, N'Tivi Độ phân giải 8K'), (8, N'Tivi Màn Hình Cong'), (9, N'Tivi Khung Tranh (The Frame)'), (10, N'Tivi Cảm Ứng'),
(11, N'Tivi Ngoài Trời (Chống nước)'), (12, N'Loa Soundbar Tivi'), (13, N'Giá Treo Tivi Đa Năng'), 
(14, N'Android TV Box'), (15, N'Cáp HDMI/Phụ kiện khác');
SET IDENTITY_INSERT LoaiSanPham OFF;
GO

-- =========================================================================
-- PHẦN 3: THÊM SẢN PHẨM VÀ NGHIỆP VỤ (HÓA ĐƠN, CHI TIẾT)
-- =========================================================================

-- 3.1 BẢNG SẢN PHẨM
SET IDENTITY_INSERT SanPham ON;
INSERT INTO SanPham (ID, LoaiSanPhamID, HangSanXuatID, TenSanPham, DonGia, SoLuong, HinhAnh, MoTa) VALUES 
(1, 3, 1, N'Google Tivi Sony 4K 55 inch KD-55X80L', 16400000, 20, 'sony_55x80l.jpg', N'Bộ xử lý X1 4K HDR, Âm thanh vòm Dolby Atmos.'),
(2, 4, 1, N'Google Tivi OLED Sony 65 inch XR-65A80L', 42990000, 10, 'sony_oled_65.jpg', N'Màn hình OLED đen sâu thẳm, XR OLED Contrast Pro.'),
(3, 5, 2, N'Smart Tivi QLED Samsung 4K 55 inch QA55Q60B', 12900000, 35, 'samsung_qled_55.jpg', N'Công nghệ Quantum Dot, Đèn nền Dual LED.'),
(4, 6, 2, N'Smart Tivi Neo QLED 8K Samsung 75 inch', 85000000, 5, 'samsung_8k_75.jpg', N'Độ phân giải 8K siêu nét, Quantum Matrix Pro.'),
(5, 1, 2, N'Smart Tivi Samsung 4K Crystal UHD 43 inch', 8500000, 50, 'samsung_43_uhd.jpg', N'Bộ xử lý Crystal 4K, Motion Xcelerator.'),
(6, 4, 3, N'Smart Tivi OLED LG 4K 55 inch 55A3PSA', 23900000, 15, 'lg_oled_55.jpg', N'Điểm ảnh tự phát sáng, Bộ xử lý AI α7 Gen6.'),
(7, 1, 3, N'Smart Tivi LG 4K 50 inch 50UQ7550', 9200000, 40, 'lg_4k_50.jpg', N'Màn hình 4K UHD sắc nét, Filmmaker Mode.'),
(8, 3, 4, N'Google Tivi TCL 4K 55 inch 55P737', 7990000, 60, 'tcl_55p737.jpg', N'Điều khiển giọng nói rảnh tay, Viền siêu mỏng.'),
(9, 2, 6, N'Android Tivi Xiaomi A Pro 43 inch 4K', 6490000, 45, 'xiaomi_apro_43.jpg', N'Thiết kế kim loại, Dolby Audio, DTS-X.'),
(10, 2, 6, N'Android Tivi Xiaomi P1 55 inch', 7990000, 30, 'xiaomi_p1_55.jpg', N'Góc nhìn rộng 178 độ, Google Assistant.');
SET IDENTITY_INSERT SanPham OFF;
GO

-- 3.2 BẢNG HÓA ĐƠN
SET IDENTITY_INSERT HoaDon ON;
INSERT INTO HoaDon (ID, NhanVienID, KhachHangID, NgayLap, GhiChuHoaDon) VALUES
(1, 1, 1, '2023-11-01 10:30:00', N'Khách mua làm quà tặng, xuất hóa đơn VAT'),
(2, 2, 2, '2023-11-02 14:15:00', NULL),
(3, 3, 3, '2023-11-05 09:00:00', N'Giao hàng sau 18h vì khách đi làm'),
(4, 4, 4, '2023-11-06 16:45:00', N'Thanh toán qua thẻ tín dụng Visa'),
(5, 1, 5, '2023-11-10 11:20:00', N'Khách VIP, tặng kèm giá treo đa năng'),
(6, 2, 6, '2023-11-11 13:10:00', NULL),
(7, 3, 7, '2023-11-15 15:30:00', N'Gọi điện trước 30 phút khi giao hàng'),
(8, 4, 8, '2023-11-18 10:05:00', N'Lắp đặt tại chung cư, cần thẻ thang máy'),
(9, 1, 9, '2023-11-20 08:30:00', NULL),
(10, 2, 10, '2023-11-22 17:00:00', N'Chuyển khoản trước 50% tiền cọc'),
(11, 3, 11, '2023-11-25 14:40:00', N'Nhờ kỹ thuật viên cài đặt sẵn các app xem phim'),
(12, 4, 12, '2023-11-28 09:15:00', NULL),
(13, 1, 13, '2023-12-01 11:50:00', N'Khách mua trả góp qua HD Saison'),
(14, 2, 14, '2023-12-05 16:20:00', N'Giao nhầm mã, đã thu hồi và đổi lại mã mới'),
(15, 3, 15, '2023-12-10 10:10:00', N'Đã thanh toán 100% bằng tiền mặt');
SET IDENTITY_INSERT HoaDon OFF;
GO

-- 3.3 BẢNG CHI TIẾT HÓA ĐƠN
SET IDENTITY_INSERT HoaDon_ChiTiet ON;
INSERT INTO HoaDon_ChiTiet (ID, HoaDonID, SanPhamID, SoLuongBan, DonGiaBan) VALUES 
(1, 1, 1, 1, 16400000), (2, 2, 3, 1, 12900000), (3, 2, 9, 1, 6490000), (4, 3, 5, 2, 8500000),
(5, 4, 7, 1, 9200000), (6, 5, 4, 1, 85000000), (7, 6, 8, 1, 7990000), (8, 7, 2, 1, 42990000),
(9, 7, 10, 1, 7990000), (10, 8, 6, 1, 23900000), (11, 9, 5, 1, 8500000), (12, 10, 1, 1, 16400000),
(13, 11, 3, 1, 12900000), (14, 12, 9, 2, 6490000), (15, 13, 2, 1, 42990000), (16, 14, 7, 1, 9200000),
(17, 15, 10, 2, 7990000);
SET IDENTITY_INSERT HoaDon_ChiTiet OFF;
GO

-- =========================================================================
-- BỔ SUNG: 3.4 BẢNG PHIẾU NHẬP (Nhập hàng về kho)
-- =========================================================================
SET IDENTITY_INSERT PhieuNhap ON;
INSERT INTO PhieuNhap (ID, NhanVienID, NhaCungCapID, NgayNhap, TongTien, GhiChu) VALUES
(1, 1, 2, '2023-10-15 08:30:00', 164000000, N'Nhập hàng lô Tivi Samsung đầu quý 4'),
(2, 2, 1, '2023-10-20 09:15:00', 470000000, N'Nhập bổ sung Tivi Sony cao cấp'),
(3, 1, 3, '2023-10-25 10:00:00', 250000000, N'Nhập lô Tivi LG bán Tết');
SET IDENTITY_INSERT PhieuNhap OFF;
GO

