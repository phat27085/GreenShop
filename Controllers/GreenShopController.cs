using GreenShop.Models;
using System; // Thêm cái này để dùng String.IsNullOrEmpty
using System.Linq;
using System.Collections.Generic;
using System.Web.Mvc;

public class GreenShopController : Controller
{
    // Lưu ý: Nếu tên máy bạn là Phat thì sửa Paht thành Phat nhé
    GreenShopDataContext data = new GreenShopDataContext("Data Source=Paht;Initial Catalog=GreenShop;Integrated Security=True;TrustServerCertificate=True");

    // Action Index nhận 2 tham số:
    // 1. searchString: Từ khóa tìm kiếm nhập từ khung search
    // 2. MaLoai: ID loại cây khi bấm vào danh mục
    public ActionResult Index(string searchString, int? MaLoai)
    {
        // 1. Tạo câu truy vấn cơ sở: Lấy tất cả sản phẩm
        var sanphams = from p in data.SanPhams select p;

        // 2. Nếu có từ khóa tìm kiếm (người dùng có nhập vào ô tìm kiếm)
        if (!String.IsNullOrEmpty(searchString))
        {
            // Lọc theo tên sản phẩm chứa từ khóa
            sanphams = sanphams.Where(s => s.TenSP.Contains(searchString));
        }

        // 3. Nếu có chọn loại sản phẩm (người dùng bấm vào danh mục bên cạnh)
        if (MaLoai != null)
        {
            // Lọc theo mã loại
            sanphams = sanphams.Where(s => s.MaLoai == MaLoai);
        }

        // 4. Sắp xếp giảm dần theo ngày cập nhật (Mới nhất lên đầu)
        var ketqua = sanphams.OrderByDescending(a => a.NgayCapNhat).ToList();

        // 5. Gửi thêm Danh sách Loại sản phẩm sang View để làm Menu bên trái (nếu cần)
        ViewBag.CacLoai = data.LoaiSanPhams.ToList();

        return View(ketqua);
    }

    // Trang chi tiết sản phẩm (Giữ nguyên)
    public ActionResult ChiTiet(int id)
    {
        var sp = data.SanPhams.SingleOrDefault(n => n.MaSP == id);
        if (sp == null)
        {
            return HttpNotFound();
        }
        return View(sp);
    }
}