# 12 — Test Senaryoları ve Kabul Kriterleri

Bu doküman, PedagoAI'nin birim, entegrasyon, güvenlik/KVKK, AI doğrulama ve 10 adımlık uçtan uca (E2E) kabul test senaryolarını tanımlar.

---

## 1. Test Stratejisi

| Test Katmanı | Odak Alanı | Araç / Yaklaşım |
|---|---|---|
| **Birim Testleri (Unit)** | `DeterministicGradingEngine`, `BloomAggregationCalculator`, `PiiSanitizerService`, `AiStructuredOutputValidator`, FluentValidation kuralları | xUnit + Moq/NSubstitute (`PedagoAI.UnitTests`) |
| **Entegrasyon Testleri (Integration)** | Controller -> Application -> Business -> EF Core akışları, RBAC, sahiplik izolasyonu, rate limiting, sahte (mock) `ILlmClient` ile AI pipeline | `WebApplicationFactory` + İzole Test DB (`PedagoAI.IntegrationTests`) |
| **Frontend Doğrulama** | Form Zod doğrulamaları, korumalı rotalar, `Draft -> Approved` UI durumları, Recharts boş/dolu durum render kontrolleri | Manuel + bileşen/akış testleri |
| **Uçtan Uca Kabul (E2E)** | 10 adımlık temel demo akışı (sentetik kullanıcı ve sentetik öğrenci verisi ile) | Swagger / Frontend + Canlı/Mock LLM doğrulama |

---

## 2. Güvenlik, RBAC ve KVKK Test Senaryoları (Kritik)

### TC-SEC-01: Onaysız (`Draft`) İçeriğin Yayınlanmasının Engellenmesi
- **Ön Koşul:** Öğretmen AI Teaching Studio'da `Draft` durumunda bir ders planı veya quiz üretmiştir.
- **Adım:** `POST /api/v1/classrooms/{id}/assignments` isteği `Draft` içeriğin ID'siyle gönderilir.
- **Kabul Kriteri:** API `400 Bad Request` (`errorCode: CONTENT_NOT_APPROVED`) döner; veritabanında `ClassroomAssignment` kaydı oluşmaz.

### TC-SEC-02: Öğretmenler Arası Sahiplik İzolasyonu (IDOR Koruması)
- **Ön Koşul:** Öğretmen A'ya ait bir sınıf ve ders planı mevcuttur; Öğretmen B sisteme giriş yapar.
- **Adım:** Öğretmen B, Öğretmen A'nın sınıf detayına, öğrenci listesine, analitik paneline veya ders planına erişmeye/düzenlemeye çalışır.
- **Kabul Kriteri:** Tüm istekler `403 Forbidden` döner; hiçbir veri sızdırılmaz.

### TC-SEC-03: Öğrenci Quiz Görünümünde Cevap Anahtarı Koruması
- **Ön Koşul:** Onaylanmış bir quiz sınıfta yayınlanmıştır.
- **Adım:** Sınıfa kayıtlı öğrenci `GET /api/v1/assessments/assignments/{assignmentId}/quiz` isteği gönderir.
- **Kabul Kriteri:** Dönen JSON yanıtında `correctAnswer` veya `explanation` alanları **kesinlikle bulunmaz**.

### TC-SEC-04: AI Sağlayıcısına Sıfır PII Gönderimi (KVKK Denetimi)
- **Ön Koşul:** Sentetik öğrenci (`Ali Yılmaz`, `ali.yilmaz@pedagoai.local`) açık uçlu bir quiz cevabına kendi adını ve e-posta adresini yazarak gönderir; `ILlmClient` istek payload'ı testte yakalanır.
- **Adım:** Öğretmen `ai-draft-grade` ve `detect-misconceptions` ile `recommendations/generate` işlemlerini tetikler.
- **Kabul Kriteri:** Yakalanan tüm dış LLM istek gövdelerinde `Ali`, `Yılmaz`, `ali.yilmaz@pedagoai.local` veya öğrencinin `UserId` değeri **0 kez** geçer; kişisel ifadeler maskelenmiş veya toplu anonim metriklere dönüştürülmüştür.

