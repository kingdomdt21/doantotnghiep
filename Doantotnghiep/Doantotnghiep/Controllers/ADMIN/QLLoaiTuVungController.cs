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
    public class QLLoaiTuVungController : Controller
    {
        private TACNEntities db = new TACNEntities();

        // GET: QLLoaiTuVung
        public ActionResult Index()
        {
            return View(db.LoaiTuVungs.ToList());
        }

        // GET: QLLoaiTuVung/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            LoaiTuVung loaiTuVung = db.LoaiTuVungs.Find(id);
            if (loaiTuVung == null)
            {
                return HttpNotFound();
            }
            return View(loaiTuVung);
        }

        // GET: QLLoaiTuVung/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: QLLoaiTuVung/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ID,TenLoai,MoTa")] LoaiTuVung loaiTuVung)
        {
            if (ModelState.IsValid)
            {
                db.LoaiTuVungs.Add(loaiTuVung);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(loaiTuVung);
        }

        // GET: QLLoaiTuVung/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            LoaiTuVung loaiTuVung = db.LoaiTuVungs.Find(id);
            if (loaiTuVung == null)
            {
                return HttpNotFound();
            }
            return View(loaiTuVung);
        }

        // POST: QLLoaiTuVung/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ID,TenLoai,MoTa")] LoaiTuVung loaiTuVung)
        {
            if (ModelState.IsValid)
            {
                db.Entry(loaiTuVung).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(loaiTuVung);
        }

        // GET: QLLoaiTuVung/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            LoaiTuVung loaiTuVung = db.LoaiTuVungs.Find(id);
            if (loaiTuVung == null)
            {
                return HttpNotFound();
            }
            return View(loaiTuVung);
        }

        // POST: QLLoaiTuVung/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            LoaiTuVung loaiTuVung = db.LoaiTuVungs.Find(id);
            db.LoaiTuVungs.Remove(loaiTuVung);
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
