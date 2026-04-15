# Mail Test Rehberi

## Seçenek 1: Gmail Kullanımı (Önerilen - Ücretsiz)

### Adımlar:

1. **Gmail Hesabı Oluştur** (yoksa)
   - https://accounts.google.com/signup
   - Yeni bir Gmail hesabı oluştur

2. **2 Adımlı Doğrulamayı Aktif Et**
   - Google Hesabınız > Güvenlik
   - "2 Adımlı Doğrulama"yı aç

3. **Uygulama Şifresi Oluştur**
   - Google Hesabınız > Güvenlik > 2 Adımlı Doğrulama
   - En altta "Uygulama şifreleri" bölümüne git
   - "Uygulama seç" → "Mail" seç
   - "Cihaz seç" → "Diğer (Özel ad)" → "Sayar Oto" yaz
   - "Oluştur" butonuna tıkla
   - 16 haneli şifreyi kopyala (örnek: `abcd efgh ijkl mnop`)

4. **Admin Panelden Ayarları Yap**
   - Admin Panel → İletişim → Mail Ayarları
   - SMTP Host: `smtp.gmail.com`
   - SMTP Port: `587`
   - SSL Aktif: `Evet`
   - SMTP Kullanıcı: `your-email@gmail.com` (Gmail adresin)
   - SMTP Şifre: `abcd efgh ijkl mnop` (16 haneli uygulama şifresi - boşluklar olmadan)
   - Gönderen: `your-email@gmail.com`
   - Alıcı: `info@sayaroto.net` (veya test için kendi e-postan)

5. **Test Et**
   - İletişim formundan test maili gönder
   - Mail'in geldiğini kontrol et

---

## Seçenek 2: Mailtrap (Test Mail Servisi - Ücretsiz)

### Avantajlar:
- Gerçek mail göndermez, sadece test için
- Mail'ler Mailtrap'ta görünür
- Spam riski yok

### Adımlar:

1. **Mailtrap Hesabı Oluştur**
   - https://mailtrap.io/ adresine git
   - Ücretsiz hesap oluştur

2. **SMTP Ayarlarını Al**
   - Mailtrap Dashboard'a gir
   - "Inboxes" → "SMTP Settings" seç
   - Ayarları kopyala:
     - Host: `smtp.mailtrap.io`
     - Port: `2525` veya `587`
     - Username: (Mailtrap'tan verilen)
     - Password: (Mailtrap'tan verilen)

3. **Admin Panelden Ayarları Yap**
   - Admin Panel → İletişim → Mail Ayarları
   - Mailtrap'tan aldığın bilgileri gir
   - SSL Aktif: `Evet`

4. **Test Et**
   - İletişim formundan mail gönder
   - Mailtrap Dashboard'da mail'i gör

---

## Seçenek 3: Outlook/Hotmail (Ücretsiz)

### Adımlar:

1. **Outlook Hesabı Oluştur** (yoksa)
   - https://outlook.live.com/

2. **Admin Panelden Ayarları Yap**
   - SMTP Host: `smtp-mail.outlook.com`
   - SMTP Port: `587`
   - SSL Aktif: `Evet`
   - SMTP Kullanıcı: `your-email@outlook.com`
   - SMTP Şifre: Outlook şifren
   - Gönderen: `your-email@outlook.com`
   - Alıcı: Test için kendi e-postan

3. **Test Et**

---

## Seçenek 4: Yandex Mail (Ücretsiz)

### Adımlar:

1. **Yandex Mail Hesabı Oluştur**
   - https://mail.yandex.com/

2. **Admin Panelden Ayarları Yap**
   - SMTP Host: `smtp.yandex.com`
   - SMTP Port: `465`
   - SSL Aktif: `Evet`
   - SMTP Kullanıcı: `your-email@yandex.com`
   - SMTP Şifre: Yandex şifren
   - Gönderen: `your-email@yandex.com`
   - Alıcı: Test için kendi e-postan

3. **Test Et**

---

## Test İçin Öneriler

### 1. Kendi E-postanı Alıcı Olarak Kullan
- Mail Ayarları'nda "Alıcı E-posta" kısmına kendi e-postanı yaz
- Böylece test maillerini kendine gönderebilirsin

### 2. İletişim Formunu Test Et
- Ana siteden İletişim sayfasına git
- Formu doldur ve gönder
- Mail'in geldiğini kontrol et

### 3. Hata Kontrolü
- Mail gönderilemezse:
  - SMTP ayarlarını kontrol et
  - Şifrenin doğru olduğundan emin ol
  - Firewall'un 587/465 portlarını engellemediğinden emin ol
  - Gmail için uygulama şifresi kullandığından emin ol (normal şifre çalışmaz)

---

## En Kolay Çözüm: Gmail

Gmail kullanmak en pratik çözümdür çünkü:
- ✅ Ücretsiz
- ✅ Kolay kurulum
- ✅ Güvenilir
- ✅ Herkesin erişimi var
- ✅ Uygulama şifresi ile güvenli

**Önemli:** Gmail için normal şifre yerine "Uygulama Şifresi" kullanman gerekir!

