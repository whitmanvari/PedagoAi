# PedagoAI — Proje Şartnamesi (PROJECT_SPEC)

## 1. Proje Özeti
**PedagoAI**, öğretmenler ve öğrenciler için geliştirilen yapay zeka destekli öğretim tasarımı, ders planlama, ölçme-değerlendirme ve öğrenme analitiği platformudur.

Platformun temel amacı, öğretim sürecini kesintisiz ve veriye dayalı bir döngüye dönüştürmektir:

```text
Instructional Design -> AI Content Creation -> Classroom Implementation -> Assessment -> Learning Analytics -> Instructional Improvement
```

## 2. Teknoloji Yığını

### 2.1 Frontend
- **Kütüphane / Derleyici:** React.js, Vite
- **Dil:** JavaScript (TypeScript kullanılmayacaktır)
- **Stil & İkonlar:** Tailwind CSS, Lucide React
- **Yönlendirme & Durum Yönetimi:** React Router, Redux Toolkit
- **Veri İletişimi:** Axios
- **Form & Doğrulama:** React Hook Form, Zod
- **Veri Görselleştirme:** Recharts

### 2.2 Backend
- **Platform & Dil:** ASP.NET Core 8 Web API, C#
- **Veri Erişimi & Veritabanı:** Entity Framework Core (EF Core), SQL Server
- **Kimlik Doğrulama & Yetkilendirme:** ASP.NET Core Identity, JWT (JSON Web Token)
- **Doğrulama & Eşleme:** FluentValidation, AutoMapper
- **API Dokümantasyonu:** Swagger / OpenAPI
- **Katmanlı Mimari:**
  - `WebAPI`
  - `Application`
  - `Business`
  - `DataAccess`
  - `Entities`

### 2.3 Yapay Zeka (AI) Mimarisi
- Backend tabanlı OpenAI / LLM servis soyutlaması (provider-agnostic arayüz)
- Yapılandırılmış JSON çıktıları (Structured Outputs / şema doğrulama)
- Özellik bazlı versiyonlanmış prompt şablonları
- Çıktı doğrulama (schema & iş kuralı kontrolü) ve hız sınırlama (rate limiting)
- **Güvenlik Kuralı:** API anahtarları hiçbir koşulda frontend'e sızdırılmaz.
- **Pedagojik Kontrol Kuralı (Human-in-the-Loop):** AI tarafından üretilen hiçbir içerik veya değerlendirme, öğretmen onayı olmadan öğrencilere yayınlanmaz.

## 3. Kullanıcı Rolleri
- **Teacher (Öğretmen):** Ders planı, etkinlik, materyal, quiz ve rubrik üretir/düzenler/onaylar; sınıfları yönetir; içerik yayınlar; açık uçlu yanıtları ve kavram yanılgılarını değerlendirir; Sokratik asistanı kontrol eder; analitik panelini ve AI pedagojik önerilerini inceler.
- **Student (Öğrenci):** Katılım kodu ile sınıflara katılır; öğrenci çalışma alanında yayınlanan içeriklere erişir; öğretmen izin verdiğinde Sokratik AI Öğrenme Asistanından rehberlik alır; quiz ve Exit Ticket yanıtlar; onaylanan geri bildirimlerini ve kendi gelişimini takip eder.
- **Admin (Yönetici):** Kullanıcı ve rol yönetimi, sistem durumu, AI kullanım limitleri ve güvenlik/denetim kayıtlarının izlenmesini yürütür.

## 4. Temel Modüller

### Modül 1: AI Teaching Studio
- **Ders Planlayıcı:** 5E, Direct Instruction, Inquiry-Based, Project-Based Learning (PBL) ve Cooperative Learning modelleri desteklenir.
- **Öğretim Yöntemi Önerici:** Konu, sınıf düzeyi ve kazanıma göre uygun pedagojik yöntem önerileri üretir.
- **Etkinlik Üretici:** Ders içi veya ders dışı etkileşimli etkinlik taslakları oluşturur.
- **Materyal Üretici + PDF:** Çalışma kağıdı, özet ve ders materyali taslakları üretir ve PDF formatında dışa aktarır.

### Modül 2: AI Learning & Assessment
- **Quiz Üretici:** Konu ve kazanıma uygun çoktan seçmeli, doğru/yanlış ve kısa/açık uçlu soru setleri oluşturur.
- **6 Seviyeli Bloom Taksonomisi Analizörü:** Soruları Remember, Understand, Apply, Analyze, Evaluate ve Create düzeylerine göre analiz eder ve dağılımı raporlar.
- **Akıllı Rubrik Üretici:** Açık uçlu görev ve projeler için ölçüt, düzey ve puan ağırlıklı değerlendirme rubrikleri oluşturur.
- **Kavram Yanılgısı (Misconception) Tespitçisi:** Öğrenci yanıtlarındaki sistematik hataları anonimleştirilmiş veri üzerinden analiz ederek kavram yanılgılarını ve giderme önerilerini belirler.
- **Hibrit Değerlendirme:** Çoktan seçmeli ve doğru/yanlış sorular için deterministik otomatik puanlama; açık uçlu sorular ve rubrik puanlaması için öğretmen onaylı değerlendirme akışı.