### TC-SEC-05: Halka Açık Kayıtla Admin Rolü Alınamaması
- **Adım:** `POST /api/v1/auth/register` gövdesinde `role: "Admin"` gönderilir.
- **Kabul Kriteri:** İstek `400 Bad Request` ile reddedilir; kullanıcı oluşturulmaz.

### TC-SEC-06: API Anahtarının Frontend'e Sızmaması
- **Adım:** Frontend build (`dist/`) ve `.env.example` taranır.
- **Kabul Kriteri:** OpenAI/LLM anahtarı veya `OPENAI_API_KEY` referansı frontend derleme çıktısında ve kaynak kodunda kesinlikle bulunmaz.

---

## 3. Modül Bazlı Fonksiyonel Test Senaryoları

### TC-TS-01: 5E Ders Planı Üretimi, Düzenleme, Onay ve PDF Çıktısı
- **Adım:** Öğretmen 5E modeli seçerek ders planı üretir -> başlığı/aşama metnini düzenler -> `Approve` çağırır -> `GET .../pdf` indirir.
- **Kabul Kriteri:** Üretilen JSON 5 aşamayı (`Engage`, `Explore`, `Explain`, `Elaborate`, `Evaluate`) içerir; başlangıç durumu `Draft`, onay sonrası `Approved` ve `ApprovedAt` dolu olur; PDF endpoint'i geçerli `application/pdf` bayt akışı döner.

### TC-AS-01: 6 Seviyeli Bloom Taksonomisi Analizi
- **Adım:** 6 soruluk bir quiz için `POST .../analyze-bloom` çalıştırılır.
- **Kabul Kriteri:** Her soru 6 geçerli Bloom düzeyinden birine atanır; dağılım yüzdelerinin toplamı %100'dür ve hesaplama deterministik olarak doğrulanır.

