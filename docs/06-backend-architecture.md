# 06 — Backend Katman Mimarisi

PedagoAI backend uygulaması **ASP.NET Core 8 Web API (C#)** üzerinde, şartnamede belirtilen **5 katmanlı mimari** (`Entities`, `DataAccess`, `Business`, `Application`, `WebAPI`) ile yapılandırılacaktır.

---

## 1. Çözüm (Solution) ve Proje Yapısı

```text
backend/
├── PedagoAI.sln
├── src/
│   ├── PedagoAI.Entities/        # Katman 1: Domain varlıkları, enum'lar, temel sınıflar
│   ├── PedagoAI.DataAccess/      # Katman 2: EF Core DbContext, Configurations, Repositories, Migrations
│   ├── PedagoAI.Business/        # Katman 3: İş kuralları, domain servisleri, puanlama motoru, AI & PDF servisleri
│   ├── PedagoAI.Application/     # Katman 4: DTO'lar, AutoMapper profilleri, FluentValidation, Application Facade servisleri
│   └── PedagoAI.WebAPI/          # Katman 5: Controllers, Middlewares, Auth/JWT, Rate Limiting, Swagger, DI
└── tests/
    ├── PedagoAI.UnitTests/       # Business, deterministik puanlama, PII maskeleme ve validator testleri
    └── PedagoAI.IntegrationTests/# WebApplicationFactory + API güvenlik/akış testleri
```

---

## 2. Katman Bağımlılık Diyagramı

```mermaid
flowchart TD
    WebAPI["PedagoAI.WebAPI<br/>(Controllers, Middleware, DI, JWT, Swagger)"]
    Application["PedagoAI.Application<br/>(DTOs, Validators, AutoMapper, Use-Case Facades)"]
    Business["PedagoAI.Business<br/>(Domain Services, Grading Engine, AI/LLM, PII Sanitizer, PDF)"]
    DataAccess["PedagoAI.DataAccess<br/>(EF Core DbContext, Repositories, UnitOfWork, Migrations)"]
    Entities["PedagoAI.Entities<br/>(Entities, Enums, BaseEntity)"]

    WebAPI --> Application
    WebAPI -.->|Composition Root DI Registration| Business
    WebAPI -.->|Composition Root DI Registration| DataAccess
    Application --> Business
    Application --> Entities
    Business --> DataAccess
    Business --> Entities
    DataAccess --> Entities
```

> **Katı Bağımlılık Kuralı:**
> - `Entities` hiçbir proje katmanına bağımlı değildir (yalnızca `Microsoft.AspNetCore.Identity.Stores` gibi hafif temel referanslar).
> - `DataAccess` yalnızca `Entities` katmanını bilir.
> - `Business` iş kurallarını ve dış servis entegrasyonlarını (AI, PDF) barındırır; HTTP, Controller veya Swagger hakkında hiçbir şey bilmez.
> - `Application`, dış dünyaya açılan sözleşmeleri (DTO, FluentValidation, AutoMapper) ve Controller'ların çağırdığı kullanım senaryosu koordinasyonunu yönetir.
> - `WebAPI` yalnızca HTTP protokolü, yetkilendirme, rate limiting, middleware ve DI bağlantısından sorumludur; Controller içinde iş kuralı veya doğrudan `DbContext` sorgusu yazılmaz.

---

## 3. Katman Sorumlulukları Detayı

### 3.1 `PedagoAI.Entities`
- `Common/BaseEntity.cs`
- `Enums/`: `ContentStatus`, `InstructionalModel`, `MaterialType`, `QuestionType`, `BloomLevel`, `AssignmentType`, `SubmissionStatus`, `MisconceptionStatus`, `ExitTicketStatus`, `SocraticSenderRole`, `RecommendationStatus`, `AiFeatureType`
- `Identity/ApplicationUser.cs`
- Modül bazlı klasörler: `Classroom/`, `TeachingStudio/`, `Assessment/`, `Analytics/`, `Governance/`

### 3.2 `PedagoAI.DataAccess`
- `Context/PedagoDbContext.cs` (`IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>`)
- `Configurations/`: Her entity için `IEntityTypeConfiguration<T>` (Fluent API ile uzunluk, indeks, benzersiz kısıt ve `DeleteBehavior.Restrict` tanımları)
- `Repositories/`:
  - `IGenericRepository<T>` & `GenericRepository<T>`
  - Özelleştirilmiş repository'ler: `IClassroomRepository`, `IQuizRepository`, `IAnalyticsRepository`, `IAssignmentRepository`
- `UnitOfWork/IUnitOfWork.cs` & `UnitOfWork.cs` (çoklu tablo yazımlarında atomik işlem garantisi)
- `Seed/DatabaseSeeder.cs`: Roller (`Teacher`, `Student`, `Admin`), demo yönetici hesabı ve geliştirme ortamına özel **sentetik** öğretmen/öğrenci/sınıf veri seti.

### 3.3 `PedagoAI.Business`
- **Domain Servisleri:**
  - `AuthService` (Identity + JWT token üretimi)
  - `ClassroomService` (CRUD, benzersiz `JoinCode` üretimi, öğrenci katılımı, sahiplik kontrolü, yayınlama kuralı: yalnızca `Approved` içerik!)
  - `TeachingStudioService` (Ders planı, yöntem önerisi, etkinlik ve materyal üretimi, taslak->onay durum makinesi)
  - `AssessmentService` (Quiz CRUD, 6 seviyeli Bloom analizi, akıllı rubrik, teslim alma, öğretmen onaylı değerlendirme, kavram yanılgısı analizi)
  - `SocraticAssistantService` (Sınıf & görev düzeyinde öğretmen izin kontrolü, konu kapsamı doğrulaması, Sokratik mesaj akışı)
  - `AnalyticsService` (Gerçek veriden sınıf metrikleri, Bloom kazanımları, Exit Ticket özeti, öğrenci gelişim verisi, AI pedagojik öneri tetikleme)
- **Çekirdek Motorlar:**
  - `Grading/DeterministicGradingEngine.cs`: `MultipleChoice` ve `TrueFalse` sorularını büyük/küçük harf ve boşluk normalize ederek deterministik biçimde puanlar; asla AI çağırmaz.
  - `Analytics/BloomAggregationCalculator.cs`: 6 Bloom düzeyinin soru ve öğrenci başarı yüzdelerini deterministik olarak hesaplar.
  - `Privacy/PiiSanitizerService.cs`: AI servisine gidecek metin ve toplu veri paketlerinden ad, soyad, e-posta, telefon, T.C./okul numarası kalıplarını temizler veya anonim etiketlerle (`Student_1`, `Student_2`) değiştirir.
  - `AI/`: `ILlmClient`, `OpenAiLlmClient`, `PromptTemplateProvider`, `AiStructuredOutputValidator`, `AiOrchestratorService` (Detay: `09-ai-service-architecture.md`).
  - `Export/PdfExportService.cs`: Ders planı ve öğretim materyallerini düzenli PDF byte dizisine dönüştürür.

### 3.4 `PedagoAI.Application`
- `Common/ServiceResult.cs` & `ApiResponse<T>`: Standartlaştırılmış başarı/hata zarfları (`Success`, `Data`, `ErrorCode`, `Message`, `ValidationErrors`).
- `DTOs/`: Modül bazlı Request/Response DTO'ları (Teacher ve Student görünümleri kesin olarak ayrılmıştır).
- `Mappings/`: `AutoMapper` profilleri (`ClassroomProfile`, `TeachingStudioProfile`, `AssessmentProfile`, `AnalyticsProfile`).
- `Validators/`: Her Request DTO için `FluentValidation` doğrulayıcıları (ör. soru sayısı sınırları, geçerli enum değerleri, `ConfidenceRating` 1-5 aralığı, parola karmaşıklığı).
- `Services/` (Application Facades): `IClassroomAppService`, `ITeachingStudioAppService`, `IAssessmentAppService`, `IAnalyticsAppService`, `ISocraticAppService`, `IAuthAppService`, `IAdminAppService`.
  - Controller'dan gelen DTO'yu doğrular, `Business` servisini çağırır, sonucu hedef DTO'ya eşleyerek döner.

### 3.5 `PedagoAI.WebAPI`
- **Controllers:** `AuthController`, `ClassroomsController`, `TeachingStudioController`, `AssessmentsController`, `SubmissionsController`, `SocraticAssistantController`, `ExitTicketsController`, `AnalyticsController`, `AdminController`.
- **Middleware & Pipeline Sırası:**
  1. `CorrelationIdMiddleware` (her isteğe izleme ID'si ekler)
  2. `GlobalExceptionHandlingMiddleware` (yakalanmamış hataları RFC 7807 `ProblemDetails` + standart `ApiResponse` formatına çevirir; stack trace yalnızca Development ortamında açılır)
  3. `HttpsRedirection` & `SecurityHeadersMiddleware`
  4. `Cors` (yalnızca izinli frontend origin'i)
  5. `RateLimiter` (ASP.NET Core yerleşik Rate Limiting: Auth, genel API ve AI endpoint'leri için ayrı politikalar)
  6. `Authentication` (JWT Bearer)
  7. `Authorization` (RBAC + politika tabanlı kontroller)
  8. `MapControllers`
- **Swagger / OpenAPI:** JWT Bearer güvenlik şeması tanımlı etkileşimli dokümantasyon.

---

## 4. Hata Yönetimi ve İş Kuralı Standartları

| Senaryo | HTTP Kodu | Standart Hata Kodu |
|---|---|---|
| FluentValidation / DTO şema hatası | `400 Bad Request` | `VALIDATION_ERROR` |
| Onaysız (`Draft`) içeriği yayınlama girişimi | `400 Bad Request` | `CONTENT_NOT_APPROVED` |
| Geçersiz veya süresi dolmuş JWT | `401 Unauthorized` | `UNAUTHORIZED` |
| Rol veya kaynak sahipliği ihlali / kapalı Sokratik asistan | `403 Forbidden` | `FORBIDDEN_ACCESS` / `SOCRATIC_DISABLED` |
| Kayıt bulunamadı | `404 Not Found` | `RESOURCE_NOT_FOUND` |
| Mükerrer sınıf kaydı veya tekrar quiz gönderimi | `409 Conflict` | `DUPLICATE_ACTION` |
| AI veya API hız limiti aşımı | `429 Too Many Requests` | `RATE_LIMIT_EXCEEDED` |
| AI servisi zaman aşımı / şema doğrulama hatası | `502 Bad Gateway` / `503 Service Unavailable` | `AI_PROVIDER_ERROR` / `AI_INVALID_OUTPUT` |
