# 03 — Modül Bazlı Fonksiyonel Gereksinimler

Bu doküman, PedagoAI'nin her modülü için uygulanabilir, test edilebilir fonksiyonel gereksinimleri (`FR-*`) tanımlar.

---

## 1. Ortak Çekirdek ve Kimlik Yönetimi (Core & Auth)

| Kod | Gereksinim | Öncelik |
|---|---|---|
| **FR-CORE-01** | Sistem, ASP.NET Core Identity kullanarak `Teacher`, `Student` ve `Admin` rollerinde kullanıcı kaydı ve yönetimi sağlamalıdır. | P0 |
| **FR-CORE-02** | Kimlik doğrulama JWT Bearer token ile yapılmalı; token içerisinde kullanıcı ID'si, e-posta ve rol claim'leri yer almalıdır. | P0 |
| **FR-CORE-03** | Tüm korunan endpoint'lerde rol bazlı yetkilendirme (`[Authorize(Roles = ...)]`) ve kaynak sahipliği doğrulaması uygulanmalıdır. | P0 |
| **FR-CORE-04** | Tüm AI üretimi içeren varlıklar (`LessonPlan`, `TeachingMaterial`, `Quiz`, `Rubric`) oluşturulduğunda varsayılan olarak `Draft` durumunda kaydedilmelidir. | P0 |
| **FR-CORE-05** | Öğretmen onayı (`Status = Approved`) olmayan hiçbir içerik sınıfta yayınlanamamalıdır (`400 Bad Request` / iş kuralı ihlali dönmelidir). | P0 |
| **FR-CORE-06** | `Admin` rolü kullanıcıları listeleyebilmeli, aktif/pasif durumunu güncelleyebilmeli ve AI kullanım özet kayıtlarını (`AiGenerationLog`) PII içermeden görüntüleyebilmelidir. | P1 |

---

## 2. Modül 1: AI Teaching Studio

| Kod | Gereksinim | Öncelik |
|---|---|---|
| **FR-TS-01** | **Ders Planı Üretimi:** Öğretmen; ders adı, sınıf düzeyi, konu, kazanımlar, süre (dakika) ve öğretim modeli (`FiveE`, `Direct`, `Inquiry`, `PBL`, `Cooperative`) girerek yapılandırılmış JSON formatında ders planı taslağı üretebilmelidir. | P0 |
| **FR-TS-02** | **Model Bazlı Yapı Doğrulaması:** Seçilen öğretim modeline göre ders planı zorunlu bölümleri içermelidir (ör. `FiveE` için Engage, Explore, Explain, Elaborate, Evaluate aşamaları). | P0 |
| **FR-TS-03** | **Öğretim Yöntemi Önerici:** Öğretmen konu, sınıf düzeyi, öğrenci profili/hedefi girdiğinde AI en az 2-3 uygun öğretim yöntemi, kullanım gerekçesi ve sınıf içi uygulama ipuçlarını yapılandırılmış JSON olarak döndürmelidir. | P1 |
| **FR-TS-04** | **Etkinlik Üretici:** Öğretmen mevcut bir ders planına bağlı veya bağımsız olarak süre, grup yapısı ve materyal gereksinimi içeren etkileşimli etkinlik taslağı üretebilmelidir. | P0 |
| **FR-TS-05** | **Materyal Üretici:** Öğretmen çalışma kağıdı (`Worksheet`), konu özeti (`Summary`) veya sunum taslağı (`PresentationOutline`) tipinde yapılandırılmış öğretim materyali üretebilmelidir. | P0 |
| **FR-TS-06** | **Düzenleme ve Onay Akışı:** Öğretmen ürettiği her ders planı, etkinlik ve materyali düzenleyebilmeli, `Draft` -> `Approved` onayından geçirebilmeli ve gerektiğinde silebilmelidir. | P0 |
| **FR-TS-07** | **PDF Dışa Aktarma:** Öğretmen oluşturduğu veya onayladığı ders planı ve materyalleri düzenli tipografiye sahip PDF dosyası olarak indirebilmelidir. | P0 |
| **FR-TS-08** | **Geri Besleme ile Ders İyileştirme:** Öğretmen, Learning Analytics modülündeki pedagojik önerilerden doğrudan yeni bir ders planı taslağı başlatabilmelidir (mevcut konu ve iyileştirme odağı ön doldurulmuş olarak). | P1 |

---

## 3. Modül 2: AI Learning & Assessment

