using Doantotnghiep.Controllers.Base;
using Doantotnghiep.Encode;
using Doantotnghiep.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Configuration;

namespace Doantotnghiep.Controllers
{
    public class MatKhauController : BaseController
    {
        // GET: MatKhau
        private TACNEntities db = new TACNEntities();
        private encode e = new encode();
        [HttpGet]
        public ActionResult DoiMatKhau()
        {
            var user = Session["User"] as NguoiDung;
            if (user == null)
            {
                return RedirectToAction("Index", "Login");
            }
            var nguoidung = db.NguoiDungs.FirstOrDefault(m => m.ID == user.ID);
            return View(nguoidung);
        }
        [HttpPost]
        public ActionResult DoiMatKhau(int? id,string matkhau)
        {
            var nguoiDung = db.NguoiDungs.FirstOrDefault(n => n.ID == id);
            if (nguoiDung == null)
            {
                ViewBag.Message = "Không tìm thấy người dùng.";
                return RedirectToAction("Index","Trangchu");
            }
            
            var mk = e.GetHash(matkhau);
            nguoiDung.MatKhau = mk;
            db.SaveChanges();
            return RedirectToAction("DoiMatKhauThanhCong");
        }
        [HttpPost]
        public JsonResult KiemTraMatKhau(int? id, string matkhau)
        {
            var mk = e.GetHash(matkhau);
            bool isAvailable = db.NguoiDungs.Any(x => x.MatKhau == mk && x.ID == id);
            string message = isAvailable ? "" : "Mật khẩu chưa trùng khớp";
            return Json(new { isAvailable, message }, JsonRequestBehavior.AllowGet);
        }
        public ActionResult DoiMatKhauThanhCong()
        {
            return View();
        }
        public ActionResult QuenMatKhau()
        {
            return View();
        }
        
        public ActionResult LayLaiMatKhau()
        {
            string email = TempData["Email"] as string;
            ViewBag.otp = (int)TempData["OTP"];
            var nguoidung = db.NguoiDungs.FirstOrDefault(m=>m.Email == email);
            return View(nguoidung);
        }
        [HttpPost]
        public ActionResult LayLaiMatKhau(int ?id,string matkhau)
        {
            var nguoidung = db.NguoiDungs.FirstOrDefault(m => m.ID == id);
            encode e = new encode();
            string mk = e.GetHash(matkhau);
            nguoidung.MatKhau = mk;
            db.SaveChanges();
            return RedirectToAction("Index","Login");
        }
        [HttpPost]
        public JsonResult KiemTraEmail(string email)
        {
            bool isExist = db.NguoiDungs.Any(u => u.Email == email);

            // Trả về kết quả kiểm tra
            return Json(new { isAvailable = !isExist, message = isExist ? "" : "Bạn chưa đăng ký với Email này" }, JsonRequestBehavior.AllowGet);
        }
        public void SendOtp(string emailTo, int otp)
        {
            var fromAddress = new MailAddress("lesauyd21989@gmail.com", "LEARN IT-SPECIFIC ENGLISH");
            var toAddress = new MailAddress(emailTo);
            string fromPassword = ConfigurationManager.AppSettings["GmailPassword"];
            string subject = "Mã OTP xác thực";
            string body = $"Mã OTP của bạn là: {otp}\nMã xác thực tồn tại trong 5 phút";

            var smtp = new SmtpClient
            {
                Host = "smtp.gmail.com",
                Port = 587,
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(fromAddress.Address, fromPassword)
            };
            using (var message = new MailMessage(fromAddress, toAddress)
            {
                Subject = subject,
                Body = body
            })
            {
                smtp.Send(message);
            }
        }
        public ActionResult GuiMail(string email)
        {
            Random rnd = new Random();
            int otp = rnd.Next(100000, 999999);
            SendOtp(email, otp);
            TempData["OTP"] = otp;
            TempData["Email"] = email;
            TempData["OTPTimestamp"] = DateTime.Now;
            return RedirectToAction("LayLaiMatKhau", "MatKhau");
        }

        [HttpPost]
        public JsonResult XacThucOTP(string otp)
        {
            var otpServer = TempData["OTP"]?.ToString();
            var timestamp = TempData["OTPTimestamp"] as DateTime?;

            if (timestamp == null || DateTime.Now > timestamp.Value.AddMinutes(5))
            {
                ViewBag.otp = -1;
                return Json(new { success = false, message = "Mã OTP đã hết hạn." });
            }

            if (otp == otpServer)
            {
                return Json(new { success = true });
            }

            return Json(new { success = false, message = "Mã OTP không đúng." });
        }
    }
}