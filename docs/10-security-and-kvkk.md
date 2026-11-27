# 10 — Güvenlik ve KVKK / Veri Gizliliği Gereksinimleri

Bu doküman, PedagoAI platformunun uygulama güvenliği, yetkilendirme, veri gizliliği ve **6698 sayılı Kişisel Verilerin Korunması Kanunu (KVKK)** uyumluluk gereksinimlerini tanımlar.

---

## 1. Kimlik Doğrulama ve Oturum Güvenliği

- **Parola Politikası (ASP.NET Core Identity):** Minimum 8 karakter, büyük harf, küçük harf, rakam ve özel karakter zorunluluğu; parolalar PBKDF2/Identity varsayılan hash algoritmasıyla saklanır.
- **Hesap Kilitleme (Lockout):** 5 ardışık hatalı giriş denemesinde 15 dakika geçici kilitleme.
- **JWT Yapılandırması:**
  - Güçlü imzalama anahtarı (en az 256-bit) yalnızca ortam değişkeni / secret store üzerinden okunur.
  - Kısa ömürlü Access Token (ör. 60 dakika) + kesin `Issuer`, `Audience`, `ValidateLifetime`, `ClockSkew = Zero` doğrulamaları.
  - Token payload içinde yalnızca zorunlu claim'ler (`sub`, `email`, `role`, `jti`) taşınır; hassas veri bulunmaz.
- **Halka Açık Kayıt Kısıtı:** `/api/v1/auth/register` yalnızca `Teacher` veya `Student` rolü kabul eder. `Admin` rolü hiçbir zaman istemci isteğiyle atanamaz.

---

## 2. Rol Bazlı Yetkilendirme (RBAC) ve Kaynak Sahipliği Matrisi

RBAC tek başına yeterli değildir; her serviste **IDOR (Insecure Direct Object Reference)** engellemek için kaynak sahipliği (ownership) doğrulaması yapılır:

| Kaynak | `Teacher` | `Student` | `Admin` |
|---|---|---|---|
| `Classroom` | Yalnızca `Classroom.TeacherId == currentUserId` olanlar | Yalnızca aktif `ClassroomEnrollment` kaydı olanlar (`JoinCode` gizli) | Sistem genel özeti (kişisel içerik değil) |
| `LessonPlan` / `TeachingMaterial` | Yalnızca `TeacherId == currentUserId` | Yalnızca kayıtlı sınıfında `ClassroomAssignment` ile yayınlanmış ve `Approved`/`Published` olanlar | Erişim yok (varsayılan en az yetki) |
| `Quiz` & `QuizQuestion` | Yalnızca kendi quizleri (cevap anahtarı dahil) | Yalnızca yayınlı görev üzerinden `QuizDetailStudentDto` (**`CorrectAnswer` gizli**) | Erişim yok |
| `QuizSubmission` | Yalnızca kendi sınıfındaki görevlere ait teslimler | Yalnızca `StudentId == currentUserId`; puan/geri bildirim yalnızca `GradedApproved` sonrası | Erişim yok |
| `SocraticSession` | Yalnızca kendi sınıfına ait oturumları salt-okunur inceleyebilir | Yalnızca `StudentId == currentUserId` ve öğretmen izin bayrakları açıkken | Erişim yok |
| `Analytics` / `Misconceptions` / `Recommendations` | Yalnızca kendi sınıfları | Yalnızca `/api/v1/analytics/my-progress` (kendi verisi) | Erişim yok |
| `Admin` (`Users`, `AiUsage`) | Erişim yok (`403`) | Erişim yok (`403`) | Tam yetki |

---

## 3. KVKK ve Veri Gizliliği İlkeleri

### 3.1 Veri Minimizasyonu ve Amaçla Sınırlılık
- Sistem yalnızca öğretim ve değerlendirme için zorunlu minimum kullanıcı bilgisini (`FirstName`, `LastName`, `Email`, `Role`) tutar.
- T.C. kimlik numarası, doğum tarihi, veli telefon numarası, ev adresi veya özel nitelikli kişisel veriler (sağlık, biyometrik vb.) **kesinlikle toplanmaz ve veritabanında sütun olarak açılmaz**.

