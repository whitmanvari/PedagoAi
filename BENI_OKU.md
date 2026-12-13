# PedagoAI — Akademik Teslim ve Kullanım Rehberi

**PedagoAI**, öğretmen ve öğrenciler için geliştirilmiş; yapay zeka destekli öğretim materyali üretimi, Bloom Taksonomisi tabanlı ölçme-değerlendirme, kavram yanılgısı analizi, Sokratik öğrenme asistanı ve çok katmanlı oyunlaştırma mimarisi sunan tam yığın (ASP.NET Core 8 + React/Vite) bir eğitim platformudur.

---

## 1. Sistem Gereksinimleri

Projeyi yerel bilgisayarda çalıştırmak için aşağıdaki araçların kurulu olması gerekir:

| Gereksinim | Önerilen Sürüm | Açıklama |
|---|---|---|
| **.NET SDK** | .NET 8.0 SDK (veya üzeri) | Backend (`PedagoAI.WebAPI`) derleme ve çalıştırma için |
| **Node.js & npm** | Node.js 20 LTS (veya 18+) | Frontend (`pedagoai-client`) bağımlılıkları ve Vite geliştirme sunucusu için |
| **SQL Server LocalDB** | `(localdb)\mssqllocaldb` | Visual Studio veya SQL Server Express LocalDB ile gelen yerel veritabanı motoru |

> **İlk Kurulum Veritabanı Notu:** Bilgisayarınızda `PedagoAIDb` veritabanı henüz oluşturulmadıysa, ilk çalıştırmadan önce proje ana dizininde aşağıdaki EF Core migration komutunu bir kez çalıştırmanız gerekir:
> ```powershell
> dotnet tool install --global dotnet-ef
> dotnet ef database update --project PedagoAI\PedagoAI.DataAccess --startup-project PedagoAI\PedagoAI.WebAPI
> ```
> Veritabanı oluşturulduktan sonra Backend ilk açılışta rolleri, sentetik demo hesaplarını, örnek sınıfı (`DEMO2026`), ders planını, quizi, kavram yanılgısı analizini, Exit Ticket verilerini ve oyunlaştırma profillerini **otomatik olarak** yükler.

---

## 2. Tek Tıkla Çalıştırma (`BASLAT.bat`)

Proje ana dizininde bulunan **`BASLAT.bat`** dosyasına çift tıklamanız yeterlidir. Betik sırasıyla şu işlemleri otomatik olarak gerçekleştirir:

1. `dotnet --version` ve `node -v` kontrollerini yapar; eksik varsa Türkçe uyarı vererek durur.
2. `PedagoAI\PedagoAI.WebAPI\appsettings.Development.json` dosyası yoksa `appsettings.Development.example.json` şablonundan otomatik oluşturur.
3. `pedagoai-client\.env` dosyası yoksa `pedagoai-client\.env.example` şablonundan otomatik oluşturur.
4. `pedagoai-client\node_modules` klasörü yoksa `npm install` komutunu çalıştırır.
5. Ayrı pencerelerde **Backend** (`https://localhost:7150`) ve **Frontend** (`http://localhost:5173`) sunucularını başlatır.
6. 6 saniye bekledikten sonra varsayılan web tarayıcısında otomatik olarak **`http://localhost:5173`** adresini açar.

> **HTTPS Geliştirme Sertifikası Notu:** İlk kez .NET HTTPS profili çalıştırılıyorsa, gerekirse tek seferlik `dotnet dev-certs https --trust` komutu ile yerel geliştirme sertifikasına güvenebilirsiniz.

---

## 3. Manuel Çalıştırma Yöntemi

Projeyi terminalden adım adım başlatmak isterseniz iki ayrı PowerShell / Komut İstemi penceresi kullanabilirsiniz:

### A. Yapılandırma Dosyalarını Hazırlama (İlk Seferde)
```powershell
Copy-Item PedagoAI\PedagoAI.WebAPI\appsettings.Development.example.json PedagoAI\PedagoAI.WebAPI\appsettings.Development.json
Copy-Item pedagoai-client\.env.example pedagoai-client\.env
```

### B. Backend'i Başlatma (1. Terminal)
```powershell
cd PedagoAI\PedagoAI.WebAPI
dotnet run --launch-profile https
```
- API Adresi: `https://localhost:7150`
- Swagger UI: `https://localhost:7150/swagger`

### C. Frontend'i Başlatma (2. Terminal)
```powershell
cd pedagoai-client
npm install
npm run dev
```
- Uygulama Adresi: `http://localhost:5173`

---

## 4. Gemini API Anahtarı Yapılandırması

PedagoAI; canlı yapay zeka çağrıları (5E/UbD ders planı üretimi, Bloom quizi oluşturma, kavram yanılgısı analizi, Sokratik asistan yanıtları) için **Google Gemini (OpenAI-Compatible Endpoint)** kullanır.

- API anahtarı tanımlanmadan da sistem açılır; demo verileri, quiz çözümü, oyunlaştırma, düello arenası ve 3D karakterli mini oyun sorunsuz çalışır, AI servisleri ise güvenli yedek (fallback) mekanizmasıyla yanıt verir.
- Canlı Gemini üretimi için `PedagoAI\PedagoAI.WebAPI\appsettings.Development.json` dosyasını açıp `Ai:ApiKey` alanına kendi Gemini API anahtarınızı yazabilirsiniz:

