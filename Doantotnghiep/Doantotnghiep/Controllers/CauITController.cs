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
    public class CauITController : BaseController
    {
        private TACNEntities db = new TACNEntities();
        // GET: CumTuIT
        public ActionResult Index()
        {
            var list = db.LoaiCaus;
            return View(list.ToList());
        }
        [HttpPost]
        public ActionResult batdauhoc(int idbai, int soluong, int hinhThuc)
        {
            if (hinhThuc == 1)
            {
                return RedirectToAction("CauIT", "ChonTiengAnh", new { idbai = idbai, soluong = soluong });
            }
            else if(hinhThuc == 2)
            {
                return RedirectToAction("CauIT", "ChonTiengViet", new { idbai = idbai, soluong = soluong });
            }    
            return RedirectToAction("Index");
        }
        [HttpPost]
        public ActionResult LuuDaHoc(List<int> daHocIds)
        {
            var user = Session["User"] as NguoiDung;
            if (user == null) return RedirectToAction("Index", "Login");

            foreach (var id in daHocIds)
            {
                var daTonTai = db.LichSuHocCaus.Any(x => x.CauID == id && x.NguoiDungID == user.ID);
                if (!daTonTai)
                {
                    db.LichSuHocCaus.Add(new LichSuHocCau
                    {
                        CauID = id,
                        NguoiDungID = user.ID,
                        ThoiGianHoc = DateTime.Now
                    });
                }
            }

            db.SaveChanges();
            return RedirectToAction("CauIT", "DaHoc");
        }
        [HttpPost]
        public ActionResult Note(int questionindex, string content)
        {
            var user = Session["User"] as NguoiDung;
            if (user == null)
            {
                if (user == null)
                {
                    return Json(new { success = false, message = "Bạn chưa đăng nhập. Vui lòng đăng nhập để thực hiện thao tác này." });
                }
            }

            db.GhiChuCaus.Add(new GhiChuCau
            {
                CauID = questionindex,
                NguoiDungID = user.ID,
                GhiChu = content
            });


            db.SaveChanges();
            return new HttpStatusCodeResult(200, "Ghi chú đã được lưu thành công!");
        }
    }
}