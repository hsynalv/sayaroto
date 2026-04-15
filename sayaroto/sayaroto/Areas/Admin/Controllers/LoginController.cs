using sayaroto.Models;
using sayaroto.TempData;
using sayaroto.Tools;
using System;
using System.Linq;
using System.Web.Mvc;

namespace sayaroto.Areas.Admin.Controllers
{
    public class LoginController : Controller
    {
        // GET: Admin/Login
        public ActionResult Index()
        {
            // Eğer zaten giriş yapılmışsa ana sayfaya yönlendir
            if (Session["AdminID"] != null)
            {
                return RedirectToAction("Index", "Home");
            }

            // İlk çalıştırmada default admin kullanıcısını oluştur
            CreateDefaultAdmin();

            return View();
        }

        // Default admin kullanıcısı oluştur
        private void CreateDefaultAdmin()
        {
            try
            {
                EntityDb db = new EntityDb();

                // Eğer hiç admin yoksa default admin oluştur
                if (!db.Admins.Any(x => !x.isDelete))
                {
                    // Şifre: 123 (MD5 hash: 202cb962ac59075b964b07152d234b70)
                    var admin = new sayaroto.Models.Admin
                    {
                        Username = "admin",
                        Password = "202cb962ac59075b964b07152d234b70", // 123 şifresinin MD5 hash'i
                        addDateTime = DateTime.Now,
                        isDelete = false
                    };
                    db.Admins.Add(admin);
                    db.SaveChanges();
                }
            }
            catch
            {
                // Hata oluşursa sessizce devam et
            }
        }

        // POST: Admin/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(string Username, string Password)
        {
            message msg = new message();

            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
            {
                msg.success = true;
                msg.style = "danger";
                msg.alert = "Hata";
                msg.info = "Kullanıcı adı ve şifre gereklidir.";
                ViewBag.message = msg;
                return View();
            }

            EntityDb db = new EntityDb();
            string hashedPassword = PasswordHelper.HashPassword(Password);

            var admin = db.Admins.FirstOrDefault(x =>
                !x.isDelete &&
                x.Username == Username &&
                x.Password == hashedPassword);

            if (admin != null)
            {
                // Session'a admin bilgilerini kaydet
                Session["AdminID"] = admin.ID;
                Session["AdminUsername"] = admin.Username;

                return RedirectToAction("Index", "Home");
            }
            else
            {
                msg.success = true;
                msg.style = "danger";
                msg.alert = "Hata";
                msg.info = "Kullanıcı adı veya şifre hatalı.";
                ViewBag.message = msg;
                return View();
            }
        }

        // GET: Admin/Login/Logout
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Index", "Login");
        }

        // GET: Admin/Login/ChangePassword
        [Filters.AdminAuthorize]
        public ActionResult ChangePassword()
        {
            int adminId = Convert.ToInt32(Session["AdminID"]);
            EntityDb db = new EntityDb();
            var admin = db.Admins.FirstOrDefault(x => !x.isDelete && x.ID == adminId);
            
            if (admin != null)
            {
                ViewBag.CurrentUsername = admin.Username;
            }
            
            return View();
        }

        // POST: Admin/Login/ChangePassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Filters.AdminAuthorize]
        public ActionResult ChangePassword(string Username, string OldPassword, string NewPassword, string ConfirmPassword)
        {
            message msg = new message();

            int adminId = Convert.ToInt32(Session["AdminID"]);
            EntityDb db = new EntityDb();
            var admin = db.Admins.FirstOrDefault(x => !x.isDelete && x.ID == adminId);

            if (admin == null)
            {
                msg.success = true;
                msg.style = "danger";
                msg.alert = "Hata";
                msg.info = "Kullanıcı bulunamadı.";
                ViewBag.message = msg;
                Session.Clear();
                return RedirectToAction("Index", "Login");
            }

            bool changesMade = false;

            // Kullanıcı adı güncelleme
            if (!string.IsNullOrWhiteSpace(Username) && Username != admin.Username)
            {
                // Kullanıcı adının başka biri tarafından kullanılıp kullanılmadığını kontrol et
                var existingAdmin = db.Admins.FirstOrDefault(x => !x.isDelete && x.Username == Username && x.ID != adminId);
                if (existingAdmin != null)
                {
                    msg.success = true;
                    msg.style = "danger";
                    msg.alert = "Hata";
                    msg.info = "Bu kullanıcı adı zaten kullanılıyor.";
                    ViewBag.message = msg;
                    ViewBag.CurrentUsername = admin.Username;
                    return View();
                }

                if (Username.Length < 3)
                {
                    msg.success = true;
                    msg.style = "danger";
                    msg.alert = "Hata";
                    msg.info = "Kullanıcı adı en az 3 karakter olmalıdır.";
                    ViewBag.message = msg;
                    ViewBag.CurrentUsername = admin.Username;
                    return View();
                }

                admin.Username = Username;
                Session["AdminUsername"] = Username;
                changesMade = true;
            }

            // Şifre güncelleme (opsiyonel - sadece doldurulursa)
            if (!string.IsNullOrWhiteSpace(OldPassword) || 
                !string.IsNullOrWhiteSpace(NewPassword) || 
                !string.IsNullOrWhiteSpace(ConfirmPassword))
            {
                if (string.IsNullOrWhiteSpace(OldPassword) ||
                    string.IsNullOrWhiteSpace(NewPassword) ||
                    string.IsNullOrWhiteSpace(ConfirmPassword))
                {
                    msg.success = true;
                    msg.style = "danger";
                    msg.alert = "Hata";
                    msg.info = "Şifre değiştirmek için tüm şifre alanlarını doldurmalısınız.";
                    ViewBag.message = msg;
                    ViewBag.CurrentUsername = admin.Username;
                    return View();
                }

                if (NewPassword != ConfirmPassword)
                {
                    msg.success = true;
                    msg.style = "danger";
                    msg.alert = "Hata";
                    msg.info = "Yeni şifreler eşleşmiyor.";
                    ViewBag.message = msg;
                    ViewBag.CurrentUsername = admin.Username;
                    return View();
                }

                if (NewPassword.Length < 3)
                {
                    msg.success = true;
                    msg.style = "danger";
                    msg.alert = "Hata";
                    msg.info = "Şifre en az 3 karakter olmalıdır.";
                    ViewBag.message = msg;
                    ViewBag.CurrentUsername = admin.Username;
                    return View();
                }

                // Eski şifreyi kontrol et
                if (!PasswordHelper.VerifyPassword(OldPassword, admin.Password))
                {
                    msg.success = true;
                    msg.style = "danger";
                    msg.alert = "Hata";
                    msg.info = "Mevcut şifre hatalı.";
                    ViewBag.message = msg;
                    ViewBag.CurrentUsername = admin.Username;
                    return View();
                }

                // Yeni şifreyi kaydet
                admin.Password = PasswordHelper.HashPassword(NewPassword);
                changesMade = true;
            }

            if (changesMade)
            {
                admin.updateDateTime = DateTime.Now;
                db.SaveChanges();

                msg.success = true;
                msg.style = "success";
                msg.alert = "Başarılı";
                msg.info = "Bilgileriniz başarıyla güncellendi.";
                TempData["message"] = msg;
            }

            ViewBag.CurrentUsername = admin.Username;
            return RedirectToAction("ChangePassword", "Login");
        }
    }
}

