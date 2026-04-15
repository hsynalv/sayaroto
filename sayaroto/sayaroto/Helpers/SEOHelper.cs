using System;
using System.Text;
using System.Web;

namespace sayaroto.Helpers
{
    public static class SEOHelper
    {
        /// <summary>
        /// Site base URL'ini döndürür
        /// </summary>
        public static string GetBaseUrl()
        {
            var request = HttpContext.Current.Request;
            var host = request.Url.Host.ToLower();
            
            // Localhost ise production URL kullan (veya boş döndür)
            if (host.Contains("localhost") || host.Contains("127.0.0.1"))
            {
                // Production domain'i buraya ekleyin
                // return "https://www.sayaroto.com"; // Örnek
            }
            
            var baseUrl = string.Format("{0}://{1}{2}", 
                request.Url.Scheme, 
                request.Url.Authority, 
                request.ApplicationPath.TrimEnd('/'));
            return baseUrl;
        }

        /// <summary>
        /// Tam URL oluşturur
        /// </summary>
        public static string GetFullUrl(string relativePath)
        {
            var baseUrl = GetBaseUrl();
            if (!relativePath.StartsWith("/"))
                relativePath = "/" + relativePath;
            return baseUrl + relativePath;
        }

        /// <summary>
        /// Organization Schema JSON-LD oluşturur
        /// </summary>
        public static string GetOrganizationSchema()
        {
            var baseUrl = GetBaseUrl();
            var schema = new StringBuilder();
            schema.AppendLine("{");
            schema.AppendLine("  \"@context\": \"https://schema.org\",");
            schema.AppendLine("  \"@type\": \"Organization\",");
            schema.AppendLine("  \"name\": \"Sayar Oto\",");
            schema.AppendLine("  \"url\": \"" + baseUrl + "\",");
            schema.AppendLine("  \"logo\": \"" + GetFullUrl("/Content/assets/img/logo.png") + "\",");
            schema.AppendLine("  \"description\": \"Engelli otomobil kullanma aparatları konusunda uzman ekibimizle hizmetinizdeyiz.\",");
            schema.AppendLine("  \"address\": {");
            schema.AppendLine("    \"@type\": \"PostalAddress\",");
            schema.AppendLine("    \"streetAddress\": \"Topçular, No:49, Eyüp Sultan Blv\",");
            schema.AppendLine("    \"addressLocality\": \"Eyüpsultan\",");
            schema.AppendLine("    \"addressRegion\": \"İstanbul\",");
            schema.AppendLine("    \"postalCode\": \"34055\",");
            schema.AppendLine("    \"addressCountry\": \"TR\"");
            schema.AppendLine("  },");
            schema.AppendLine("  \"contactPoint\": {");
            schema.AppendLine("    \"@type\": \"ContactPoint\",");
            schema.AppendLine("    \"telephone\": \"+90-212-612-6565\",");
            schema.AppendLine("    \"contactType\": \"customer service\",");
            schema.AppendLine("    \"areaServed\": \"TR\",");
            schema.AppendLine("    \"availableLanguage\": \"Turkish\"");
            schema.AppendLine("  }");
            schema.Append("}");
            return schema.ToString();
        }

