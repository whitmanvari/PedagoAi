# 07 — REST API Endpoint Listesi

Tüm endpoint'ler `/api/v1` ön ekiyle sürüm kontrollü olarak sunulur. Yanıtlar standart `ApiResponse<T>` zarfında döner (`{ success, data, message, errorCode, errors }`).

> **Yetki Kısaltmaları:** `Public` (Herkese açık), `Auth` (Giriş yapmış herhangi bir rol), `Teacher`, `Student`, `Admin`. Tüm korumalı endpoint'lerde kaynak sahipliği (ownership) ayrıca doğrulanır.

---

## 1. Kimlik Doğrulama (`/api/v1/auth`)

| Metot | Endpoint | Yetki | Açıklama |
|---|---|---|---|
| `POST` | `/api/v1/auth/register` | Public | `Teacher` veya `Student` kaydı oluşturur |
| `POST` | `/api/v1/auth/login` | Public | E-posta/parola doğrular ve JWT token döner |
| `GET` | `/api/v1/auth/me` | Auth | Giriş yapmış kullanıcının profil ve rol bilgisini döner |

---

## 2. Classroom Hub (`/api/v1/classrooms`)

| Metot | Endpoint | Yetki | Açıklama |
|---|---|---|---|
| `GET` | `/api/v1/classrooms` | Teacher, Student | Öğretmen kendi sınıflarını, öğrenci kayıtlı olduğu sınıfları listeler |
| `POST` | `/api/v1/classrooms` | Teacher | Yeni sınıf oluşturur ve benzersiz `JoinCode` üretir |
| `GET` | `/api/v1/classrooms/{classroomId}` | Teacher, Student | Sınıf detayını döner (sahiplik/kayıt kontrolüyle; `JoinCode` yalnızca öğretmene döner) |
| `PUT` | `/api/v1/classrooms/{classroomId}` | Teacher | Sınıf bilgilerini ve `IsSocraticAssistantEnabled` ayarını günceller |
| `DELETE` | `/api/v1/classrooms/{classroomId}` | Teacher | Sınıfı arşivler (`IsArchived = true`) |
| `POST` | `/api/v1/classrooms/{classroomId}/regenerate-join-code` | Teacher | Sınıf için yeni benzersiz `JoinCode` üretir |
| `POST` | `/api/v1/classrooms/join` | Student | `JoinCode` ile aktif sınıfa kaydolur |
| `GET` | `/api/v1/classrooms/{classroomId}/students` | Teacher | Sınıfa kayıtlı öğrencileri listeler |
| `DELETE` | `/api/v1/classrooms/{classroomId}/students/{studentId}` | Teacher | Öğrencinin sınıf kaydını pasife alır |
| `GET` | `/api/v1/classrooms/{classroomId}/assignments` | Teacher, Student | Sınıfta yayınlanan etkinlik, materyal, quiz ve Exit Ticket listesini döner |
| `POST` | `/api/v1/classrooms/{classroomId}/assignments` | Teacher | Yalnızca `Approved` durumundaki içeriği sınıfta yayınlar |
| `PATCH` | `/api/v1/classrooms/{classroomId}/assignments/{assignmentId}` | Teacher | Görev son tarihini, aktifliğini veya `IsSocraticAssistantAllowed` bayrağını günceller |

---

## 3. AI Teaching Studio (`/api/v1/studio`)

