using sayaroto.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace sayaroto.Controllers
{
    public class UrunlerController : Controller
    {
        // GET: Urunler
        public ActionResult Index()
        {
            EntityDb db = new EntityDb();
            var products = db.Uruns
                .Where(x => !x.isDelete && x.isActive)
                .OrderBy(x => x.OrderNo)
                .ThenBy(x => x.Title)
                .ToList();

            // Sayfa ayarları için ilk ürünü al (Settings'den gelen hero ve SEO bilgileri)
            var pageSettings = db.Uruns.FirstOrDefault(x => !x.isDelete);
            ViewBag.PageSettings = pageSettings;

            return View(products);
        }
    }
}