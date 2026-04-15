using System;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using sayaroto.Models;

namespace sayaroto.Controllers
{
    public class SEOController : Controller
    {
        /// <summary>
        /// Robots.txt dosyası
        /// </summary>
        public ActionResult Robots()
        {
            var host = Request.Url.Host.ToLower();
            
            // Localhost ise sitemap URL ekleme
            var robotsContent = new StringBuilder();
            robotsContent.AppendLine("User-agent: *");
            robotsContent.AppendLine("Allow: /");
            robotsContent.AppendLine("Disallow: /Admin/");
            robotsContent.AppendLine("Disallow: /Areas/Admin/");
            robotsContent.AppendLine("Disallow: /Uploads/temp/");
            robotsContent.AppendLine("Disallow: /bin/");
            robotsContent.AppendLine("Disallow: /obj/");
            robotsContent.AppendLine("Disallow: /packages/");
            
            // Sadece production domain'de sitemap ekle
            if (!host.Contains("localhost") && !host.Contains("127.0.0.1"))
            {
                var baseUrl = Request.Url.Scheme + "://" + Request.Url.Authority + Request.ApplicationPath.TrimEnd('/');
                var sitemapUrl = baseUrl + "/sitemap.xml";
                robotsContent.AppendLine("");
                robotsContent.AppendLine("Sitemap: " + sitemapUrl);
            }
            
            Response.ContentType = "text/plain";
            Response.ContentEncoding = Encoding.UTF8;
            
            return Content(robotsContent.ToString());
        }

        /// <summary>
        /// XML Sitemap oluşturur
        /// </summary>
        public ActionResult Sitemap()
        {
            var host = Request.Url.Host.ToLower();
            
            // Localhost ise boş sitemap döndür
            if (host.Contains("localhost") || host.Contains("127.0.0.1"))
            {
                Response.ContentType = "application/xml";
                Response.ContentEncoding = Encoding.UTF8;
                return Content("<?xml version=\"1.0\" encoding=\"UTF-8\"?><urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\"></urlset>");
            }
            
            var baseUrl = Request.Url.Scheme + "://" + Request.Url.Authority + Request.ApplicationPath.TrimEnd('/');
            var sitemap = new StringBuilder();
            
            sitemap.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
            sitemap.AppendLine("<urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\"");
            sitemap.AppendLine("        xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"");
            sitemap.AppendLine("        xsi:schemaLocation=\"http://www.sitemaps.org/schemas/sitemap/0.9");
            sitemap.AppendLine("        http://www.sitemaps.org/schemas/sitemap/0.9/sitemap.xsd\">");
            
            // Anasayfa
            sitemap.AppendLine("  <url>");
            sitemap.AppendLine("    <loc>" + baseUrl + "/</loc>");
            sitemap.AppendLine("    <lastmod>" + DateTime.Now.ToString("yyyy-MM-dd") + "</lastmod>");
            sitemap.AppendLine("    <changefreq>daily</changefreq>");
            sitemap.AppendLine("    <priority>1.0</priority>");
            sitemap.AppendLine("  </url>");
            
            // Hakkımızda
            sitemap.AppendLine("  <url>");
            sitemap.AppendLine("    <loc>" + baseUrl + "/Hakkimizda</loc>");
            sitemap.AppendLine("    <lastmod>" + DateTime.Now.ToString("yyyy-MM-dd") + "</lastmod>");
            sitemap.AppendLine("    <changefreq>monthly</changefreq>");
            sitemap.AppendLine("    <priority>0.8</priority>");
            sitemap.AppendLine("  </url>");
            
            // Ürünler
            sitemap.AppendLine("  <url>");
            sitemap.AppendLine("    <loc>" + baseUrl + "/Urunler</loc>");
            sitemap.AppendLine("    <lastmod>" + DateTime.Now.ToString("yyyy-MM-dd") + "</lastmod>");
            sitemap.AppendLine("    <changefreq>weekly</changefreq>");
            sitemap.AppendLine("    <priority>0.9</priority>");
            sitemap.AppendLine("  </url>");
            
            // İletişim
            sitemap.AppendLine("  <url>");
            sitemap.AppendLine("    <loc>" + baseUrl + "/İletisim</loc>");
            sitemap.AppendLine("    <lastmod>" + DateTime.Now.ToString("yyyy-MM-dd") + "</lastmod>");
            sitemap.AppendLine("    <changefreq>monthly</changefreq>");
            sitemap.AppendLine("    <priority>0.7</priority>");
            sitemap.AppendLine("  </url>");
            
            // Aktif ürünler (gelecekte ürün detay sayfaları için)
            try
            {
                EntityDb db = new EntityDb();
                var activeProducts = db.Uruns
                    .Where(x => !x.isDelete && x.isActive)
                    .OrderBy(x => x.OrderNo)
                    .ToList();
                
                foreach (var product in activeProducts)
                {
                    // Şimdilik sadece ürün listesi var, detay sayfası yok
                    // Gelecekte ürün detay sayfaları eklendiğinde buraya eklenebilir
                }
            }
            catch
            {
                // Hata durumunda sessizce devam et
            }
            
            sitemap.AppendLine("</urlset>");
            
            Response.ContentType = "application/xml";
            Response.ContentEncoding = Encoding.UTF8;
            
            return Content(sitemap.ToString());
        }
    }
}



