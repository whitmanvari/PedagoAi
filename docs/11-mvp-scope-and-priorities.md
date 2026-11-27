# 11 — MVP Kapsamı ve Geliştirme Öncelikleri

Bu doküman, PedagoAI'nin **6 fazlı geliştirme yol haritasını** ve tüm mimariyi doğrulayan **10 adımlık temel demo akışına** odaklı MVP önceliklerini tanımlar.

---

## 1. 10 Adımlık Temel Demo Akışı (North Star MVP Flow)

MVP'nin tamamlanmış sayılması için aşağıdaki 10 adımın kesintisiz, hatasız ve öğretim döngüsünü kapatacak biçimde uçtan uca çalışması zorunludur:

| Adım | Aktör | İşlem | İlgili Modül / Döngü Aşaması |
|---|---|---|---|
| **1** | Öğretmen | Sisteme giriş yapar (JWT + `Teacher` rolü) | Foundation |
| **2** | Öğretmen | Yeni bir sınıf oluşturur, benzersiz katılım kodunu (`JoinCode`) alır ve Sokratik asistanı sınıf düzeyinde etkinleştirir | Classroom Hub |
| **3** | Öğrenci (Sentetik) | Katılım kodu ile sınıfa kaydolur ve Öğrenci Çalışma Alanında sınıfı görür | Classroom Hub |
| **4** | Öğretmen | AI Teaching Studio'da 5E/seçili modelle ders planı ve çalışma materyali taslağı üretir, inceler, `Approved` olarak onaylar ve PDF çıktısı alır | AI Teaching Studio (*Design & Creation*) |
| **5** | Öğretmen | AI Learning & Assessment'ta konuya uygun quiz (MCQ + Doğru/Yanlış + Kısa Cevap) ve akıllı rubrik üretir; 6 seviyeli Bloom analizini inceler ve quizi onaylar | AI Learning & Assessment (*Creation*) |
| **6** | Öğretmen | Onayladığı materyali, quizi ve ders sonu Exit Ticket'ını sınıfta yayınlar; çalışma materyali için Sokratik asistan iznini açar (quiz için kapalı tutabilir) | Classroom Hub (*Implementation*) |
| **7** | Öğrenci | Çalışma alanında materyali inceler, takıldığı kavramda Sokratik AI asistandan doğrudan cevap almadan yönlendirici ipucu alır; ardından quizi ve Exit Ticket'ı yanıtlayıp gönderir | Classroom Hub & Assessment (*Implementation & Assessment*) |
| **8** | Sistem & Öğretmen | Sistem MCQ/Doğru-Yanlış sorularını deterministik olarak anında puanlar; öğretmen açık uçlu yanıt için AI ön değerlendirme taslağını inceleyip nihai puanı onaylar (`GradedApproved`) ve sınıf genelinde kavram yanılgısı (Misconception) tespitini çalıştırır | AI Learning & Assessment (*Assessment*) |
| **9** | Öğretmen | Learning Analytics (Recharts) panelinde ortalama başarıyı, 6 seviyeli Bloom kazanımlarını, kavram yanılgılarını, Exit Ticket güven dağılımını ve bireysel öğrenci gelişimini inceler | Learning Analytics (*Analytics*) |
| **10** | Öğretmen | Gerçek ve anonimleştirilmiş sınıf metriklerinden AI Pedagojik Önerileri üretir ve tek aksiyonla sonraki ders planı iyileştirmesine (`Instructional Improvement`) aktarır | Learning Analytics -> AI Teaching Studio (*Improvement*) |

---

## 2. Faz Bazlı Geliştirme Planı ve Teslimat Kriterleri

### Phase 1 — Foundation (Temel Altyapı)
- **Kapsam (P0):**
  - 5 katmanlı .NET 8 solution (`Entities`, `DataAccess`, `Business`, `Application`, `WebAPI`) ve React/Vite (JavaScript) + Tailwind CSS iskeleti
  - SQL Server + EF Core `PedagoDbContext`, ilk migration ve temel rollerin (`Teacher`, `Student`, `Admin`) seed edilmesi
  - ASP.NET Core Identity + JWT auth (`/auth/register`, `/auth/login`, `/auth/me`)
  - Global exception middleware, `FluentValidation`, `AutoMapper`, Swagger (JWT destekli), rate limiting temeli
  - `ILlmClient`, `PiiSanitizerService`, `PromptTemplateProvider` ve `AiGenerationLog` soyutlama iskeleti
  - Frontend `AppShell`, `ProtectedRoute`, `RoleRoute`, `apiClient` (Axios), `authSlice` (Redux Toolkit)
- **Faz Bitiş Kriteri:** Öğretmen, öğrenci ve admin rollerinin ayrı sayfalara erişimi ve yetkisiz erişimlerde `401`/`403` dönmesi doğrulanır.

