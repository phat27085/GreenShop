﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using GreenShop.Models;

namespace GreenShop.Controllers
{
    public class GioHangController : Controller
    {
        GreenShopDataContext data = new GreenShopDataContext("Data Source=Paht;Initial Catalog=GreenShop;Integrated Security=True;TrustServerCertificate=True");

        public List<GioHang> Laygiohang()
        {
            List<GioHang> lstGiohang = Session["GioHang"] as List<GioHang>;
            if (lstGiohang == null)
            {
                lstGiohang = new List<GioHang>();
                Session["GioHang"] = lstGiohang;
            }
            return lstGiohang;
        }

        public ActionResult ThemGioHang(int iMaSP, string strURL, FormCollection f)
        {
            List<GioHang> lstGiohang = Laygiohang();
            GioHang sanpham = lstGiohang.Find(n => n.iMaSP == iMaSP);

            int soLuongMua = 1;
            if (f["txtSoluong"] != null)
            {
                soLuongMua = int.Parse(f["txtSoluong"]);
            }

            if (sanpham == null)
            {
                sanpham = new GioHang(iMaSP);
                sanpham.iSoLuong = soLuongMua;
                lstGiohang.Add(sanpham);
            }
            else
            {
                sanpham.iSoLuong += soLuongMua;
            }

            return Redirect(strURL);
        }

        private int TongSoLuong()
        {
            int iTongSoLuong = 0;
            List<GioHang> lstGiohang = Session["GioHang"] as List<GioHang>;
            if (lstGiohang != null)
                iTongSoLuong = lstGiohang.Sum(n => n.iSoLuong);
            return iTongSoLuong;
        }

        private double TongTien()
        {
            double iTongTien = 0;
            List<GioHang> lstGiohang = Session["GioHang"] as List<GioHang>;
            if (lstGiohang != null)
                iTongTien = lstGiohang.Sum(n => n.dThanhTien);
            return iTongTien;
        }

        public ActionResult GioHang()
        {
            List<GioHang> lstGiohang = Laygiohang();
            ViewBag.Tongsoluong = TongSoLuong();
            ViewBag.Tongtien = TongTien();
            return View(lstGiohang);
        }

        public ActionResult XoaGioHang(int iMaSP)
        {
            List<GioHang> lstGiohang = Laygiohang();
            GioHang sanpham = lstGiohang.SingleOrDefault(n => n.iMaSP == iMaSP);
            if (sanpham != null)
                lstGiohang.RemoveAll(n => n.iMaSP == iMaSP);
            if (lstGiohang.Count == 0)
                return RedirectToAction("Index", "GreenShop");
            return RedirectToAction("GioHang");
        }

        public ActionResult CapnhatGiohang(int iMaSP, FormCollection f)
        {
            List<GioHang> lstGiohang = Laygiohang();
            GioHang sanpham = lstGiohang.SingleOrDefault(n => n.iMaSP == iMaSP);
            if (sanpham != null)
            {
                int soLuongMoi = int.Parse(f["txtSoluong"].ToString());

                // Không cho cập nhật vượt quá tồn kho
                SanPham sp = data.SanPhams.SingleOrDefault(n => n.MaSP == iMaSP);
                if (sp != null && soLuongMoi > sp.SoLuongTon)
                {
                    TempData["ThongBao"] = "Chỉ còn " + sp.SoLuongTon + " sản phẩm trong kho!";
                    sanpham.iSoLuong = sp.SoLuongTon.Value;
                }
                else
                {
                    sanpham.iSoLuong = soLuongMoi;
                }
            }
            return RedirectToAction("GioHang");
        }

        [HttpGet]
        public ActionResult DatHang()
        {
            if (Session["TaiKhoan"] == null) return RedirectToAction("DangNhap", "NguoiDung");

            List<GioHang> lstGiohang = Session["GioHang"] as List<GioHang>;
            if (lstGiohang == null || lstGiohang.Count == 0) return RedirectToAction("Index", "GreenShop");

            return View(lstGiohang);
        }

        [HttpPost]
        public ActionResult DatHang(FormCollection collection)
        {
            DonHang ddh = new DonHang();
            KhachHang kh = (KhachHang)Session["TaiKhoan"];
            List<GioHang> gh = Laygiohang();

            ddh.MaKH = kh.MaKH;
            ddh.NgayDat = DateTime.Now;
            ddh.TinhTrangGiaoHang = 0;
            ddh.DaThanhToan = false;

            data.DonHangs.InsertOnSubmit(ddh);
            data.SubmitChanges();

            foreach (var item in gh)
            {
                ChiTietDonHang ctdh = new ChiTietDonHang();
                ctdh.MaDonHang = ddh.MaDonHang;
                ctdh.MaSP = item.iMaSP;
                ctdh.SoLuong = item.iSoLuong;
                ctdh.DonGia = (decimal)item.dDonGia;
                data.ChiTietDonHangs.InsertOnSubmit(ctdh);

                // Trừ tồn kho khi đặt hàng thành công
                SanPham sp = data.SanPhams.SingleOrDefault(n => n.MaSP == item.iMaSP);
                if (sp != null && sp.SoLuongTon >= item.iSoLuong)
                    sp.SoLuongTon -= item.iSoLuong;
            }
            data.SubmitChanges();

            Session["GioHang"] = null;
            TempData["MaDonHang"] = ddh.MaDonHang;
            return RedirectToAction("XacNhanDonHang", "GioHang");
        }

        public ActionResult XacNhanDonHang()
        {
            return View();
        }
    }
}