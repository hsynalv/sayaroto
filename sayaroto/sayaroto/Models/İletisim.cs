using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace sayaroto.Models
{
    public class İletisim : _meta
    {
        public string Name { get; set; }

        // Form Başlığı
        public string FormTitle { get; set; }

        // Adres Bilgileri
        public string AddressTitle { get; set; }
        public string Address { get; set; }
         
        // Telefon Bilgileri
        public string PhoneTitle { get; set; }
        public string Phone1 { get; set; }
        public string Phone2 { get; set; }
        public string Phone3 { get; set; }
        public string Phone4 { get; set; }

        // Çalışma Saatleri
        public string WorkingHoursTitle { get; set; }
        public string WorkingHours1 { get; set; }
        public string WorkingHours2 { get; set; }
        public string WorkingHours3 { get; set; }

        // Harita
        public string MapEmbedUrl { get; set; }
    }
}

