# 04 — Veritabanı ER Diyagramı (Mermaid)

Bu doküman, PedagoAI platformunun SQL Server + Entity Framework Core (EF Core) ilişkisel veritabanı tasarımını Mermaid `erDiagram` formatında ve temel indeks/kısıtlama kararlarıyla birlikte sunar.

## 1. İlişkisel ER Diyagramı

```mermaid
erDiagram
    ApplicationUser {
        uniqueidentifier Id PK
        nvarchar Email UK
        nvarchar FirstName
        nvarchar LastName
        bit IsActive
        datetime2 CreatedAt
        datetime2 UpdatedAt
    }

    Classroom {
        uniqueidentifier Id PK
        uniqueidentifier TeacherId FK
        nvarchar Name
        nvarchar Subject
        nvarchar GradeLevel
        nvarchar Description
        nvarchar JoinCode UK
        bit IsSocraticAssistantEnabled
        bit IsArchived
        datetime2 CreatedAt
        datetime2 UpdatedAt
    }

    ClassroomEnrollment {
        uniqueidentifier Id PK
        uniqueidentifier ClassroomId FK
        uniqueidentifier StudentId FK
        datetime2 EnrolledAt
        bit IsActive
    }

    LessonPlan {
        uniqueidentifier Id PK
        uniqueidentifier TeacherId FK
        uniqueidentifier ClassroomId FK
        nvarchar Title
        nvarchar Subject
        nvarchar GradeLevel
        nvarchar Topic
        nvarchar LearningObjectives
        nvarchar InstructionalModel
        int DurationMinutes
        nvarchar ContentJson
        nvarchar Status
        bit IsAiGenerated
        datetime2 ApprovedAt
        datetime2 CreatedAt
        datetime2 UpdatedAt
    }

    TeachingMaterial {
        uniqueidentifier Id PK
        uniqueidentifier TeacherId FK
        uniqueidentifier LessonPlanId FK
        nvarchar Title
        nvarchar MaterialType
        nvarchar ContentJson
        nvarchar Status
        bit IsAiGenerated
        datetime2 ApprovedAt
        datetime2 CreatedAt
        datetime2 UpdatedAt
    }

    Quiz {
        uniqueidentifier Id PK
        uniqueidentifier TeacherId FK
        uniqueidentifier LessonPlanId FK
        nvarchar Title
        nvarchar Subject
        nvarchar GradeLevel
        nvarchar Topic
        nvarchar Instructions
        decimal TotalPoints
        nvarchar Status
        bit IsAiGenerated
        nvarchar BloomSummaryJson
        datetime2 ApprovedAt
        datetime2 CreatedAt
        datetime2 UpdatedAt
    }

    QuizQuestion {
        uniqueidentifier Id PK
        uniqueidentifier QuizId FK
        int OrderIndex
        nvarchar QuestionText
        nvarchar QuestionType
        nvarchar OptionsJson
        nvarchar CorrectAnswer
        decimal Points
        nvarchar BloomLevel
        nvarchar Explanation
    }

    Rubric {
        uniqueidentifier Id PK
        uniqueidentifier TeacherId FK
        uniqueidentifier QuizId FK
        uniqueidentifier LessonPlanId FK
        nvarchar Title
        nvarchar CriteriaJson
        decimal MaxScore
        nvarchar Status
        bit IsAiGenerated
        datetime2 ApprovedAt
        datetime2 CreatedAt
        datetime2 UpdatedAt
    }

    ExitTicket {
        uniqueidentifier Id PK
        uniqueidentifier TeacherId FK
        uniqueidentifier ClassroomId FK
        uniqueidentifier LessonPlanId FK
        nvarchar Title
        nvarchar PromptsJson
        nvarchar Status
        datetime2 CreatedAt
        datetime2 ClosedAt
    }

    ExitTicketResponse {
        uniqueidentifier Id PK
        uniqueidentifier ExitTicketId FK
        uniqueidentifier StudentId FK
        nvarchar ResponsesJson
        int ConfidenceRating
        datetime2 SubmittedAt
    }

    ClassroomAssignment {
        uniqueidentifier Id PK
        uniqueidentifier ClassroomId FK
        uniqueidentifier TeacherId FK
        nvarchar Title
        nvarchar Description
        nvarchar AssignmentType
        uniqueidentifier LessonPlanId FK
        uniqueidentifier TeachingMaterialId FK
        uniqueidentifier QuizId FK
        uniqueidentifier ExitTicketId FK
        uniqueidentifier RubricId FK
        bit IsSocraticAssistantAllowed
        datetime2 DueDate
        datetime2 PublishedAt
        bit IsActive
    }

    QuizSubmission {
        uniqueidentifier Id PK
        uniqueidentifier ClassroomAssignmentId FK
        uniqueidentifier QuizId FK
        uniqueidentifier StudentId FK
        datetime2 SubmittedAt
        decimal AutoScore
        decimal FinalScore
        decimal MaxScore
        nvarchar Status
        nvarchar TeacherFeedback
        uniqueidentifier ApprovedByTeacherId FK
        datetime2 ApprovedAt
    }

    QuestionAnswer {
        uniqueidentifier Id PK
        uniqueidentifier QuizSubmissionId FK
        uniqueidentifier QuizQuestionId FK
        nvarchar StudentAnswer
        bit IsCorrect
        decimal AwardedPoints
        decimal AiSuggestedPoints
        nvarchar AiFeedbackDraft
        decimal TeacherFinalPoints
        nvarchar TeacherFeedback
    }

    MisconceptionRecord {
        uniqueidentifier Id PK
        uniqueidentifier ClassroomId FK
        uniqueidentifier QuizId FK
        uniqueidentifier QuizQuestionId FK
        nvarchar Topic
        nvarchar MisconceptionTitle
        nvarchar Description
        int AffectedStudentCount
        nvarchar SuggestedRemediation
        nvarchar ConfidenceLevel
        nvarchar Status
        datetime2 DetectedAt
    }

    SocraticSession {
        uniqueidentifier Id PK
        uniqueidentifier ClassroomId FK
        uniqueidentifier ClassroomAssignmentId FK
        uniqueidentifier StudentId FK
        nvarchar TopicContext
        datetime2 StartedAt
        datetime2 LastMessageAt
        bit IsClosed
    }

    SocraticMessage {
        uniqueidentifier Id PK
        uniqueidentifier SocraticSessionId FK
        nvarchar SenderRole
        nvarchar MessageText
        datetime2 CreatedAt
    }

    PedagogicalRecommendation {
        uniqueidentifier Id PK
        uniqueidentifier ClassroomId FK
        uniqueidentifier TeacherId FK
        datetime2 BasedOnPeriodStart
        datetime2 BasedOnPeriodEnd
        nvarchar SummaryMetricsJson
        nvarchar RecommendationsJson
        nvarchar Status
        datetime2 CreatedAt
    }

    AiGenerationLog {
        uniqueidentifier Id PK
        uniqueidentifier UserId FK
        nvarchar FeatureType
        nvarchar PromptTemplateVersion
        nvarchar ModelName
        int InputTokens
        int OutputTokens
        int LatencyMs
        bit IsSuccess
        nvarchar ErrorCode
        datetime2 CreatedAt
    }

    ApplicationUser ||--o{ Classroom : "teaches"
    ApplicationUser ||--o{ ClassroomEnrollment : "enrolls_in"
    Classroom ||--o{ ClassroomEnrollment : "has_members"

    ApplicationUser ||--o{ LessonPlan : "authors"
    Classroom ||--o{ LessonPlan : "optional_context"
    LessonPlan ||--o{ TeachingMaterial : "has_materials"
    ApplicationUser ||--o{ TeachingMaterial : "authors"

    ApplicationUser ||--o{ Quiz : "authors"
    LessonPlan ||--o{ Quiz : "optional_source"
    Quiz ||--o{ QuizQuestion : "contains"

    ApplicationUser ||--o{ Rubric : "authors"
    Quiz ||--o{ Rubric : "optional_rubric"
    LessonPlan ||--o{ Rubric : "optional_rubric"

    Classroom ||--o{ ClassroomAssignment : "publishes"
    ApplicationUser ||--o{ ClassroomAssignment : "publishes"
    LessonPlan ||--o{ ClassroomAssignment : "assigned_as"
    TeachingMaterial ||--o{ ClassroomAssignment : "assigned_as"
    Quiz ||--o{ ClassroomAssignment : "assigned_as"
    ExitTicket ||--o{ ClassroomAssignment : "assigned_as"
    Rubric ||--o{ ClassroomAssignment : "evaluated_with"

    ClassroomAssignment ||--o{ QuizSubmission : "receives"
    Quiz ||--o{ QuizSubmission : "submitted_for"
    ApplicationUser ||--o{ QuizSubmission : "submits"
    QuizSubmission ||--o{ QuestionAnswer : "contains"
    QuizQuestion ||--o{ QuestionAnswer : "answered_by"

    Classroom ||--o{ MisconceptionRecord : "tracks"
    Quiz ||--o{ MisconceptionRecord : "detected_from"
    QuizQuestion ||--o{ MisconceptionRecord : "linked_question"

    Classroom ||--o{ ExitTicket : "hosts"
    ApplicationUser ||--o{ ExitTicket : "creates"
    LessonPlan ||--o{ ExitTicket : "optional_lesson"
    ExitTicket ||--o{ ExitTicketResponse : "collects"
    ApplicationUser ||--o{ ExitTicketResponse : "responds"

    Classroom ||--o{ SocraticSession : "scopes"
    ClassroomAssignment ||--o{ SocraticSession : "context_for"
    ApplicationUser ||--o{ SocraticSession : "participates"
    SocraticSession ||--o{ SocraticMessage : "contains"

    Classroom ||--o{ PedagogicalRecommendation : "analyzed_for"
    ApplicationUser ||--o{ PedagogicalRecommendation : "generated_for"

    ApplicationUser ||--o{ AiGenerationLog : "initiates"
```

