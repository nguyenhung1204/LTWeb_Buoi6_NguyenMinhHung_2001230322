using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TLWeb_Buoi6.Models;

namespace TLWeb_Buoi6.Controllers
{
    public class HomeController : Controller
    {
        DuLieu csdl = new DuLieu();

        public ActionResult TrangChinh()
        {
            List<Loai> dsLoai = csdl.dsLoai;
            return View(dsLoai);
        }

        public ActionResult HienThiDanhSachSanPham(int MALOAI = -1)
        {
            SanPhamTheoLoai sanPhamTheoLoai = new SanPhamTheoLoai();

            sanPhamTheoLoai.loais = csdl.dsLoai;
            sanPhamTheoLoai.SanPhams = (MALOAI == -1)
                ? csdl.dsSP
                : csdl.LoadSanPhamTheoMaLoai(MALOAI);

            return View(sanPhamTheoLoai);
        }
        public ActionResult ChiTietSanPham(string MASANPHAM)
        {
            var sp = csdl.dsSP.FirstOrDefault(s => s.MASANPHAM == MASANPHAM);
            if (sp == null)
                return HttpNotFound();

            return View(sp);
        }
        public ActionResult TimKiem()
        {
            return View();
        }

        [HttpPost]
        public ActionResult TimKiem(string keyword, float? gia)
        {
            var ketQua = csdl.TimKiemSanPham(keyword, gia);
            return View(ketQua);
        }

        public ActionResult LichSuGiaoDich()
        {
            List<HoaDon> ds = csdl.dsHD;
            return View(ds);
        }

    }
}