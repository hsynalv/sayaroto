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
    public class ProductsController : Controller
    {
        // GET: Admin/Products
        public ActionResult Index()
        {
            EntityDb db = new EntityDb();
            var products = db.Uruns
                .Where(x => !x.isDelete)
                .OrderBy(x => x.OrderNo)
                .ThenBy(x => x.Title)
                .ToList();

            ViewBag.message = TempData["message"];
            return View(products);
        }

        // GET: Admin/Products/Add
        public ActionResult Add()
        {
            EntityDb db = new EntityDb();

            int nextOrder = 1;
            if (db.Uruns.Any(x => !x.isDelete))
            {
                nextOrder = db.Uruns.Where(x => !x.isDelete).Max(x => x.OrderNo) + 1;
            }

            var model = new Urun
            {
                isActive = true,
                OrderNo = nextOrder
            };

            return View(model);
        }

        // POST: Admin/Products/Add
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Add(Urun model)
        {
            EntityDb db = new EntityDb();
            message msg = new message();

            if (model == null)
            {
                msg.success = true;
                msg.style = "danger";
                msg.alert = "Hata";
                msg.info = "<br>* Eklenecek ürün bilgisi bulunamadı.";
                TempData["message"] = msg;
                return RedirectToAction("Index");
            }

            var product = new Urun
            {
                addDateTime = DateTime.Now,
                isDelete = false
            };

            // Temel alanlar
            product.Title = model.Title;
            product.Description = model.Description;
            product.isActive = model.isActive;
            product.OrderNo = model.OrderNo;

            // _meta alanları
            product.Name = model.Title;
            if (!string.IsNullOrWhiteSpace(model.Title))
            {
                product.url = doseo.replace(model.Title);
            }

            // Görseller
            UploadProductImages(product);

            db.Uruns.Add(product);
            db.SaveChanges();

            msg.success = true;
            msg.style = "success";
            msg.alert = "Başarılı";
            msg.info = "<br>--- Ürün eklendi. ---";
            TempData["message"] = msg;

            return RedirectToAction("Index");
        }

        // GET: Admin/Products/Update/5
        public ActionResult Update(int id)
        {
            EntityDb db = new EntityDb();
            var product = db.Uruns.FirstOrDefault(x => !x.isDelete && x.ID == id);

            if (product == null)
            {
                message msg = new message
                {
                    success = true,
                    style = "danger",
                    alert = "Hata",
                    info = "<br>* Düzenlemek istediğiniz ürün bulunamıyor. Silinmiş olabilir."
                };
                TempData["message"] = msg;
                return RedirectToAction("Index");
            }

            return View(product);
        }

        // POST: Admin/Products/Update/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Update(Urun model)
        {
            EntityDb db = new EntityDb();
            message msg = new message();

            if (model == null)
            {
                msg.success = true;
                msg.style = "danger";
                msg.alert = "Hata";
                msg.info = "<br>* Düzenlenecek ürün bilgisi bulunamadı.";
                TempData["message"] = msg;
                return RedirectToAction("Index");
            }

            var product = db.Uruns.FirstOrDefault(x => !x.isDelete && x.ID == model.ID);
            if (product == null)
            {
                msg.success = true;
                msg.style = "danger";
                msg.alert = "Hata";
                msg.info = "<br>* Düzenlemek istediğiniz ürün bulunamıyor. Silinmiş olabilir.";
                TempData["message"] = msg;
                return RedirectToAction("Index");
            }

            // Temel alanlar
            product.Title = model.Title;
            product.Description = model.Description;
            product.isActive = model.isActive;
            product.OrderNo = model.OrderNo;

            // _meta alanları
            product.Name = model.Title;
            if (!string.IsNullOrWhiteSpace(model.Title))
            {
                product.url = doseo.replace(model.Title);
            }

            // Silme checkbox'larını Request.Form'dan oku (daha güvenilir)
            bool del1 = !string.IsNullOrEmpty(Request.Form["DeleteImage1"]) && Request.Form["DeleteImage1"].ToLower() == "true";
            bool del2 = !string.IsNullOrEmpty(Request.Form["DeleteImage2"]) && Request.Form["DeleteImage2"].ToLower() == "true";
            bool del3 = !string.IsNullOrEmpty(Request.Form["DeleteImage3"]) && Request.Form["DeleteImage3"].ToLower() == "true";

            // Silme mesajları için sayaç
            int deletedCount = 0;

            // Görseller (silme ve/veya yeni yükleme)
            if (del1 && !string.IsNullOrEmpty(product.Image1))
            {
                DeleteImageFile(product.Image1);
                product.Image1 = null;
                deletedCount++;
            }
            if (del2 && !string.IsNullOrEmpty(product.Image2))
            {
                DeleteImageFile(product.Image2);
                product.Image2 = null;
                deletedCount++;
            }
            if (del3 && !string.IsNullOrEmpty(product.Image3))
            {
                DeleteImageFile(product.Image3);
                product.Image3 = null;
                deletedCount++;
            }

            // Yeni görselleri yükle
            UploadProductImages(product, false, false, false);

            product.updateDateTime = DateTime.Now;
            db.SaveChanges();

            msg.success = true;
            msg.style = "success";
            msg.alert = "Başarılı";
            msg.info = "<br>--- Ürün güncellendi. ---";
            if (deletedCount > 0)
            {
                msg.info += "<br>* " + deletedCount + " görsel silindi.";
            }
            TempData["message"] = msg;

            return RedirectToAction("Index");
        }

        // GET: Admin/Products/Delete/5
        public ActionResult Delete(int id)
        {
            EntityDb db = new EntityDb();
            message msg = new message();

            var product = db.Uruns.FirstOrDefault(x => !x.isDelete && x.ID == id);
            if (product == null)
            {
                msg.success = true;
                msg.style = "danger";
                msg.alert = "Hata";
                msg.info = "<br>* Silmek istediğiniz ürün bulunamıyor.";
                TempData["message"] = msg;
                return RedirectToAction("Index");
            }

            // Ürün dosyalarını da temizlemeye çalış
            if (!string.IsNullOrEmpty(product.Image1))
            {
                DeleteImageFile(product.Image1);
            }
            if (!string.IsNullOrEmpty(product.Image2))
            {
                DeleteImageFile(product.Image2);
            }
            if (!string.IsNullOrEmpty(product.Image3))
            {
                DeleteImageFile(product.Image3);
            }

            product.isDelete = true;
            product.updateDateTime = DateTime.Now;
            db.SaveChanges();

            msg.success = true;
            msg.style = "success";
            msg.alert = "Başarılı";
            msg.info = "<br>--- Ürün silindi. ---";
            TempData["message"] = msg;

            return RedirectToAction("Index");
        }

        /// <summary>
        /// Ürün için 3 görseli, ~/Uploads/ klasörüne kaydeder.
        /// Input isimleri: Image1, Image2, Image3
        /// Not: Silme işlemi Update action'ında yapılıyor, burada sadece yükleme yapılıyor.
        /// </summary>
        private void UploadProductImages(Urun product, bool deleteImage1 = false, bool deleteImage2 = false, bool deleteImage3 = false)
        {
            // 1. görsel
            HttpPostedFileBase image1 = Request.Files["Image1"];
            if (image1 != null && image1.ContentLength > 0)
            {
                // Eğer mevcut görsel varsa önce sil
                if (!string.IsNullOrEmpty(product.Image1))
                {
                    DeleteImageFile(product.Image1);
                }
                product.Image1 = SaveImageFile(image1);
            }

            // 2. görsel
            HttpPostedFileBase image2 = Request.Files["Image2"];
            if (image2 != null && image2.ContentLength > 0)
            {
                // Eğer mevcut görsel varsa önce sil
                if (!string.IsNullOrEmpty(product.Image2))
                {
                    DeleteImageFile(product.Image2);
                }
                product.Image2 = SaveImageFile(image2);
            }

            // 3. görsel
            HttpPostedFileBase image3 = Request.Files["Image3"];
            if (image3 != null && image3.ContentLength > 0)
            {
                // Eğer mevcut görsel varsa önce sil
                if (!string.IsNullOrEmpty(product.Image3))
                {
                    DeleteImageFile(product.Image3);
                }
                product.Image3 = SaveImageFile(image3);
            }
        }

        private void DeleteImageFile(string fileName)
        {
            try
            {
                if (string.IsNullOrEmpty(fileName))
                    return;

                string uploadPath = Server.MapPath("~/Uploads/");
                if (!Directory.Exists(uploadPath))
                    return;

                string filePath = Path.Combine(uploadPath, fileName);
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }
            catch (Exception ex)
            {
                // Dosya silinemezse log tutulabilir ama uygulamayı bozmasın
                System.Diagnostics.Debug.WriteLine("Görsel silinirken hata: " + ex.Message);
            }
        }

        private string SaveImageFile(HttpPostedFileBase file)
        {
            string fileName = Path.GetFileName(file.FileName);
            string uniqueFileName = Guid.NewGuid() + "_" + fileName;
            string uploadPath = Server.MapPath("~/Uploads/");

            if (!Directory.Exists(uploadPath))
            {
                Directory.CreateDirectory(uploadPath);
            }

            string filePath = Path.Combine(uploadPath, uniqueFileName);
            file.SaveAs(filePath);

            return uniqueFileName;
        }

        // GET: Admin/Products/Settings
        public ActionResult Settings()
        {
            EntityDb db = new EntityDb();
            message msg = new message();
            
            // Tek bir ürün ayarları kaydı tutuyoruz (ilk ürünü kullanıyoruz)
            var firstProduct = db.Uruns.FirstOrDefault(x => !x.isDelete);
            
            if (firstProduct == null)
            {
                msg.success = true;
                msg.style = "warning";
                msg.alert = "Uyarı";
                msg.info = "<br>* Henüz ürün eklenmemiş. Önce bir ürün ekleyin.";
                TempData["message"] = msg;
                return RedirectToAction("Index");
            }

            ViewBag.message = TempData["message"];
            return View(firstProduct);
        }

        // POST: Admin/Products/Settings
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Settings(Urun model)
        {
            EntityDb db = new EntityDb();
            message msg = new message();

            if (model == null || model.ID == 0)
            {
                msg.success = true;
                msg.style = "danger";
                msg.alert = "Hata";
                msg.info = "<br>* Düzenlenecek ürün bilgisi bulunamadı.";
                TempData["message"] = msg;
                return RedirectToAction("Settings");
            }

            var product = db.Uruns.FirstOrDefault(x => !x.isDelete && x.ID == model.ID);
            if (product == null)
            {
                msg.success = true;
                msg.style = "danger";
                msg.alert = "Hata";
                msg.info = "<br>* Ürün bulunamadı.";
                TempData["message"] = msg;
                return RedirectToAction("Settings");
            }

            // Hero alanları (sadece başlık)
            product.HeroTitle = model.HeroTitle;

            // SEO alanları
            product.m_title = model.m_title;
            product.m_description = model.m_description;
            product.m_keywords = model.m_keywords;
            product.m_canonicallink = model.m_canonicallink;

            product.updateDateTime = DateTime.Now;
            db.SaveChanges();

            msg.success = true;
            msg.style = "success";
            msg.alert = "Başarılı";
            msg.info = "<br>--- Ürün sayfa ayarları güncellendi. ---";
            TempData["message"] = msg;

            return RedirectToAction("Settings");
        }
    }
}


