using sayaroto.Models;
using sayaroto.TempData;
using sayaroto.Tools;
using System;
using System.Configuration;
using System.Linq;
using System.Web.Configuration;
using System.Web.Mvc;

namespace sayaroto.Areas.Admin.Controllers
{
    [Filters.AdminAuthorize]
    public class ContactController : Controller
    {
        // GET: Admin/Contact
        public ActionResult Index()
        {
            return View();
        }

        // GET: Admin/Contact/settings
        public ActionResult settings()
        {
            message msg = new message();
            ViewBag.message = TempData["message"];

            try
            {
                EntityDb db = new EntityDb();

                // İletişim için de, silinmemiş ilk kaydı al. isActive ile filtreleme ki
                // "Aktif mi?" kutusu false olsa bile aynı kaydı düzenlemeye devam edelim.
                İletisim contact = db.İletisims.FirstOrDefault(x => x.isDelete == false);
                if (contact == null)
                {
                    contact = new İletisim
                    {
                        isActive = true,
                        addDateTime = DateTime.Now
                    };
                    db.İletisims.Add(contact);
                    db.SaveChanges();
                }

                return View(contact);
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
        public ActionResult settings(İletisim model)
        {
            EntityDb db = new EntityDb();
            message msg = new message();

            if (model == null)
            {
                msg.success = true;
                msg.style = "danger";
                msg.info = "<br>* Düzenlemek istediğiniz İletişim sayfası bulunamıyor. Silinmiş olabilir.";
                msg.alert = "Hata";
                TempData["message"] = msg;
                return RedirectToAction("settings");
            }

            // Silinmemiş ilgili kaydı ID üzerinden bul; yoksa yeni oluştur.
            İletisim contact = db.İletisims.FirstOrDefault(x => !x.isDelete && x.ID == model.ID);
            if (contact == null)
            {
                contact = new İletisim
                {
                    addDateTime = DateTime.Now
                };
                db.İletisims.Add(contact);
            }

            // Temel alanlar
            contact.Name = model.Name;
            contact.isActive = model.isActive;

            // URL'yi isimden üret
            if (!string.IsNullOrWhiteSpace(model.Name))
            {
                contact.url = doseo.replace(model.Name);
            }

            // SEO alanları
            contact.m_canonicallink = model.m_canonicallink;
            contact.m_title = model.m_title;
            contact.m_description = model.m_description;
            contact.m_keywords = model.m_keywords;

            // Form
            contact.FormTitle = model.FormTitle;

            // Contact Info
            contact.AddressTitle = model.AddressTitle;
            contact.Address = model.Address;

            contact.PhoneTitle = model.PhoneTitle;
            contact.Phone1 = model.Phone1;
            contact.Phone2 = model.Phone2;
            contact.Phone3 = model.Phone3;
            contact.Phone4 = model.Phone4;

            contact.WorkingHoursTitle = model.WorkingHoursTitle;
            contact.WorkingHours1 = model.WorkingHours1;
            contact.WorkingHours2 = model.WorkingHours2;
            contact.WorkingHours3 = model.WorkingHours3;

            // Map
            contact.MapEmbedUrl = model.MapEmbedUrl;

            contact.updateDateTime = DateTime.Now;
            db.SaveChanges();

            msg.success = true;
            msg.style = "success";
            msg.info = "<br>--- İletişim sayfası güncellendi. ---";
            msg.alert = "Başarılı";
            TempData["message"] = msg;

            return RedirectToAction("settings");
        }

        // GET: Admin/Contact/MailSettings
        public ActionResult MailSettings()
        {
            message msg = new message();
            ViewBag.message = TempData["message"];

            MailSettingsViewModel model;

            try
            {
                // Önce veritabanından oku
                EntityDb db = new EntityDb();
                var mailSettings = db.MailSettings.OrderByDescending(x => x.updateDateTime ?? x.addDateTime).FirstOrDefault();

                if (mailSettings != null)
                {
                    // Veritabanından al
                    model = new MailSettingsViewModel
                    {
                        SmtpHost = mailSettings.SmtpHost ?? "",
                        SmtpPort = mailSettings.SmtpPort ?? "587",
                        SmtpEnableSsl = mailSettings.SmtpEnableSsl ? "true" : "false",
                        SmtpUser = mailSettings.SmtpUser ?? "",
                        SmtpPassword = "", // Güvenlik için şifreyi gösterme
                        SmtpFrom = mailSettings.SmtpFrom ?? "",
                        SmtpTo = mailSettings.SmtpTo ?? ""
                    };
                }
                else
                {
                    // Veritabanında yoksa Web.config'den oku
                    model = new MailSettingsViewModel
                    {
                        SmtpHost = ConfigurationManager.AppSettings["SmtpHost"] ?? "smtp.gmail.com",
                        SmtpPort = ConfigurationManager.AppSettings["SmtpPort"] ?? "587",
                        SmtpEnableSsl = ConfigurationManager.AppSettings["SmtpEnableSsl"] ?? "true",
                        SmtpUser = ConfigurationManager.AppSettings["SmtpUser"] ?? "",
                        SmtpPassword = "",
                        SmtpFrom = ConfigurationManager.AppSettings["SmtpFrom"] ?? "",
                        SmtpTo = ConfigurationManager.AppSettings["SmtpTo"] ?? ""
                    };
                }
            }
            catch
            {
                // Hata durumunda Web.config'den oku
                model = new MailSettingsViewModel
                {
                    SmtpHost = ConfigurationManager.AppSettings["SmtpHost"] ?? "smtp.gmail.com",
                    SmtpPort = ConfigurationManager.AppSettings["SmtpPort"] ?? "587",
                    SmtpEnableSsl = ConfigurationManager.AppSettings["SmtpEnableSsl"] ?? "true",
                    SmtpUser = ConfigurationManager.AppSettings["SmtpUser"] ?? "",
                    SmtpPassword = "",
                    SmtpFrom = ConfigurationManager.AppSettings["SmtpFrom"] ?? "",
                    SmtpTo = ConfigurationManager.AppSettings["SmtpTo"] ?? ""
                };
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult MailSettings(MailSettingsViewModel model)
        {
            message msg = new message();

            // Validasyon
            if (model == null)
            {
                msg.ismessage = true;
                msg.style = "danger";
                msg.alert = "Hata!";
                msg.info = "<br>Geçersiz form verisi.";
                TempData["message"] = msg;
                return RedirectToAction("MailSettings");
            }

            if (string.IsNullOrWhiteSpace(model.SmtpHost) || string.IsNullOrWhiteSpace(model.SmtpPort) || 
                string.IsNullOrWhiteSpace(model.SmtpUser) || string.IsNullOrWhiteSpace(model.SmtpFrom) || 
                string.IsNullOrWhiteSpace(model.SmtpTo))
            {
                msg.ismessage = true;
                msg.style = "danger";
                msg.alert = "Hata!";
                msg.info = "<br>Lütfen tüm zorunlu alanları doldurun.";
                TempData["message"] = msg;
                return View(model);
            }

            try
            {
                // Veritabanına kaydet (Web.config'e yazma izni gerekmez)
                EntityDb db = new EntityDb();
                var mailSettings = db.MailSettings.OrderByDescending(x => x.updateDateTime ?? x.addDateTime).FirstOrDefault();

                if (mailSettings == null)
                {
                    // Yeni kayıt oluştur
                    mailSettings = new MailSettings
                    {
                        addDateTime = DateTime.Now
                    };
                    db.MailSettings.Add(mailSettings);
                }

                // Ayarları güncelle
                mailSettings.SmtpHost = model.SmtpHost;
                mailSettings.SmtpPort = model.SmtpPort;
                mailSettings.SmtpEnableSsl = (model.SmtpEnableSsl ?? "true").ToLower() == "true";
                mailSettings.SmtpUser = model.SmtpUser;
                
                // Şifre değiştirilmişse güncelle (boş değilse)
                if (!string.IsNullOrWhiteSpace(model.SmtpPassword))
                {
                    mailSettings.SmtpPassword = model.SmtpPassword;
                }
                // Şifre boşsa mevcut şifreyi koru (güncelleme yapma)
                
                mailSettings.SmtpFrom = model.SmtpFrom;
                mailSettings.SmtpTo = model.SmtpTo;
                mailSettings.updateDateTime = DateTime.Now;

                db.SaveChanges();

                // İsteğe bağlı: Web.config'i de güncellemeyi dene (başarısız olursa sorun değil)
                try
                {
                    Configuration config = WebConfigurationManager.OpenWebConfiguration("~");
                    AppSettingsSection appSettings = (AppSettingsSection)config.GetSection("appSettings");
                    if (appSettings != null)
                    {
                        UpdateAppSetting(appSettings, "SmtpHost", model.SmtpHost);
                        UpdateAppSetting(appSettings, "SmtpPort", model.SmtpPort);
                        UpdateAppSetting(appSettings, "SmtpEnableSsl", model.SmtpEnableSsl ?? "true");
                        UpdateAppSetting(appSettings, "SmtpUser", model.SmtpUser);
                        if (!string.IsNullOrWhiteSpace(model.SmtpPassword))
                        {
                            UpdateAppSetting(appSettings, "SmtpPassword", model.SmtpPassword);
                        }
                        UpdateAppSetting(appSettings, "SmtpFrom", model.SmtpFrom);
                        UpdateAppSetting(appSettings, "SmtpTo", model.SmtpTo);
                        config.Save(ConfigurationSaveMode.Modified);
                        ConfigurationManager.RefreshSection("appSettings");
                    }
                }
                catch
                {
                    // Web.config güncelleme başarısız olursa sorun değil, veritabanında zaten kayıtlı
                }

                msg.success = true;
                msg.style = "success";
                msg.info = "<br>--- Mail ayarları başarıyla veritabanına kaydedildi. ---";
                msg.alert = "Başarılı";
                TempData["message"] = msg;

                return RedirectToAction("MailSettings");
            }
            catch (Exception ex)
            {
                msg.ismessage = true;
                msg.style = "danger";
                msg.alert = "Hata!";
                msg.info = "<br>Bir hata oluştu: " + ex.Message + "<br><small>Detay: " + ex.GetType().Name + "</small>";
                TempData["message"] = msg;
                return View(model);
            }
        }

        private void UpdateAppSetting(AppSettingsSection appSettings, string key, string value)
        {
            if (appSettings.Settings[key] != null)
            {
                appSettings.Settings[key].Value = value;
            }
            else
            {
                appSettings.Settings.Add(key, value);
            }
        }
    }

    public class MailSettingsViewModel
    {
        public string SmtpHost { get; set; }
        public string SmtpPort { get; set; }
        public string SmtpEnableSsl { get; set; }
        public string SmtpUser { get; set; }
        public string SmtpPassword { get; set; }
        public string SmtpFrom { get; set; }
        public string SmtpTo { get; set; }
    }
}
