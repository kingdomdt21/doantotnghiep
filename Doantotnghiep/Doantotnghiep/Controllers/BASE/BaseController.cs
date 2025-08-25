using Doantotnghiep.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Doantotnghiep.Controllers.Base
{
    public class BaseController : Controller
    {
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var user = Session["User"] as NguoiDung;
            ViewBag.khach = user != null ? user.HoTen : "Khách";
            ViewBag.avt = user != null ? user.AvatarURL : "nguoi.jpg";
            ViewBag.id = user != null ? user.ID : 0;
            ViewBag.exp = user != null ? user.DiemKinhNghiem : 0;
            ViewBag.level = user != null ? user.CapDo : 0;
            base.OnActionExecuting(filterContext);
        }
    }
}