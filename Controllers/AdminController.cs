using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using GreenShop.Models;
using System.IO;

namespace GreenShop.Controllers
{
    public class AdminController : Controller
    {
        GreenShopDataContext data = new GreenShopDataContext("Data Source=Paht;Initial Catalog=GreenShop;Integrated Security=True;TrustServerCertificate=True");

        private bool IsAdmin() => Session["TaikhoanAdmin"] != null;

        // 1. Danh sách sản phẩm + Tìm kiếm
        public ActionResult Index(string tuKhoa, int? maLoai)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Admin");

            ViewBag.MaLoai = new SelectList(
                data.LoaiSanPhams.OrderBy(n => n.TenLoai).ToList(),
                "MaLoai", "TenLoai");

            var dsSP = data.SanPhams.AsQueryable();

            if (!string.IsNullOrEmpty(tuKhoa))
                dsSP = dsSP.Where(n => n.TenSP.Contains(tuKhoa));

            if (maLoai.HasValue)
                dsSP = dsSP.Where(n => n.MaLoai == maLoai);

            ViewBag.TuKhoa = tuKhoa;

            return View(dsSP.OrderByDescending(n => n.MaSP).ToList());
        }

        // 2. Đăng nhập Admin - GET
        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        // 3. Đăng nhập Admin - POST
        [HttpPost]
        public ActionResult Login(FormCollection collection)
        {
            var tendn = collection["username"];
            var matkhau = collection["password"];

            if (String.IsNullOrEmpty(tendn))
                ViewData["Loi1"] = "Phải nhập tên đăng nhập";
            else if (String.IsNullOrEmpty(matkhau))
                ViewData["Loi2"] = "Phải nhập mật khẩu";
            else
            {
                AdminUser ad = data.AdminUsers.SingleOrDefault(n => n.UserAdmin == tendn && n.PassAdmin == matkhau);
                if (ad != null)
                {
                    Session["TaikhoanAdmin"] = ad;
                    return RedirectToAction("Index", "Admin");
                }
                else
                    ViewBag.ThongBao = "Tên đăng nhập hoặc mật khẩu không đúng";
            }
            return View();
        }

        // 4. Đăng xuất Admin
        public ActionResult DangXuat()
        {
            Session.Remove("TaikhoanAdmin");
            return RedirectToAction("Login", "Admin");
        }

