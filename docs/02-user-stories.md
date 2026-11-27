# 02 — Kullanıcı Hikâyeleri (User Stories)

Bu doküman, PedagoAI'nin üç kullanıcı rolü (`Teacher`, `Student`, `Admin`) için modül ve faz bazlı kullanıcı hikâyelerini ve kısa kabul özetlerini içerir.

---

## 1. Kimlik Doğrulama ve Hesap Yönetimi (Foundation)

- **US-AUTH-01 (Kayıt ve Giriş):** Bir kullanıcı (`Teacher` veya `Student`) olarak e-posta ve parola ile kayıt olup giriş yapabilmek istiyorum; böylece rolüme uygun çalışma alanına güvenli biçimde erişebilirim.
- **US-AUTH-02 (Oturum Yönetimi):** Oturum açmış bir kullanıcı olarak geçerli JWT oturumumla profil bilgilerimi görebilmek ve güvenle çıkış yapabilmek istiyorum.
- **US-AUTH-03 (Admin Kullanıcı Yönetimi):** Bir `Admin` olarak kayıtlı kullanıcıları listeleyebilmek, rollerini yönetebilmek ve gerektiğinde hesapları pasife alabilmek istiyorum; böylece platform güvenliğini koruyabilirim.

---

## 2. Modül 1 — AI Teaching Studio

- **US-TS-01 (Ders Planı Üretimi):** Bir `Teacher` olarak ders, sınıf düzeyi, konu, kazanım ve pedagojik model (5E, Direct, Inquiry, PBL, Cooperative) seçerek AI destekli yapılandırılmış bir ders planı taslağı oluşturabilmek istiyorum; böylece ders hazırlık süremi azaltabilirim.
- **US-TS-02 (Öğretim Yöntemi Önerisi):** Bir `Teacher` olarak hedef konu ve sınıf düzeyine göre hangi öğretim yöntemlerinin neden uygun olduğunu gerekçeleriyle öneri olarak alabilmek istiyorum; böylece pedagojik olarak doğru yöntem seçebilirim.
- **US-TS-03 (Etkinlik Üretimi):** Bir `Teacher` olarak mevcut bir ders planına bağlı veya bağımsız sınıf içi etkileşimli etkinlik taslakları üretebilmek istiyorum; böylece öğrenci katılımını artırabilirim.
- **US-TS-04 (Materyal Üretimi ve PDF Dışa Aktarma):** Bir `Teacher` olarak ders materyali / çalışma kağıdı taslağı üretip düzenleyebilmek ve bunu PDF olarak indirebilmek istiyorum; böylece sınıfta veya çevrimiçi ortamda paylaşabilirim.
- **US-TS-05 (Taslak Düzenleme ve Onaylama):** Bir `Teacher` olarak AI tarafından üretilen ders planı, etkinlik ve materyalleri önce `Draft` durumunda inceleyip düzenleyebilmek ve ancak `Approved` durumuna getirdiğimde sınıfta yayınlanabilir hâle getirmek istiyorum.

---

## 3. Modül 2 — AI Learning & Assessment

- **US-AS-01 (Quiz Üretimi):** Bir `Teacher` olarak konu, kazanım, soru sayısı ve soru tiplerini (Çoktan Seçmeli, Doğru/Yanlış, Kısa/Açık Uçlu) belirterek AI destekli yapılandırılmış quiz taslağı oluşturabilmek istiyorum.
- **US-AS-02 (6 Seviyeli Bloom Analizi):** Bir `Teacher` olarak oluşturduğum quizin sorularını 6 seviyeli Bloom Taksonomisine (Remember, Understand, Apply, Analyze, Evaluate, Create) göre analiz edebilmek ve eksik bilişsel düzeyleri görebilmek istiyorum.
- **US-AS-03 (Akıllı Rubrik Üretimi):** Bir `Teacher` olarak açık uçlu sorular veya etkinlikler için ölçüt, düzey ve puan ağırlıkları içeren akıllı rubrik taslağı üretip düzenleyerek onaylayabilmek istiyorum.
- **US-AS-04 (Deterministik Otomatik Puanlama):** Bir `Teacher` olarak öğrencilerin çoktan seçmeli ve doğru/yanlış cevaplarının sistem tarafından anında ve deterministik olarak puanlanmasını istiyorum; böylece nesnel sorularda zaman kazanıp hatasız sonuç alabilirim.
- **US-AS-05 (Öğretmen Onaylı Değerlendirme):** Bir `Teacher` olarak açık uçlu öğrenci yanıtları için sistemin oluşturduğu rubrik tabanlı AI ön değerlendirme taslağını inceleyip puan ve geri bildirimi düzenleyerek onaylamak istiyorum; böylece nihai değerlendirme kararı bana ait olur.
- **US-AS-06 (Kavram Yanılgısı Tespiti):** Bir `Teacher` olarak bir quiz veya konu kapsamında sınıf genelindeki yanlış yanıtlar üzerinden anonimleştirilmiş analizle tekrarlayan kavram yanılgılarını (misconceptions) ve giderme önerilerini görmek istiyorum.

---

## 4. Modül 3 — Classroom Hub