### 3.2 Dış AI Sağlayıcısına Sıfır PII Kuralı (Kritik Zorunluluk)
OpenAI veya herhangi bir dış LLM API'sine gönderilen tüm istekler `PiiSanitizerService` katmanından geçmek zorundadır:

| AI Özelliği | LLM'e Gönderilen Veri | LLM'e ASLA Gönderilmeyecek Veri |
|---|---|---|
| Ders Planı / Materyal / Quiz / Rubrik | Ders, sınıf düzeyi, konu, kazanımlar, pedagojik model | Öğretmen veya öğrenci adı, okul adı, e-posta |
| Açık Uçlu Ön Değerlendirme (`GradingDraft`) | Soru metni, rubrik ölçütleri, PII temizlenmiş öğrenci cevabı | Öğrenci adı, soyadı, e-posta, `StudentId` |
| Kavram Yanılgısı Tespiti (`MisconceptionDetection`) | Soru metni, doğru cevap, anonimleştirilmiş yanlış yanıt kümesi ve frekansları (`Yanıt A: 6 öğrenci`) | Hangi öğrencinin hangi yanlışı yaptığı, öğrenci kimlikleri |
| Sokratik AI Asistan | Konu bağlamı, PII temizlenmiş öğrenci sorusu ve oturumun anonim son mesajları | Öğrenci profil bilgileri, sınıf arkadaşlarının verileri |
| AI Pedagojik Öneriler | Toplu sınıf istatistikleri (ortalama puan, Bloom yüzdeleri, kavram yanılgısı başlıkları, Exit Ticket özet skorları) | Bireysel öğrenci listeleri veya kimlik belirleyici kayıtlar |

- **Önleyici Metin Maskeleme:** Öğrenci açık uçlu bir cevaba veya Sokratik mesaja yanlışlıkla kendi adını, e-postasını ya da telefon numarasını yazarsa regex + aktif kullanıcı ad/soyad eşleştiricisi gönderim öncesi bu ifadeleri `[KISISEL_VERI_GIZLENDI]` ile değiştirir.

### 3.3 Geliştirme ve Test Ortamında Sentetik Öğrenci Verisi
- Geliştirme, demo ve test süreçlerinde hiçbir gerçek öğrencinin adı, e-postası veya sınav yanıtı kullanılmaz.
- `DatabaseSeeder` yalnızca kurgusal/sentetik hesaplar (ör. `ogrenci1@pedagoai.local`, `Sentetik Öğrenci 1`) ve sentetik değerlendirme yanıtları üretir.

### 3.4 Loglama ve Denetim İzleri
- Uygulama loglarında JWT token, parola, API anahtarı ve ham öğrenci cevapları maskelenir/yazılmaz.
- `AiGenerationLog` tablosu yalnızca operasyonel metrikleri (özellik tipi, prompt sürümü, token sayısı, gecikme, başarı durumu) saklar.

---

## 4. Uygulama Güvenliği Sıkılaştırmaları

- **Gizli Anahtar Yönetimi:** `.env`, `appsettings.Development.json`, `secrets.json` ve anahtar dosyaları `.gitignore` ile sürüm kontrolünden tamamen dışlanmıştır; yalnızca yer tutucu değerler içeren `.env.example` paylaşılabilir.
- **CORS Politikası:** Production ortamında wildcard (`*`) yasaktır; yalnızca tanımlı frontend origin'ine izin verilir.
- **SQL Injection & XSS Koruması:** Tüm sorgular EF Core parametreli LINQ sorgularıyla çalıştırılır; ham SQL birleştirme yasaktır. React'te `dangerouslySetInnerHTML` kullanılmaz; AI çıktıları düz metin / yapılandırılmış bileşenler olarak render edilir.
- **Rate Limiting:** Auth, standart API ve AI endpoint'leri ayrı kotalarla korunur (`429 Too Many Requests`).
- **Dosya / PDF Güvenliği:** PDF üretimi backend'de kontrollü yapılandırılmış şablondan yapılır; kullanıcıdan rastgele HTML veya dosya yüklemesi çalıştırılmaz.
- **İletişim Güvenliği:** HTTPS zorunluluğu ve temel güvenlik başlıkları (`X-Content-Type-Options: nosniff`, `X-Frame-Options: DENY`, `Referrer-Policy: strict-origin-when-cross-origin`).