| Metot | Endpoint | Yetki | Açıklama |
|---|---|---|---|
| `POST` | `/api/v1/studio/lesson-plans/generate` | Teacher | AI ile 5E/Direct/Inquiry/PBL/Cooperative ders planı taslağı (`Draft`) üretir |
| `GET` | `/api/v1/studio/lesson-plans` | Teacher | Öğretmenin ders planlarını (durum/ders filtresiyle) listeler |
| `GET` | `/api/v1/studio/lesson-plans/{id}` | Teacher, Student | Ders planı detayını döner (öğrenci yalnızca kendi sınıfında yayınlananı görebilir) |
| `PUT` | `/api/v1/studio/lesson-plans/{id}` | Teacher | Ders planı taslağını düzenler |
| `POST` | `/api/v1/studio/lesson-plans/{id}/approve` | Teacher | Ders planını `Approved` durumuna geçirir |
| `DELETE` | `/api/v1/studio/lesson-plans/{id}` | Teacher | Yayınlanmamış ders planını siler |
| `GET` | `/api/v1/studio/lesson-plans/{id}/pdf` | Teacher, Student | Ders planını PDF dosyası (`application/pdf`) olarak indirir |
| `POST` | `/api/v1/studio/method-recommendations/generate` | Teacher | Konu ve kazanıma göre öğretim yöntemi önerileri üretir |
| `POST` | `/api/v1/studio/materials/generate` | Teacher | AI ile etkinlik (`Activity`) veya materyal (`Worksheet`, `Summary`, `PresentationOutline`) taslağı üretir |
| `GET` | `/api/v1/studio/materials` | Teacher | Öğretmenin etkinlik ve materyallerini listeler |
| `GET` | `/api/v1/studio/materials/{id}` | Teacher, Student | Materyal detayını döner (öğrenci yalnızca yayınlananı görür) |
| `PUT` | `/api/v1/studio/materials/{id}` | Teacher | Etkinlik/materyal taslağını düzenler |
| `POST` | `/api/v1/studio/materials/{id}/approve` | Teacher | Etkinlik/materyali `Approved` durumuna geçirir |
| `GET` | `/api/v1/studio/materials/{id}/pdf` | Teacher, Student | Materyali PDF olarak dışa aktarır |

---

## 4. AI Learning & Assessment (`/api/v1/assessments`)

### 4.1 Quiz, Bloom Analizi ve Akıllı Rubrik
| Metot | Endpoint | Yetki | Açıklama |
|---|---|---|---|
| `POST` | `/api/v1/assessments/quizzes/generate` | Teacher | AI ile yapılandırılmış quiz taslağı (`Draft`) üretir |
| `GET` | `/api/v1/assessments/quizzes` | Teacher | Öğretmenin quizlerini listeler |
| `GET` | `/api/v1/assessments/quizzes/{quizId}` | Teacher | Quiz detayını doğru cevaplar ve Bloom özetiyle döner |
| `PUT` | `/api/v1/assessments/quizzes/{quizId}` | Teacher | Quiz üst bilgilerini ve sorularını düzenler |
| `POST` | `/api/v1/assessments/quizzes/{quizId}/analyze-bloom` | Teacher | 6 seviyeli Bloom Taksonomisi analizini çalıştırır ve dağılımı günceller |
| `POST` | `/api/v1/assessments/quizzes/{quizId}/approve` | Teacher | Quizi `Approved` durumuna getirir |
| `POST` | `/api/v1/assessments/rubrics/generate` | Teacher | AI ile akıllı rubrik taslağı (`Draft`) üretir |
| `GET` | `/api/v1/assessments/rubrics` | Teacher | Öğretmenin rubriklerini listeler |
| `PUT` | `/api/v1/assessments/rubrics/{rubricId}` | Teacher | Rubrik kriterlerini ve puanlarını düzenler |
| `POST` | `/api/v1/assessments/rubrics/{rubricId}/approve` | Teacher | Rubriği `Approved` durumuna getirir |

### 4.2 Öğrenci Quiz Çözümü, Hibrit Puanlama ve Kavram Yanılgıları
| Metot | Endpoint | Yetki | Açıklama |
|---|---|---|---|
| `GET` | `/api/v1/assessments/assignments/{assignmentId}/quiz` | Student | Yayınlanmış quizi cevap anahtarı olmadan öğrenci görünümünde döner |
| `POST` | `/api/v1/assessments/assignments/{assignmentId}/submit` | Student | Öğrenci yanıtlarını kaydeder; MCQ/TF sorularını deterministik puanlar |
| `GET` | `/api/v1/assessments/assignments/{assignmentId}/submissions` | Teacher | Göreve ait tüm öğrenci teslimlerini ve inceleme durumlarını listeler |
| `GET` | `/api/v1/assessments/submissions/{submissionId}` | Teacher, Student | Teslim detayını döner (öğrenci yalnızca kendi onaylanmış sonucunu görebilir) |
| `POST` | `/api/v1/assessments/submissions/{submissionId}/ai-draft-grade` | Teacher | Açık uçlu yanıtlar için PII olmadan rubrik destekli AI puan/geri bildirim taslağı üretir |
| `POST` | `/api/v1/assessments/submissions/{submissionId}/review-approve` | Teacher | Öğretmenin nihai puan ve geri bildirimini kaydedip `GradedApproved` olarak onaylar |
| `POST` | `/api/v1/assessments/classrooms/{classroomId}/quizzes/{quizId}/detect-misconceptions` | Teacher | Anonimleştirilmiş yanlış yanıtlar üzerinden kavram yanılgılarını tespit eder |
| `GET` | `/api/v1/assessments/classrooms/{classroomId}/misconceptions` | Teacher | Sınıfa ait tespit edilmiş kavram yanılgılarını listeler |
| `PATCH` | `/api/v1/assessments/misconceptions/{id}/status` | Teacher | Kavram yanılgısı durumunu (`Reviewed` / `Resolved`) günceller |

