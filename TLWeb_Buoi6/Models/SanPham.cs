using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace TLWeb_Buoi6.Models
{
    public class SanPham
    {
        public string MASANPHAM { get; set; }
        public string TENSP { get; set; }
        public int MALOAI { get; set; }
        public string MANSX { get; set; }
        public float GIA { get; set; }      
        public string GHICHU { get; set; }
        public string HINH { get; set; }
    }
}