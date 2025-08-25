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
    public class GhiChuController : BaseController
    {
        // GET: GhiChu
        private TACNEntities db = new TACNEntities();
        public ActionResult TuVungIT()
        {
            var tuvung = db.GhiChuTuVungs.Include(m => m.TuVungIT).ToList(); ;
            return View(tuvung);
        }
        public ActionResult CumTuIT()
        {
            var cumtu = db.GhiChuCumTus.Include(m => m.CumTuIT).ToList(); ;
            return View(cumtu);
        }
        public ActionResult CauIT()
        {
            var cau = db.GhiChuCaus.Include(m => m.CauIT).ToList(); ;
            return View(cau);
        }
        [HttpPost]
        public ActionResult XoaGhiChuTuVung(int id)
        {
            var ghiChu = db.GhiChuTuVungs.Find(id);
            if (ghiChu == null)
            {
                return HttpNotFound("Ghi chú không tồn tại.");
            }

            db.GhiChuTuVungs.Remove(ghiChu);
            db.SaveChanges();

            return new HttpStatusCodeResult(HttpStatusCode.OK); // Trả về trạng thái thành công
        }
        [HttpPost]
        public ActionResult XoaGhiChuCumTu(int id)
        {
            var ghiChu = db.GhiChuCumTus.Find(id);
            if (ghiChu == null)
            {
                return HttpNotFound("Ghi chú không tồn tại.");
            }

            db.GhiChuCumTus.Remove(ghiChu);
            db.SaveChanges();

            return new HttpStatusCodeResult(HttpStatusCode.OK); // Trả về trạng thái thành công
        }
        [HttpPost]
        public ActionResult XoaGhiChuCau(int id)
        {
            var ghiChu = db.GhiChuCaus.Find(id);
            if (ghiChu == null)
            {
                return HttpNotFound("Ghi chú không tồn tại.");
            }

            db.GhiChuCaus.Remove(ghiChu);
            db.SaveChanges();

            return new HttpStatusCodeResult(HttpStatusCode.OK); // Trả về trạng thái thành công
        }
    }
}