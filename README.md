# OTMİ Sensör İzleme Sistemi

OTMİ; sensörlerden TCP üzerinden veri alan, verileri PostgreSQL'de saklayan, REST API ile sunan ve Windows Forms arayüzünde izlenmesini sağlayan bir sensör takip uygulamasıdır.

## Proje yapısı

- `backend/`: Python, FastAPI, TCP sensör sunucusu ve PostgreSQL erişimi
- `frontend/`: .NET 8 Windows Forms masaüstü arayüzü

Backend, sensör bağlantılarını `1201` portunda dinler ve REST API'yi `8000` portunda çalıştırır. Gerekli tablolar ilk çalıştırmada otomatik oluşturulur.

## Gereksinimler

- Python 3.12 veya güncel uyumlu bir Python 3 sürümü
- PostgreSQL
- .NET 8 SDK
- Windows (masaüstü arayüzü için)

## Backend kurulumu

Önce PostgreSQL'de bir veritabanı oluşturun:

```sql
CREATE DATABASE sensor_db;
```

PowerShell'de:

```powershell
cd backend
python -m venv .venv
.\.venv\Scripts\Activate.ps1
pip install -r requirements.txt

$env:POSTGRES_DB = "sensor_db"
$env:POSTGRES_USER = "postgres"
$env:POSTGRES_PASSWORD = "postgres-sifreniz"
$env:POSTGRES_HOST = "localhost"
$env:POSTGRES_PORT = "5432"

python main.py
```

Telegram bildirimleri isteğe bağlıdır. Kullanmak için aynı terminalde `TELEGRAM_BOT_TOKEN` ve `TELEGRAM_CHAT_ID` değişkenlerini tanımlayın. Tüm desteklenen değişkenler [backend/.env.example](backend/.env.example) dosyasında gösterilir. Uygulama `.env` dosyasını otomatik yüklemez; değişkenleri terminalden veya çalıştırma ortamından sağlayın.

## Arayüz kurulumu

Backend çalışırken ikinci bir PowerShell terminalinde:

```powershell
cd frontend
$env:OTMI_API_BASE_URL = "http://localhost:8000"
dotnet run
```

Başka bir bilgisayardaki backend'e bağlanılacaksa `OTMI_API_BASE_URL` değerini o bilgisayarın IP adresiyle ayarlayın.

## Test sensörü

Backend çalışırken örnek sensör verisi göndermek için:

```powershell
cd backend
python test_sensor_sender.py
```

## Güvenlik

Veritabanı şifresi, Telegram bot anahtarı ve diğer gizli bilgiler kaynak koda yazılmamalıdır. `.env` dosyaları ve yerel veritabanı çıktıları Git tarafından yok sayılır.

