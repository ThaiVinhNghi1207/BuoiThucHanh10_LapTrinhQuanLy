USE QuanLyCuaHangTivi;
GO

-- =============================================
-- 1. XÓA DỮ LIỆU CŨ ĐỂ LÀM SẠCH
-- =============================================
DELETE FROM HoaDon_ChiTiet;
DELETE FROM PhieuNhap_ChiTiet; -- Nếu có
DELETE FROM BaoHanh; -- Nếu có
DELETE FROM SanPham;
DELETE FROM LoaiSanPham;
DELETE FROM HangSanXuat;

-- Reset lại bộ đếm ID về 0
DBCC CHECKIDENT('SanPham', RESEED, 0);
DBCC CHECKIDENT('LoaiSanPham', RESEED, 0);
DBCC CHECKIDENT('HangSanXuat', RESEED, 0);

-- =============================================
-- 2. THÊM HÃNG SẢN XUẤT TIVI (SONY, SAMSUNG, LG...)
-- =============================================
SET IDENTITY_INSERT HangSanXuat ON;
INSERT INTO HangSanXuat (ID, TenHangSanXuat) VALUES 
(1, N'Sony'),
(2, N'Samsung'),
(3, N'LG'),
(4, N'TCL'),
(5, N'Casper'),
(6, N'Xiaomi'),
(7, N'Sharp'),
(8, N'Toshiba'),
(9, N'Coocaa');
SET IDENTITY_INSERT HangSanXuat OFF;

-- =============================================
-- 3. THÊM LOẠI TIVI (OLED, QLED, SMART TV...)
-- =============================================
SET IDENTITY_INSERT LoaiSanPham ON;
INSERT INTO LoaiSanPham (ID, TenLoai) VALUES 
(1, N'Smart TV 4K'),
(2, N'Android TV'),
(3, N'Google TV'),
(4, N'TV OLED'),
(5, N'TV QLED'),
(6, N'TV Mini LED');
SET IDENTITY_INSERT LoaiSanPham OFF;

USE QuanLyCuaHangTivi; -- Đổi tên này nếu Database của bạn tên khác
GO

-- =======================================================
-- 1. THÊM DỮ LIỆU BẢNG NHÂN VIÊN
-- (QuyenHan: 1 = Quản lý, 0 = Nhân viên)
-- =======================================================
INSERT INTO NhanVien (HoVaTen, DienThoai, DiaChi, TenDangNhap, MatKhau, QuyenHan)
VALUES 
(N'Nguyễn Văn An', '0901234567', N'Quận 1, TP. Hồ Chí Minh', 'admin', '123456', 1),
(N'Hoàng Thảo My', '0912345678', N'Quận 3, TP. Hồ Chí Minh', 'thaomy', '123456', 0),
(N'Trần Trung Kiên', '0923456789', N'Hải Châu, TP. Đà Nẵng', 'kiencute', '123', 0),
(N'Lê Tấn Phát', '0934567890', N'Ninh Kiều, TP. Cần Thơ', 'phatle', '123', 0);

-- =======================================================
-- 2. THÊM DỮ LIỆU BẢNG KHÁCH HÀNG
-- =======================================================
INSERT INTO KhachHang (HoVaTen, DienThoai, DiaChi)
VALUES 
(N'Lê Thị Kim Yến', '0987654321', N'TP. Thủ Đức, TP. Hồ Chí Minh'),
(N'Nguyễn Huỳnh Minh Trí', '0976543210', N'Dĩ An, Bình Dương'),
(N'Phạm Thị Mai', '0965432109', N'Biên Hòa, Đồng Nai'),
(N'Vương Nhật Nam', '0954321098', N'Quận 10, TP. Hồ Chí Minh');
GO
-- =============================================
-- 4. THÊM SẢN PHẨM TIVI (KÈM TÊN FILE ẢNH)
-- =============================================
SET IDENTITY_INSERT SanPham ON;

INSERT INTO SanPham (ID, LoaiSanPhamID, HangSanXuatID, TenSanPham, DonGia, SoLuong, HinhAnh, MoTa) VALUES 
-- SONY (HangID = 1)
(1, 3, 1, N'Google Tivi Sony 4K 55 inch KD-55X80L', 16400000, 20, 'sony_55x80l.jpg', N'Bộ xử lý X1 4K HDR, Âm thanh vòm Dolby Atmos, Điều khiển bằng giọng nói rảnh tay.'),
(2, 4, 1, N'Google Tivi OLED Sony 65 inch XR-65A80L', 42990000, 10, 'sony_oled_65.jpg', N'Màn hình OLED đen sâu thẳm, Công nghệ XR OLED Contrast Pro, Loa màn hình độc đáo.'),

-- SAMSUNG (HangID = 2)
(3, 5, 2, N'Smart Tivi QLED Samsung 4K 55 inch QA55Q60B', 12900000, 35, 'samsung_qled_55.jpg', N'Công nghệ Quantum Dot hiển thị 100% dải màu, Đèn nền Dual LED tăng độ tương phản.'),
(4, 6, 2, N'Smart Tivi Neo QLED 8K Samsung 75 inch', 85000000, 5, 'samsung_8k_75.jpg', N'Độ phân giải 8K siêu nét, Công nghệ Quantum Matrix Pro, Thiết kế Infinity One tràn viền.'),
(5, 1, 2, N'Smart Tivi Samsung 4K Crystal UHD 43 inch', 8500000, 50, 'samsung_43_uhd.jpg', N'Bộ xử lý Crystal 4K, Công nghệ Motion Xcelerator mượt mà từng chuyển động.'),

-- LG (HangID = 3)
(6, 4, 3, N'Smart Tivi OLED LG 4K 55 inch 55A3PSA', 23900000, 15, 'lg_oled_55.jpg', N'Điểm ảnh tự phát sáng, Bộ xử lý AI α7 Gen6, Trải nghiệm điện ảnh Dolby Vision IQ.'),
(7, 1, 3, N'Smart Tivi LG 4K 50 inch 50UQ7550', 9200000, 40, 'lg_4k_50.jpg', N'Màn hình 4K UHD sắc nét, Chế độ làm phim Filmmaker Mode, Hệ điều hành WebOS trực quan.'),

-- TCL (HangID = 4)
(8, 3, 4, N'Google Tivi TCL 4K 55 inch 55P737', 7990000, 60, 'tcl_55p737.jpg', N'Điều khiển giọng nói không cần remote, Viền màn hình siêu mỏng, MEMC 60Hz.'),

-- XIAOMI (HangID = 6)
(9, 2, 6, N'Android Tivi Xiaomi A Pro 43 inch 4K', 6490000, 45, 'xiaomi_apro_43.jpg', N'Thiết kế khung kim loại nguyên khối, Dolby Audio, DTS-X, DTS Virtual:X.'),
(10, 2, 6, N'Android Tivi Xiaomi P1 55 inch', 7990000, 30, 'xiaomi_p1_55.jpg', N'Góc nhìn rộng 178 độ, Điều khiển Bluetooth 360 độ, Trợ lý ảo Google Assistant.');

SET IDENTITY_INSERT SanPham OFF;
GO