# 01 — Product Requirements Document (PRD): PedagoAI

## 1. Belge Özeti
- **Ürün Adı:** PedagoAI
- **Sürüm:** 1.0 (Mimari ve MVP Temel Şartnamesi)
- **Hedef Kitle:** İlköğretim, ortaöğretim ve yükseköğretim öğretmenleri, öğrenciler ve sistem yöneticileri
- **Temel Değer Önerisi:** Yapay zekayı pedagojik kontrolü öğretmende tutan, ders planlamadan öğrenme analitiğine kadar tüm öğretim döngüsünü tek çatı altında kapatan bir öğretim ve değerlendirme platformuna dönüştürmek.

## 2. Problem Tanımı
Öğretmenler günlük öğretim süreçlerinde dört temel darboğaz yaşamaktadır:
1. **Zaman Baskısı:** 5E, Inquiry veya PBL gibi pedagojik modellere uygun ders planı, etkinlik, materyal ve rubrik hazırlamak yüksek zaman maliyeti doğurur.
2. **Ölçme-Değerlendirme Dengesizliği:** Hazırlanan soruların Bloom Taksonomisi seviyelerine göre bilişsel dağılımını kontrol etmek ve sınıf genelindeki kavram yanılgılarını (misconceptions) erken tespit etmek manuel olarak zordur.
3. **Kontrolsüz Yapay Zeka Kullanımı:** Genel amaçlı sohbet botları öğrencilere doğrudan hazır cevap vererek öğrenmeyi zayıflatır, ayrıca öğretmen denetimi ve KVKK/PII güvenliği sağlamaz.
4. **Kopan Veri Döngüsü:** Sınav sonuçları, ders sonu çıkış biletleri (Exit Ticket) ve sınıf gözlemleri bir sonraki dersin tasarımına sistematik ve ölçülebilir biçimde aktarılamaz.

## 3. Ürün Vizyonu ve Öğretim Döngüsü
PedagoAI, aşağıdaki 6 aşamalı kapalı pedagojik döngüyü uçtan uca dijitalleştirir:

```mermaid
flowchart LR
    A["1. Instructional Design"] --> B["2. AI Content Creation"]
    B --> C["3. Classroom Implementation"]
    C --> D["4. Assessment"]
    D --> E["5. Learning Analytics"]
    E --> F["6. Instructional Improvement"]
    F --> A
```

| Döngü Aşaması | Platform Karşılığı | Sorumlu Modül |
|---|---|---|
| 1. Instructional Design | Konu, kazanım ve öğretim modeli/yöntemi seçimi | AI Teaching Studio |
| 2. AI Content Creation | Ders planı, etkinlik, materyal, quiz ve rubrik taslağı üretimi + öğretmen onayı | AI Teaching Studio & AI Learning & Assessment |
| 3. Classroom Implementation | Onaylı içeriğin sınıfta yayınlanması, Öğrenci Çalışma Alanı ve Sokratik AI rehberliği | Classroom Hub |
| 4. Assessment | Quiz çözümü, deterministik puanlama, öğretmen onaylı değerlendirme, Bloom ve kavram yanılgısı analizi | AI Learning & Assessment |
| 5. Learning Analytics | Recharts öğretmen paneli, Exit Ticket analizleri, bireysel öğrenci gelişim takibi | Learning Analytics |
| 6. Instructional Improvement | Gerçek sınıf metriklerine dayalı AI pedagojik öneriler ve yeni ders planına geri besleme | Learning Analytics -> AI Teaching Studio |

## 4. Hedef Kullanıcı Personaları

### 4.1 Öğretmen (`Teacher`)
- **Profil:** Haftalık birden fazla sınıfa ders veren, ders planı, ölçme aracı ve geri bildirim hazırlamak zorunda olan eğitimci.
- **Hedefler:** Pedagojik modellere uygun kaliteli ders içeriğini hızlıca taslak olarak üretmek, kontrolü elinde tutarak düzenleyip onaylamak, öğrenci kavram yanılgılarını veriye dayalı görüp sonraki dersi iyileştirmek.
- **Kısıtlar:** AI çıktısına körü körüne güvenmek istemez; her içeriğin öğrenciye gitmeden önce kendi onayından geçmesini ister.

### 4.2 Öğrenci (`Student`)
- **Profil:** Katılım kodu ile sınıfa dahil olan, yayınlanan materyalleri inceleyen, quiz ve Exit Ticket yanıtlayan öğrenci.
- **Hedefler:** Anlamadığı kavramlarda doğrudan cevabı kopyalamak yerine adım adım yönlendirilerek öğrenmek, kendi performansını ve onaylı öğretmen geri bildirimlerini net biçimde görmek.
- **Kısıtlar:** Öğretmenin izin vermediği bir etkinlikte Sokratik asistanı kullanamaz; yalnızca kayıtlı olduğu sınıfların içeriklerine erişebilir.

### 4.3 Yönetici (`Admin`)
- **Profil:** Platformun güvenli, düzenli ve sürdürülebilir çalışmasından sorumlu sistem yöneticisi.
- **Hedefler:** Kullanıcı hesaplarını/rollerini yönetmek, AI kullanım metriklerini ve rate limit politikalarını izlemek, sistem sağlığını ve KVKK uyumluluğunu denetlemek.

## 5. Ürün Kapsamı ve Modül Özeti

### 5.1 Kapsam İçi (In-Scope)
1. **Kimlik Doğrulama & Yetkilendirme:** ASP.NET Core Identity + JWT, `Teacher` / `Student` / `Admin` rolleri, kaynak sahipliği kontrolleri.
2. **Modül 1 — AI Teaching Studio:**
   - 5E, Direct, Inquiry, PBL, Cooperative ders planlayıcı
   - Öğretim yöntemi önerici
   - Etkinlik üretici
   - Materyal üretici + PDF dışa aktarma
   - Taslak (`Draft`) -> Onaylı (`Approved`) -> Yayınlı (`Published`) yaşam döngüsü
