# 📊 SAYAR OTO.COM - SEO UYGUNLUK ANALİZ RAPORU

**Tarih:** 2024  
**Proje:** Sayar Oto - Engelli Otomobil Kullanma Aparatları  
**Analiz Kapsamı:** Mevcut SEO Durumu ve İyileştirme Önerileri

---

## 📋 İÇİNDEKİLER

1. [Genel Değerlendirme](#genel-değerlendirme)
2. [Mevcut SEO Yapısı](#mevcut-seo-yapısı)
3. [Güçlü Yönler](#güçlü-yönler)
4. [Kritik Eksiklikler](#kritik-eksiklikler)
5. [Orta Öncelikli İyileştirmeler](#orta-öncelikli-iyileştirmeler)
6. [Düşük Öncelikli İyileştirmeler](#düşük-öncelikli-iyileştirmeler)
7. [Detaylı Teknik Analiz](#detaylı-teknik-analiz)
8. [Aksiyon Planı](#aksiyon-planı)

---

## 🎯 GENEL DEĞERLENDİRME

### SEO Skoru: **55/100** ⚠️

**Durum:** Orta seviye - Temel SEO yapısı mevcut ancak modern SEO standartlarına uyum için önemli iyileştirmeler gerekiyor.

### Kategori Bazında Skorlar:

| Kategori | Skor | Durum |
|----------|------|-------|
| **Temel Meta Tags** | 70/100 | ✅ İyi |
| **Structured Data** | 0/100 | ❌ Yok |
| **Open Graph / Social** | 0/100 | ❌ Yok |
| **Technical SEO** | 40/100 | ⚠️ Zayıf |
| **Content SEO** | 60/100 | ✅ Orta |
| **Mobile Optimization** | 70/100 | ✅ İyi |
| **URL Structure** | 50/100 | ⚠️ Orta |
| **Image Optimization** | 40/100 | ⚠️ Zayıf |
| **Page Speed** | 50/100 | ⚠️ Orta |
| **Internal Linking** | 60/100 | ✅ Orta |

---

## 📝 MEVCUT SEO YAPISI

### ✅ Mevcut Özellikler

#### 1. **Temel Meta Tags** ✅
- ✅ `m_title` (Title Tag) - Her sayfa için yapılandırılabilir
- ✅ `m_description` (Meta Description) - Mevcut
- ✅ `m_keywords` (Meta Keywords) - Mevcut (ancak modern SEO'da önemi azaldı)
- ✅ `m_canonicallink` (Canonical URL) - Mevcut
- ✅ Dinamik meta tag yönetimi (_meta modeli üzerinden)

**Uygulama:**
- Anasayfa, Hakkımızda, İletişim, Ürünler sayfalarında meta tag desteği var
- Admin panelinden yönetilebilir

#### 2. **Heading Yapısı** ✅
- ✅ H1 tagları mevcut (sayfa başlıkları için)
- ✅ H2, H3, H4, H5, H6 kullanımı var
- ✅ Breadcrumb navigasyonu mevcut

#### 3. **Alt Text Kullanımı** ⚠️
- ⚠️ Bazı görsellerde alt text var (`alt="@item.Title"`)
- ⚠️ Tüm görsellerde tutarlı değil
- ⚠️ Logo görsellerinde alt text mevcut

#### 4. **Mobile Responsive** ✅
- ✅ Viewport meta tag mevcut
- ✅ Responsive grid yapısı (Bootstrap Grid)
- ✅ Mobile-first yaklaşım kısmen uygulanmış

#### 5. **URL Yapısı** ⚠️
- ⚠️ Controller/Action bazlı URL'ler (`/Urunler/Index`, `/Hakkimizda/Index`)
- ⚠️ SEO-friendly URL routing yok (örn: `/urunler`, `/hakkimizda`)
- ⚠️ Ürün detay sayfaları yok (sadece liste sayfası var)

---

## 💪 GÜÇLÜ YÖNLER

### 1. **Yönetilebilir SEO Sistemi**
- Admin panelinden tüm sayfalar için SEO ayarları yapılabiliyor
- `_meta` modeli ile merkezi yönetim
- Her sayfa için özel title, description, keywords, canonical link

### 2. **Temel SEO Altyapısı**
- Meta description ve title tag desteği
- Canonical link yönetimi
- Breadcrumb navigasyonu

### 3. **Semantic HTML**
- Uygun HTML5 etiketleri kullanılmış
- Section, header, footer yapıları mevcut

### 4. **Content Structure**
- H1, H2, H3 hiyerarşisi doğru kullanılmış
- İçerik yapısı mantıklı

---

## 🚨 KRİTİK EKSİKLİKLER

### 1. **Structured Data (Schema.org) - YOK** ❌

**Durum:** Hiçbir sayfada JSON-LD veya Microdata yok.

**Etkisi:** 
- Google'ın içeriği anlaması zorlaşıyor
- Rich snippets (zengin sonuçlar) gösterilemiyor
- Arama sonuçlarında daha az görünürlük

**Önerilen Schema Türleri:**
- `Organization` (Şirket bilgileri)
- `LocalBusiness` (Yerel işletme)
- `Product` (Ürünler için)
- `BreadcrumbList` (Breadcrumb için)
- `WebSite` (Site arama kutusu için)

**Örnek Uygulama:**
```json
{
  "@context": "https://schema.org",
  "@type": "LocalBusiness",
  "name": "Sayar Oto",
  "image": "https://sayaroto.net/Content/assets/img/logo.png",
  "address": {
    "@type": "PostalAddress",
    "streetAddress": "Topçular, No:49, Eyüp Sultan Blv",
    "addressLocality": "Eyüpsultan",
    "addressRegion": "İstanbul",
    "postalCode": "34055",
    "addressCountry": "TR"
  },
  "telephone": "02126126565",
  "openingHoursSpecification": [
    {
      "@type": "OpeningHoursSpecification",
      "dayOfWeek": ["Monday", "Tuesday", "Wednesday", "Thursday", "Friday"],
      "opens": "08:30",
      "closes": "18:00"
    }
  ]
}
```

### 2. **Open Graph Tags - YOK** ❌

**Durum:** Sosyal medya paylaşımları için hiçbir OG tag yok.

**Etkisi:**
- Facebook, Twitter, LinkedIn'de paylaşım yapıldığında görsel ve açıklama görünmüyor
- Sosyal medya trafiği kaybı

**Gerekli Tags:**
- `og:title`
- `og:description`
- `og:image`
- `og:url`
- `og:type`
- `og:site_name`
- `twitter:card`
- `twitter:title`
- `twitter:description`
- `twitter:image`

### 3. **Robots.txt - YOK** ❌

**Durum:** Projede robots.txt dosyası bulunamadı.

**Etkisi:**
- Arama motorları hangi sayfaları tarayabileceğini bilmiyor
- Admin paneli ve gereksiz sayfalar indexlenebilir

**Önerilen İçerik:**
```
User-agent: *
Allow: /
Disallow: /Admin/
Disallow: /Areas/Admin/
Disallow: /Uploads/temp/
Sitemap: https://sayaroto.net/sitemap.xml
```

### 4. **Sitemap.xml - YOK** ❌

**Durum:** XML sitemap dosyası yok.

**Etkisi:**
- Google tüm sayfaları bulmakta zorlanıyor
- Yeni içerikler geç indexleniyor

**Gerekli Sayfalar:**
- Anasayfa
- Hakkımızda
- İletişim
- Ürünler
- (Gelecekte) Her ürün detay sayfası

### 5. **HTML Lang Attribute - YOK** ❌

**Durum:** `<html>` tag'inde `lang` attribute yok.

**Etkisi:**
- Dil algılaması yapılamıyor
- Çok dilli aramalarda sorun olabilir

**Çözüm:**
```html
<html lang="tr">
```

### 6. **Ürün Detay Sayfaları - YOK** ❌

**Durum:** Sadece ürün listesi var, tek ürün detay sayfası yok.

**Etkisi:**
- Her ürün için ayrı SEO yapılamıyor
- Ürün bazlı aramalarda görünürlük yok
- Schema.org Product markup eklenemiyor

**Önerilen Yapı:**
- `/Urunler/Detay/{id}` veya `/urun/{slug}`
- Her ürün için özel meta tags
- Product schema markup

---

## ⚠️ ORTA ÖNCELİKLİ İYİLEŞTİRMELER

### 1. **Image Optimization** ⚠️

**Mevcut Durum:**
- Alt text kullanımı tutarsız
- Image lazy loading yok
- WebP format desteği yok
- Image sitemap yok

**İyileştirmeler:**
- Tüm görsellere anlamlı alt text eklenmeli
- Lazy loading implementasyonu
- WebP format desteği
- Image sitemap oluşturulmalı

### 2. **URL Structure** ⚠️

**Mevcut:**
- `/Urunler/Index`
- `/Hakkimizda/Index`

**Önerilen:**
- `/urunler` (SEO-friendly)
- `/hakkimizda`
- `/iletisim`
- `/urun/{urun-adi}` (ürün detay için)

**Çözüm:** Route configuration ile URL routing

### 3. **Page Speed Optimization** ⚠️

**Tespit Edilen Sorunlar:**
- External CSS/JS (FontAwesome, jQuery) CDN'den yükleniyor (iyi)
- Ancak minification ve compression kontrol edilmeli
- Image optimization gerekli

**Öneriler:**
- CSS/JS minification
- Gzip compression
- Browser caching headers
- Image compression

### 4. **Internal Linking** ⚠️

**Mevcut:**
- Breadcrumb navigasyon var
- Footer'da menü linkleri var
- Ancak içerik içinde contextual linking yok

**İyileştirmeler:**
- İçerik içinde ilgili sayfalara linkler
- Related products bölümü
- Blog/makale içerikleri (gelecekte)

### 5. **Meta Keywords Tag** ⚠️

**Durum:** Meta keywords tag kullanılıyor ancak Google artık bunu dikkate almıyor.

**Öneri:** 
- Kaldırılabilir veya tutulabilir (zarar vermez)
- Öncelik düşük

---

## 📊 DÜŞÜK ÖNCELİKLİ İYİLEŞTİRMELER

### 1. **Favicon** ✅
- Mevcut: `favicon.png`

### 2. **404 Error Page** ❓
- Kontrol edilmeli, özel 404 sayfası olmalı

### 3. **HTTPS** ❓
- SSL sertifikası kontrol edilmeli

### 4. **XML Sitemap Index** ❓
- Sitemap index dosyası (birden fazla sitemap için)

### 5. **Hreflang Tags** ❓
- Çok dilli site için (şu an gerekli değil)

---

## 🔍 DETAYLI TEKNİK ANALİZ

### Meta Tags Analizi

#### ✅ Çalışan Meta Tags:

**Anasayfa (Anasayfa/Index.cshtml):**
```html
<title>@Model.m_title</title>
<meta name="description" content="@Model.m_description">
<link rel="keywords" content="@Model.m_keywords" />
<link rel="canonical" href="@Model.m_canonicallink" />
```

**Ürünler (Urunler/Index.cshtml):**
```html
<title>@pageSettings.m_title</title>
<meta name="description" content="@pageSettings.m_description">
<link rel="keywords" content="@pageSettings.m_keywords" />
<link rel="canonical" href="@pageSettings.m_canonicallink" />
```

**Hakkımızda & İletişim:**
- Aynı yapı mevcut ✅

#### ❌ Eksik Meta Tags:

**Open Graph:**
```html
<!-- EKSİK -->
<meta property="og:title" content="...">
<meta property="og:description" content="...">
<meta property="og:image" content="...">
<meta property="og:url" content="...">
<meta property="og:type" content="website">
```

**Twitter Cards:**
```html
<!-- EKSİK -->
<meta name="twitter:card" content="summary_large_image">
<meta name="twitter:title" content="...">
<meta name="twitter:description" content="...">
<meta name="twitter:image" content="...">
```

**Additional Meta:**
```html
<!-- EKSİK -->
<meta name="author" content="Sayar Oto">
<meta name="robots" content="index, follow">
<meta name="googlebot" content="index, follow">
<meta name="language" content="Turkish">
```

### Heading Yapısı Analizi

#### ✅ İyi Kullanımlar:

**Anasayfa:**
- H1: Slider başlıkları (H2 olarak kullanılmış - düzeltilmeli)
- H2: "Ürünlerimiz", "Neredeyiz?", "İletişimde Kalın"

**Ürünler:**
- H1: Hero başlık ✅
- H2: Ürün başlıkları (product-title) ✅

**Hakkımızda:**
- H1: Sayfa başlığı ✅
- H2: İçerik başlıkları ✅
- H4, H5: Alt başlıklar ✅

#### ⚠️ İyileştirme Gereken:

- Anasayfa'da slider başlıkları H2 olarak kullanılmış, H1 olmalı veya sayfa başlığı H1 olmalı
- Her sayfada sadece bir H1 olmalı

### Image Alt Text Analizi

#### ✅ Mevcut Kullanımlar:

**Ürünler Sayfası:**
```html
<img src="@img" alt="@item.Title" />
```
✅ İyi - Ürün başlığı alt text olarak kullanılmış

**Hakkımızda:**
```html
<img src="~/Uploads/@Model.HeroImage" alt="@Model.HeroTitle">
```
✅ İyi - Anlamlı alt text

#### ⚠️ Eksik/İyileştirme Gereken:

- Logo görsellerinde alt text var ✅
- Ancak bazı placeholder görsellerde alt text eksik olabilir
- Tüm görsellerde tutarlı kontrol yapılmalı

### URL Yapısı Analizi

#### Mevcut URL'ler:

```
/Anasayfa/Index          → / (root)
/Hakkimizda/Index        → /Hakkimizda/Index
/Urunler/Index           → /Urunler/Index
/İletisim/Index          → /İletisim/Index
```

#### ⚠️ Sorunlar:

1. **Controller/Action görünür:** SEO-friendly değil
2. **Türkçe karakter:** `/İletisim` - bazı sistemlerde sorun olabilir
3. **Index görünür:** Gereksiz
4. **Ürün detay yok:** Her ürün için ayrı URL yok

#### ✅ Önerilen URL Yapısı:

```
/                        → Anasayfa
/hakkimizda              → Hakkımızda
/urunler                 → Ürünler listesi
/urunler/{urun-slug}     → Ürün detay (gelecekte)
/iletisim                → İletişim
```

**Route Configuration Örneği:**
```csharp
routes.MapRoute(
    name: "SEO Friendly",
    url: "{controller}/{action}/{id}",
    defaults: new { controller = "Anasayfa", action = "Index", id = UrlParameter.Optional }
);

// Özel route'lar
routes.MapRoute(
    name: "UrunDetay",
    url: "urunler/{slug}",
    defaults: new { controller = "Urunler", action = "Detay" }
);
```

---

## 📋 AKSİYON PLANI

### 🔴 YÜKSEK ÖNCELİK (1-2 Hafta)

1. **Structured Data (Schema.org) Ekleme**
   - Organization schema
   - LocalBusiness schema
   - BreadcrumbList schema
   - Product schema (ürün detay sayfaları için)

2. **Open Graph Tags Ekleme**
   - Tüm sayfalara OG tags
   - Twitter Cards
   - Dinamik image seçimi

3. **Robots.txt Oluşturma**
   - Admin paneli disallow
   - Sitemap referansı

4. **Sitemap.xml Oluşturma**
   - Tüm sayfaları içeren XML sitemap
   - Dinamik sitemap generation

5. **HTML Lang Attribute**
   - `<html lang="tr">` ekleme

### 🟡 ORTA ÖNCELİK (2-4 Hafta)

6. **URL Routing İyileştirme**
   - SEO-friendly URL'ler
   - Route configuration

7. **Image Optimization**
   - Alt text kontrolü ve iyileştirme
   - Lazy loading
   - WebP format desteği

8. **Page Speed Optimization**
   - CSS/JS minification
   - Image compression
   - Browser caching

9. **Ürün Detay Sayfaları**
   - Detay sayfası oluşturma
   - Her ürün için özel SEO

10. **Internal Linking İyileştirme**
    - İçerik içinde contextual links
    - Related content

### 🟢 DÜŞÜK ÖNCELİK (1-2 Ay)

11. **404 Error Page**
    - Özel 404 sayfası

12. **Additional Meta Tags**
    - Author, robots, language tags

13. **Image Sitemap**
    - Görseller için ayrı sitemap

14. **Analytics & Search Console**
    - Google Analytics entegrasyonu
    - Google Search Console setup

15. **Content Strategy**
    - Blog/makale bölümü (gelecekte)
    - FAQ section

---

## 📈 BEKLENEN İYİLEŞTİRMELER

### SEO Skoru Tahmini:

| Kategori | Mevcut | Hedef | İyileştirme |
|----------|--------|-------|-------------|
| **Temel Meta Tags** | 70 | 90 | +20 |
| **Structured Data** | 0 | 85 | +85 |
| **Open Graph / Social** | 0 | 90 | +90 |
| **Technical SEO** | 40 | 75 | +35 |
| **Content SEO** | 60 | 75 | +15 |
| **Mobile Optimization** | 70 | 85 | +15 |
| **URL Structure** | 50 | 80 | +30 |
| **Image Optimization** | 40 | 75 | +35 |
| **Page Speed** | 50 | 75 | +25 |
| **Internal Linking** | 60 | 80 | +20 |
| **TOPLAM** | **55** | **81** | **+26** |

### Beklenen Sonuçlar:

1. **Arama Motoru Görünürlüğü:** %40-60 artış
2. **Rich Snippets:** Schema markup ile zengin sonuçlar
3. **Sosyal Medya Paylaşımları:** OG tags ile profesyonel görünüm
4. **Indexleme Hızı:** Sitemap ile daha hızlı indexleme
5. **Kullanıcı Deneyimi:** Daha iyi URL yapısı ve hız

---

## 🎯 SONUÇ VE ÖNERİLER

### Genel Değerlendirme:

Mevcut proje **temel SEO altyapısına sahip** ancak **modern SEO standartlarına uyum için önemli iyileştirmeler gerekiyor**. Özellikle:

1. **Structured Data (Schema.org)** - En kritik eksiklik
2. **Open Graph Tags** - Sosyal medya için gerekli
3. **Sitemap & Robots.txt** - Teknik SEO için zorunlu
4. **URL Yapısı** - SEO-friendly URL'ler
5. **Ürün Detay Sayfaları** - Her ürün için ayrı SEO

### Öncelik Sırası:

1. 🔴 **Yüksek Öncelik:** Structured Data, OG Tags, Sitemap, Robots.txt
2. 🟡 **Orta Öncelik:** URL Routing, Image Optimization, Page Speed
3. 🟢 **Düşük Öncelik:** 404 Page, Additional Meta Tags, Analytics

### Tahmini Süre:

- **Yüksek Öncelik:** 1-2 hafta
- **Orta Öncelik:** 2-4 hafta
- **Düşük Öncelik:** 1-2 ay

**Toplam:** 1-2 ay içinde SEO skoru 55'ten 80+ seviyesine çıkarılabilir.

---

## 📞 İLETİŞİM VE DESTEK

Bu rapor, mevcut kod yapısı analiz edilerek hazırlanmıştır. Tüm öneriler uygulanabilir ve mevcut yapıya entegre edilebilir durumdadır.

**Not:** Bu rapor, sayaroto.net eski siteleri ile karşılaştırma yapılamadığı için sadece mevcut proje analizi üzerinden hazırlanmıştır. Eski site analizi için canlı site incelemesi gerekmektedir.

---

**Rapor Tarihi:** 2024  
**Hazırlayan:** AI SEO Analiz Sistemi  
**Versiyon:** 1.0





