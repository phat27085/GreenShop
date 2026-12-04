﻿using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using GreenShop.Models;

namespace GreenShop.Controllers
{
    public class NguoiDungController : Controller
    {
        GreenShopDataContext data = new GreenShopDataContext("Data Source=Paht;Initial Catalog=GreenShop;Integrated Security=True;TrustServerCertificate=True");

        public ActionResult Index()
        {
            return RedirectToAction("Index", "GreenShop");
        }

        [HttpGet]
        public ActionResult DangKy()
        {
            return View();
        }

        [HttpPost]
        public ActionResult DangKy(FormCollection collection, KhachHang kh)
        {
            var hoten = collection["HoTenKH"];
            var tendn = collection["TaiKhoan"];  
            var matkhau = collection["MatKhau"];
            var matkhaunhaplai = collection["MatKhauNhapLai"];
            var email = collection["Email"];
            var diachi = collection["DiaChi"];
            var dienthoai = collection["DienThoai"];
            var ngaysinh = String.Format("{0:MM/dd/yyyy}", collection["NgaySinh"]);

            if (String.IsNullOrEmpty(hoten)) { ViewData["Loi1"] = "Họ tên khách hàng không được để trống"; }
            else if (String.IsNullOrEmpty(tendn)) { ViewData["Loi2"] = "Phải nhập tên đăng nhập"; }
            else if (String.IsNullOrEmpty(matkhau)) { ViewData["Loi3"] = "Phải nhập mật khẩu"; }
            else if (String.IsNullOrEmpty(matkhaunhaplai)) { ViewData["Loi4"] = "Phải nhập lại mật khẩu"; }
            else if (String.IsNullOrEmpty(email)) { ViewData["Loi5"] = "Email không được bỏ trống"; }
            else if (String.IsNullOrEmpty(dienthoai)) { ViewData["Loi6"] = "Phải nhập điện thoại"; }
            else
            {
                kh.HoTen = hoten;
                kh.TaiKhoan = tendn;
                kh.MatKhau = matkhau;
                kh.Email = email;
                kh.DiaChi = diachi;
                kh.DienThoai = dienthoai;
                kh.NgaySinh = DateTime.Parse(ngaysinh);

                data.KhachHangs.InsertOnSubmit(kh);
                data.SubmitChanges();
                return RedirectToAction("DangNhap");
            }
            return View();
        }

        [HttpGet]
        public ActionResult DangNhap()
        {
            return View();
        }

        [HttpPost]
        public ActionResult DangNhap(FormCollection collection)
        {
            var tendn = collection["TaiKhoan"];
            var matkhau = collection["MatKhau"];

            if (String.IsNullOrEmpty(tendn)) { ViewData["Loi1"] = "Phải nhập tên đăng nhập"; }
            else if (String.IsNullOrEmpty(matkhau)) { ViewData["Loi2"] = "Phải nhập mật khẩu"; }
            else
            {
                KhachHang kh = data.KhachHangs.SingleOrDefault(n => n.TaiKhoan == tendn && n.MatKhau == matkhau);
                if (kh != null)
                {
                    Session["TaiKhoan"] = kh;
                    return RedirectToAction("Index", "GreenShop");
                }
                else
                    ViewBag.ThongBao = "Tên đăng nhập hoặc mật khẩu không đúng";
            }
            return View();
        }

        public ActionResult DangXuat()
        {
            Session["TaiKhoan"] = null;
            return RedirectToAction("Index", "GreenShop");
        }

        public ActionResult LichSuDonHang()
        {
            if (Session["TaiKhoan"] == null)
            {
                return RedirectToAction("DangNhap", "NguoiDung");
            }

            KhachHang kh = (KhachHang)Session["TaiKhoan"];
            var lichsu = data.DonHangs.Where(n => n.MaKH == kh.MaKH).OrderByDescending(n => n.NgayDat).ToList();

            return View(lichsu);
        }

        public ActionResult ChiTietDonHangDaDat(int id)
        {
            if (Session["TaiKhoan"] == null) return RedirectToAction("DangNhap", "NguoiDung");

            var chiTiet = data.ChiTietDonHangs.Where(n => n.MaDonHang == id).ToList();
            ViewBag.Tongtien = chiTiet.Sum(n => n.SoLuong * n.DonGia);

            ViewBag.DonHang = data.DonHangs.SingleOrDefault(n => n.MaDonHang == id);
            return View(chiTiet);
        }
    }
}