using GreenShop.Models;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Web.Mvc;

public class GreenShopController : Controller
{
    GreenShopDataContext data = new GreenShopDataContext("Data Source=Paht;Initial Catalog=GreenShop;Integrated Security=True;TrustServerCertificate=True");

    public ActionResult Index(string searchString, int? MaLoai)
    {
        var sanphams = from p in data.SanPhams
                       where p.IsDeleted == false || p.IsDeleted == null
                       select p;

        if (!String.IsNullOrEmpty(searchString))
            sanphams = sanphams.Where(s => s.TenSP.Contains(searchString));

        if (MaLoai != null)
            sanphams = sanphams.Where(s => s.MaLoai == MaLoai);

        var ketqua = sanphams.OrderByDescending(a => a.NgayCapNhat).Take(8).ToList();
        ViewBag.CacLoai = data.LoaiSanPhams.ToList();
        return View(ketqua);
    }

    public ActionResult ChiTiet(int id)
    {
        var sp = data.SanPhams.SingleOrDefault(n => n.MaSP == id && (n.IsDeleted == false || n.IsDeleted == null));
        if (sp == null) return HttpNotFound();
        return View(sp);
    }

    public ActionResult SanPham(string tuKhoa, int? maLoai, int trang = 1, string sapXep = "moi")
    {
        int soSPMoiTrang = 8;

        ViewBag.MaLoai = new SelectList(
            data.LoaiSanPhams.OrderBy(n => n.TenLoai).Take(8).ToList(),
            "MaLoai", "TenLoai");

        var dsSP = data.SanPhams
            .Where(n => n.IsDeleted == false || n.IsDeleted == null)
            .AsQueryable();

        if (!string.IsNullOrEmpty(tuKhoa))
            dsSP = dsSP.Where(n => n.TenSP.Contains(tuKhoa));

        if (maLoai.HasValue)
            dsSP = dsSP.Where(n => n.MaLoai == maLoai);

        // ✅ SẮP XẾP
        switch (sapXep)
        {
            case "gia-tang":
                dsSP = dsSP.OrderBy(n => n.GiaBan);
                break;
            case "gia-giam":
                dsSP = dsSP.OrderByDescending(n => n.GiaBan);
                break;
            default: // "moi"
                dsSP = dsSP.OrderByDescending(n => n.NgayCapNhat);
                break;
        }

        int tongSP = dsSP.Count();
        int tongTrang = (int)Math.Ceiling((double)tongSP / soSPMoiTrang);

        var spTheoTrang = dsSP
            .Skip((trang - 1) * soSPMoiTrang)
            .Take(soSPMoiTrang)
            .ToList();

        ViewBag.TuKhoa = tuKhoa;
        ViewBag.MaLoaiDaChon = maLoai;
        ViewBag.TrangHienTai = trang;
        ViewBag.TongTrang = tongTrang;
        ViewBag.TongSP = tongSP;
        ViewBag.SapXep = sapXep;

        return View(spTheoTrang);
    }
}