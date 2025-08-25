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
    public class QLCumTuITController : Controller
    {
        private TACNEntities db = new TACNEntities();

        // GET: QLCumTuIT
        public ActionResult Index()
        {
            var cumTuITs = db.CumTuITs.Include(c => c.LoaiCumTu1);
            return View(cumTuITs.ToList());
        }

        // GET: QLCumTuIT/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CumTuIT cumTuIT = db.CumTuITs.Find(id);
            if (cumTuIT == null)
            {
                return HttpNotFound();
            }
            return View(cumTuIT);
        }

        // GET: QLCumTuIT/Create
        public ActionResult Create()
        {
            ViewBag.LoaiCumTu = new SelectList(db.LoaiCumTus, "ID", "TenLoai");
            return View();
        }

        // POST: QLCumTuIT/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ID,LoaiCumTu,CumTu,Nghia,ViDu,NghiaVD")] CumTuIT cumTuIT)
        {
            if (ModelState.IsValid)
            {
                db.CumTuITs.Add(cumTuIT);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.LoaiCumTu = new SelectList(db.LoaiCumTus, "ID", "TenLoai", cumTuIT.LoaiCumTu);
            return View(cumTuIT);
        }

        // GET: QLCumTuIT/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CumTuIT cumTuIT = db.CumTuITs.Find(id);
            if (cumTuIT == null)
            {
                return HttpNotFound();
            }
            ViewBag.LoaiCumTu = new SelectList(db.LoaiCumTus, "ID", "TenLoai", cumTuIT.LoaiCumTu);
            return View(cumTuIT);
        }

        // POST: QLCumTuIT/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ID,LoaiCumTu,CumTu,Nghia,ViDu,NghiaVD")] CumTuIT cumTuIT)
        {
            if (ModelState.IsValid)
            {
                db.Entry(cumTuIT).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.LoaiCumTu = new SelectList(db.LoaiCumTus, "ID", "TenLoai", cumTuIT.LoaiCumTu);
            return View(cumTuIT);
        }

        // GET: QLCumTuIT/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CumTuIT cumTuIT = db.CumTuITs.Find(id);
            if (cumTuIT == null)
            {
                return HttpNotFound();
            }
            return View(cumTuIT);
        }

        // POST: QLCumTuIT/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            CumTuIT cumTuIT = db.CumTuITs.Find(id);
            db.CumTuITs.Remove(cumTuIT);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
