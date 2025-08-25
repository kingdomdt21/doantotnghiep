using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;
using Doantotnghiep.Models;

namespace Doantotnghiep.Controllers
{
    public class TrangChuAdminController : Controller
    {
        // GET: TrangChuAdmin
        private TACNEntities db = new TACNEntities();
        public ActionResult Index(string range = "1M")
        {
            ViewBag.TuVung = db.TuVungITs.Count();
            ViewBag.CumTu = db.CumTuITs.Count();
            ViewBag.Cau = db.CauITs.Count();
            var nd = db.NguoiDungs.AsQueryable();

            DateTime toDate = DateTime.Now;
            DateTime fromDate = toDate;

            switch (range)
            {
                case "7D":
                    fromDate = toDate.AddDays(-7);
                    break;
                case "1M":
                    fromDate = toDate.AddMonths(-1);
                    break;
                case "6M":
                    fromDate = toDate.AddMonths(-6);
                    break;
                case "12M":
                    fromDate = toDate.AddMonths(-12);
                    break;
                case "3Y":
                    fromDate = toDate.AddYears(-3);
                    break;
                case "5Y":
                    fromDate = toDate.AddYears(-5);
                    break;
                default:
                    fromDate = toDate.AddDays(-30); // mặc định 30 ngày
                    break;
            }
            var ndlist = nd.Where(m => m.NgayDangKy.HasValue && m.NgayDangKy >= fromDate && m.NgayDangKy <= toDate)
                .ToList();
            bool groupByDay = (toDate - fromDate).Days <= 180;
            var data = ndlist.GroupBy(m =>
                groupByDay
                ? m.NgayDangKy.Value.Date
                : new DateTime(m.NgayDangKy.Value.Year, m.NgayDangKy.Value.Month, 1))
            .Select(g => new UserViewTime
            {
                month = groupByDay
                    ? g.Key.ToString("dd/MM/yyyy")
                    : g.Key.ToString("MM/yyyy"),
                count = g.Count()
            })
            .OrderBy(m => m.month)
            .ToList();
            return View(data);
        }
    }
}