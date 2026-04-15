using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace sayaroto.Models
{
    public class Hakkimizda : _meta
    {
        public string Name { get; set; }

        // ===== HERO (Sayar Oto Hakkında) =====
        public string HeroTitle { get; set; }          // Sayar Oto Hakkında
        public string HeroSubTitle { get; set; }       // Yılların Deneyimi
        public string HeroDescription { get; set; }    // Açıklama

        public string MissionTitle { get; set; }       // Misyonumuz
        public string MissionText { get; set; }        // Misyon metni

        public string HeroImage { get; set; }


        // ===== HISTORY (Tarihçemiz) =====
        public string HistoryTitle { get; set; }       // Tarihçemiz
        public string HistoryDescription { get; set; }

        public string HistoryImage { get; set; }


        // ===== TIMELINE (Sağ taraf 4 madde) =====
        public string TimelineItem1Title { get; set; }       // Kuruluş...
        public string TimelineItem1Description { get; set; }

        public string TimelineItem2Title { get; set; }       // Gelişim...
        public string TimelineItem2Description { get; set; }

        public string TimelineItem3Title { get; set; }       // Büyüme...
        public string TimelineItem3Description { get; set; }

        public string TimelineItem4Title { get; set; }       // Bugün...
        public string TimelineItem4Description { get; set; }

        // ===== STATS (Alt kırmızı alan 4 kutu) =====
        public string Stat1Value { get; set; }  // 25+
        public string Stat1Label { get; set; }  // Yıllık Deneyim

        public string Stat2Value { get; set; }  // 3k+
        public string Stat2Label { get; set; }  // Mutlu Müşteri

        public string Stat3Value { get; set; }  // 50+
        public string Stat3Label { get; set; }  // Ürün Çeşidi

        public string Stat4Value { get; set; }  // 100%
        public string Stat4Label { get; set; }  // Müşteri Memnuniyeti


    }

}
