using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace TLWeb_Buoi6.Models
{
    public class DuLieu
    {
        static string constr = ConfigurationManager.ConnectionStrings["Shopconnection"].ConnectionString;
        SqlConnection con = new SqlConnection(constr);
        public List<SanPham> dsSP = new List<SanPham>();
        public List<Loai> dsLoai = new List<Loai>();
        public DuLieu()
        {
            ThietLap_DSSP();
            ThietLap_LoaiSanPham();
            ThietLap_DSHD();

        }
        public void ThietLap_DSSP()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM SANPHAM", con);
            DataTable dt = new DataTable();
            da.Fill(dt);

            foreach (DataRow dr in dt.Rows)
            {
                var dl = new SanPham();
                dl.MASANPHAM = dr["MASANPHAM"].ToString();
                dl.TENSP = dr["TENSP"].ToString();
                dl.MALOAI = Convert.ToInt32(dr["MALOAI"]);   
                dl.MANSX = dr["MANSX"].ToString();
                dl.GIA = float.Parse(dr["GIA"].ToString());
                dl.GHICHU = dr["GHICHU"].ToString();
                dl.HINH = dr["HINH"].ToString();
                dsSP.Add(dl);
            }
            
        }

        public void ThietLap_LoaiSanPham()
        {
            dsLoai.Clear();

            string sql = "SELECT MALOAI, TENLOAI FROM LOAI";
            SqlDataAdapter da = new SqlDataAdapter(sql, con);
            DataTable dt = new DataTable();
            da.Fill(dt);

            foreach (DataRow dr in dt.Rows)
            {
                Loai loai = new Loai();
                loai.MALOAI = Convert.ToInt32(dr["MALOAI"]);
                loai.TENLOAI = dr["TENLOAI"].ToString();
                dsLoai.Add(loai);
            }

        }

        public List<SanPham> LoadSanPhamTheoMaLoai(int MALOAI)
        {
            List<SanPham> sanPhams = new List<SanPham>();

            string sql = "SELECT * FROM SANPHAM WHERE MALOAI = @MALOAI";
            SqlCommand cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@MALOAI", MALOAI);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            foreach (DataRow dr in dt.Rows)
            {
                var sp = new SanPham
                {
                    MASANPHAM = dr["MASANPHAM"].ToString(),
                    TENSP = dr["TENSP"].ToString(),
                    MALOAI = Convert.ToInt32(dr["MALOAI"]),
                    MANSX = dr["MANSX"].ToString(),
                    GIA = float.Parse(dr["GIA"].ToString()),
                    GHICHU = dr["GHICHU"].ToString(),
                    HINH = dr["HINH"].ToString()
                };
                sanPhams.Add(sp);
            }

            return sanPhams;
        }

        public List<SanPham> TimKiemSanPham(string keyword, float? gia)
        {
            List<SanPham> ketQua = new List<SanPham>();

            string sql = "SELECT * FROM SANPHAM WHERE 1=1";

            if (!string.IsNullOrEmpty(keyword))
                sql += " AND TENSP LIKE N'%" + keyword + "%'";

            if (gia.HasValue)
                sql += " AND GIA <= " + gia.Value;

            SqlDataAdapter da = new SqlDataAdapter(sql, con);
            DataTable dt = new DataTable();
            da.Fill(dt);

            foreach (DataRow dr in dt.Rows)
            {
                var sp = new SanPham
                {
                    MASANPHAM = dr["MASANPHAM"].ToString(),
                    TENSP = dr["TENSP"].ToString(),
                    GIA = float.Parse(dr["GIA"].ToString()),
                    HINH = dr["HINH"].ToString(),
                    GHICHU = dr["GHICHU"].ToString()
                };
                ketQua.Add(sp);
            }

            return ketQua;
        }

      

        public List<HoaDon> dsHD = new List<HoaDon>();

        public void ThietLap_DSHD()
        {
            string sql = "SELECT * FROM HOADON";
            SqlDataAdapter da = new SqlDataAdapter(sql, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
          

            foreach (DataRow dr in dt.Rows)
            {
                HoaDon hd = new HoaDon();
                hd.MAHOADON = dr["MAHOADON"].ToString();
                hd.NGAYTAO = Convert.ToDateTime(dr["NGAYTAO"]);
                hd.MAKHACHHANG = dr["MAKHACHHANG"].ToString();
                dsHD.Add(hd);
            }
        }




    }


}
