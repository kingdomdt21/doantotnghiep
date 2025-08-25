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
    public class QLTuVungITController : Controller
    {
        private TACNEntities db = new TACNEntities();

        // GET: QLTuVungIT
        public ActionResult Index()
        {
            var tuVungITs = db.TuVungITs.Include(t => t.LoaiTuVung1);
            return View(tuVungITs.ToList());
        }

        // GET: QLTuVungIT/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TuVungIT tuVungIT = db.TuVungITs.Find(id);
            if (tuVungIT == null)
            {
                return HttpNotFound();
            }
            return View(tuVungIT);
        }

        // GET: QLTuVungIT/Create
        public ActionResult Create()
        {
            ViewBag.LoaiTuVung = new SelectList(db.LoaiTuVungs, "ID", "TenLoai");
            return View();
        }

        // POST: QLTuVungIT/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ID,LoaiTuVung,TuVung,PhatAm,Nghia,ViDu,NghiaVD")] TuVungIT tuVungIT)
        {
            if (ModelState.IsValid)
            {
                db.TuVungITs.Add(tuVungIT);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.LoaiTuVung = new SelectList(db.LoaiTuVungs, "ID", "TenLoai", tuVungIT.LoaiTuVung);
            return View(tuVungIT);
        }

        // GET: QLTuVungIT/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TuVungIT tuVungIT = db.TuVungITs.Find(id);
            if (tuVungIT == null)
            {
                return HttpNotFound();
            }
            ViewBag.LoaiTuVung = new SelectList(db.LoaiTuVungs, "ID", "TenLoai", tuVungIT.LoaiTuVung);
            return View(tuVungIT);
        }

        // POST: QLTuVungIT/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ID,LoaiTuVung,TuVung,PhatAm,Nghia,ViDu,NghiaVD")] TuVungIT tuVungIT)
        {
            if (ModelState.IsValid)
            {
                db.Entry(tuVungIT).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.LoaiTuVung = new SelectList(db.LoaiTuVungs, "ID", "TenLoai", tuVungIT.LoaiTuVung);
            return View(tuVungIT);
        }

        // GET: QLTuVungIT/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            TuVungIT tuVungIT = db.TuVungITs.Find(id);
            if (tuVungIT == null)
            {
                return HttpNotFound();
            }
            return View(tuVungIT);
        }

        // POST: QLTuVungIT/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            TuVungIT tuVungIT = db.TuVungITs.Find(id);
            db.TuVungITs.Remove(tuVungIT);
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
