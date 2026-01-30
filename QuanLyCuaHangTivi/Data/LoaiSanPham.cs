using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyCuaHangTivi.Data
{
    public class LoaiSanPham
    {
        public int ID { get; set; }
        public string TenLoai { get; set; }

        // Quan hệ
        public virtual ICollection<SanPham> SanPham { get; set; } = new List<SanPham>();
    }
}