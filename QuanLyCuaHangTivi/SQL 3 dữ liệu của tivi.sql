USE QuanLyCuaHangTivi;
GO

-- =========================================================================
-- PHẦN 1: XÓA SẠCH DỮ LIỆU CŨ VÀ RESET BỘ ĐẾM ID
-- =========================================================================
DELETE FROM HoaDon_ChiTiet;
DELETE FROM HoaDon;
DELETE FROM PhieuNhap_ChiTiet; 
DELETE FROM PhieuNhap; 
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
DBCC CHECKIDENT('PhieuNhap_ChiTiet', RESEED, 0); 
DBCC CHECKIDENT('PhieuNhap', RESEED, 0);         
DBCC CHECKIDENT('SanPham', RESEED, 0);
DBCC CHECKIDENT('LoaiSanPham', RESEED, 0);
DBCC CHECKIDENT('HangSanXuat', RESEED, 0);
DBCC CHECKIDENT('NhaCungCap', RESEED, 0);
DBCC CHECKIDENT('KhachHang', RESEED, 0);
DBCC CHECKIDENT('NhanVien', RESEED, 0);
-- Lưu ý: Không reset cho BaoHanh vì đề phòng bạn không để ID tự tăng
GO

-- =========================================================================
-- PHẦN 2: THÊM DỮ LIỆU CÁC BẢNG DANH MỤC & KHÁCH HÀNG (40 người)
-- =========================================================================
SET IDENTITY_INSERT NhanVien ON;
INSERT INTO NhanVien (ID, HoVaTen, DienThoai, DiaChi, TenDangNhap, MatKhau, QuyenHan) VALUES 
(1, N'Thái Vĩnh Nghi', '0931082845', N'Long Xuyên, An Giang', 'Bo', '123', 1),
(2, N'Phó Bảo Phong', '0912345678', N'Long Xuyên, An Giang', 'Vu', '123', 0),
(3, N'Huỳnh Minh Thuận', '0923456789', N'Long Xuyên, An Giang', 'Thuan', '123', 0),
(4, N'Lê Tấn Phát', '0934567890', N'Ninh Kiều, TP. Cần Thơ', 'phatle', '123', 0),
(5, N'Đặng Phương Nam', '0945678901', N'Gò Vấp, TP. Hồ Chí Minh', 'namdang', '123', 0),
(6, N'Lý Nhã Kỳ', '0956789012', N'Bình Thạnh, TP. Hồ Chí Minh', 'kyly', '123', 1);
SET IDENTITY_INSERT NhanVien OFF;
GO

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
(15, N'Hồ Bảo Trâm', '0908111222', N'Tòa nhà The Manor, Nam Từ Liêm, Hà Nội'),
(16, N'Trần Văn Hùng', '0981234567', N'Quận 1, TP. Hồ Chí Minh'),
(17, N'Lê Thị Bích Trâm', '0902345678', N'Cái Răng, TP. Cần Thơ'),
(18, N'Nguyễn Hoàng Nam', '0933456789', N'Đống Đa, Hà Nội'),
(19, N'Phạm Ngọc Thảo', '0944567890', N'Sơn Trà, TP. Đà Nẵng'),
(20, N'Vũ Hải Đăng', '0915678901', N'Phú Nhuận, TP. Hồ Chí Minh'),
(21, N'Đặng Thị Kim Ngọc', '0976789012', N'Thuận An, Bình Dương'),
(22, N'Bùi Minh Triết', '0987890123', N'TP. Mỹ Tho, Tiền Giang'),
(23, N'Ngô Quỳnh Hương', '0998901234', N'Tân Bình, TP. Hồ Chí Minh'),
(24, N'Trịnh Công Sơn', '0909012345', N'TP. Huế, Thừa Thiên Huế'),
(25, N'Lý Thảo My', '0930123456', N'Cầu Giấy, Hà Nội'),
(26, N'Hồ Tấn Đạt', '0941234567', N'Quận 8, TP. Hồ Chí Minh'),
(27, N'Đinh Trọng Quý', '0912345670', N'TP. Biên Hòa, Đồng Nai'),
(28, N'Tăng Thanh Hà', '0973456781', N'Quận 2, TP. Hồ Chí Minh'),
(29, N'Châu Khải Phong', '0984567892', N'Thanh Khê, TP. Đà Nẵng'),
(30, N'Mai Phương Thúy', '0995678903', N'Nam Từ Liêm, Hà Nội'),
(31, N'Lương Gia Huy', '0906789014', N'Tân Phú, TP. Hồ Chí Minh'),
(32, N'Vương Tú Anh', '0937890125', N'Gò Vấp, TP. Hồ Chí Minh'),
(33, N'Cao Thái Sơn', '0948901236', N'TP. Vũng Tàu, Bà Rịa - Vũng Tàu'),
(34, N'Đoàn Văn Hậu', '0919012347', N'Hưng Hà, Thái Bình'),
(35, N'Nguyễn Quang Hải', '0970123458', N'Đông Anh, Hà Nội'),
(36, N'Phan Văn Đức', '0981234569', N'TP. Vinh, Nghệ An'),
(37, N'Quách Ngọc Ngoan', '0992345670', N'TP. Cà Mau, Cà Mau'),
(38, N'Trương Đình Hoàng', '0903456781', N'TP. Buôn Ma Thuột, Đắk Lắk'),
(39, N'Khổng Tú Quỳnh', '0934567892', N'Quận 5, TP. Hồ Chí Minh'),
(40, N'Lâm Chấn Khang', '0945678903', N'Bình Thủy, TP. Cần Thơ');
SET IDENTITY_INSERT KhachHang OFF;
GO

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

