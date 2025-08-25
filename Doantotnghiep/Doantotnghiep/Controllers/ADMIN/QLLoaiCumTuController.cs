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
    public class QLLoaiCumTuController : Controller
    {
        private TACNEntities db = new TACNEntities();

        // GET: QLLoaiCumTu
        public ActionResult Index()
        {
            return View(db.LoaiCumTus.ToList());
        }

        // GET: QLLoaiCumTu/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            LoaiCumTu loaiCumTu = db.LoaiCumTus.Find(id);
            if (loaiCumTu == null)
            {
                return HttpNotFound();
            }
            return View(loaiCumTu);
        }

        // GET: QLLoaiCumTu/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: QLLoaiCumTu/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ID,TenLoai,MoTa")] LoaiCumTu loaiCumTu)
        {
            if (ModelState.IsValid)
            {
                db.LoaiCumTus.Add(loaiCumTu);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(loaiCumTu);
        }

        // GET: QLLoaiCumTu/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            LoaiCumTu loaiCumTu = db.LoaiCumTus.Find(id);
            if (loaiCumTu == null)
            {
                return HttpNotFound();
            }
            return View(loaiCumTu);
        }

        // POST: QLLoaiCumTu/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ID,TenLoai,MoTa")] LoaiCumTu loaiCumTu)
        {
            if (ModelState.IsValid)
            {
                db.Entry(loaiCumTu).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(loaiCumTu);
        }

        // GET: QLLoaiCumTu/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            LoaiCumTu loaiCumTu = db.LoaiCumTus.Find(id);
            if (loaiCumTu == null)
            {
                return HttpNotFound();
            }
            return View(loaiCumTu);
        }

        // POST: QLLoaiCumTu/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            LoaiCumTu loaiCumTu = db.LoaiCumTus.Find(id);
            db.LoaiCumTus.Remove(loaiCumTu);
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
