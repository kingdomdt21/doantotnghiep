using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Doantotnghiep.Models;

namespace Doantotnghiep.Controllers
{
    public class ChonTiengVietController : Controller
    {
        private TACNEntities db = new TACNEntities();
        // GET: ChonTiengAnh
        public ActionResult TuVungIT(int? idbai, int? soluong)
        {
            if (idbai == null || soluong == null)
            {
                return RedirectToAction("Index", "TuVungIT");
            }
            var tuvung = db.TuVungITs.Include(t => t.LoaiTuVung1).Where(m => m.LoaiTuVung == idbai).ToList();
            ViewBag.sl = soluong;
            return View(tuvung);
        }
        public ActionResult CumTuIT(int? idbai, int? soluong)
        {
            if (idbai == null || soluong == null)
            {
                return RedirectToAction("Index", "CumTuIT");
            }
            var tuvung = db.CumTuITs.Include(t => t.LoaiCumTu1).Where(m => m.LoaiCumTu == idbai).ToList();
            ViewBag.sl = soluong;
            return View(tuvung);
        }
        public ActionResult CauIT(int? idbai, int? soluong)
        {
            if (idbai == null || soluong == null)
            {
                return RedirectToAction("Index", "CauIT");
            }
            var tuvung = db.CauITs.Include(t => t.LoaiCau1).Where(m => m.LoaiCau == idbai).ToList();
            ViewBag.sl = soluong;
            return View(tuvung);
        }
    }
}