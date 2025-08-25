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
    public class DaHocController : BaseController
    {
        // GET: DaHoc
        private TACNEntities db = new TACNEntities();
        public ActionResult TuVungIT()
        {
            var tuvung = db.LichSuHocTuVungs.Include(m=>m.TuVungIT).ToList();
            return View(tuvung);
        }
        public ActionResult CumTuIT()
        {

            var cumtu = db.LichSuHocCumTus.Include(m => m.CumTuIT).ToList();
            return View(cumtu);
        }
        public ActionResult CauIT(int? idbai, int? soluong)
        {
            var cau = db.LichSuHocCaus.Include(m => m.CauIT).ToList();
            return View(cau);
        }
    }
}