using sayaroto.Models;
using sayaroto.TempData;
using System;
using System.Linq;
using System.Web.Mvc;

namespace sayaroto.Areas.Admin.Controllers
{
    [Filters.AdminAuthorize]
    public class ContactMessagesController : Controller
    {
        // GET: Admin/ContactMessages
        public ActionResult Index()
        {
            message msg = new message();
            ViewBag.message = TempData["message"];

            try
            {
                EntityDb db = new EntityDb();
                
                // Tablo yoksa boş liste döndür
                try
                {
                    var messages = db.ContactMessages
                        .Where(x => !x.isDelete)
                        .OrderByDescending(x => x.addDateTime)
                        .ToList();

                    return View(messages);
                }
                catch (System.Data.Entity.Core.EntityException)
                {
                    // Tablo yoksa boş liste göster
                    msg.ismessage = true;
                    msg.style = "warning";
                    msg.alert = "Uyarı!";
                    msg.info = "Veritabanı tablosu henüz oluşturulmamış. Lütfen 'Update-Database' komutunu çalıştırın.";
                    ViewBag.message = msg;
                    return View(new System.Collections.Generic.List<ContactMessage>());
                }
            }
            catch (Exception ex)
            {
                msg.ismessage = true;
                msg.style = "danger";
                msg.alert = "Hata!";
                msg.info = "Bir hata oluştu: " + ex.Message + "<br><small>Detay: " + ex.GetType().Name + "</small>";
                ViewBag.message = msg;
                return View(new System.Collections.Generic.List<ContactMessage>());
            }
        }

        // GET: Admin/ContactMessages/Details/5
        public ActionResult Details(int id)
        {
            try
            {
                EntityDb db = new EntityDb();
                var message = db.ContactMessages.FirstOrDefault(x => x.ID == id && !x.isDelete);

                if (message == null)
                {
                    return HttpNotFound();
                }

                // Mesajı okundu olarak işaretle
                if (!message.IsRead)
                {
                    message.IsRead = true;
                    message.ReadDateTime = DateTime.Now;
                    db.SaveChanges();
                }

                return View(message);
            }
            catch
            {
                return RedirectToAction("Index");
            }
        }

        // POST: Admin/ContactMessages/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            message msg = new message();
            try
            {
                EntityDb db = new EntityDb();
                var message = db.ContactMessages.FirstOrDefault(x => x.ID == id && !x.isDelete);

                if (message != null)
                {
                    message.isDelete = true;
                    message.updateDateTime = DateTime.Now;
                    db.SaveChanges();

                    msg.success = true;
                    msg.style = "success";
                    msg.info = "Mesaj başarıyla silindi.";
                    msg.alert = "Başarılı";
                }
                else
                {
                    msg.ismessage = true;
                    msg.style = "danger";
                    msg.info = "Mesaj bulunamadı.";
                    msg.alert = "Hata!";
                }
            }
            catch
            {
                msg.ismessage = true;
                msg.style = "danger";
                msg.info = "Mesaj silinirken bir hata oluştu.";
                msg.alert = "Hata!";
            }

            TempData["message"] = msg;
            return RedirectToAction("Index");
        }

        // POST: Admin/ContactMessages/MarkAsRead/5
        [HttpPost]
        public ActionResult MarkAsRead(int id)
        {
            try
            {
                EntityDb db = new EntityDb();
                var message = db.ContactMessages.FirstOrDefault(x => x.ID == id && !x.isDelete);

                if (message != null)
                {
                    message.IsRead = true;
                    message.ReadDateTime = DateTime.Now;
                    db.SaveChanges();
                    return Json(new { success = true });
                }

                return Json(new { success = false });
            }
            catch
            {
                return Json(new { success = false });
            }
        }
    }
}