## 2. ASP.NET Core Identity Tabloları
`ApplicationUser`, `IdentityUser<Guid>` sınıfından türetilir. Standart ASP.NET Core Identity tabloları (`AspNetRoles`, `AspNetUserRoles`, `AspNetUserClaims`, `AspNetUserLogins`, `AspNetRoleClaims`, `AspNetUserTokens`) `PedagoDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>` üzerinden yönetilir. Roller (`Teacher`, `Student`, `Admin`) sistem açılışında seed edilir.

## 3. Kritik Benzersizlik, İndeks ve Silme (Delete Behavior) Kuralları

| Tablo | Benzersiz Kısıt / İndeks | Silme Davranışı (SQL Server Multiple Cascade Path Koruması) |
|---|---|---|
| `Classroom` | `UNIQUE(JoinCode)` + `INDEX(TeacherId)` | `TeacherId -> Restrict` |
| `ClassroomEnrollment` | `UNIQUE(ClassroomId, StudentId)` | `ClassroomId -> Restrict`, `StudentId -> Restrict` |
| `ClassroomAssignment` | `INDEX(ClassroomId, IsActive, PublishedAt)` | Tüm FK'lar `Restrict` / `NoAction` (silme yerine `IsActive = false` tercih edilir) |
| `QuizQuestion` | `UNIQUE(QuizId, OrderIndex)` | `QuizId -> Cascade` |
| `QuizSubmission` | `UNIQUE(ClassroomAssignmentId, StudentId)` (her öğrenci bir görevde 1 kez gönderim yapar) | `ClassroomAssignmentId -> Restrict`, `StudentId -> Restrict` |
| `QuestionAnswer` | `UNIQUE(QuizSubmissionId, QuizQuestionId)` | `QuizSubmissionId -> Cascade`, `QuizQuestionId -> Restrict` |
| `ExitTicketResponse` | `UNIQUE(ExitTicketId, StudentId)` | `ExitTicketId -> Cascade`, `StudentId -> Restrict` |
| `SocraticMessage` | `INDEX(SocraticSessionId, CreatedAt)` | `SocraticSessionId -> Cascade` |
| `MisconceptionRecord` | `INDEX(ClassroomId, Status, DetectedAt)` | `ClassroomId -> Restrict`, `QuizId -> SetNull` |
| `AiGenerationLog` | `INDEX(UserId, CreatedAt)` + `INDEX(FeatureType, CreatedAt)` | `UserId -> Restrict` (PII veya öğrenci metni saklanmaz) |

