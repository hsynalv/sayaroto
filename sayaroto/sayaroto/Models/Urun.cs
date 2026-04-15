using System;

namespace sayaroto.Models
{
    /// <summary>
    /// Ürünler için temel model.
    /// Kategori yok; tüm ürünler tek listede gösterilecek.
    /// Her ürün için başlık, açıklama ve 3 adet görsel alanı vardır.
    /// </summary>
    public class Urun : _meta
    {

        public String Name { get; set; }

        /// <summary>
        /// Ürün başlığı
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Ürün kısa / orta açıklaması (HTML kabul edilebilir)
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Ana görsel (listede görünen ve carousel 1. görsel)
        /// </summary>
        public string Image1 { get; set; }

        /// <summary>
        /// İkinci görsel (carousel 2. görsel)
        /// </summary>
        public string Image2 { get; set; }

        /// <summary>
        /// Üçüncü görsel (carousel 3. görsel)
        /// </summary>
        public string Image3 { get; set; }

        /// <summary>
        /// Listede sıralama için (küçükten büyüğe)
        /// </summary>
        public int OrderNo { get; set; }

        /// <summary>
        /// Ürün aktif mi? (frontend'de gösterilsin mi)
        /// </summary>
        public bool isActive { get; set; }

        /// <summary>
        /// Hero bölümü başlığı
        /// </summary>
        public string HeroTitle { get; set; }

        /// <summary>
        /// Hero bölümü alt başlık
        /// </summary>
        public string HeroSubTitle { get; set; }

        /// <summary>
        /// Hero bölümü açıklama
        /// </summary>
        public string HeroDescription { get; set; }

        /// <summary>
        /// Hero bölümü görseli
        /// </summary>
        public string HeroImage { get; set; }
    }
}


