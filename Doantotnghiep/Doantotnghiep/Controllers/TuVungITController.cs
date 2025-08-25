using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Doantotnghiep.Models;
using Doantotnghiep.Encode;
using Doantotnghiep.Controllers.Base;

namespace Doantotnghiep.Controllers
{
    public class TuVungITController : BaseController
    {
        // GET: TuVungIT
        private TACNEntities db = new TACNEntities();
        public ActionResult Index()
        {
            var list = db.LoaiTuVungs;
            return View(list.ToList());
        }
        [HttpPost]
        public ActionResult batdauhoc(int idbai, int soluong, int hinhThuc)
        {
            if(hinhThuc==1)
            {
                return RedirectToAction("TuVungIT", "ChonTiengAnh", new { idbai = idbai, soluong = soluong });
            }
            else if (hinhThuc == 2)
            {
                return RedirectToAction("TuVungIT", "ChonTiengViet", new { idbai = idbai, soluong = soluong });
            }
            else if (hinhThuc == 3)
            {
                return RedirectToAction("TuVungIT", "NhapTiengAnh", new { idbai = idbai, soluong = soluong });
            }
            else if (hinhThuc == 4)
            {
                return RedirectToAction("TuVungIT", "NhapTiengViet", new { idbai = idbai, soluong = soluong });
            }
            return RedirectToAction("Index");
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

            db.GhiChuTuVungs.Add(new GhiChuTuVung
            {
                TuVungID = questionindex,
                NguoiDungID = user.ID,
                GhiChu = content
            });


            db.SaveChanges();
            return new HttpStatusCodeResult(200, "Ghi chú đã được lưu thành công!");
        }
        [HttpPost]
        public ActionResult LuuDaHoc(List<int> daHocIds)
        {
            var user = Session["User"] as NguoiDung;
            if (user == null) return RedirectToAction("Index", "Login");

            foreach (var id in daHocIds)
            {
                var daTonTai = db.LichSuHocTuVungs.Any(x => x.TuVungID == id && x.NguoiDungID == user.ID);
                if (!daTonTai)
                {
                    db.LichSuHocTuVungs.Add(new LichSuHocTuVung
                    {
                        TuVungID = id,
                        NguoiDungID = user.ID,
                        ThoiGianHoc = DateTime.Now
                    });
                }
            }

            db.SaveChanges();
            return RedirectToAction("TuVungIT", "DaHoc");
        }
        
    }
}