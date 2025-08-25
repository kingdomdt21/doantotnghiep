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
    public class QLCauITController : Controller
    {
        private TACNEntities db = new TACNEntities();

        // GET: QLCauIT
        public ActionResult Index()
        {
            var cauITs = db.CauITs.Include(c => c.LoaiCau1);
            return View(cauITs.ToList());
        }

        // GET: QLCauIT/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CauIT cauIT = db.CauITs.Find(id);
            if (cauIT == null)
            {
                return HttpNotFound();
            }
            return View(cauIT);
        }

        // GET: QLCauIT/Create
        public ActionResult Create()
        {
            ViewBag.LoaiCau = new SelectList(db.LoaiCaus, "ID", "TenLoai");
            return View();
        }

        // POST: QLCauIT/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ID,LoaiCau,Cau,Nghia")] CauIT cauIT)
        {
            if (ModelState.IsValid)
            {
                db.CauITs.Add(cauIT);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.LoaiCau = new SelectList(db.LoaiCaus, "ID", "TenLoai", cauIT.LoaiCau);
            return View(cauIT);
        }

        // GET: QLCauIT/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CauIT cauIT = db.CauITs.Find(id);
            if (cauIT == null)
            {
                return HttpNotFound();
            }
            ViewBag.LoaiCau = new SelectList(db.LoaiCaus, "ID", "TenLoai", cauIT.LoaiCau);
            return View(cauIT);
        }

        // POST: QLCauIT/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ID,LoaiCau,Cau,Nghia")] CauIT cauIT)
        {
            if (ModelState.IsValid)
            {
                db.Entry(cauIT).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.LoaiCau = new SelectList(db.LoaiCaus, "ID", "TenLoai", cauIT.LoaiCau);
            return View(cauIT);
        }

        // GET: QLCauIT/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            CauIT cauIT = db.CauITs.Find(id);
            if (cauIT == null)
            {
                return HttpNotFound();
            }
            return View(cauIT);
        }

        // POST: QLCauIT/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            CauIT cauIT = db.CauITs.Find(id);
            db.CauITs.Remove(cauIT);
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
