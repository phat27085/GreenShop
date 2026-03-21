using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using GreenShop.Models;

namespace GreenShop.Controllers
{
    public class QuanLyDonHangController : Controller
    {
        GreenShopDataContext data = new GreenShopDataContext("Data Source=Paht;Initial Catalog=GreenShop;Integrated Security=True;TrustServerCertificate=True");

        private bool IsAdmin() => Session["TaikhoanAdmin"] != null;

        // 1. Danh sách đơn hàng + Tìm kiếm + Lọc trạng thái
        public ActionResult Index(string tuKhoa, int? trangThai)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Admin");

            var lstDonHang = data.DonHangs.AsQueryable();

            // Tìm theo tên khách hàng hoặc mã đơn
            if (!string.IsNullOrEmpty(tuKhoa))
            {
                int maDH;
                if (int.TryParse(tuKhoa, out maDH))
                    lstDonHang = lstDonHang.Where(n => n.MaDonHang == maDH);
                else
                    lstDonHang = lstDonHang.Where(n => n.KhachHang.HoTen.Contains(tuKhoa));
            }

            // Lọc theo trạng thái giao hàng
            // trangThai: 0 = Chưa giao, 1 = Đã giao
            if (trangThai.HasValue)
                lstDonHang = lstDonHang.Where(n => n.TinhTrangGiaoHang == trangThai);

            ViewBag.TuKhoa = tuKhoa;
            ViewBag.TrangThai = trangThai;
            ViewBag.TongDon = lstDonHang.Count();

            return View(lstDonHang.OrderByDescending(n => n.NgayDat).ToList());
        }

        // 2. Chi tiết đơn hàng
        public ActionResult ChiTietDonHang(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Admin");

            var donhang = data.DonHangs.SingleOrDefault(n => n.MaDonHang == id);
            var chitiet = data.ChiTietDonHangs.Where(n => n.MaDonHang == id).ToList();

            ViewBag.DonHang = donhang;
            return View(chitiet);
        }

        // 3. Duyệt đơn hàng
        [HttpGet]
        public ActionResult DuyetDonHang(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Admin");

            var donhang = data.DonHangs.SingleOrDefault(n => n.MaDonHang == id);
            if (donhang != null)
            {
                donhang.DaThanhToan = true;
                donhang.TinhTrangGiaoHang = 1;
                data.SubmitChanges();
            }
            return RedirectToAction("Index");
        }
    }
}