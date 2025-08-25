using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Doantotnghiep.Encode;
using Doantotnghiep.Models;

namespace Doantotnghiep.Controllers
{
    public class SignupController : Controller
    {
        private TACNEntities db = new TACNEntities();
        // GET: Signup
        [HttpGet]
        public ActionResult Index()
        {
            var nguoidung = db.NguoiDungs.ToList();
            return View(nguoidung);
        }
        [HttpPost]
        public ActionResult Index(string user,string mail,string pass, string hoten, DateTime date, HttpPostedFileBase image)
        {
            var nguoidung = db.NguoiDungs;
            var fileName = "";
            if (image != null && image.ContentLength > 0)
            {
                fileName = Path.GetFileName(image.FileName);

                var path = Path.Combine(Server.MapPath("~/img/"), fileName);

                image.SaveAs(path);
            }
             encode e = new encode();
            string mk = e.GetHash(pass);
            NguoiDung us = new NguoiDung
            {
                TenDangNhap = user,
                MatKhau = mk,
                Email = mail.ToLower(),
                HoTen = hoten,
                NgaySinh = date,
                NgayDangKy = DateTime.Now,
                AvatarURL = fileName,
                CapDo = 0,
                DiemKinhNghiem = 0
            };
            nguoidung.Add(us);
            db.SaveChanges();
            return RedirectToAction("Index","Login");
        }

        [HttpPost]
        public JsonResult KiemTraTenDangNhap(string tendangnhap)
        {
            bool isExist = db.NguoiDungs.Any(u => u.TenDangNhap == tendangnhap);

            // Trả về kết quả kiểm tra
            return Json(new { isAvailable = !isExist, message = isExist ? "Tên đăng nhập đã tồn tại" : "Tên đăng nhập có sẵn" }, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public JsonResult KiemTraEmail(string email)
        {
            bool isExist = db.NguoiDungs.Any(u => u.Email == email);

            // Trả về kết quả kiểm tra
            return Json(new { isAvailable = !isExist, message = isExist ? "Email đã tồn tại" : "Email có sẵn" }, JsonRequestBehavior.AllowGet);
        }
    }
}