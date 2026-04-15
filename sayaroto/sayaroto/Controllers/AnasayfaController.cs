using sayaroto.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace sayaroto.Controllers
{
    public class AnasayfaController : Controller
    {
        // GET: Anasayfa
        public ActionResult Index()
        {
            EntityDb db = new EntityDb();
            Anasayfa asyfa = db.Anasayfas.FirstOrDefault();
            
            // Slider'ları ViewBag ile gönder
            var sliders = db.Sliders
                .Where(x => !x.isDelete && x.isActive)
                .OrderBy(x => x.OrderNo)
                .ToList();
            ViewBag.Sliders = sliders;
            
            // Ürünleri ViewBag ile gönder (anasayfada gösterilecek)
            // Sadece aktif ve silinmemiş ürünleri getir
            var products = db.Uruns
                .Where(x => !x.isDelete && x.isActive)
                .OrderBy(x => x.OrderNo)
                .ThenBy(x => x.Title)
                .ToList();
            
            // Debug: Tüm ürünleri kontrol et (geçici)
            var allProducts = db.Uruns.Where(x => !x.isDelete).ToList();
            ViewBag.DebugProducts = allProducts; // Debug için
            
            ViewBag.Products = products;
            
            return View(asyfa);
        }
    }
}