---

## 5. Sokratik AI Öğrenme Asistanı (`/api/v1/socratic`)

| Metot | Endpoint | Yetki | Açıklama |
|---|---|---|---|
| `POST` | `/api/v1/socratic/sessions` | Student | Öğretmen izni açık olan sınıf/görev bağlamında yeni Sokratik oturum başlatır |
| `GET` | `/api/v1/socratic/sessions` | Student | Öğrencinin kendi Sokratik oturum geçmişini listeler |
| `GET` | `/api/v1/socratic/sessions/{sessionId}` | Student, Teacher | Oturum mesajlarını döner (öğretmen kendi sınıfı için pedagojik denetim amaçlı görüntüleyebilir) |
| `POST` | `/api/v1/socratic/sessions/{sessionId}/messages` | Student | Öğrenci sorusunu iletir; PII filtresi ve Sokratik sistem kuralıyla yönlendirici ipucu yanıtı döner |

---

## 6. Learning Analytics & Exit Tickets (`/api/v1/analytics` & `/api/v1/exit-tickets`)

| Metot | Endpoint | Yetki | Açıklama |
|---|---|---|---|
| `POST` | `/api/v1/exit-tickets` | Teacher | Yeni Exit Ticket oluşturur |
| `POST` | `/api/v1/exit-tickets/{id}/publish` | Teacher | Exit Ticket'ı ilgili sınıfta yayınlar |
| `POST` | `/api/v1/exit-tickets/{id}/close` | Teacher | Exit Ticket'ı kapatır |
| `GET` | `/api/v1/exit-tickets/classroom/{classroomId}` | Teacher, Student | Sınıfa ait Exit Ticket listesini döner |
| `POST` | `/api/v1/exit-tickets/{id}/responses` | Student | Exit Ticket yanıtını ve 1-5 arası güven derecelendirmesini gönderir |
| `GET` | `/api/v1/analytics/classrooms/{classroomId}/dashboard` | Teacher | Recharts öğretmen paneli için tüm gerçek sınıf metriklerini döner |
| `GET` | `/api/v1/analytics/classrooms/{classroomId}/students/{studentId}/progress` | Teacher | Belirli bir öğrencinin sınıf içi gelişim verilerini döner |
| `GET` | `/api/v1/analytics/my-progress` | Student | Giriş yapmış öğrencinin kendi onaylı gelişim ve Bloom metriklerini döner |
| `POST` | `/api/v1/analytics/classrooms/{classroomId}/recommendations/generate` | Teacher | Gerçek sınıf metriklerinin anonim özetiyle AI pedagojik iyileştirme önerisi üretir |
| `GET` | `/api/v1/analytics/classrooms/{classroomId}/recommendations` | Teacher | Üretilen pedagojik önerileri listeler |
| `PATCH` | `/api/v1/analytics/recommendations/{id}/status` | Teacher | Öneri durumunu (`Acknowledged` / `Applied`) günceller |

---

## 7. Yönetici Paneli (`/api/v1/admin`)

| Metot | Endpoint | Yetki | Açıklama |
|---|---|---|---|
| `GET` | `/api/v1/admin/users` | Admin | Kullanıcı listesini rol ve durum filtresiyle döner |
| `PATCH` | `/api/v1/admin/users/{userId}/status` | Admin | Kullanıcı hesabını aktif/pasif yapar |
| `GET` | `/api/v1/admin/ai-usage` | Admin | PII içermeyen `AiGenerationLog` özet metriklerini (çağrı sayısı, token, hata oranı, gecikme) döner |
| `GET` | `/api/v1/health` | Public | Sistem ve veritabanı sağlık durumunu döner |