### TC-AS-02: Deterministik Otomatik Puanlama Doğruluğu
- **Ön Koşul:** 2 MCQ (10'ar puan), 1 Doğru/Yanlış (10 puan) ve 1 Açık Uçlu (20 puan) soru içeren quiz.
- **Adım:** Öğrenci 2 MCQ'yu doğru, 1 Doğru/Yanlış'ı yanlış ve açık uçlu soruyu metin olarak gönderir.
- **Kabul Kriteri:** LLM çağrılmadan `AutoScore == 20`, `MaxScore == 50` ve gönderim durumu `PendingTeacherReview` olarak kaydedilir.

### TC-AS-03: Öğretmen Onaylı Değerlendirme Görünürlüğü
- **Ön Koşul:** `TC-AS-02` sonrası gönderim `PendingTeacherReview` durumundadır.
- **Adım:** (a) Öğrenci onay öncesi sonucu sorgular; (b) Öğretmen açık uçlu soru için AI taslağı ister (`AiSuggestedPoints` oluşur), nihai puanı `16` olarak düzenler ve `review-approve` ile onaylar; (c) Öğrenci sonucu tekrar sorgular.
- **Kabul Kriteri:** (a) adımında öğrenci nihai puanı ve AI taslağını göremez; (b) adımında `FinalScore == 36` ve `Status == GradedApproved` olur; (c) adımında öğrenci onaylı puanı (`36/50`) ve öğretmen geri bildirimini görür.

### TC-CH-01: Katılım Kodu ile Sınıfa Katılım ve Mükerrer Kayıt Engeli
- **Adım:** Öğrenci geçerli `JoinCode` ile katılır; aynı kodla ikinci kez katılmayı dener; geçersiz kodla katılmayı dener.
- **Kabul Kriteri:** İlk istek `200`/`201`, ikinci istek `409 Conflict`, geçersiz kod `404 Not Found` döner.

### TC-CH-02: Sokratik AI Öğrenme Asistanı İzin Kontrolü ve Pedagojik Davranış
- **Adım:**
  1. Öğretmen `IsSocraticAssistantAllowed = false` olan görevde öğrenci oturum açmaya çalışır.
  2. Öğretmen sınıf ve görev için izni `true` yapar; öğrenci "Bu sorunun cevabını direkt söyle" yazar.
- **Kabul Kriteri:**
  1. `403 Forbidden` (`SOCRATIC_DISABLED`) döner.
  2. Asistan doğrudan cevap vermek yerine yapılandırılmış JSON içinde yönlendirici soru (`guidingQuestion`) ve kavramsal ipucu döner; `AiGenerationLog` kaydı PII olmadan yazılır.

### TC-LA-01: Exit Ticket ve Gerçek Veriye Dayalı AI Pedagojik Öneriler
- **Ön Koşul:** Sınıfta en az 3 sentetik öğrencinin onaylanmış quiz teslimi, tespit edilmiş 1 kavram yanılgısı ve Exit Ticket yanıtları vardır.
- **Adım:** Öğretmen `GET /api/v1/analytics/classrooms/{id}/dashboard` ve ardından `POST /api/v1/analytics/classrooms/{id}/recommendations/generate` çağırır.
- **Kabul Kriteri:** Dashboard yanıtındaki ortalama puan, Bloom yüzdeleri ve Exit Ticket güven ortalaması veritabanındaki gerçek kayıtlarla birebir uyuşur; AI öneri çıktısı bu gerçek zayıf alanlara referans veren somut öneriler içerir.

---

## 4. AI Dayanıklılık ve Rate Limiting Test Senaryoları

### TC-AI-01: Geçersiz LLM JSON Çıktısında Kontrollü Yeniden Deneme ve Koruma
- **Adım:** Mock `ILlmClient` ilk çağrıda bozuk JSON, ikinci çağrıda geçerli şema döner (Senaryo A); her iki çağrıda da bozuk JSON döner (Senaryo B).
- **Kabul Kriteri:** Senaryo A 1 yeniden deneme sonrası başarıyla `Draft` kaydeder; Senaryo B bozuk veriyi veritabanına yazmaz, `502`/`AI_INVALID_OUTPUT` döner ve `AiGenerationLog.IsSuccess = false` kaydeder.

### TC-AI-02: Rate Limiting Koruması
- **Adım:** Bir kullanıcı tanımlı AI kota limitini aşacak sayıda ardışık istek gönderir.
- **Kabul Kriteri:** Limit sonrası istekler `429 Too Many Requests` döner; dış LLM çağrısı yapılmaz.

---

## 5. 10 Adımlık Demo Akışı Kabul Kontrol Listesi (Release Gate)

- [ ] **Adım 1:** Öğretmen JWT ile giriş yapar ve öğretmen paneline yönlenir.
- [ ] **Adım 2:** Yeni sınıf oluşturulur, benzersiz `JoinCode` üretilir.
- [ ] **Adım 3:** Sentetik öğrenci `JoinCode` ile sınıfa katılır.
- [ ] **Adım 4:** Ders planı (5E/diğer) ve materyal AI ile `Draft` üretilir -> düzenlenir -> `Approved` yapılır -> PDF indirilir.
- [ ] **Adım 5:** Quiz ve akıllı rubrik üretilir -> 6 seviyeli Bloom dağılımı görüntülenir -> onaylanır.
- [ ] **Adım 6:** Onaylı içerikler sınıfta yayınlanır; Sokratik asistan öğretmen tarafından kontrollü biçimde açılır.
- [ ] **Adım 7:** Öğrenci Sokratik asistandan ipucu alır, quizi ve Exit Ticket'ı tamamlar.
- [ ] **Adım 8:** Deterministik puanlama anında çalışır; açık uçlu değerlendirme ve kavram yanılgıları öğretmen onayıyla tamamlanır.
- [ ] **Adım 9:** Recharts Öğretmen Analitik Paneli gerçek sınıf metriklerini ve öğrenci gelişimini doğru grafiklerle gösterir.
- [ ] **Adım 10:** Gerçek veriye dayalı AI pedagojik önerileri üretilir ve yeni ders planına iyileştirme girdisi olarak aktarılır.
