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
    public class NhapTiengAnhController : BaseController
    {
        // GET: NhapTiengAnh
        private TACNEntities db = new TACNEntities();
        public ActionResult TuVungIT(int? idbai, int? soluong)
        {
            if (idbai == null || soluong == null)
            {
                return RedirectToAction("Index", "TuVungIT");
            }

            var tuvung = db.TuVungITs
                .Include(t => t.LoaiTuVung1)
                .Where(m => m.LoaiTuVung == idbai)
                .OrderBy(x => Guid.NewGuid())
                .Take(soluong.Value)
                .ToList();

            ViewBag.sl = soluong;
            return View(tuvung);
        }
        public ActionResult CumTuIT(int? idbai, int? soluong)
        {
            if (idbai == null || soluong == null)
            {
                return RedirectToAction("Index", "CumTuIT");
            }

            var cumtu = db.CumTuITs
                .Include(t => t.LoaiCumTu1)
                .Where(m => m.LoaiCumTu == idbai)
                .OrderBy(x => Guid.NewGuid())
                .Take(soluong.Value)
                .ToList();

            ViewBag.sl = soluong;
            return View(cumtu);
        }
    }
}