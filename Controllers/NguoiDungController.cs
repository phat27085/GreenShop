using System;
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

        // 1. Trang chủ Controller này (không dùng, redirect về trang chủ)
        public ActionResult Index()
        {
            return RedirectToAction("Index", "GreenShop");
        }

        // 2. ĐĂNG KÝ (GET - Hiển thị form)
        [HttpGet]
        public ActionResult DangKy()
        {
            return View();
        }

        // 3. ĐĂNG KÝ (POST - Xử lý dữ liệu)
        [HttpPost]
        public ActionResult DangKy(FormCollection collection, KhachHang kh)
        {
            // Gán các giá trị
            var hoten = collection["HoTenKH"];
            var tendn = collection["TaiKhoan"];  
            var matkhau = collection["MatKhau"];
            var matkhaunhaplai = collection["MatKhauNhapLai"];
            var email = collection["Email"];
            var diachi = collection["DiaChi"];
            var dienthoai = collection["DienThoai"];
            // Date format: yyyy-MM-dd
            var ngaysinh = String.Format("{0:MM/dd/yyyy}", collection["NgaySinh"]);

            // Validate dữ liệu (Kiểm tra rỗng)
            if (String.IsNullOrEmpty(hoten)) { ViewData["Loi1"] = "Họ tên khách hàng không được để trống"; }
            else if (String.IsNullOrEmpty(tendn)) { ViewData["Loi2"] = "Phải nhập tên đăng nhập"; }
            else if (String.IsNullOrEmpty(matkhau)) { ViewData["Loi3"] = "Phải nhập mật khẩu"; }
            else if (String.IsNullOrEmpty(matkhaunhaplai)) { ViewData["Loi4"] = "Phải nhập lại mật khẩu"; }
            else if (String.IsNullOrEmpty(email)) { ViewData["Loi5"] = "Email không được bỏ trống"; }
            else if (String.IsNullOrEmpty(dienthoai)) { ViewData["Loi6"] = "Phải nhập điện thoại"; }
            else
            {
                // Gán giá trị vào đối tượng kh
                kh.HoTen = hoten;
                kh.TaiKhoan = tendn;
                kh.MatKhau = matkhau; // Nên mã hóa password nếu có thể
                kh.Email = email;
                kh.DiaChi = diachi;
                kh.DienThoai = dienthoai;
                kh.NgaySinh = DateTime.Parse(ngaysinh);

                // Lưu xuống DB
                data.KhachHangs.InsertOnSubmit(kh);
                data.SubmitChanges();
                return RedirectToAction("DangNhap");
            }
            return View(); // Nếu lỗi thì trả về form đăng ký
        }

        // 4. ĐĂNG NHẬP (GET)
        [HttpGet]
        public ActionResult DangNhap()
        {
            return View();
        }

        // 5. ĐĂNG NHẬP (POST)
        [HttpPost]
        public ActionResult DangNhap(FormCollection collection)
        {
            var tendn = collection["TaiKhoan"];
            var matkhau = collection["MatKhau"];

            if (String.IsNullOrEmpty(tendn)) { ViewData["Loi1"] = "Phải nhập tên đăng nhập"; }
            else if (String.IsNullOrEmpty(matkhau)) { ViewData["Loi2"] = "Phải nhập mật khẩu"; }
            else
            {
                // Tìm khách hàng trong DB
                KhachHang kh = data.KhachHangs.SingleOrDefault(n => n.TaiKhoan == tendn && n.MatKhau == matkhau);
                if (kh != null)
                {
                    // Thông báo thành công và lưu Session
                    // ViewBag.ThongBao = "Chúc mừng đăng nhập thành công";
                    Session["TaiKhoan"] = kh;
                    return RedirectToAction("Index", "GreenShop"); // Về trang chủ
                }
                else
                    ViewBag.ThongBao = "Tên đăng nhập hoặc mật khẩu không đúng";
            }
            return View();
        }

        // 6. ĐĂNG XUẤT
        public ActionResult DangXuat()
        {
            Session["TaiKhoan"] = null;
            return RedirectToAction("Index", "GreenShop");
        }
        // 7. LỊCH SỬ ĐƠN HÀNG
        public ActionResult LichSuDonHang()
        {
            // Kiểm tra đăng nhập
            if (Session["TaiKhoan"] == null)
            {
                return RedirectToAction("DangNhap", "NguoiDung");
            }

            // Lấy thông tin khách hàng từ Session
            KhachHang kh = (KhachHang)Session["TaiKhoan"];

            // Truy vấn danh sách đơn hàng của khách hàng này (sắp xếp mới nhất lên đầu)
            var lichsu = data.DonHangs.Where(n => n.MaKH == kh.MaKH).OrderByDescending(n => n.NgayDat).ToList();

            return View(lichsu);
        }

        // 8. CHI TIẾT ĐƠN HÀNG ĐÃ ĐẶT
        public ActionResult ChiTietDonHangDaDat(int id)
        {
            if (Session["TaiKhoan"] == null) return RedirectToAction("DangNhap", "NguoiDung");

            // Lấy danh sách chi tiết đơn hàng
            var chiTiet = data.ChiTietDonHangs.Where(n => n.MaDonHang == id).ToList();

            // THÊM DÒNG NÀY: Tính tổng tiền của đơn hàng
            ViewBag.Tongtien = chiTiet.Sum(n => n.SoLuong * n.DonGia);

            ViewBag.DonHang = data.DonHangs.SingleOrDefault(n => n.MaDonHang == id);
            return View(chiTiet);
        }
    }
}