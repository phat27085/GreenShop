using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using GreenShop.Models;
using System.IO; // Thư viện để xử lý file và ảnh

namespace GreenShop.Controllers
{
    public class AdminController : Controller
    {
        GreenShopDataContext data = new GreenShopDataContext("Data Source=Paht;Initial Catalog=GreenShop;Integrated Security=True;TrustServerCertificate=True");

        // 1. Trang chủ Admin (Danh sách sản phẩm)
        public ActionResult Index()
        {
            // Kiểm tra đăng nhập
            if (Session["TaikhoanAdmin"] == null)
                return RedirectToAction("Login", "Admin");

            // Lấy danh sách sản phẩm, sắp xếp theo ngày mới nhất
            return View(data.SanPhams.OrderByDescending(n => n.MaSP).ToList());
        }

        // 2. Đăng nhập Admin - GET (Hiển thị form)
        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        // 3. Đăng nhập Admin - POST (Xử lý dữ liệu)
        [HttpPost]
        public ActionResult Login(FormCollection collection)
        {
            // Gán các giá trị người dùng nhập liệu cho các biến
            var tendn = collection["username"];
            var matkhau = collection["password"];

            if (String.IsNullOrEmpty(tendn))
            {
                ViewData["Loi1"] = "Phải nhập tên đăng nhập";
            }
            else if (String.IsNullOrEmpty(matkhau))
            {
                ViewData["Loi2"] = "Phải nhập mật khẩu";
            }
            else
            {
                // Gán giá trị cho đối tượng được tạo mới (ad)
                AdminUser ad = data.AdminUsers.SingleOrDefault(n => n.UserAdmin == tendn && n.PassAdmin == matkhau);
                if (ad != null)
                {
                    ViewBag.ThongBao = "Chúc mừng đăng nhập thành công";
                    Session["TaikhoanAdmin"] = ad;
                    return RedirectToAction("Index", "Admin");
                }
                else
                    ViewBag.ThongBao = "Tên đăng nhập hoặc mật khẩu không đúng";
            }
            return View();
        }

        // 4. Thêm mới sản phẩm - GET (Hiển thị form)
        [HttpGet]
        public ActionResult ThemMoiSanPham()
        {
            // Kiểm tra đăng nhập
            if (Session["TaikhoanAdmin"] == null)
                return RedirectToAction("Login", "Admin");

            // Đưa dữ liệu vào DropdownList (Lấy từ bảng LoaiSanPham)
            ViewBag.MaLoai = new SelectList(data.LoaiSanPhams.ToList().OrderBy(n => n.TenLoai), "MaLoai", "TenLoai");
            return View();
        }

        // 5. Thêm mới sản phẩm - POST (Xử lý lưu ảnh và dữ liệu)
        [HttpPost]
        [ValidateInput(false)] // Cho phép nhập nội dung HTML ở phần mô tả
        public ActionResult ThemMoiSanPham(SanPham sp, HttpPostedFileBase fileUpload)
        {
            // Đưa lại dữ liệu vào DropdownList (đề phòng trường hợp lỗi thì vẫn còn list để chọn)
            ViewBag.MaLoai = new SelectList(data.LoaiSanPhams.ToList().OrderBy(n => n.TenLoai), "MaLoai", "TenLoai");

            // Kiểm tra đường dẫn hình ảnh
            if (fileUpload == null)
            {
                ViewBag.ThongBao = "Vui lòng chọn ảnh bìa";
                return View();
            }
            else
            {
                if (ModelState.IsValid) // Nếu dữ liệu đầu vào đúng chuẩn
                {
                    // Lưu tên file
                    var fileName = Path.GetFileName(fileUpload.FileName);
                    // Lưu đường dẫn file về server
                    var path = Path.Combine(Server.MapPath("~/hinh"), fileName);

                    // Kiểm tra hình ảnh đã tồn tại chưa
                    if (System.IO.File.Exists(path))
                    {
                        ViewBag.ThongBao = "Hình ảnh đã tồn tại";
                    }
                    else
                    {
                        fileUpload.SaveAs(path); // Lưu file vào thư mục Images
                    }

                    sp.AnhBia = fileName; // Lưu tên file vào CSDL
                    sp.NgayCapNhat = DateTime.Now; // Tự động lấy ngày giờ hiện tại

                    data.SanPhams.InsertOnSubmit(sp);
                    data.SubmitChanges();
                }
                return RedirectToAction("Index");
            }
        }
        [HttpGet]
        public ActionResult Sua(int id)
        {
            // Kiểm tra đăng nhập
            if (Session["TaikhoanAdmin"] == null)
                return RedirectToAction("Login", "Admin");

            // Lấy sản phẩm cần sửa theo Mã (id)
            var sp = data.SanPhams.SingleOrDefault(n => n.MaSP == id);

            if (sp == null)
            {
                Response.StatusCode = 404;
                return null;
            }

            // Đưa dữ liệu vào DropdownList (để chọn lại loại cây nếu muốn)
            // Tham số thứ 4 là giá trị được chọn sẵn (sp.MaLoai)
            ViewBag.MaLoai = new SelectList(data.LoaiSanPhams.ToList().OrderBy(n => n.TenLoai), "MaLoai", "TenLoai", sp.MaLoai);

            return View(sp);
        }