### Phase 2 — Classroom (Sınıf Merkezi)
- **Kapsam (P0):**
  - `Classroom` CRUD, benzersiz `JoinCode` üretimi/yenileme ve sınıf arşivleme
  - Öğrencinin `JoinCode` ile sınıfa katılımı (`ClassroomEnrollment`) ve mükerrer kayıt engeli
  - `ClassroomAssignment` yayınlama altyapısı (`Approved` içerik zorunluluğu ile)
  - Öğretmen sınıf detay sayfası ve Öğrenci Çalışma Alanı (`StudentWorkspacePage`) iskeleti
- **Faz Bitiş Kriteri:** Demo Akışı Adım 1, 2 ve 3 uçtan uca çalışır.

### Phase 3 — AI Teaching Studio (Öğretim Stüdyosu)
- **Kapsam (P0):**
  - 5E, Direct, Inquiry, PBL, Cooperative ders planı üretici (structured JSON + doğrulama)
  - Etkinlik ve materyal üretici + düzenleme + `Draft -> Approved` onay akışı
  - Ders planı ve materyal PDF dışa aktarma
  - **P1:** Öğretim yöntemi önerici (`MethodRecommenderPanel`)
- **Faz Bitiş Kriteri:** Demo Akışı Adım 4 uçtan uca çalışır; onaysız (`Draft`) içeriğin sınıfta yayınlanamadığı doğrulanır.

### Phase 4 — Assessment & Socratic Assistant (Ölçme-Değerlendirme ve Sokratik Rehber)
- **Kapsam (P0):**
  - Quiz üretici (MCQ, TrueFalse, ShortAnswer) + soru düzenleme + onaylama
  - 6 seviyeli Bloom Taksonomisi analizörü ve dağılım görselleştirmesi
  - Akıllı Rubrik üretici + düzenleme + onaylama
  - Öğrenci quiz çözümü (`CorrectAnswer` sızdırmadan) + `DeterministicGradingEngine`
  - Açık uçlu yanıtlar için PII-siz AI ön değerlendirme taslağı + zorunlu öğretmen nihai onayı (`GradedApproved`)
  - Anonimleştirilmiş verilerle Kavram Yanılgısı (Misconception) tespitçisi
  - Öğretmen kontrollü Sokratik AI Öğrenme Asistanı (sınıf + görev bazlı izin kontrolü ve doğrudan cevap engeli)
- **Faz Bitiş Kriteri:** Demo Akışı Adım 5, 6, 7 (quiz + Sokratik) ve 8 uçtan uca çalışır.

### Phase 5 — Learning Analytics (Öğrenme Analitiği)
- **Kapsam (P0):**
  - Exit Ticket oluşturma, yayınlama, öğrenci yanıtlama (1-5 güven puanı dahil) ve kapatma
  - Recharts tabanlı Öğretmen Analitik Paneli (başarı trendi, Bloom kazanım grafiği, kavram yanılgısı dağılımı, Exit Ticket özeti)
  - Bireysel Öğrenci Gelişim Takibi (öğretmen görünümü; P1: öğrencinin kendi gelişim sayfası)
  - Gerçek ve anonimleştirilmiş sınıf verisine dayalı AI Pedagojik Öneriler + yeni ders planına geri besleme bağlantısı
- **Faz Bitiş Kriteri:** Demo Akışı Adım 7 (Exit Ticket), 9 ve 10 uçtan uca çalışır; 6 aşamalı pedagojik döngü kapanır.

### Phase 6 — Finalization (Sıkılaştırma ve Doğrulama)
- **Kapsam (P0):**
  - KVKK & PII sızıntı denetimi (tüm AI çağrılarında payload doğrulaması)
  - Geliştirme/demo için gerçekçi sentetik öğrenci veri seti (`DatabaseSeeder`)
  - Rate limiting ayarları, Admin kullanıcı ve `AiGenerationLog` özet ekranı
  - 10 adımlık demo akışının uçtan uca regresyon testleri ve teslimat kontrol listesi
- **Faz Bitiş Kriteri:** `12-test-scenarios-and-acceptance-criteria.md` içindeki tüm kritik kabul kriterleri yeşil geçer.

---

## 3. Öncelik Matrisi (MoSCoW Özeti)

| Öncelik | Kapsam |
|---|---|
| **Must Have (P0)** | Auth/JWT/RBAC + sahiplik, Sınıf CRUD & JoinCode, Ders Planlayıcı (5 model) + Materyal/Etkinlik + PDF, `Draft->Approved` onayı, Quiz + 6 Seviyeli Bloom + Rubrik + Deterministik Puanlama + Öğretmen Onaylı Değerlendirme + Misconception, Öğretmen Kontrollü Sokratik Asistan, Exit Ticket, Recharts Öğretmen Paneli, Gerçek Verili AI Pedagojik Öneri, Öğrenci Gelişim Takibi, PII Koruması & Rate Limiting |
| **Should Have (P1)** | Öğretim Yöntemi Önerici ayrı paneli, Öğrencinin kendi gelişim sayfası, Admin AI kullanım ve kullanıcı yönetimi ekranları, Öneriden tek tıkla ders planı ön doldurma |
| **Won't Have (v1.0 Kapsam Dışı)** | Canlı video ders, harici okul/LMS entegrasyonları, mobil yerel uygulama, ödeme sistemi, veli portalı |