3. **Modül 2 — AI Learning & Assessment:**
   - Quiz üretici (Çoktan seçmeli, Doğru/Yanlış, Kısa/Açık uçlu)
   - 6 seviyeli Bloom Taksonomisi analizörü
   - Akıllı Rubrik üretici
   - Kavram yanılgısı (Misconception) tespitçisi
   - Deterministik otomatik puanlama + öğretmen onaylı değerlendirme
4. **Modül 3 — Classroom Hub:**
   - Sınıf CRUD ve benzersiz katılım kodu (`JoinCode`)
   - Onaylı etkinlik/materyal/quiz/exit ticket yayınlama
   - Öğrenci Çalışma Alanı (Student Workspace)
   - Öğretmen kontrollü Sokratik AI Öğrenme Asistanı
5. **Modül 4 — Learning Analytics:**
   - Recharts tabanlı öğretmen analitik paneli
   - Exit Ticket oluşturma, toplama ve analiz
   - Gerçek veriye dayalı AI pedagojik öneriler
   - Bireysel öğrenci gelişim takibi
6. **Güvenlik, AI Yönetişimi ve KVKK:**
   - Backend tabanlı LLM soyutlaması, yapılandırılmış JSON şemaları, prompt şablonları, doğrulama, rate limiting
   - AI çağrılarında sıfır PII prensibi, geliştirme/test için sentetik öğrenci verisi

### 5.2 Kapsam Dışı (Out-of-Scope — MVP ve v1.0)
Şartname tutarlılığını korumak adına aşağıdaki unsurlar kapsam dışıdır:
- Canlı görüntülü ders / video konferans (WebRTC / Zoom entegrasyonu)
- Gerçek zamanlı okul yönetim sistemi (MEBBİS / e-Okul / LMS LTI) entegrasyonları
- Mobil yerel (iOS/Android) uygulamalar (yalnızca duyarlı/responsive web)
- Ödeme, abonelik veya faturalandırma modülü
- Veli portalı veya üçüncü parti e-posta/SMS bildirim sistemleri
- Dosya depolama bulutu veya büyük medya (video/ses) barındırma

## 6. Temel Ürün İlkeleri (Non-Negotiable Rules)
1. **Human-in-the-Loop Zorunluluğu:** Hiçbir AI üretimi (ders planı, etkinlik, materyal, quiz, rubrik, açık uçlu puan taslağı) öğretmen açıkça onaylamadan (`Approved`) öğrenciye görünür olamaz.
2. **Deterministik Öncelik:** Çoktan seçmeli ve doğru/yanlış sorular asla LLM ile puanlanmaz; backend deterministik kurallarla kesin puanlama yapar.
3. **Sıfır PII Dışa Aktarımı:** OpenAI/LLM sağlayıcısına öğrenci adı, soyadı, e-posta, kullanıcı ID'si veya doğrudan kimlik belirleyici hiçbir bilgi gönderilmez.
4. **Frontend'de Sıfır API Anahtarı:** Tüm AI istekleri ASP.NET Core 8 Web API üzerinden geçer.
5. **Pedagojik Sokratik Sınır:** Sokratik AI Öğrenme Asistanı, öğretmenin izin verdiği bağlam içinde kalır ve öğrenciye doğrudan yanıt vermek yerine yönlendirici sorular sorar.

## 7. Başarı Ölçütleri (KPIs)
- **Öğretim Döngüsü Tamamlanma:** Bir öğretmenin 10 adımlık temel akışı (sınıf açma -> içerik/quiz üretimi & onayı -> yayınlama -> öğrenci katılımı & Sokratik destek -> puanlama & kavram yanılgısı -> analitik & AI iyileştirme önerisi) hatasız tamamlayabilmesi.
- **İçerik Doğrulama Kalitesi:** AI servisinden dönen JSON çıktılarının %100 şema doğrulamasından geçmesi; geçersiz çıktılarda kontrollü yeniden deneme veya anlamlı hata geri bildirimi verilmesi.
- **Güvenlik & KVKK Uyumu:** Rol/sahiplik ihlali testlerinde %100 red (`401`/`403`), dış AI çağrı yüklerinde %0 PII sızıntısı.
- **Deterministik Puanlama Doğruluğu:** Nesnel (MCQ/TF) sorularda %100 tutarlı puanlama.

## 8. Yol Haritası Özeti (6 Faz)
- **Phase 1 — Foundation:** Çözüm iskeleti, kimlik/rol altyapısı, veritabanı, global hata/doğrulama ve AI soyutlama temeli.
- **Phase 2 — Classroom:** Sınıf CRUD, katılım kodu, öğrenci kaydı ve yayınlama iskeleti.
- **Phase 3 — AI Teaching Studio:** Ders planlayıcı, yöntem önerici, etkinlik & materyal üretici, onay akışı ve PDF dışa aktarma.
- **Phase 4 — Assessment:** Quiz üretici, 6 seviyeli Bloom analizörü, akıllı rubrik, hibrit puanlama, kavram yanılgısı tespitçisi ve Sokratik AI asistan.
- **Phase 5 — Analytics:** Exit Ticket, Recharts öğretmen paneli, öğrenci gelişim takibi ve gerçek veriye dayalı AI pedagojik öneriler.
- **Phase 6 — Finalization:** KVKK/PII denetimi, sentetik veri seti, rate limit ve uçtan uca doğrulama.
