using System;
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

        // 1. Lấy giỏ hàng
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

        // 2. Thêm hàng vào giỏ
        // Sửa hàm ThemGioHang để nhận thêm tham số 'f' (FormCollection)
        public ActionResult ThemGioHang(int iMaSP, string strURL, FormCollection f)
        {
            // Lấy giỏ hàng hiện tại
            List<GioHang> lstGiohang = Laygiohang();

            // Kiểm tra sản phẩm này đã có trong giỏ hàng chưa
            GioHang sanpham = lstGiohang.Find(n => n.iMaSP == iMaSP);

            // Lấy số lượng từ input (nếu không có thì mặc định là 1)
            int soLuongMua = 1;
            if (f["txtSoluong"] != null)
            {
                soLuongMua = int.Parse(f["txtSoluong"]);
            }

            if (sanpham == null)
            {
                sanpham = new GioHang(iMaSP);
                sanpham.iSoLuong = soLuongMua; // Gán số lượng người dùng đã chọn
                lstGiohang.Add(sanpham);
            }
            else
            {
                sanpham.iSoLuong += soLuongMua; // Nếu có rồi thì cộng thêm số lượng mới vào
            }

            return Redirect(strURL);
        }

        // 3. Tính tổng số lượng
        private int TongSoLuong()
        {
            int iTongSoLuong = 0;
            List<GioHang> lstGiohang = Session["GioHang"] as List<GioHang>;
            if (lstGiohang != null)
                iTongSoLuong = lstGiohang.Sum(n => n.iSoLuong);
            return iTongSoLuong;
        }

        // 4. Tính tổng tiền
        private double TongTien()
        {
            double iTongTien = 0;
            List<GioHang> lstGiohang = Session["GioHang"] as List<GioHang>;
            if (lstGiohang != null)
                iTongTien = lstGiohang.Sum(n => n.dThanhTien);
            return iTongTien;
        }

        // 5. Trang Giỏ hàng
        public ActionResult GioHang()
        {
            List<GioHang> lstGiohang = Laygiohang();
            ViewBag.Tongsoluong = TongSoLuong();
            ViewBag.Tongtien = TongTien();
            return View(lstGiohang);
        }

        // 6. Xóa giỏ hàng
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

        // 7. Cập nhật giỏ hàng
        public ActionResult CapnhatGiohang(int iMaSP, FormCollection f)
        {
            List<GioHang> lstGiohang = Laygiohang();
            GioHang sanpham = lstGiohang.SingleOrDefault(n => n.iMaSP == iMaSP);
            if (sanpham != null)
            {
                int soLuongMoi = int.Parse(f["txtSoluong"].ToString());

                // ✅ Không cho cập nhật vượt quá tồn kho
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

        // 8. Đặt hàng - GET
        [HttpGet]
        public ActionResult DatHang()
        {
            if (Session["TaiKhoan"] == null) return RedirectToAction("DangNhap", "NguoiDung");

            List<GioHang> lstGiohang = Session["GioHang"] as List<GioHang>;
            if (lstGiohang == null || lstGiohang.Count == 0) return RedirectToAction("Index", "GreenShop");

            return View(lstGiohang);
        }

        // 9. Đặt hàng - POST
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

                // ✅ Trừ tồn kho khi đặt hàng thành công
                SanPham sp = data.SanPhams.SingleOrDefault(n => n.MaSP == item.iMaSP);
                if (sp != null && sp.SoLuongTon >= item.iSoLuong)
                    sp.SoLuongTon -= item.iSoLuong;
            }
            data.SubmitChanges();

            Session["GioHang"] = null;
            TempData["MaDonHang"] = ddh.MaDonHang; // ✅ Truyền mã đơn sang trang xác nhận
            return RedirectToAction("XacNhanDonHang", "GioHang");
        }

        // 10. Xác nhận đơn hàng
        public ActionResult XacNhanDonHang()
        {
            return View();
        }
    }
}