        /// <summary>
        /// LocalBusiness Schema JSON-LD oluşturur
        /// </summary>
        public static string GetLocalBusinessSchema()
        {
            var baseUrl = GetBaseUrl();
            var schema = new StringBuilder();
            schema.AppendLine("{");
            schema.AppendLine("  \"@context\": \"https://schema.org\",");
            schema.AppendLine("  \"@type\": \"LocalBusiness\",");
            schema.AppendLine("  \"name\": \"Sayar Oto\",");
            schema.AppendLine("  \"image\": \"" + GetFullUrl("/Content/assets/img/logo.png") + "\",");
            schema.AppendLine("  \"@id\": \"" + baseUrl + "\",");
            schema.AppendLine("  \"url\": \"" + baseUrl + "\",");
            schema.AppendLine("  \"telephone\": \"02126126565\",");
            schema.AppendLine("  \"priceRange\": \"$$\",");
            schema.AppendLine("  \"address\": {");
            schema.AppendLine("    \"@type\": \"PostalAddress\",");
            schema.AppendLine("    \"streetAddress\": \"Topçular, No:49, Eyüp Sultan Blv\",");
            schema.AppendLine("    \"addressLocality\": \"Eyüpsultan\",");
            schema.AppendLine("    \"addressRegion\": \"İstanbul\",");
            schema.AppendLine("    \"postalCode\": \"34055\",");
            schema.AppendLine("    \"addressCountry\": \"TR\"");
            schema.AppendLine("  },");
            schema.AppendLine("  \"geo\": {");
            schema.AppendLine("    \"@type\": \"GeoCoordinates\",");
            schema.AppendLine("    \"latitude\": 41.03934745218376,");
            schema.AppendLine("    \"longitude\": 28.92425973513218");
            schema.AppendLine("  },");
            schema.AppendLine("  \"openingHoursSpecification\": [");
            schema.AppendLine("    {");
            schema.AppendLine("      \"@type\": \"OpeningHoursSpecification\",");
            schema.AppendLine("      \"dayOfWeek\": [");
            schema.AppendLine("        \"Monday\",");
            schema.AppendLine("        \"Tuesday\",");
            schema.AppendLine("        \"Wednesday\",");
            schema.AppendLine("        \"Thursday\",");
            schema.AppendLine("        \"Friday\"");
            schema.AppendLine("      ],");
            schema.AppendLine("      \"opens\": \"08:30\",");
            schema.AppendLine("      \"closes\": \"18:00\"");
            schema.AppendLine("    },");
            schema.AppendLine("    {");
            schema.AppendLine("      \"@type\": \"OpeningHoursSpecification\",");
            schema.AppendLine("      \"dayOfWeek\": \"Saturday\",");
            schema.AppendLine("      \"opens\": \"08:30\",");
            schema.AppendLine("      \"closes\": \"15:00\"");
            schema.AppendLine("    }");
            schema.AppendLine("  ],");
            schema.AppendLine("  \"sameAs\": [");
            schema.AppendLine("    \"https://www.facebook.com/sayaroto\",");
            schema.AppendLine("    \"https://www.instagram.com/sayaroto\",");
            schema.AppendLine("    \"https://www.youtube.com/sayaroto\"");
            schema.AppendLine("  ]");
            schema.Append("}");
            return schema.ToString();
        }

        /// <summary>
        /// BreadcrumbList Schema JSON-LD oluşturur
        /// </summary>
        public static string GetBreadcrumbSchema(string[] items)
        {
            var baseUrl = GetBaseUrl();
            var schema = new StringBuilder();
            schema.AppendLine("{");
            schema.AppendLine("  \"@context\": \"https://schema.org\",");
            schema.AppendLine("  \"@type\": \"BreadcrumbList\",");
            schema.AppendLine("  \"itemListElement\": [");
            
            for (int i = 0; i < items.Length; i++)
            {
                var parts = items[i].Split('|');
                var name = parts[0];
                var url = parts.Length > 1 ? parts[1] : baseUrl;
                
                schema.AppendLine("    {");
                schema.AppendLine("      \"@type\": \"ListItem\",");
                schema.AppendLine("      \"position\": " + (i + 1) + ",");
                schema.AppendLine("      \"name\": \"" + name + "\",");
                schema.AppendLine("      \"item\": \"" + url + "\"");
                schema.Append("    }");
                
                if (i < items.Length - 1)
                    schema.Append(",");
                schema.AppendLine();
            }
            
            schema.AppendLine("  ]");
            schema.Append("}");
            return schema.ToString();
        }

        /// <summary>
        /// WebSite Schema JSON-LD oluşturur (arama kutusu için)
        /// </summary>
        public static string GetWebSiteSchema()
        {
            var baseUrl = GetBaseUrl();
            var schema = new StringBuilder();
            schema.AppendLine("{");
            schema.AppendLine("  \"@context\": \"https://schema.org\",");
            schema.AppendLine("  \"@type\": \"WebSite\",");
            schema.AppendLine("  \"name\": \"Sayar Oto\",");
            schema.AppendLine("  \"url\": \"" + baseUrl + "\",");
            schema.AppendLine("  \"potentialAction\": {");
            schema.AppendLine("    \"@type\": \"SearchAction\",");
            schema.AppendLine("    \"target\": \"" + baseUrl + "/arama?q={search_term_string}\",");
            schema.AppendLine("    \"query-input\": \"required name=search_term_string\"");
            schema.AppendLine("  }");
            schema.Append("}");
            return schema.ToString();
        }
    }
}



