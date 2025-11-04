using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using LTW09_01.Models;

namespace LTW09_01.Controllers
{
    public class HomeController : Controller
    {
        //
        // GET: /Home/
        QuanLyBanSachEntities data = new QuanLyBanSachEntities();
        public ActionResult Index()
        {
            List<Sach> dsS = data.Saches.Take(20).ToList();
            return View(dsS);
        }
        public ActionResult DSMenu_ChuDe()
        {
            List<ChuDe> dsCD = data.ChuDes.ToList();
            return View(dsCD);//model
        }

        //DSMenu_NXB
        public ActionResult DSMenu_NXB()
        {
            List<NhaXuatBan> dsNXB = data.NhaXuatBans.ToList();
            return View(dsNXB);//model
        }
        public ActionResult ChiTietSach(int id)
        {
            Sach s = data.Saches.FirstOrDefault(item => item.MaSach == id);

            //lay ds cac tac gia
            List<ThamGia> dsThamGia = data.ThamGias.Where(item => item.MaSach == id).ToList();
            ViewBag.tg = dsThamGia;
            List<Sach> dsCungNXB = data.Saches
                                   .Where(item => item.MaNXB == s.MaNXB && item.MaSach != id)
                                   .Take(5)
                                   .ToList();
            ViewBag.SachCungNXB = dsCungNXB;
            return View(s);//model
        }
        public ActionResult SachTheoChuDe(int id)
        {
            
            ChuDe cd = data.ChuDes.FirstOrDefault(c => c.MaChuDe == id);
            ViewBag.TenChuDe = cd != null ? cd.TenChuDe : "khong xac dinh";

           
            List<Sach> dsSach = data.Saches
                                    .Where(s => s.MaChuDe == id)
                                    .ToList();

            return View(dsSach);
        }

        public ActionResult DangKy()
        {
            return View();
        }
        public ActionResult DangNhap()
        {
            return View();
        }
        public ActionResult Search()
        {
            ViewBag.MaChuDe = new SelectList(data.ChuDes.ToList(), "MaChuDe", "TenChuDe");
            return View();
        }

        [HttpPost]
        public ActionResult XLSearch(string txtTuKhoa, int MaChuDe)
        {
            List<Sach> dss = data.Saches.Where(item => item.TenSach.Contains(txtTuKhoa) && item.MaChuDe == MaChuDe).ToList();
            return View("Index", dss);
        }

    }
}
