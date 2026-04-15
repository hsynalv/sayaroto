using sayaroto.Models;
using sayaroto.TempData;
using sayaroto.Tools;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Description;

namespace sayaroto.Areas.Admin.Controllers
{
    [Filters.AdminAuthorize]
    public class HomeController : Controller
    {
        // GET: Admin/Home
        public ActionResult Index()
        {
            try
            {
                EntityDb db = new EntityDb();

                // İstatistikleri hesapla
                ViewBag.TotalProducts = db.Uruns.Count(x => !x.isDelete);
                ViewBag.ActiveProducts = db.Uruns.Count(x => !x.isDelete && x.isActive);
                ViewBag.TotalSliders = db.Sliders.Count(x => !x.isDelete);
                ViewBag.ActiveSliders = db.Sliders.Count(x => !x.isDelete && x.isActive);

                // Son eklenen ürünler (5 adet)
                ViewBag.RecentProducts = db.Uruns
                    .Where(x => !x.isDelete)
                    .OrderByDescending(x => x.addDateTime)
                    .Take(5)
                    .Select(x => new { x.Title, x.addDateTime, x.isActive })
                    .ToList();

                // Son eklenen slider'lar (5 adet)
                ViewBag.RecentSliders = db.Sliders
                    .Where(x => !x.isDelete)
                    .OrderByDescending(x => x.addDateTime)
                    .Take(5)
                    .Select(x => new { x.Title, x.addDateTime, x.isActive })
                    .ToList();
            }
            catch
            {
                // Hata durumunda varsayılan değerler
                ViewBag.TotalProducts = 0;
                ViewBag.ActiveProducts = 0;
                ViewBag.TotalSliders = 0;
                ViewBag.ActiveSliders = 0;
            }

            return View();
        }
        public ActionResult settings()
        {
            message msg = new message();
            ViewBag.message = TempData["message"];
            try
            {
                EntityDb db = new EntityDb();

                // Aktiflik ayarı düzgün çalışsın diye sadece silinmemiş kaydı al,
                // isActive filtresini burada kullanma. Böylece pasif yapsak bile
                // aynı kayıt üzerinden düzenlemeye devam ederiz.
                Anasayfa ansyfa = db.Anasayfas.FirstOrDefault(x => x.isDelete == false);
                if (ansyfa == null)
                {
                    ansyfa = new Anasayfa();
                    ansyfa.isActive = true;
                    ansyfa.addDateTime = DateTime.Now;
                    db.Anasayfas.Add(ansyfa);
                    db.SaveChanges();
                }



                return View(ansyfa);
            }
            catch (Exception ex)
            {
                msg.ismessage = true;
                msg.style = "danger";
                msg.alert = "Hata!";
                msg.info = "Bir Hata Oluştu. Yöneticiyle İletişime Geçin.";
                TempData["message"] = msg;
                return RedirectToAction("index", "Home");
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult settings(Anasayfa cmansyfa)
        {
            EntityDb dB = new EntityDb();
            message msg = new message();
            bool isUpdate = false;
            if (cmansyfa != null)
            {
                Anasayfa ansyfa = dB.Anasayfas.FirstOrDefault(x => !x.isDelete && x.ID == cmansyfa.ID && x.url == cmansyfa.url);
                if (ansyfa != null)
                {
                    if (ansyfa.Name != cmansyfa.Name)
                    {
                        ansyfa.Name = cmansyfa.Name;
                        cmansyfa.url = doseo.replace(cmansyfa.Name);
                        if (!dB.Anasayfas.Any(x => !x.isDelete && x.ID != ansyfa.ID && x.url == cmansyfa.url))
                        {
                            ansyfa.url = cmansyfa.url;
                        }
                        else
                        {
                            msg.success = true;
                            msg.style = "warning";
                            msg.info = "<br>* " + cmansyfa.Name + " için bu url kullanılamaz.";
                            msg.alert = "Uyarı";
                            ViewBag.message = msg;

                            return View(cmansyfa);
                        }
                        isUpdate = true;
                        msg.info = msg.info + "<br>* Anasayfa adı güncellendi.";
                    }

                    if (ansyfa.isActive != cmansyfa.isActive)
                    {
                        ansyfa.isActive = cmansyfa.isActive;
                        isUpdate = true;
                        if (ansyfa.isActive)
                        {
                            msg.info = msg.info + "<br>* Anasayfa yayınlandı.";
                        }
                        else
                        {
                            msg.info = msg.info + "<br>* Anasayfa yayından kaldırıldı..";
                        }
                    }



                    if (ansyfa.m_canonicallink != cmansyfa.m_canonicallink)
                    {
                        ansyfa.m_canonicallink = cmansyfa.m_canonicallink;
                        isUpdate = true;
                        msg.info = msg.info + "<br>* Arama Motorları (Seo) için orjinal sayfa (meta canonical) güncellendi.";
                    }
                    if (ansyfa.m_title != cmansyfa.m_title)
                    {
                        ansyfa.m_title = cmansyfa.m_title;
                        isUpdate = true;
                        msg.info = msg.info + "<br>* Arama Motorları (Seo) için başlık (head title) güncellendi.";
                    }
                    if (ansyfa.m_description != cmansyfa.m_description)
                    {
                        ansyfa.m_description = cmansyfa.m_description;
                        isUpdate = true;
                        msg.info = msg.info + "<br>* Arama Motorları (Seo) için açıklama (meta description) güncellendi";
                    }
                    if (ansyfa.m_keywords != cmansyfa.m_keywords)
                    {
                        ansyfa.m_keywords = cmansyfa.m_keywords;
                        isUpdate = true;
                        msg.info = msg.info + "<br>* Arama Motorları (Seo) için Anahtar Kelime (meta keywords) güncellendi";
                    }
                    if (isUpdate)
                    {
                        ansyfa.updateDateTime = DateTime.Now;
                        dB.SaveChanges();
                        msg.success = true;
                        msg.style = "success";
                        msg.info = msg.info + "<br>--- Anasayfa sayfası güncellendi.---";
                        msg.alert = "Başarılı";
                        TempData["message"] = msg;

                        return RedirectToAction("settings");
                    }
                    else
                    {
                        msg.success = true;
                        msg.style = "warning";
                        msg.info = "<br>* Anasayfa sayfası için hiç bir düzenleme yapılmadı.";
                        msg.alert = "Uyarı";
                        ViewBag.message = msg;

                        TempData["message"] = msg;

                        return RedirectToAction("settings");
                    }
                }
                else
                {
                    msg.success = true;
                    msg.style = "danger";
                    msg.info = "<br>* Düzenlemek istediğiniz Anasayfa sayfası bulunamıyor. Silinmiş olabilir. Aksi halde yazılımcı firmanıza başvurunuz.";
                    msg.alert = "Hata";
                    TempData["message"] = msg;
                    return RedirectToAction("settings");
                }
            }
            else
            {
                msg.success = true;
                msg.style = "danger";
                msg.info = "<br>* Düzenlemek istediğiniz Anasayfa sayfası bulunamıyor. Silinmiş olabilir. Aksi halde yazılımcı firmanıza başvurunuz.";
                msg.alert = "Hata";
                TempData["message"] = msg;
                return RedirectToAction("settings");
            }
        }
    }
}