```json
"Ai": {
  "Provider": "GeminiOpenAICompatible",
  "BaseUrl": "https://generativelanguage.googleapis.com/v1beta/openai/",
  "ApiKey": "BURAYA_GEMINI_API_ANAHTARINIZI_YAZIN",
  "Model": "gemini-3.5-flash-lite",
  "FallbackModels": [
    "gemini-3.8-flash"
  ]
}
```

Alternatif olarak ortam değişkeni (`Ai__ApiKey`) üzerinden de tanımlama yapılabilir. `appsettings.Development.json` ve `.env` dosyaları `.gitignore` ile korunmakta olup GitHub deposuna gönderilmez.

---

## 5. Demo Öğretmen, Öğrenci ve Yönetici Giriş Bilgileri

Backend (`Development` ortamında) başlatıldığında `DatabaseSeeder` tarafından aşağıdaki sentetik demo hesapları ve **`8. Sınıf Fen Bilimleri — Demo`** (Sınıf Katılım Kodu: **`DEMO2026`**) otomatik olarak oluşturulur:

| Rol | Ad Soyad | E-posta (Kullanıcı Adı) | Şifre | Başlangıç Durumu / Test Senaryosu |
|---|---|---|---|---|
| **Öğretmen** | Sentetik Öğretmen | `ogretmen@pedagoai.local` | `Ogretmen123!` | Demo sınıf, 5E ders planı, quiz, analizler ve öğrenciye bonus XP verme |
| **Öğrenci 1** | Sentetik Öğrenci 1 | `ogrenci1@pedagoai.local` | `Ogrenci123!` | Seviye 3 • Bilgin Ligi • 310 XP • 140 Altın • Onboarding tamamlanmış |
| **Öğrenci 2** | Sentetik Öğrenci 2 | `ogrenci2@pedagoai.local` | `Ogrenci123!` | Seviye 2 • Kaşif Ligi • 165 XP • 85 Altın • Kavram yanılgısı ve düello testi |
| **Öğrenci 3** | Sentetik Öğrenci 3 | `ogrenci3@pedagoai.local` | `Ogrenci123!` | Seviye 1 • Kaşif Ligi • 95 XP • 45 Altın • İlk giriş **Onboarding** ekranını görmek için ideal |
| **Yönetici (Admin)** | Sistem Yöneticisi | `admin@pedagoai.local` | `Admin123!` | Kullanıcı yönetimi ve sistem güvenlik/denetim paneli |

---

## 6. Çok Katmanlı Oyunlaştırma Mimarisi ve 3D Karakterli Mini Oyun

PedagoAI'nin öğrenci motivasyon katmanı, **Bartle'ın 4 Oyuncu Tipi (Bartle Taxonomy of Player Types)** kuramına dayalı çok katmanlı bir mimariyle tasarlanmıştır. Öğrenci profilinde (`/student/journey`) dört boyut gerçek etkileşim verilerine göre dinamik olarak hesaplanır ve görselleştirilir:

| Bartle Oyuncu Tipi | PedagoAI'deki Karşılığı ve Mekanikleri | İlgili Sayfa / Modül |
|---|---|---|
| **Başarıcı (Achiever)** | XP kazanımı, seviye atlama, ünvanlar, günlük/haftalık görevler (Quest), 12+ kazanılabilir rozet (Badge) ve ilerleme analitiği | Öğrenme Yolculuğum (`/student/journey`), Gelişimim (`/student/progress`) |
| **Kaşif (Explorer)** | Sokratik yapay zeka asistanıyla sorgulayıcı keşif adımları, kavram yanılgısı incelemesi, ödül mağazası (Reward Shop), maskot temaları, aksesuarlar ve profil çerçeveleri | Sokratik Asistan (`/student/socratic`), Ödül Mağazası (`/student/journey`) |
| **Sosyalleşici (Socializer)** | Sınıf içi liderlik tablosu, günlük çalışma serisi (Streak) ve rekor takibi, öğretmenden motivasyon amaçlı **Bonus XP** ödülleri | Sınıflarım (`/student/classrooms`), Sınıf Liderlik Tablosu |
| **Rekabetçi (Killer / Competitor)** | Sınıf arkadaşlarıyla **1v1 Bilgi Düellosu (Duel Arena)**, meydan okuma gönderme/kabul etme, puan yarışı ve düello şampiyonu rozeti | Düello Arenası (`/student/duels`) |

### 3D Blender Karakterli Kavram Eşleştirme Mini Oyunu (`/student/game`)
- **Özel 3D Görseller:** Blender ile modellenip render alınan üç özgün karakter (`pedagoai-client/public/characters/`) oyuna entegre edilmiştir:
  - **Kaşif Robot Kahraman** (`kahraman.png`) — Öğrenciyi temsil eden ana karakter; doğru eşleşmelerde enerji ışını gönderir, serilerde enerji yeniler.
  - **Bulmaca Muhafızı** (`muhafiz.png`) — Kalkanını aşmak için kavram-tanım eşleşmelerinin tamamlanması gereken rakip karakter.
  - **Bilge Baykuş Rehber** (`rehber.png`) — Oyun boyunca pedagojik ipuçları ve yönlendirici geri bildirimler veren rehber karakter.
- **Pedagojik Desteler:** Hem hazır tematik çalışma desteleri hem de öğrencinin kayıtlı olduğu sınıflardaki tamamlanmış quiz sorularından otomatik üretilen kişisel pekiştirme desteleriyle oynanabilir.
- **Oyun Mekaniği:** Kombo çarpanı, enerji/can barı, akıllı ipucu sistemi ve CSS tabanlı karakter durum animasyonları (`idle`, `attack`, `hit`, `cheer`) içerir.
