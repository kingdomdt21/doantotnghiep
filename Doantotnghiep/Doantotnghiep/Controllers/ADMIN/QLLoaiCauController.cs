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
    public class QLLoaiCauController : Controller
    {
        private TACNEntities db = new TACNEntities();

        // GET: QLLoaiCau
        public ActionResult Index()
        {
            return View(db.LoaiCaus.ToList());
        }

        // GET: QLLoaiCau/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            LoaiCau loaiCau = db.LoaiCaus.Find(id);
            if (loaiCau == null)
            {
                return HttpNotFound();
            }
            return View(loaiCau);
        }

        // GET: QLLoaiCau/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: QLLoaiCau/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ID,TenLoai,MoTa")] LoaiCau loaiCau)
        {
            if (ModelState.IsValid)
            {
                db.LoaiCaus.Add(loaiCau);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(loaiCau);
        }

        // GET: QLLoaiCau/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            LoaiCau loaiCau = db.LoaiCaus.Find(id);
            if (loaiCau == null)
            {
                return HttpNotFound();
            }
            return View(loaiCau);
        }

        // POST: QLLoaiCau/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ID,TenLoai,MoTa")] LoaiCau loaiCau)
        {
            if (ModelState.IsValid)
            {
                db.Entry(loaiCau).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(loaiCau);
        }

        // GET: QLLoaiCau/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            LoaiCau loaiCau = db.LoaiCaus.Find(id);
            if (loaiCau == null)
            {
                return HttpNotFound();
            }
            return View(loaiCau);
        }

        // POST: QLLoaiCau/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            LoaiCau loaiCau = db.LoaiCaus.Find(id);
            db.LoaiCaus.Remove(loaiCau);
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
