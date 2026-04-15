using sayaroto.Models;
using sayaroto.TempData;
using System;
using System.Linq;
using System.Web.Mvc;

namespace sayaroto.Areas.Admin.Controllers
{
    [Filters.AdminAuthorize]
    public class SliderController : Controller
    {
        // GET: Admin/Slider
        public ActionResult Index()
        {
            EntityDb db = new EntityDb();
            var sliders = db.Sliders
                .Where(x => !x.isDelete)
                .OrderBy(x => x.OrderNo)
                .ThenBy(x => x.Title)
                .ToList();

            ViewBag.message = TempData["message"];
            return View(sliders);
        }

        // GET: Admin/Slider/Add
        public ActionResult Add()
        {
            EntityDb db = new EntityDb();

            int nextOrder = 1;
            if (db.Sliders.Any(x => !x.isDelete))
            {
                nextOrder = db.Sliders.Where(x => !x.isDelete).Max(x => x.OrderNo) + 1;
            }

            var model = new Slider
            {
                isActive = true,
                OrderNo = nextOrder
            };

            return View(model);
        }

        // POST: Admin/Slider/Add
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Add(Slider model)
        {
            EntityDb db = new EntityDb();
            message msg = new message();

            if (model == null)
            {
                msg.success = true;
                msg.style = "danger";
                msg.alert = "Hata";
                msg.info = "<br>* Slider bilgileri bulunamadı.";
                ViewBag.message = msg;
                return View();
            }

            if (string.IsNullOrWhiteSpace(model.Title))
            {
                msg.success = true;
                msg.style = "danger";
                msg.alert = "Hata";
                msg.info = "<br>* Başlık gereklidir.";
                ViewBag.message = msg;
                return View(model);
            }

            var slider = new Slider
            {
                Title = model.Title,
                SubTitle = model.SubTitle,
                Tag = model.Tag,
                Button1Text = model.Button1Text,
                Button1Url = model.Button1Url,
                Button2Text = model.Button2Text,
                Button2Url = model.Button2Url,
                OrderNo = model.OrderNo,
                isActive = model.isActive,
                addDateTime = DateTime.Now,
                isDelete = false
            };

            db.Sliders.Add(slider);
            db.SaveChanges();

            msg.success = true;
            msg.style = "success";
            msg.alert = "Başarılı";
            msg.info = "<br>--- Slider eklendi. ---";
            TempData["message"] = msg;

            return RedirectToAction("Index");
        }

        // GET: Admin/Slider/Update/5
        public ActionResult Update(int id)
        {
            EntityDb db = new EntityDb();
            message msg = new message();

            var slider = db.Sliders.FirstOrDefault(x => !x.isDelete && x.ID == id);
            if (slider == null)
            {
                msg.success = true;
                msg.style = "danger";
                msg.alert = "Hata";
                msg.info = "<br>* Düzenlemek istediğiniz slider bulunamadı.";
                TempData["message"] = msg;
                return RedirectToAction("Index");
            }

            ViewBag.message = TempData["message"];
            return View(slider);
        }

        // POST: Admin/Slider/Update/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Update(Slider model)
        {
            EntityDb db = new EntityDb();
            message msg = new message();

            if (model == null)
            {
                msg.success = true;
                msg.style = "danger";
                msg.alert = "Hata";
                msg.info = "<br>* Düzenlenecek slider bilgisi bulunamadı.";
                TempData["message"] = msg;
                return RedirectToAction("Index");
            }

            var slider = db.Sliders.FirstOrDefault(x => !x.isDelete && x.ID == model.ID);
            if (slider == null)
            {
                msg.success = true;
                msg.style = "danger";
                msg.alert = "Hata";
                msg.info = "<br>* Düzenlemek istediğiniz slider bulunamıyor. Silinmiş olabilir.";
                TempData["message"] = msg;
                return RedirectToAction("Index");
            }

            if (string.IsNullOrWhiteSpace(model.Title))
            {
                msg.success = true;
                msg.style = "danger";
                msg.alert = "Hata";
                msg.info = "<br>* Başlık gereklidir.";
                TempData["message"] = msg;
                return RedirectToAction("Update", new { id = model.ID });
            }

            // Güncelleme
            slider.Title = model.Title;
            slider.SubTitle = model.SubTitle;
            slider.Tag = model.Tag;
            slider.Button1Text = model.Button1Text;
            slider.Button1Url = model.Button1Url;
            slider.Button2Text = model.Button2Text;
            slider.Button2Url = model.Button2Url;
            slider.OrderNo = model.OrderNo;
            slider.isActive = model.isActive;
            slider.updateDateTime = DateTime.Now;

            db.SaveChanges();

            msg.success = true;
            msg.style = "success";
            msg.alert = "Başarılı";
            msg.info = "<br>--- Slider güncellendi. ---";
            TempData["message"] = msg;

            return RedirectToAction("Index");
        }

        // GET: Admin/Slider/Delete/5
        public ActionResult Delete(int id)
        {
            EntityDb db = new EntityDb();
            message msg = new message();

            var slider = db.Sliders.FirstOrDefault(x => !x.isDelete && x.ID == id);
            if (slider == null)
            {
                msg.success = true;
                msg.style = "danger";
                msg.alert = "Hata";
                msg.info = "<br>* Silmek istediğiniz slider bulunamıyor.";
                TempData["message"] = msg;
                return RedirectToAction("Index");
            }

            slider.isDelete = true;
            slider.updateDateTime = DateTime.Now;
            db.SaveChanges();

            msg.success = true;
            msg.style = "success";
            msg.alert = "Başarılı";
            msg.info = "<br>--- Slider silindi. ---";
            TempData["message"] = msg;

            return RedirectToAction("Index");
        }
    }
}
