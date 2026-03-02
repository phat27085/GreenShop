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

        // 1. Xem danh sách đơn hàng (Chưa thanh toán/Chưa giao)
        public ActionResult Index()
        {
            // Sắp xếp đơn hàng mới nhất lên đầu
            var lstDonHang = data.DonHangs.OrderByDescending(n => n.NgayDat).ToList();
            return View(lstDonHang);
        }

        // 2. Xem chi tiết 1 đơn hàng (Mua những cây gì?)
        public ActionResult ChiTietDonHang(int id)
        {
            // Lấy đơn hàng theo mã
            var donhang = data.DonHangs.SingleOrDefault(n => n.MaDonHang == id);

            // Lấy danh sách sản phẩm trong đơn đó
            var chitiet = data.ChiTietDonHangs.Where(n => n.MaDonHang == id).ToList();

            // Để hiển thị thông tin chung đơn hàng ra View, ta dùng ViewBag
            ViewBag.DonHang = donhang;

            return View(chitiet);
        }

        // 3. Duyệt đơn hàng (Xác nhận đã giao/đã thanh toán)
        [HttpGet]
        public ActionResult DuyetDonHang(int id)
        {
            var donhang = data.DonHangs.SingleOrDefault(n => n.MaDonHang == id);
            if (donhang != null)
            {
                // Cập nhật tình trạng
                donhang.DaThanhToan = true;
                donhang.TinhTrangGiaoHang = 1; // 1: Đã giao
                data.SubmitChanges();
            }
            return RedirectToAction("Index");
        }
    }
}