### Modül 3: Classroom Hub
- **Sınıf Yönetimi (CRUD):** Sınıf oluşturma, düzenleme, listeleme ve arşivleme.
- **Katılım Kodu (Join Code):** Benzersiz katılım kodu üretme, yenileme ve öğrencilerin sınıfa katılımı.
- **Etkinlik & İçerik Yayınlama:** Yalnızca öğretmen tarafından onaylanmış ders planı, materyal, quiz ve Exit Ticket içeriklerinin sınıfta yayınlanması.
- **Öğrenci Çalışma Alanı (Student Workspace):** Öğrencinin kayıtlı sınıflardaki aktif görevlere, materyallere, quizlere ve sonuçlara eriştiği birleşik çalışma ortamı.
- **Öğretmen Kontrollü Sokratik AI Öğrenme Asistanı:** Öğretmen tarafından sınıf/etkinlik bazında etkinleştirilebilen, doğrudan yanıt vermek yerine yönlendirici Sokratik sorular soran AI öğrenme rehberi.

### Modül 4: Learning Analytics
- **Recharts Öğretmen Paneli:** Sınıf performansı, Bloom taksonomisi kazanım grafikleri, kavram yanılgısı dağılımı ve tamamlama oranlarının görselleştirilmesi.
- **Exit Ticket:** Ders sonu anlama ve güven düzeyi yoklaması oluşturma, yayınlama ve toplu analiz etme.
- **Gerçek Veriye Dayalı AI Pedagojik Öneriler:** Gerçek quiz, Bloom, kavram yanılgısı ve Exit Ticket metriklerinin anonimleştirilmiş özeti üzerinden sonraki ders için somut öğretim iyileştirme önerileri üretme.
- **Öğrenci Gelişim Takibi:** Bireysel öğrenci ilerlemesinin zaman, konu ve Bloom düzeyleri bazında takibi.

## 5. Güvenlik ve KVKK İlkeleri
- Rol tabanlı yetkilendirme (RBAC: Teacher, Student, Admin)
- Kaynak sahipliği kontrolleri (öğretmen yalnızca kendi sınıflarına/içeriklerine, öğrenci yalnızca kayıtlı olduğu sınıflara ve kendi gönderimlerine erişebilir)
- **PII Koruması:** AI sağlayıcısına (OpenAI/LLM) hiçbir koşulda öğrenci adı, soyadı, e-posta, okul numarası veya doğrudan kimlik belirleyici kişisel veri (PII) gönderilmez.
- Geliştirme ve test aşamalarında gerçek öğrenci verisi yerine yalnızca sentetik öğrenci verisi kullanılır.

## 6. Geliştirme Fazları
| Faz | Adı | Kapsam |
|---|---|---|
| **Phase 1** | Foundation | Proje iskeleti (5 katmanlı .NET 8 + React/Vite JS), Identity & JWT, RBAC, EF Core & SQL Server, temel doğrulama/hata yönetimi, AI soyutlama iskeleti |
| **Phase 2** | Classroom | Classroom Hub (CRUD, katılım kodu, öğrenci kaydı, rol panelleri, yayınlama altyapısı) |
| **Phase 3** | AI Teaching Studio | Ders planlayıcı (5 model), öğretim yöntemi önerici, etkinlik & materyal üretici, taslak-onay akışı, PDF dışa aktarma |
| **Phase 4** | Assessment | Quiz üretici, 6 seviyeli Bloom analizörü, akıllı rubrik, deterministik puanlama + öğretmen onaylı değerlendirme, kavram yanılgısı tespitçisi, Sokratik AI asistan |
| **Phase 5** | Analytics | Exit Ticket, Recharts öğretmen analitik paneli, öğrenci gelişim takibi, gerçek veriye dayalı AI pedagojik öneriler |
| **Phase 6** | Finalization | KVKK/PII denetimi, sentetik veri seti, rate limiting & güvenlik sıkılaştırması, 10 adımlık demo akışı uçtan uca testleri |

## 7. Mimari Dokümantasyon Dizini
Ayrıntılı ürün, mimari, veri modeli, API, AI, güvenlik ve test dokümanları `docs/` klasöründe yer almaktadır:
1. [01-prd.md](docs/01-prd.md) — Ürün Gereksinimleri Dokümanı (PRD)
2. [02-user-stories.md](docs/02-user-stories.md) — Kullanıcı Hikâyeleri
3. [03-functional-requirements.md](docs/03-functional-requirements.md) — Modül Bazlı Fonksiyonel Gereksinimler
4. [04-database-er-diagram.md](docs/04-database-er-diagram.md) — Veritabanı ER Diyagramı (Mermaid)
5. [05-entities-and-dtos.md](docs/05-entities-and-dtos.md) — Entity ve DTO Tasarımları
6. [06-backend-architecture.md](docs/06-backend-architecture.md) — Backend Katman Mimarisi
7. [07-api-endpoints.md](docs/07-api-endpoints.md) — REST API Endpoint Listesi
8. [08-frontend-architecture.md](docs/08-frontend-architecture.md) — Frontend Sayfa ve Component Hiyerarşisi
9. [09-ai-service-architecture.md](docs/09-ai-service-architecture.md) — AI Servis Mimarisi ve Prompt Yönetimi
10. [10-security-and-kvkk.md](docs/10-security-and-kvkk.md) — Güvenlik ve KVKK/Veri Gizliliği Gereksinimleri
11. [11-mvp-scope-and-priorities.md](docs/11-mvp-scope-and-priorities.md) — MVP Kapsamı ve Geliştirme Öncelikleri
12. [12-test-scenarios-and-acceptance-criteria.md](docs/12-test-scenarios-and-acceptance-criteria.md) — Test Senaryoları ve Kabul Kriterleri