| Kod | Gereksinim | Öncelik |
|---|---|---|
| **FR-AS-01** | **Quiz Üretimi:** Öğretmen; konu, kazanımlar, sınıf düzeyi, soru sayısı ve soru tipi dağılımı (`MultipleChoice`, `TrueFalse`, `ShortAnswer`) belirterek yapılandırılmış JSON formatında quiz taslağı üretebilmelidir. | P0 |
| **FR-AS-02** | **Quiz Soru Yönetimi:** Öğretmen quiz içindeki soruları, seçenekleri, doğru cevabı, puan ağırlığını ve Bloom seviyesini manuel olarak ekleyebilmeli, düzenleyebilmeli veya silebilmelidir. | P0 |
| **FR-AS-03** | **6 Seviyeli Bloom Taksonomisi Analizörü:** Sistem, bir quizdeki her soruyu 6 Bloom düzeyinden birine (`Remember`, `Understand`, `Apply`, `Analyze`, `Evaluate`, `Create`) eşlemeli, yüzde/adet dağılımını hesaplamalı ve bilişsel denge geri bildirimi sunmalıdır. | P0 |
| **FR-AS-04** | **Akıllı Rubrik Üretici:** Öğretmen konu/görev açıklaması ve maksimum puan girerek kriterler, performans düzeyleri (ör. Başlangıç, Gelişmekte, Yetkin, İleri) ve puan aralıkları içeren rubrik taslağı üretebilmeli, düzenleyip onaylayabilmelidir. | P0 |
| **FR-AS-05** | **Deterministik Otomatik Puanlama:** Öğrenci bir quizi gönderdiğinde `MultipleChoice` ve `TrueFalse` tipindeki sorular backend tarafından deterministik olarak puanlanmalı ve `AutoScore` anında hesaplanmalıdır. | P0 |
| **FR-AS-06** | **Öğretmen Onaylı Değerlendirme:** Quiz içinde `ShortAnswer` sorusu varsa gönderim `PendingTeacherReview` durumuna geçmelidir. İsteğe bağlı olarak AI (anonimleştirilmiş yanıt + rubrik ile) puan ve geri bildirim taslağı (`AiSuggestedPoints`, `AiFeedbackDraft`) önerebilir; ancak puan öğrencilere yalnızca öğretmen nihai puanı (`TeacherFinalPoints`) ve gönderimi onayladığında (`GradedApproved`) yansımalıdır. | P0 |
| **FR-AS-07** | **Sadece Nesnel Quiz Akışı:** Quiz yalnızca nesnel sorulardan (`MultipleChoice` / `TrueFalse`) oluşuyorsa deterministik puanlama sonrası `AutoGraded` hesaplanır; öğretmen tek tıkla onaylayarak (`GradedApproved`) veya quiz ayarına göre sonucu öğrencilere açabilir. (Varsayılan güvenli mod: öğretmen incelemesi/onayı desteklenir.) | P0 |
| **FR-AS-08** | **Kavram Yanılgısı (Misconception) Tespitçisi:** Öğretmen belirli bir quiz veya sınıf için analiz tetiklediğinde, sistem öğrencilerin yanlış cevaplarını ve anonimleştirilmiş açık uçlu yanıtlarını toplu olarak AI servisine ileterek tespit edilen kavram yanılgılarını, etkilenen öğrenci sayısını ve pedagojik giderme önerisini `Draft` olarak kaydetmelidir. Öğretmen bunları `Reviewed` / `Resolved` olarak işaretleyebilir. | P0 |

---

## 4. Modül 3: Classroom Hub

| Kod | Gereksinim | Öncelik |
|---|---|---|
| **FR-CH-01** | **Sınıf CRUD:** Öğretmen sınıf adı, ders, sınıf düzeyi ve açıklama ile sınıf oluşturabilmeli; kendi sınıflarını listeleyebilmeli, güncelleyebilmeli ve arşivleyebilmelidir. | P0 |
| **FR-CH-02** | **Katılım Kodu (Join Code):** Her sınıf oluşturulurken çakışmasız, okunabilir (ör. 6-8 karakter alfanümerik) bir `JoinCode` otomatik üretilmelidir. Öğretmen kodu istediği zaman yenileyebilmelidir. | P0 |
| **FR-CH-03** | **Öğrenci Katılımı:** Öğrenci geçerli bir `JoinCode` girerek aktif bir sınıfa kaydolabilmelidir. Aynı sınıfa mükerrer kayıt engellenmelidir. Arşivlenmiş sınıflara yeni kayıt kabul edilmemelidir. | P0 |
| **FR-CH-04** | **Sınıf Listesi Yönetimi:** Öğretmen kendi sınıfındaki kayıtlı öğrencileri görebilmeli ve gerektiğinde bir öğrencinin kaydını pasife alabilmelidir. | P1 |
| **FR-CH-05** | **İçerik Yayınlama (`ClassroomAssignment`):** Öğretmen yalnızca kendine ait ve `Approved` durumundaki ders planı, materyal, quiz veya Exit Ticket içeriğini seçtiği sınıfa (isteğe bağlı son teslim tarihi ve Sokratik asistan izniyle) yayınlayabilmelidir. | P0 |
| **FR-CH-06** | **Öğrenci Çalışma Alanı:** Öğrenci yalnızca kayıtlı olduğu sınıflarda yayınlanan aktif içerikleri, materyalleri, quizleri, Exit Ticket görevlerini ve onaylanmış geri bildirimlerini görüntüleyebilmelidir. | P0 |
| **FR-CH-07** | **Öğretmen Kontrollü Sokratik AI Ayarı:** Öğretmen, Sokratik AI Öğrenme Asistanını hem sınıf genelinde (`Classroom.IsSocraticAssistantEnabled`) hem de etkinlik/görev bazında (`ClassroomAssignment.IsSocraticAssistantAllowed`) açıp kapatabilmelidir. Her iki bayrak da aktif değilse öğrenci asistanı başlatamaz (`403 Forbidden`). | P0 |
| **FR-CH-08** | **Sokratik AI Öğrenme Asistanı Davranışı:** Öğrenci izinli bir etkinlik bağlamında mesaj gönderdiğinde asistan: (a) doğrudan final cevabı vermez, (b) öğrencinin mevcut düşüncesini sorgulayan ve ipucu veren Sokratik sorular sorar, (c) yalnızca ders/etkinlik konusu içinde kalır, (d) oturum başına ve kullanıcı başına rate limit kurallarına tabidir. | P0 |

