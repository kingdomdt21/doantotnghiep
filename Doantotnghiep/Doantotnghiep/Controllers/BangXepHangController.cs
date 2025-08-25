using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Doantotnghiep.Controllers.Base;
using Doantotnghiep.Models;

namespace Doantotnghiep.Controllers
{
    public class BangXepHangController : BaseController
    {
        // GET: BangXepHang
        private TACNEntities db = new TACNEntities();
        public ActionResult Index()
        {
            var list = db.NguoiDungs.OrderByDescending(m => m.DiemKinhNghiem);
            return View(list.ToList());
        }
    }
}