# Sayar Oto (Flask)

Sayar Oto web uygulaması — Flask, SQL Server, tek deploy birimi. **Tüm statik dosyalar ve yükleme klasörü proje içinde `www/` altındadır** (`Content/`, `Uploads/`).

## Gereksinimler

- Python 3.11+
- SQL Server + [ODBC Driver 18](https://learn.microsoft.com/sql/connect/odbc/download-odbc-driver-for-sql-server) (Linux container imajında kurulu)

## Kurulum

```powershell
cd <repo-kökü>
python -m venv .venv
.\.venv\Scripts\Activate.ps1
pip install -r requirements.txt
copy .env.example .env
```

`.env` için asgari alanlar:

| Değişken | Açıklama |
|----------|----------|
| `SECRET_KEY` | Güçlü rastgele değer |
| `SAYAROTO_DB_CONNECTION_STRING` veya `SQLALCHEMY_DATABASE_URI` | SQL Server (ADO.NET dizesi veya `mssql+pyodbc://...`) |
| `SAYAROTO_WWW_ROOT` | İsteğe bağlı. Boş bırakılırsa varsayılan: proje kökünde **`www/`** |

Docker’da `SAYAROTO_WWW_ROOT=/app/www` kullanılır; imaj içine `www/` kopyalanır, isteğe bağlı volume ile üzerine yazabilirsin.

**ODBC notu:** ADO.NET dizeleri otomatik olarak `Driver`, `Encrypt`/`TrustServerCertificate` (yes/no), `User Id`→`UID`, `Password`→`PWD` biçimine çevrilir.

## `www/` dizin yapısı

- `www/Content/` — CSS, JS, admin ve site görselleri (`/Content/...` URL’leri)
- `www/Uploads/` — ürün / hakkımızda yüklemeleri (`/Uploads/...`)
- Kök favicon dosyaları — `www/` içinde (`/<dosya>` route’u)

## Çalıştırma

```powershell
$env:FLASK_APP = "wsgi:app"
flask run --debug
```

### Docker

```powershell
docker compose build
docker compose up -d
```

Üretimde kalıcı yüklemeler için `www/Uploads` volume veya bind mount kullan.

## Tablo adları

SSMS’te tablo adı farklıysa: `SAYAROTO_TABLE_MAP={"Iletisim":"İletisims"}` (anahtar: Python model sınıf adı).

## slug (`doseo`)

Eski .NET `doseo.replace` ile aynı Replace zinciri; `tr-TR` ToLower farkı olabilir — kritik URL’leri kontrol edin.

## Güvenlik

Bağlantı dizeleri ve sırları repoya koymayın; `.env` git’e eklenmesin.

Tek deploy birimi: bu klasörü ayrı bir Git reposu olarak da kullanabilirsin (`git init` burada).
