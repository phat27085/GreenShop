using System.Linq;
using System.Web.Mvc;
using GreenShop.Models;

namespace GreenShop.Controllers
{
    public class KhachHangController : Controller
    {
        GreenShopDataContext data = new GreenShopDataContext(
            "Data Source=Paht;Initial Catalog=GreenShop;Integrated Security=True;TrustServerCertificate=True");

        private bool IsAdmin() => Session["TaikhoanAdmin"] != null;

        // Danh sách khách hàng + tìm kiếm
        public ActionResult Index(string tuKhoa)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Admin");

            var dsKH = data.KhachHangs.AsQueryable();

            if (!string.IsNullOrEmpty(tuKhoa))
                dsKH = dsKH.Where(n => n.HoTen.Contains(tuKhoa)
                                    || n.TaiKhoan.Contains(tuKhoa)
                                    || n.DienThoai.Contains(tuKhoa));

            ViewBag.TuKhoa = tuKhoa;
            return View(dsKH.OrderByDescending(n => n.MaKH).ToList());
        }
    }
}