SET IDENTITY_INSERT HangSanXuat ON;
INSERT INTO HangSanXuat (ID, TenHangSanXuat) VALUES 
(1, N'Sony'), (2, N'Samsung'), (3, N'LG'), (4, N'TCL'), (5, N'Casper'), 
(6, N'Xiaomi'), (7, N'Sharp'), (8, N'Toshiba'), (9, N'Coocaa');
SET IDENTITY_INSERT HangSanXuat OFF;
GO

SET IDENTITY_INSERT LoaiSanPham ON;
INSERT INTO LoaiSanPham (ID, TenLoai) VALUES 
(1, N'Smart TV 4K'), (2, N'Android TV'), (3, N'Google TV'), (4, N'TV OLED'), (5, N'TV QLED'), (6, N'TV Mini LED'),
(7, N'Tivi Độ phân giải 8K'), (8, N'Tivi Màn Hình Cong'), (9, N'Tivi Khung Tranh (The Frame)'), (10, N'Tivi Cảm Ứng'),
(11, N'Tivi Ngoài Trời (Chống nước)'), (12, N'Loa Soundbar Tivi'), (13, N'Giá Treo Tivi Đa Năng'), 
(14, N'Android TV Box'), (15, N'Cáp HDMI/Phụ kiện khác');
SET IDENTITY_INSERT LoaiSanPham OFF;
GO

-- =========================================================================
-- PHẦN 3: BẢNG SẢN PHẨM 
-- =========================================================================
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
(10, 2, 6, N'Android Tivi Xiaomi P1 55 inch', 7990000, 30, 'xiaomi_p1_55.jpg', N'Góc nhìn rộng 178 độ, Google Assistant.'),
(11, 1, 3, N'Smart Tivi LG NanoCell 4K 65 inch', 15900000, 20, 'lg_nanocell_65.jpg', N'Màu sắc thuần khiết, bộ xử lý α5 Gen5 4K.'),
(12, 9, 2, N'Smart Tivi Khung Tranh The Frame Samsung', 25500000, 10, 'samsung_theframe_55.jpg', N'Thiết kế khung tranh nghệ thuật, chống chói.'),
(13, 1, 1, N'Google Tivi Sony Bravia 4K 85 inch', 65900000, 5, 'sony_bravia_85.jpg', N'Màn hình khổng lồ, công nghệ Triluminos Pro.'),
(14, 6, 4, N'Smart Tivi TCL Mini LED 65 inch', 28900000, 15, 'tcl_miniled_65.jpg', N'Độ sáng cực cao, tần số quét 144Hz chơi game.'),
(15, 5, 5, N'Android Tivi Casper QLED 55 inch', 10500000, 25, 'casper_qled_55.jpg', N'Chấm lượng tử QLED, thiết kế tràn viền.'),
(16, 2, 7, N'Android Tivi Sharp 42 inch', 5200000, 40, 'sharp_42_fhd.jpg', N'Âm thanh Dolby Audio, công nghệ Nhật Bản.'),
(17, 1, 8, N'Smart Tivi Toshiba 4K 50 inch', 8500000, 30, 'toshiba_4k_50.jpg', N'Bộ xử lý Regza Engine 4K, công nghệ bù trừ chuyển động.'),
(18, 1, 9, N'Smart Tivi Coocaa 4K 55 inch', 7200000, 35, 'coocaa_4k_55.jpg', N'Màn hình bảo vệ mắt, viền siêu mỏng vô cực.'),
(19, 4, 3, N'Smart Tivi OLED Evo LG 77 inch', 85000000, 3, 'lg_oledevo_77.jpg', N'Độ sáng tăng cường 20%, thiết kế mỏng như giấy.'),
(20, 1, 2, N'Smart Tivi Samsung Crystal 4K 65 inch', 13500000, 40, 'samsung_crystal_65.jpg', N'Màu sắc sống động, thiết kế AirSlim tinh tế.');
SET IDENTITY_INSERT SanPham OFF;
GO

