using Doantotnghiep.Controllers.Base;
using Doantotnghiep.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Helpers;
using System.Web.Mvc;
using System.Web.Razor.Text;

namespace Doantotnghiep.Controllers
{
    public class TrangchuController : BaseController
    {
        private TACNEntities db = new TACNEntities();
        // GET: Trangchu
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult CapNhatTaiKhoan()
        {
            var user = Session["User"] as NguoiDung; 
            if(user == null)
            {
                return RedirectToAction("Index", "Login");
            }    
            var nguoidung = db.NguoiDungs.FirstOrDefault(m=>m.ID==user.ID);
            return View(nguoidung);
        }
        [HttpPost]
        public ActionResult CapNhatTaiKhoan(int id, string tendn, string email, string hoten, string ngaysinh, HttpPostedFileBase avatar)
        {
            var nguoiDung = db.NguoiDungs.FirstOrDefault(n => n.ID == id);
            if (nguoiDung == null)
            {
                ViewBag.Message = "Không tìm thấy người dùng.";
                return RedirectToAction("Index");
            }

            nguoiDung.TenDangNhap = tendn;
            nguoiDung.Email = email;
            nguoiDung.HoTen = hoten;

            // Kiểm tra và cập nhật ngày sinh
            if (DateTime.TryParse(ngaysinh, out DateTime ngaySinhValue))
            {
                nguoiDung.NgaySinh = ngaySinhValue;
            }

            // Kiểm tra nếu có ảnh đại diện mới
            if (avatar != null && avatar.ContentLength > 0)
            {
                var fileName = Path.GetFileName(avatar.FileName);
                var path = Path.Combine(Server.MapPath("~/img/"), fileName);

                // Kiểm tra và lưu ảnh mới
                avatar.SaveAs(path);
                nguoiDung.AvatarURL = fileName;
            }

            // Lưu thay đổi vào cơ sở dữ liệu
            db.SaveChanges();
            Session["User"] = nguoiDung;
            ViewBag.Message = "Cập nhật thành công!";
            return RedirectToAction("CapNhatTaiKhoan");
        }
        [HttpPost]
        public JsonResult CapNhatKinhNghiem(int diem)
        {
            try
            {
                var user = Session["User"] as NguoiDung;
                var us = db.NguoiDungs.FirstOrDefault(m => m.ID == user.ID);
                if (user != null)
                {
                    user.DiemKinhNghiem += diem;
                    us.DiemKinhNghiem += diem;
                    user.CapDo = us.CapDo = (int) us.DiemKinhNghiem / 100;
                    db.SaveChanges();
                    return Json(new { success = true, tongKinhNghiem = user.DiemKinhNghiem });
                }
                return Json(new { success = false, message = "Không tìm thấy người dùng hoặc user không hợp lệ." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        [HttpPost]
        public JsonResult KiemTraTenDangNhap(int? id,string tendangnhap)
        {
            bool isAvailable = !db.NguoiDungs.Any(x => x.TenDangNhap == tendangnhap && x.ID != id);
            string message = isAvailable ? "Tên đăng nhập có thể sử dụng" : "Tên đăng nhập đã tồn tại";
            return Json(new { isAvailable, message }, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public JsonResult KiemTraEmail(int? id,string email)
        {
            bool isAvailable = !db.NguoiDungs.Any(x => x.Email == email && x.ID != id);
            string message = isAvailable ? "Email có thể sử dụng" : "Email đã tồn tại";
            return Json(new { isAvailable, message }, JsonRequestBehavior.AllowGet);
        }
    }
}