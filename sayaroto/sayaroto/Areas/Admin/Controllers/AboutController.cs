using sayaroto.Models;
using sayaroto.TempData;
using sayaroto.Tools;
using System;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace sayaroto.Areas.Admin.Controllers
{
    [Filters.AdminAuthorize]
    public class AboutController : Controller
    {
        // GET: Admin/About/settings
        public ActionResult settings()
        {
            message msg = new message();
            ViewBag.message = TempData["message"];

            try
            {
                EntityDb db = new EntityDb();

                // Hakkımızda için de, silinmemiş ilk kaydı al. isActive ile filtreleme ki
                // "Aktif mi?" kutusu false olsa bile aynı kaydı düzenlemeye devam edelim.
                Hakkimizda about = db.Hakkimizdas.FirstOrDefault(x => x.isDelete == false);
                if (about == null)
                {
                    about = new Hakkimizda
                    {
                        isActive = true,
                        addDateTime = DateTime.Now
                    };
                    db.Hakkimizdas.Add(about);
                    db.SaveChanges();
                }

                return View(about);
            }
            catch (Exception)
            {
                msg.ismessage = true;
                msg.style = "danger";
                msg.alert = "Hata!";
                msg.info = "Bir Hata Oluştu. Yöneticiyle İletişime Geçin.";
                TempData["message"] = msg;
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult settings(Hakkimizda model)
        {
            EntityDb db = new EntityDb();
            message msg = new message();

            if (model == null)
            {
                msg.success = true;
                msg.style = "danger";
                msg.info = "<br>* Düzenlemek istediğiniz Hakkımızda sayfası bulunamıyor. Silinmiş olabilir.";
                msg.alert = "Hata";
                TempData["message"] = msg;
                return RedirectToAction("settings");
            }

            // Silinmemiş ilgili kaydı ID üzerinden bul; yoksa yeni oluştur.
            Hakkimizda about = db.Hakkimizdas.FirstOrDefault(x => !x.isDelete && x.ID == model.ID);
            if (about == null)
            {
                about = new Hakkimizda
                {
                    addDateTime = DateTime.Now
                };
                db.Hakkimizdas.Add(about);
            }

            // Temel alanlar
            about.Name = model.Name;
            about.isActive = model.isActive;

            // URL'yi isimden üret
            if (!string.IsNullOrWhiteSpace(model.Name))
            {
                about.url = doseo.replace(model.Name);
            }

            // SEO alanları
            about.m_canonicallink = model.m_canonicallink;
            about.m_title = model.m_title;
            about.m_description = model.m_description;
            about.m_keywords = model.m_keywords;

            // Hero
            about.HeroTitle = model.HeroTitle;
            about.HeroSubTitle = model.HeroSubTitle;
            about.HeroDescription = model.HeroDescription;
            
            // Hero Image Upload
            HttpPostedFileBase heroImageFile = Request.Files["HeroImage"];
            if (heroImageFile != null && heroImageFile.ContentLength > 0)
            {
                string fileName = Path.GetFileName(heroImageFile.FileName);
                string uniqueFileName = Guid.NewGuid().ToString() + "_" + fileName;
                string uploadPath = Server.MapPath("~/Uploads/");
                if (!Directory.Exists(uploadPath))
                {
                    Directory.CreateDirectory(uploadPath);
                }
                string filePath = Path.Combine(uploadPath, uniqueFileName);
                heroImageFile.SaveAs(filePath);
                about.HeroImage = uniqueFileName;
            }
            // Eğer yeni görsel yüklenmezse, mevcut görseli koru (about nesnesi zaten mevcut görseli içeriyor)

            // Mission
            about.MissionTitle = model.MissionTitle;
            about.MissionText = model.MissionText;

            // History
            about.HistoryTitle = model.HistoryTitle;
            about.HistoryDescription = model.HistoryDescription;
            
            // History Image Upload
            HttpPostedFileBase historyImageFile = Request.Files["HistoryImage"];
            if (historyImageFile != null && historyImageFile.ContentLength > 0)
            {
                string fileName = Path.GetFileName(historyImageFile.FileName);
                string uniqueFileName = Guid.NewGuid().ToString() + "_" + fileName;
                string uploadPath = Server.MapPath("~/Uploads/");
                if (!Directory.Exists(uploadPath))
                {
                    Directory.CreateDirectory(uploadPath);
                }
                string filePath = Path.Combine(uploadPath, uniqueFileName);
                historyImageFile.SaveAs(filePath);
                about.HistoryImage = uniqueFileName;
            }
            // Eğer yeni görsel yüklenmezse, mevcut görseli koru (about nesnesi zaten mevcut görseli içeriyor)

            // Timeline
            about.TimelineItem1Title = model.TimelineItem1Title;
            about.TimelineItem1Description = model.TimelineItem1Description;
            about.TimelineItem2Title = model.TimelineItem2Title;
            about.TimelineItem2Description = model.TimelineItem2Description;
            about.TimelineItem3Title = model.TimelineItem3Title;
            about.TimelineItem3Description = model.TimelineItem3Description;
            about.TimelineItem4Title = model.TimelineItem4Title;
            about.TimelineItem4Description = model.TimelineItem4Description;

            // Stats
            about.Stat1Value = model.Stat1Value;
            about.Stat1Label = model.Stat1Label;
            about.Stat2Value = model.Stat2Value;
            about.Stat2Label = model.Stat2Label;
            about.Stat3Value = model.Stat3Value;
            about.Stat3Label = model.Stat3Label;
            about.Stat4Value = model.Stat4Value;
            about.Stat4Label = model.Stat4Label;

            about.updateDateTime = DateTime.Now;
            db.SaveChanges();

            msg.success = true;
            msg.style = "success";
            msg.info = "<br>--- Hakkımızda sayfası güncellendi. ---";
            msg.alert = "Başarılı";
            TempData["message"] = msg;

            return RedirectToAction("settings");
        }
    }
}