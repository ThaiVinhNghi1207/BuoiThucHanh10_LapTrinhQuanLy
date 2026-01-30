using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyCuaHangTivi.Data
{
    public class HangSanXuat
    {
        public int ID { get; set; }
        public string TenHangSanXuat { get; set; }

        // Quan hệ
        public virtual ICollection<SanPham> SanPham { get; set; } = new List<SanPham>();
    }
}