## 4. Yapılandırılmış JSON Alanları
SQL Server üzerinde `nvarchar(max)` olarak saklanan ve backend tarafında kesin C# şema sınıflarıyla serialize/deserialize edilen JSON sütunları:
- `LessonPlan.ContentJson`: Öğretim modeline özel aşamalar (ör. 5E: `Engage`, `Explore`, `Explain`, `Elaborate`, `Evaluate`), kaynaklar, farklılaştırma notları.
- `TeachingMaterial.ContentJson`: Etkinlik yönergeleri, çalışma kağıdı bölümleri veya yöntem öneri listesi.
- `Quiz.BloomSummaryJson`: 6 Bloom düzeyinin soru adedi, yüzdesi ve denge notu.
- `QuizQuestion.OptionsJson`: Çoktan seçmeli seçenek dizisi (`["A) ...", "B) ...", ...]`).
- `Rubric.CriteriaJson`: Kriterler, ağırlıklar ve düzey açıklamaları.
- `ExitTicket.PromptsJson` & `ExitTicketResponse.ResponsesJson`: Ders sonu soru-cevap çiftleri.
- `PedagogicalRecommendation.SummaryMetricsJson` & `RecommendationsJson`: Anonimleştirilmiş analitik girdi özeti ve somut öğretim iyileştirme eylemleri.