        // 7. Xử lý cập nhật Sửa (POST)
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult Sua(SanPham sp, HttpPostedFileBase fileUpload)
        {
            ViewBag.MaLoai = new SelectList(data.LoaiSanPhams.ToList().OrderBy(n => n.TenLoai), "MaLoai", "TenLoai", sp.MaLoai);

            // Lấy dữ liệu cũ của sản phẩm đó trong CSDL ra để sửa
            SanPham spInDb = data.SanPhams.SingleOrDefault(n => n.MaSP == sp.MaSP);

            if (spInDb == null) return HttpNotFound();

            // 1. Xử lý logic Hình ảnh
            if (fileUpload == null)
            {
                // Nếu người dùng KHÔNG chọn ảnh mới -> Giữ nguyên tên ảnh cũ
                // (Không làm gì cả, spInDb.AnhBia vẫn là giá trị cũ)
            }
            else
            {
                // Nếu người dùng CÓ chọn ảnh mới
                if (ModelState.IsValid)
                {
                    var fileName = Path.GetFileName(fileUpload.FileName);
                    // Lưu ý: Dùng thư mục ~/hinh/ cho khớp với View bạn đã sửa
                    var path = Path.Combine(Server.MapPath("~/hinh"), fileName);

                    // Kiểm tra và lưu ảnh
                    if (!System.IO.File.Exists(path))
                    {
                        fileUpload.SaveAs(path);
                    }

                    // Cập nhật tên ảnh mới vào CSDL
                    spInDb.AnhBia = fileName;
                }
            }

            // 2. Cập nhật các thông tin khác
            spInDb.TenSP = sp.TenSP;
            spInDb.GiaBan = sp.GiaBan;
            spInDb.MoTa = sp.MoTa;
            spInDb.NgayCapNhat = DateTime.Now;
            spInDb.SoLuongTon = sp.SoLuongTon;
            spInDb.DoKhoChamSoc = sp.DoKhoChamSoc; // Cập nhật mấy trường mới thêm
            spInDb.NhuCauNuoc = sp.NhuCauNuoc;
            spInDb.NhuCauAnhSang = sp.NhuCauAnhSang;
            spInDb.MaLoai = sp.MaLoai;

            // 3. Lưu xuống SQL
            data.SubmitChanges();

            return RedirectToAction("Index");
        }

        // ---------------------------------------------------------
        // PHẦN BỔ SUNG: CHỨC NĂNG XÓA (DELETE)
        // ---------------------------------------------------------

        // 8. Hiển thị trang xác nhận Xóa (GET)
        [HttpGet]
        public ActionResult Xoa(int id)
        {
            // Kiểm tra đăng nhập
            if (Session["TaikhoanAdmin"] == null)
                return RedirectToAction("Login", "Admin");

            // Lấy sản phẩm cần xóa
            var sp = data.SanPhams.SingleOrDefault(n => n.MaSP == id);

            if (sp == null)
            {
                Response.StatusCode = 404;
                return null;
            }
            return View(sp);
        }

        // 9. Xử lý Xóa thật sự (POST)
        [HttpPost, ActionName("Xoa")]
        public ActionResult XacNhanXoa(int id)
        {
            // Lấy sản phẩm cần xóa
            var sp = data.SanPhams.SingleOrDefault(n => n.MaSP == id);

            if (sp == null)
            {
                Response.StatusCode = 404;
                return null;
            }

            // Xóa khỏi Database
            data.SanPhams.DeleteOnSubmit(sp);
            data.SubmitChanges();

            return RedirectToAction("Index");
        }
    }
}