-- =========================================================================
-- PHẦN 4: HÓA ĐƠN & CHI TIẾT
-- =========================================================================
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
-- PHẦN 5: BẢNG PHIẾU NHẬP 
-- =========================================================================
SET IDENTITY_INSERT PhieuNhap ON;
INSERT INTO PhieuNhap (ID, NhanVienID, NhaCungCapID, NgayNhap, TongTien, GhiChu) VALUES
(1, 1, 2, '2023-10-15 08:30:00', 164000000, N'Nhập hàng lô Tivi Samsung đầu quý 4'),
(2, 2, 1, '2023-10-20 09:15:00', 470000000, N'Nhập bổ sung Tivi Sony cao cấp'),
(3, 1, 3, '2023-10-25 10:00:00', 250000000, N'Nhập lô Tivi LG bán Tết'),
(4, 3, 4, '2023-11-01 08:00:00', 125000000, N'Nhập lô hàng TCL tháng 11'),
(5, 4, 5, '2023-11-05 09:30:00', 85000000, N'Nhập bổ sung Tivi Casper'),
(6, 1, 8, '2023-11-10 14:00:00', 140000000, N'Nhập Xiaomi phục vụ Black Friday'),
(7, 2, 9, '2023-11-12 10:15:00', 95000000, N'Nhập hàng Sharp về kho Thủ Đức'),
(8, 3, 6, '2023-11-15 11:00:00', 110000000, N'Nhập lô Toshiba'),
(9, 4, 15, '2023-11-20 15:45:00', 65000000, N'Nhập Coocaa giá rẻ cho sinh viên'),
(10, 1, 1, '2023-11-25 08:30:00', 210000000, N'Nhập Samsung đợt 2 tháng 11'),
(11, 2, 2, '2023-12-01 09:00:00', 320000000, N'Nhập Sony chuẩn bị Noel'),
(12, 3, 3, '2023-12-05 13:20:00', 180000000, N'Nhập LG OLED đợt cuối năm'),
(13, 4, 4, '2023-12-10 16:10:00', 155000000, N'Nhập bổ sung TCL Mini LED'),
(14, 1, 5, '2023-12-15 10:30:00', 75000000, N'Nhập Casper đợt 2'),
(15, 2, 8, '2023-12-20 14:45:00', 195000000, N'Nhập Xiaomi đợt 2'),
(16, 3, 1, '2023-12-25 08:00:00', 450000000, N'Nhập số lượng lớn Samsung bán Tết Dương lịch'),
(17, 4, 2, '2024-01-05 09:15:00', 500000000, N'Nhập Sony bán Tết Nguyên Đán'),
(18, 1, 3, '2024-01-10 11:30:00', 380000000, N'Nhập LG bán Tết Nguyên Đán');
SET IDENTITY_INSERT PhieuNhap OFF;
GO

