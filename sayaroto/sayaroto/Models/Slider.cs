using System;

namespace sayaroto.Models
{
    /// <summary>
    /// Anasayfa slider modeli
    /// </summary>
    public class Slider : _base
    {
        /// <summary>
        /// Slider başlığı (ana metin)
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Slider alt başlığı (span içindeki kısım)
        /// </summary>
        public string SubTitle { get; set; }

        /// <summary>
        /// Slider etiketi (örn: #SayarOto)
        /// </summary>
        public string Tag { get; set; }

        /// <summary>
        /// 1. Buton metni
        /// </summary>
        public string Button1Text { get; set; }

        /// <summary>
        /// 1. Buton URL'i
        /// </summary>
        public string Button1Url { get; set; }

        /// <summary>
        /// 2. Buton metni
        /// </summary>
        public string Button2Text { get; set; }

        /// <summary>
        /// 2. Buton URL'i
        /// </summary>
        public string Button2Url { get; set; }

        /// <summary>
        /// Sıralama numarası (küçükten büyüğe)
        /// </summary>
        public int OrderNo { get; set; }

        /// <summary>
        /// Slider aktif mi?
        /// </summary>
        public bool isActive { get; set; }
    }
}