        // 5. Thêm mới sản phẩm - GET
        [HttpGet]
        public ActionResult ThemMoiSanPham()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Admin");
            ViewBag.MaLoai = new SelectList(data.LoaiSanPhams.ToList().OrderBy(n => n.TenLoai), "MaLoai", "TenLoai");
            return View();
        }

        // 6. Thêm mới sản phẩm - POST
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult ThemMoiSanPham(SanPham sp, HttpPostedFileBase fileUpload)
        {
            ViewBag.MaLoai = new SelectList(data.LoaiSanPhams.ToList().OrderBy(n => n.TenLoai), "MaLoai", "TenLoai");

            if (fileUpload == null)
            {
                ViewBag.ThongBao = "Vui lòng chọn ảnh bìa";
                return View();
            }

            if (ModelState.IsValid)
            {
                var fileName = Path.GetFileName(fileUpload.FileName);
                var path = Path.Combine(Server.MapPath("~/hinh"), fileName);

                if (System.IO.File.Exists(path))
                    ViewBag.ThongBao = "Hình ảnh đã tồn tại";
                else
                    fileUpload.SaveAs(path);

                sp.AnhBia = fileName;
                sp.NgayCapNhat = DateTime.Now;
                sp.IsDeleted = false;

                data.SanPhams.InsertOnSubmit(sp);
                data.SubmitChanges();
            }
            return RedirectToAction("Index");
        }

        // 7. Sửa sản phẩm - GET
        [HttpGet]
        public ActionResult Sua(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Admin");

            var sp = data.SanPhams.SingleOrDefault(n => n.MaSP == id);
            if (sp == null) return HttpNotFound();

            ViewBag.MaLoai = new SelectList(data.LoaiSanPhams.ToList().OrderBy(n => n.TenLoai), "MaLoai", "TenLoai", sp.MaLoai);
            return View(sp);
        }

        // 8. Sửa sản phẩm - POST
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Sua(SanPham sp, HttpPostedFileBase fileUpload)
        {
            ViewBag.MaLoai = new SelectList(data.LoaiSanPhams.ToList().OrderBy(n => n.TenLoai), "MaLoai", "TenLoai", sp.MaLoai);

            SanPham spInDb = data.SanPhams.SingleOrDefault(n => n.MaSP == sp.MaSP);
            if (spInDb == null) return HttpNotFound();

            if (fileUpload != null && fileUpload.ContentLength > 0)
            {
                var fileName = Path.GetFileName(fileUpload.FileName);
                var path = Path.Combine(Server.MapPath("~/hinh"), fileName);
                if (!System.IO.File.Exists(path))
                    fileUpload.SaveAs(path);
                spInDb.AnhBia = fileName;
            }

            spInDb.TenSP = sp.TenSP;
            spInDb.GiaBan = sp.GiaBan;
            spInDb.MoTa = sp.MoTa;
            spInDb.NgayCapNhat = DateTime.Now;
            spInDb.SoLuongTon = sp.SoLuongTon;
            spInDb.MaLoai = sp.MaLoai;
            data.SubmitChanges();
            return RedirectToAction("Index");
        }

        // 9. Ẩn sản phẩm (xóa mềm) - POST, không chuyển trang xác nhận
        [HttpPost]
        public ActionResult AnSanPham(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Admin");

            var sp = data.SanPhams.SingleOrDefault(n => n.MaSP == id);
            if (sp != null)
            {
                sp.IsDeleted = true;
                data.SubmitChanges();
            }
            return RedirectToAction("Index");
        }

        // 10. Khôi phục sản phẩm đã ẩn
        public ActionResult KhoiPhuc(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Admin");

            var sp = data.SanPhams.SingleOrDefault(n => n.MaSP == id);
            if (sp == null) return HttpNotFound();

            sp.IsDeleted = false;
            data.SubmitChanges();
            return RedirectToAction("Index");
        }

        // 11. Xóa vĩnh viễn khỏi Database
        public ActionResult XoaVinhVien(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Admin");

            var sp = data.SanPhams.SingleOrDefault(n => n.MaSP == id);
            if (sp == null) return HttpNotFound();

            data.SanPhams.DeleteOnSubmit(sp);
            data.SubmitChanges();
            return RedirectToAction("Index");
        }

        // 12. Thống kê
        public ActionResult ThongKe()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Admin");

            ViewBag.TongDoanhThu = data.ChiTietDonHangs.Sum(n => n.SoLuong * n.DonGia) ?? 0;
            ViewBag.TongDonHang = data.DonHangs.Count();
            ViewBag.TongKhachHang = data.KhachHangs.Count();
            ViewBag.TongSanPham = data.SanPhams.Count(n => n.IsDeleted == false);

            var doanhThuTheoThang = data.DonHangs
                .Where(n => n.NgayDat.HasValue)
                .GroupBy(n => new {
                    Thang = n.NgayDat.Value.Month,
                    Nam = n.NgayDat.Value.Year
                })
                .Select(g => new ThongKeThang
                {
                    Thang = g.Key.Thang,
                    Nam = g.Key.Nam,
                    SoDon = g.Count(),
                    DoanhThu = (decimal)(g.SelectMany(dh => dh.ChiTietDonHangs)
                                          .Sum(ct => ct.SoLuong * ct.DonGia) ?? 0)
                })
                .OrderByDescending(n => n.Nam)
                .ThenByDescending(n => n.Thang)
                .Take(6)
                .ToList();

            ViewBag.DoanhThuTheoThang = doanhThuTheoThang;

            return View();
        }
    }
}
