using sayaroto.Models;
using sayaroto.TempData;
using System;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace sayaroto.Areas.Admin.Controllers
{
    [Filters.AdminAuthorize]
    public class SiteSettingsController : Controller
    {
        // GET: Admin/SiteSettings
        public ActionResult Index()
        {
            message msg = new message();
            ViewBag.message = TempData["message"];

            try
            {
                EntityDb db = new EntityDb();
                var settings = db.SiteSettings.OrderByDescending(x => x.updateDateTime ?? x.addDateTime).FirstOrDefault();

                if (settings == null)
                {
                    settings = new SiteSettings
                    {
                        SiteTitle = "Sayar Oto",
                        LogoAltText = "Sayar Oto Logo",
                        FooterText = "Sayar Oto - Otomotiv Çözümleri",
                        CopyrightText = "© " + DateTime.Now.Year + " Sayar Oto. Tüm hakları saklıdır.",
                        addDateTime = DateTime.Now
                    };
                    db.SiteSettings.Add(settings);
                    db.SaveChanges();
                }

                return View(settings);
            }
            catch (Exception ex)
            {
                msg.ismessage = true;
                msg.style = "danger";
                msg.alert = "Hata!";
                msg.info = "Bir Hata Oluştu: " + ex.Message;
                TempData["message"] = msg;
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Index(SiteSettings model, HttpPostedFileBase LogoFile, HttpPostedFileBase FaviconFile)
        {
            EntityDb db = new EntityDb();
            message msg = new message();

            try
            {
                var settings = db.SiteSettings.OrderByDescending(x => x.updateDateTime ?? x.addDateTime).FirstOrDefault();

                if (settings == null)
                {
                    settings = new SiteSettings
                    {
                        addDateTime = DateTime.Now
                    };
                    db.SiteSettings.Add(settings);
                }

                // Logo yükleme
                if (LogoFile != null && LogoFile.ContentLength > 0)
                {
                    string logoFileName = "logo_" + DateTime.Now.Ticks + Path.GetExtension(LogoFile.FileName);
                    string logoPath = Path.Combine(Server.MapPath("~/Content/assets/img/"), logoFileName);
                    LogoFile.SaveAs(logoPath);
                    settings.LogoPath = "Content/assets/img/" + logoFileName;
                }

                // Favicon yükleme
                if (FaviconFile != null && FaviconFile.ContentLength > 0)
                {
                    string faviconFileName = "favicon_" + DateTime.Now.Ticks + Path.GetExtension(FaviconFile.FileName);
                    string faviconPath = Path.Combine(Server.MapPath("~/"), faviconFileName);
                    FaviconFile.SaveAs(faviconPath);
                    settings.FaviconPath = faviconFileName;
                }

                // Diğer alanları güncelle
                settings.LogoAltText = model.LogoAltText;
                settings.FooterText = model.FooterText;
                settings.CopyrightText = model.CopyrightText;
                settings.FacebookUrl = model.FacebookUrl;
                settings.InstagramUrl = model.InstagramUrl;
                settings.TwitterUrl = model.TwitterUrl;
                settings.LinkedInUrl = model.LinkedInUrl;
                settings.YouTubeUrl = model.YouTubeUrl;
                settings.WhatsAppNumber = model.WhatsAppNumber;
                settings.GoogleAnalyticsCode = model.GoogleAnalyticsCode;
                settings.updateDateTime = DateTime.Now;

                // Cache'i temizle
                sayaroto.Helpers.SiteSettingsHelper.ClearCache();

                db.SaveChanges();

                msg.success = true;
                msg.style = "success";
                msg.info = "<br>--- Site ayarları başarıyla güncellendi. ---";
                msg.alert = "Başarılı";
                TempData["message"] = msg;

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                msg.ismessage = true;
                msg.style = "danger";
                msg.alert = "Hata!";
                msg.info = "<br>Bir hata oluştu: " + ex.Message;
                TempData["message"] = msg;
                return View(model);
            }
        }
    }
}

