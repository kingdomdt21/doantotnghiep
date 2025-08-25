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
    public class CumTuITController : BaseController
    {
        private TACNEntities db = new TACNEntities();
        // GET: CumTuIT
        public ActionResult Index()
        {
            var list = db.LoaiCumTus;
            return View(list.ToList());
        }
        [HttpPost]
        public ActionResult batdauhoc(int idbai, int soluong, int hinhThuc)
        {
            if (hinhThuc == 1)
            {
                return RedirectToAction("CumtuIT", "ChonTiengAnh", new { idbai = idbai, soluong = soluong });
            }
            else if (hinhThuc == 2)
            {
                return RedirectToAction("CumTuIT", "ChonTiengViet", new { idbai = idbai, soluong = soluong });
            }
            else if (hinhThuc == 3)
            {
                return RedirectToAction("CumTuIT", "NhapTiengAnh", new { idbai = idbai, soluong = soluong });
            }
            else if (hinhThuc == 3)
            {
                return RedirectToAction("CumTuIT", "NhapTiengViet", new { idbai = idbai, soluong = soluong });
            }
            return RedirectToAction("Index");
        }
        public ActionResult LuuDaHoc(List<int> daHocIds)
        {
            var user = Session["User"] as NguoiDung;
            if (user == null) return RedirectToAction("Index", "Login");

            foreach (var id in daHocIds)
            {
                var daTonTai = db.LichSuHocCumTus.Any(x => x.CumTuID == id && x.NguoiDungID == user.ID);
                if (!daTonTai)
                {
                    db.LichSuHocCumTus.Add(new LichSuHocCumTu
                    {
                        CumTuID = id,
                        NguoiDungID = user.ID,
                        ThoiGianHoc = DateTime.Now
                    });
                }
            }

            db.SaveChanges();
            return RedirectToAction("CumTuIT", "DaHoc");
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

            db.GhiChuCumTus.Add(new GhiChuCumTu
            {
                CumTuID = questionindex,
                NguoiDungID = user.ID,
                GhiChu = content
            });


            db.SaveChanges();
            return new HttpStatusCodeResult(200, "Ghi chú đã được lưu thành công!");
        }
    }
}