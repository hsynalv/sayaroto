using System;
using System.ComponentModel.DataAnnotations;

namespace sayaroto.Models
{
    /// <summary>
    /// Site genel ayarları için model
    /// Logo, favicon, sosyal medya linkleri, footer bilgileri vb.
    /// </summary>
    public class SiteSettings
    {
        [Key]
        public int ID { get; set; }

        // Logo
        public string LogoPath { get; set; }
        public string LogoAltText { get; set; }

        // Favicon
        public string FaviconPath { get; set; }

        // Site Bilgileri
        public string SiteTitle { get; set; }
        public string SiteDescription { get; set; }
        public string SiteKeywords { get; set; }

        // İletişim Bilgileri (Footer için)
        public string FooterText { get; set; }
        public string CopyrightText { get; set; }

        // Sosyal Medya
        public string FacebookUrl { get; set; }
        public string InstagramUrl { get; set; }
        public string TwitterUrl { get; set; }
        public string LinkedInUrl { get; set; }
        public string YouTubeUrl { get; set; }
        public string WhatsAppNumber { get; set; }

        // Diğer
        public string GoogleAnalyticsCode { get; set; }

        public DateTime addDateTime { get; set; }
        public DateTime? updateDateTime { get; set; }
    }
}




