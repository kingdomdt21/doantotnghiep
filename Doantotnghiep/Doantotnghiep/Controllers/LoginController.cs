using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Doantotnghiep.Encode;
using Doantotnghiep.Models;

namespace Doantotnghiep.Controllers
{
    public class LoginController : Controller
    {
        // GET: Login
        private TACNEntities db = new TACNEntities();
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Index(string username, string password)
        {
            encode e = new encode();
            string pass = e.GetHash(password);
            var tim = db.NguoiDungs.FirstOrDefault(m => m.TenDangNhap == username && m.MatKhau == pass);
            if (tim != null)
            {
                Session["User"] = tim;
                return RedirectToAction("Index","Trangchu");
            }
            ViewBag.error = "Sai tài khoản hoặc mật khẩu";
            return View();
        }
        public ActionResult ChinhSachBaoMat()
        {
            return View();
        }
        public ActionResult ChinhSachTrangWeb()
        {
            return View();
        }
        public ActionResult Dangxuat()
        {
            var user = Session["User"] as NguoiDung;
            if (user != null)
            {
                db.SaveChanges();
            }

            // Xóa session
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Index");
        }
    }
}