---

## 5. Modül 4: Learning Analytics

| Kod | Gereksinim | Öncelik |
|---|---|---|
| **FR-LA-01** | **Exit Ticket Yönetimi:** Öğretmen ders sonu için 1-3 kısa soru ve 1-5 arası güven/anlama derecelendirmesi içeren Exit Ticket oluşturabilmeli, sınıfta yayınlayabilmeli ve kapatabilmelidir. | P0 |
| **FR-LA-02** | **Exit Ticket Yanıtlama:** Kayıtlı öğrenci aktif bir Exit Ticket'a bir kez yanıt gönderebilmelidir. | P0 |
| **FR-LA-03** | **Sınıf Analitik Özeti (Recharts Verisi):** Sistem bir sınıf için aşağıdaki gerçek metrikleri hesaplayıp API üzerinden döndürmelidir: ortalama quiz başarısı, tamamlanma/katılım oranı, 6 seviyeli Bloom taksonomisi başarı dağılımı, en sık görülen kavram yanılgıları, Exit Ticket ortalama güven düzeyi ve yanıt özeti. | P0 |
| **FR-LA-04** | **Gerçek Veriye Dayalı AI Pedagojik Öneriler:** Öğretmen sınıf analitik panelinden öneri üretimi tetiklediğinde, backend yalnızca gerçek ve anonimleştirilmiş toplu sınıf metriklerini (Bloom zayıf alanları, kavram yanılgısı başlıkları, Exit Ticket özeti, ortalama başarı) AI servisine göndererek somut öğretim iyileştirme önerileri üretmeli ve kaydetmelidir. | P0 |
| **FR-LA-05** | **Öğrenci Gelişim Takibi (Öğretmen):** Öğretmen sınıfındaki bir öğrencinin tarih sırasına göre quiz puan trendini, Bloom seviyesi bazlı doğruluk oranlarını ve görev tamamlama durumunu inceleyebilmelidir. | P0 |
| **FR-LA-06** | **Öğrenci Gelişim Takibi (Öğrenci):** Öğrenci kendi profilinde yalnızca kendine ait onaylanmış değerlendirmeleri, Bloom güçlü/gelişime açık alanlarını ve ilerleme grafiğini görebilmelidir. | P1 |

---

## 6. Fonksiyonel Olmayan Temel Gereksinimler (Özet)

- **NFR-01 (Performans):** Standart CRUD ve analitik sorguları p95 < 500 ms; AI destekli istekler zaman aşımı korumalı (ör. 30-45 sn) ve kullanıcıya yükleme durumu göstergeli olmalıdır.
- **NFR-02 (Güvenilirlik):** AI servisinden dönen JSON bozuk veya şemaya aykırıysa en fazla 1 kontrollü yeniden deneme yapılmalı, yine başarısız olursa veritabanına bozuk kayıt yazılmamalıdır.
- **NFR-03 (Güvenlik & KVKK):** AI sağlayıcısına PII gönderilmemeli; tüm şifreler Identity hash algoritmasıyla saklanmalı; API anahtarları yalnızca backend ortam değişkenlerinde tutulmalıdır.
- **NFR-04 (Duyarlılık):** Frontend arayüzü Tailwind CSS ile masaüstü ve tablet ekranlarda sorunsuz çalışacak şekilde tasarlanmalıdır.