- **US-CH-01 (Sınıf CRUD):** Bir `Teacher` olarak yeni sınıf oluşturabilmek, sınıflarımı listeleyebilmek, bilgilerini güncelleyebilmek ve dönemi biten sınıfları arşivleyebilmek istiyorum.
- **US-CH-02 (Katılım Kodu Yönetimi):** Bir `Teacher` olarak her sınıf için benzersiz bir katılım kodu (`JoinCode`) görüntüleyebilmek ve güvenlik gerekçesiyle gerektiğinde yenileyebilmek istiyorum.
- **US-CH-03 (Katılım Kodu ile Sınıfa Katılma):** Bir `Student` olarak öğretmenimden aldığım katılım kodunu girerek ilgili sınıfa katılabilmek ve kayıtlı sınıflarımı listeleyebilmek istiyorum.
- **US-CH-04 (Onaylı İçerik Yayınlama):** Bir `Teacher` olarak yalnızca `Approved` durumundaki ders planı, etkinlik, materyal, quiz ve Exit Ticket içeriklerini seçtiğim sınıfa son tarih (opsiyonel) ile yayınlayabilmek istiyorum.
- **US-CH-05 (Öğrenci Çalışma Alanı):** Bir `Student` olarak kayıtlı olduğum sınıflarda yayınlanan materyalleri, aktif quizleri, Exit Ticket görevlerini ve öğretmen onaylı puan/geri bildirimlerimi tek bir Öğrenci Çalışma Alanında görebilmek istiyorum.
- **US-CH-06 (Öğretmen Kontrollü Sokratik Asistan Ayarı):** Bir `Teacher` olarak Sokratik AI Öğrenme Asistanını sınıf veya belirli bir etkinlik/görev bazında açıp kapatabilmek istiyorum; böylece ölçme sırasında (ör. sınav anında) kapalı, çalışma sırasında açık tutabilirim.
- **US-CH-07 (Sokratik AI Öğrenme Asistanı ile Çalışma):** Bir `Student` olarak öğretmenimin izin verdiği bir etkinlikte anlamadığım bir konuda Sokratik AI asistana soru sorabilmek ve doğrudan cevap yerine beni düşünmeye yönlendiren ipuçları almak istiyorum.

---

## 5. Modül 4 — Learning Analytics

- **US-LA-01 (Exit Ticket Oluşturma ve Yayınlama):** Bir `Teacher` olarak ders sonunda öğrencilerin anlama düzeylerini ve özgüven puanlarını ölçmek için kısa bir Exit Ticket oluşturup sınıfta yayınlayabilmek istiyorum.
- **US-LA-02 (Exit Ticket Yanıtlama):** Bir `Student` olarak yayınlanan Exit Ticket sorularını ve 1-5 arası anlama/güven derecelendirmesini hızlıca gönderebilmek istiyorum.
- **US-LA-03 (Recharts Öğretmen Analitik Paneli):** Bir `Teacher` olarak sınıfımın ortalama başarı puanını, Bloom Taksonomisi kazanım dağılımını, kavram yanılgısı sıklıklarını, katılım/tamamlama oranlarını ve Exit Ticket özetlerini Recharts grafikleriyle tek panelde incelemek istiyorum.
- **US-LA-04 (Gerçek Veriye Dayalı AI Pedagojik Öneriler):** Bir `Teacher` olarak sınıfımın gerçek quiz sonuçları, Bloom eksikleri, kavram yanılgıları ve Exit Ticket yanıtlarına dayalı AI pedagojik iyileştirme önerileri üretmek ve bunu sonraki ders planıma referans olarak kullanmak istiyorum.
- **US-LA-05 (Öğrenci Gelişim Takibi — Öğretmen Görünümü):** Bir `Teacher` olarak sınıfımdaki her bir öğrencinin zaman içindeki quiz performansını, Bloom düzeylerindeki gelişimini ve tamamlanan görevlerini bireysel olarak takip edebilmek istiyorum.
- **US-LA-06 (Öğrenci Gelişim Takibi — Öğrenci Görünümü):** Bir `Student` olarak yalnızca kendi onaylanmış puanlarımı, konu/Bloom bazlı güçlü ve gelişime açık yönlerimi zaman çizelgesi üzerinde görebilmek istiyorum.

---

## 6. Güvenlik, Yönetişim ve KVKK

- **US-SEC-01 (Sahiplik İzolasyonu):** Bir `Teacher` olarak başka bir öğretmenin sınıfına, taslaklarına veya öğrenci verilerine erişilememesini; bir `Student` olarak da kayıtlı olmadığım sınıflara veya başka öğrencilerin gönderimlerine erişilememesini bekliyorum.
- **US-SEC-02 (PII Korumalı AI Kullanımı):** Bir `Teacher` ve `Admin` olarak AI sağlayıcısına giden hiçbir istekte öğrenci ad-soyad, e-posta veya kimlik numarası gibi kişisel verilerin bulunmamasını bekliyorum.
- **US-SEC-03 (AI Kullanım ve Hız Limiti İzleme):** Bir `Admin` olarak AI servis kullanım istatistiklerini (istek sayısı, token kullanımı, başarı/hata oranları, gecikme) kişisel içerik barındırmayan denetim kayıtları üzerinden izleyebilmek istiyorum.