-- =========================================================================
-- PHẦN 6: BẢNG BẢO HÀNH 
-- =========================================================================
-- CHÚ Ý: Nếu SQL báo lỗi "Table 'BaoHanh' does not have the identity property",
-- hãy XÓA 2 dòng "SET IDENTITY_INSERT BaoHanh ON;" và "OFF;".
SET IDENTITY_INSERT BaoHanh ON; 
INSERT INTO BaoHanh (ID, HoaDonID, SanPhamID, SoSerial, NgayKichHoat, NgayHetHan, TrangThai) VALUES
(1, 1, 1, 'SN-SONY-10001', '2023-11-01', '2025-11-01', N'Đang bảo hành'),
(2, 2, 3, 'SN-SAMSUNG-20001', '2023-11-02', '2025-11-02', N'Đang bảo hành'),
(3, 3, 5, 'SN-SAMSUNG-20002', '2023-11-05', '2025-11-05', N'Đang bảo hành'),
(4, 4, 7, 'SN-LG-30001', '2023-11-06', '2025-11-06', N'Đang bảo hành'),
(5, 5, 4, 'SN-SAMSUNG-20003', '2023-11-10', '2025-11-10', N'Đang bảo hành'),
(6, 6, 8, 'SN-TCL-40001', '2023-11-11', '2026-11-11', N'Đang bảo hành'),
(7, 7, 2, 'SN-SONY-10002', '2023-11-15', '2025-11-15', N'Đang bảo hành'),
(8, 8, 6, 'SN-LG-30002', '2023-11-18', '2025-11-18', N'Đang bảo hành'),
(9, 9, 5, 'SN-SAMSUNG-20004', '2023-11-20', '2025-11-20', N'Đang bảo hành'),
(10, 10, 1, 'SN-SONY-10003', '2023-11-22', '2025-11-22', N'Đang bảo hành'),
(11, 11, 3, 'SN-SAMSUNG-20005', '2023-11-25', '2025-11-25', N'Đang bảo hành'),
(12, 12, 9, 'SN-XIAOMI-50001', '2023-11-28', '2025-11-28', N'Đang bảo hành'),
(13, 13, 2, 'SN-SONY-10004', '2023-12-01', '2025-12-01', N'Đang bảo hành'),
(14, 14, 7, 'SN-LG-30003', '2023-12-05', '2025-12-05', N'Đang bảo hành'),
(15, 15, 10, 'SN-XIAOMI-50002', '2023-12-10', '2025-12-10', N'Đã hủy');
SET IDENTITY_INSERT BaoHanh OFF;
GO

USE QuanLyCuaHangTivi;
GO

-- 1. Xóa sạch dữ liệu nhân viên cũ và reset bộ đếm ID về 0
DELETE FROM NhanVien;
DBCC CHECKIDENT('NhanVien', RESEED, 0);
GO

-- 2. Thêm dữ liệu mới (Đã bổ sung NgaySinh và NgayVaoLam)
SET IDENTITY_INSERT NhanVien ON;
INSERT INTO NhanVien (ID, HoVaTen, NgaySinh, NgayVaoLam, DienThoai, DiaChi, TenDangNhap, MatKhau, QuyenHan) VALUES 
(1, N'Thái Vĩnh Nghi', '1995-05-15', '2020-01-10', '0931082845', N'Long Xuyên, An Giang', 'Bo', '123', 1),
(2, N'Phó Bảo Phong', '1998-08-22', '2022-03-15', '0912345678', N'Long Xuyên, An Giang', 'Vu', '123', 0),
(3, N'Huỳnh Minh Thuận', '1999-11-30', '2023-05-20', '0923456789', N'Long Xuyên, An Giang', 'Thuan', '123', 0),
(4, N'Lê Tấn Phát', '1990-02-14', '2021-07-01', '0934567890', N'Ninh Kiều, TP. Cần Thơ', 'phatle', '123', 0),
(5, N'Đặng Phương Nam', '2001-09-09', '2023-10-05', '0945678901', N'Gò Vấp, TP. Hồ Chí Minh', 'namdang', '123', 0),
(6, N'Lý Nhã Kỳ', '1985-12-25', '2018-06-15', '0956789012', N'Bình Thạnh, TP. Hồ Chí Minh', 'kyly', '123', 1);
SET IDENTITY_INSERT NhanVien OFF;
GO