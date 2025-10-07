using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using TLWeb_Buoi6;

namespace TLWeb_Buoi6.Models
{
    public class SanPhamTheoLoai
    {
        public List<SanPham> SanPhams { get; set; }
        public List<Loai> loais { get; set; }

    }
}