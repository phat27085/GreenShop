using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace GreenShop.Models
{
    public class GioHang
    {
        // Tạo đối tượng data để lấy thông tin từ CSDL
        GreenShopDataContext data = new GreenShopDataContext("Data Source=Paht;Initial Catalog=GreenShop;Integrated Security=True;TrustServerCertificate=True");

        public int iMaSP { get; set; }
        public string sTenSP { get; set; }
        public string sAnhBia { get; set; }
        public Double dDonGia { get; set; }
        public int iSoLuong { get; set; }
        public Double dThanhTien
        {
            get { return iSoLuong * dDonGia; }
        }

        // Hàm tạo cho Giỏ hàng (Constructor)
        public GioHang(int MaSP)
        {
            iMaSP = MaSP;
            SanPham sp = data.SanPhams.Single(n => n.MaSP == iMaSP);
            sTenSP = sp.TenSP;
            sAnhBia = sp.AnhBia;
            dDonGia = double.Parse(sp.GiaBan.ToString());
            iSoLuong = 1; // Mặc định mua là 1
        }
    }
}