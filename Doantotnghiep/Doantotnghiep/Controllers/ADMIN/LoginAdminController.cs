using Doantotnghiep.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Doantotnghiep.Controllers
{
    public class LoginAdminController : Controller
    {
        // GET: LoginAdmin
        private TACNEntities db = new TACNEntities();
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult CheckLogin(string tk, string mk)
        {
            var ad = db.Admins.FirstOrDefault(b => b.tenTaiKhoan == tk && b.matKhau == mk);
            if (ad != null)
            {
                return RedirectToAction("Index", "TrangChuAdmin");
            }
            ViewBag.Error = "Sai tài khoản hoặc mật khẩu!";
            return View("Index");
        }
    }
}