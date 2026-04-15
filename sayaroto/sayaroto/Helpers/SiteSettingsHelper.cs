using sayaroto.Models;
using System;
using System.Linq;
using System.Web;

namespace sayaroto.Helpers
{
    public static class SiteSettingsHelper
    {
        private static SiteSettings _cachedSettings = null;
        private static DateTime _cacheTime = DateTime.MinValue;
        private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(5); // 5 dakika cache

        public static SiteSettings GetSettings()
        {
            // Cache kontrolü
            if (_cachedSettings != null && (DateTime.Now - _cacheTime) < CacheDuration)
            {
                return _cachedSettings;
            }

            try
            {
                EntityDb db = new EntityDb();
                var settings = db.SiteSettings
                    .OrderByDescending(x => x.updateDateTime ?? x.addDateTime)
                    .FirstOrDefault();

                if (settings == null)
                {
                    // Varsayılan ayarlar
                    settings = new SiteSettings
                    {
                        SiteTitle = "Sayar Oto",
                        LogoPath = "Content/assets/img/logo.png",
                        LogoAltText = "Sayar Oto Logo",
                        FaviconPath = "Content/assets/img/favicon.png",
                        FooterText = "Sayar Oto ile artık engelliler de trafikte yer almaktadır. Engelli otomobil kullanma aparatları konusunda uzman ekibimizle hizmetinizdeyiz.",
                        CopyrightText = "© " + DateTime.Now.Year + " Sayar Oto. Tüm Hakları Saklıdır."
                    };
                }

                // Cache'e kaydet
                _cachedSettings = settings;
                _cacheTime = DateTime.Now;

                return settings;
            }
            catch
            {
                // Hata durumunda varsayılan ayarları döndür
                return new SiteSettings
                {
                    SiteTitle = "Sayar Oto",
                    LogoPath = "Content/assets/img/logo.png",
                    LogoAltText = "Sayar Oto Logo",
                    FaviconPath = "Content/assets/img/favicon.png",
                    FooterText = "Sayar Oto ile artık engelliler de trafikte yer almaktadır. Engelli otomobil kullanma aparatları konusunda uzman ekibimizle hizmetinizdeyiz.",
                    CopyrightText = "© " + DateTime.Now.Year + " Sayar Oto. Tüm Hakları Saklıdır."
                };
            }
        }

        public static void ClearCache()
        {
            _cachedSettings = null;
            _cacheTime = DateTime.MinValue;
        }
    }
}




