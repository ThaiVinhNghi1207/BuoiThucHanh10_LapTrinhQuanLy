using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using System.Configuration;

namespace QuanLyCuaHangTivi.Data
{
    public class QLBHDbContext : DbContext
    {
        // --- 1. Danh Mục ---
        public DbSet<LoaiSanPham> LoaiSanPham { get; set; }
        public DbSet<HangSanXuat> HangSanXuat { get; set; }
        public DbSet<NhaCungCap> NhaCungCap { get; set; }

        // --- 2. Con Người ---
        public DbSet<NhanVien> NhanVien { get; set; }
        public DbSet<KhachHang> KhachHang { get; set; }

        // --- 3. Sản Phẩm ---
        public DbSet<SanPham> SanPham { get; set; }

        // --- 4. Bán Hàng ---
        public DbSet<HoaDon> HoaDon { get; set; }
        public DbSet<HoaDon_ChiTiet> HoaDon_ChiTiet { get; set; }

        // --- 5. Nhập Hàng ---
        public DbSet<PhieuNhap> PhieuNhap { get; set; }
        public DbSet<PhieuNhap_ChiTiet> PhieuNhap_ChiTiet { get; set; }

        // --- 6. Hậu Mãi ---
        public DbSet<BaoHanh> BaoHanh { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Đảm bảo bạn đã có chuỗi kết nối trong App.config
            optionsBuilder.UseSqlServer(ConfigurationManager.ConnectionStrings["QLBHConnection"].ConnectionString);
        }
    }
}
