# 05 — Entity ve DTO Tasarımları

Bu doküman, `PedagoAI.Entities` katmanındaki domain varlıkları ile `PedagoAI.Application` katmanındaki temel Request/Response DTO tasarımlarını ve modüller arası veri ilişkilerini tanımlar.

---

## 1. Ortak Temel Yapılar ve Enum'lar (`PedagoAI.Entities`)

### 1.1 `BaseEntity`
- `Guid Id`
- `DateTime CreatedAt` (UTC)
- `DateTime? UpdatedAt` (UTC)

### 1.2 Domain Enum'ları
| Enum | Değerler | Kullanım Yeri |
|---|---|---|
| `ContentStatus` | `Draft`, `Approved`, `Published` | `LessonPlan`, `TeachingMaterial`, `Quiz`, `Rubric` |
| `InstructionalModel` | `FiveE`, `Direct`, `Inquiry`, `PBL`, `Cooperative` | `LessonPlan` |
| `MaterialType` | `Activity`, `Worksheet`, `Summary`, `PresentationOutline`, `MethodRecommendation` | `TeachingMaterial` |
| `QuestionType` | `MultipleChoice`, `TrueFalse`, `ShortAnswer` | `QuizQuestion` |
| `BloomLevel` | `Remember`, `Understand`, `Apply`, `Analyze`, `Evaluate`, `Create` | `QuizQuestion`, Analytics |
| `AssignmentType` | `LessonPlan`, `Material`, `Quiz`, `ExitTicket` | `ClassroomAssignment` |
| `SubmissionStatus` | `Submitted`, `AutoGraded`, `PendingTeacherReview`, `GradedApproved` | `QuizSubmission` |
| `MisconceptionStatus` | `Draft`, `Reviewed`, `Resolved` | `MisconceptionRecord` |
| `ExitTicketStatus` | `Draft`, `Published`, `Closed` | `ExitTicket` |
| `SocraticSenderRole` | `Student`, `Assistant` | `SocraticMessage` |
| `RecommendationStatus` | `New`, `Acknowledged`, `Applied` | `PedagogicalRecommendation` |
| `AiFeatureType` | `LessonPlan`, `MethodRecommendation`, `Activity`, `Material`, `Quiz`, `BloomAnalysis`, `Rubric`, `GradingDraft`, `MisconceptionDetection`, `SocraticAssistant`, `PedagogicalRecommendation` | `AiGenerationLog` |

---

## 2. Modül Bazlı Entity Tasarımları

### 2.1 Kimlik ve Kullanıcılar
- **`ApplicationUser : IdentityUser<Guid>`**
  - Alanlar: `FirstName`, `LastName`, `IsActive`, `CreatedAt`, `UpdatedAt`
  - İlişkiler: Öğretmen olarak oluşturduğu `Classrooms`, `LessonPlans`, `TeachingMaterials`, `Quizzes`, `Rubrics`, `ExitTickets`, `PedagogicalRecommendations`; öğrenci olarak `Enrollments`, `QuizSubmissions`, `ExitTicketResponses`, `SocraticSessions`.

### 2.2 Modül 3 — Classroom Hub Entity'leri
- **`Classroom`**
  - Alanlar: `Id`, `TeacherId`, `Name`, `Subject`, `GradeLevel`, `Description`, `JoinCode`, `IsSocraticAssistantEnabled`, `IsArchived`, `CreatedAt`, `UpdatedAt`
  - Modüller arası bağ: `ClassroomAssignment` üzerinden Studio, Assessment ve ExitTicket içeriklerini sınıfa bağlar; `MisconceptionRecord`, `SocraticSession` ve `PedagogicalRecommendation` kayıtlarının kapsamıdır.
- **`ClassroomEnrollment`**
  - Alanlar: `Id`, `ClassroomId`, `StudentId`, `EnrolledAt`, `IsActive`
- **`ClassroomAssignment`**
  - Alanlar: `Id`, `ClassroomId`, `TeacherId`, `Title`, `Description`, `AssignmentType`, `LessonPlanId?`, `TeachingMaterialId?`, `QuizId?`, `ExitTicketId?`, `RubricId?`, `IsSocraticAssistantAllowed`, `DueDate?`, `PublishedAt`, `IsActive`
  - İş Kuralı: Yalnızca `AssignmentType` ile eşleşen bir içerik ID'si dolu olur ve referans verilen içeriğin durumu `Approved` (veya zaten `Published`) olmalıdır.
- **`SocraticSession` & `SocraticMessage`**
  - `SocraticSession`: `Id`, `ClassroomId`, `ClassroomAssignmentId?`, `StudentId`, `TopicContext`, `StartedAt`, `LastMessageAt`, `IsClosed`
  - `SocraticMessage`: `Id`, `SocraticSessionId`, `SenderRole`, `MessageText`, `CreatedAt`

### 2.3 Modül 1 — AI Teaching Studio Entity'leri
- **`LessonPlan`**
  - Alanlar: `Id`, `TeacherId`, `ClassroomId?`, `Title`, `Subject`, `GradeLevel`, `Topic`, `LearningObjectives`, `InstructionalModel`, `DurationMinutes`, `ContentJson`, `Status`, `IsAiGenerated`, `ApprovedAt?`, `CreatedAt`, `UpdatedAt`
  - İlişkiler: Bağlı `TeachingMaterials`, `Quizzes`, `Rubrics`, `ExitTickets`.
- **`TeachingMaterial`**
  - Alanlar: `Id`, `TeacherId`, `LessonPlanId?`, `Title`, `MaterialType`, `ContentJson`, `Status`, `IsAiGenerated`, `ApprovedAt?`, `CreatedAt`, `UpdatedAt`

### 2.4 Modül 2 — AI Learning & Assessment Entity'leri
- **`Quiz`**
  - Alanlar: `Id`, `TeacherId`, `LessonPlanId?`, `Title`, `Subject`, `GradeLevel`, `Topic`, `Instructions`, `TotalPoints`, `Status`, `IsAiGenerated`, `BloomSummaryJson`, `ApprovedAt?`, `CreatedAt`, `UpdatedAt`
- **`QuizQuestion`**
  - Alanlar: `Id`, `QuizId`, `OrderIndex`, `QuestionText`, `QuestionType`, `OptionsJson?`, `CorrectAnswer`, `Points`, `BloomLevel`, `Explanation`
- **`Rubric`**
  - Alanlar: `Id`, `TeacherId`, `QuizId?`, `LessonPlanId?`, `Title`, `CriteriaJson`, `MaxScore`, `Status`, `IsAiGenerated`, `ApprovedAt?`, `CreatedAt`, `UpdatedAt`
- **`QuizSubmission`**
  - Alanlar: `Id`, `ClassroomAssignmentId`, `QuizId`, `StudentId`, `SubmittedAt`, `AutoScore`, `FinalScore?`, `MaxScore`, `Status`, `TeacherFeedback?`, `ApprovedByTeacherId?`, `ApprovedAt?`
- **`QuestionAnswer`**
  - Alanlar: `Id`, `QuizSubmissionId`, `QuizQuestionId`, `StudentAnswer`, `IsCorrect?`, `AwardedPoints?`, `AiSuggestedPoints?`, `AiFeedbackDraft?`, `TeacherFinalPoints?`, `TeacherFeedback?`
- **`MisconceptionRecord`**
  - Alanlar: `Id`, `ClassroomId`, `QuizId?`, `QuizQuestionId?`, `Topic`, `MisconceptionTitle`, `Description`, `AffectedStudentCount`, `SuggestedRemediation`, `ConfidenceLevel`, `Status`, `DetectedAt`

### 2.5 Modül 4 — Learning Analytics & AI Governance Entity'leri
- **`ExitTicket` & `ExitTicketResponse`**
  - `ExitTicket`: `Id`, `TeacherId`, `ClassroomId`, `LessonPlanId?`, `Title`, `PromptsJson`, `Status`, `CreatedAt`, `ClosedAt?`
  - `ExitTicketResponse`: `Id`, `ExitTicketId`, `StudentId`, `ResponsesJson`, `ConfidenceRating` (1..5), `SubmittedAt`
- **`PedagogicalRecommendation`**
  - Alanlar: `Id`, `ClassroomId`, `TeacherId`, `BasedOnPeriodStart`, `BasedOnPeriodEnd`, `SummaryMetricsJson`, `RecommendationsJson`, `Status`, `CreatedAt`
- **`AiGenerationLog`**
  - Alanlar: `Id`, `UserId`, `FeatureType`, `PromptTemplateVersion`, `ModelName`, `InputTokens`, `OutputTokens`, `LatencyMs`, `IsSuccess`, `ErrorCode?`, `CreatedAt`

---

## 3. Temel DTO Tasarımları (`PedagoAI.Application.DTOs`)

> **Kural:** Entity sınıfları hiçbir zaman doğrudan API yanıtı olarak döndürülmez. Öğrenci DTO'ları, quiz çözümü tamamlanıp öğretmen onaylamadan doğru cevap (`CorrectAnswer`) alanını **asla** içermez.

### 3.1 Auth & Admin DTO'ları
- `RegisterRequestDto`: `FirstName`, `LastName`, `Email`, `Password`, `Role` (`Teacher` veya `Student`; `Admin` kaydı halka açık değildir)
- `LoginRequestDto`: `Email`, `Password`
- `AuthResponseDto`: `AccessToken`, `ExpiresAt`, `User` (`UserProfileDto`: `Id`, `FirstName`, `LastName`, `Email`, `Role`)
- `AdminUserSummaryDto`: `Id`, `FirstName`, `LastName`, `Email`, `Role`, `IsActive`, `CreatedAt`
- `AiUsageStatsDto`: `TotalCalls`, `SuccessRate`, `TotalInputTokens`, `TotalOutputTokens`, `AverageLatencyMs`, `BreakdownByFeature`

### 3.2 AI Teaching Studio DTO'ları
- `GenerateLessonPlanRequestDto`: `ClassroomId?`, `Subject`, `GradeLevel`, `Topic`, `LearningObjectives`, `InstructionalModel`, `DurationMinutes`, `ImprovementFocus?`
- `UpdateLessonPlanRequestDto`: `Title`, `LearningObjectives`, `DurationMinutes`, `Content` (`LessonPlanContentDto`)
- `LessonPlanDto`: `Id`, `ClassroomId?`, `Title`, `Subject`, `GradeLevel`, `Topic`, `LearningObjectives`, `InstructionalModel`, `DurationMinutes`, `Content`, `Status`, `IsAiGenerated`, `ApprovedAt?`, `CreatedAt`
- `RecommendMethodRequestDto`: `Subject`, `GradeLevel`, `Topic`, `LearningObjectives`, `ClassContext?`
- `MethodRecommendationResponseDto`: `RecommendedMethods[]` (`MethodName`, `SuitabilityScore`, `PedagogicalRationale`, `ClassroomTips[]`)
- `GenerateMaterialRequestDto`: `LessonPlanId?`, `Subject`, `GradeLevel`, `Topic`, `MaterialType`, `AdditionalInstructions?`
- `TeachingMaterialDto`: `Id`, `LessonPlanId?`, `Title`, `MaterialType`, `Content`, `Status`, `IsAiGenerated`, `ApprovedAt?`, `CreatedAt`

### 3.3 AI Learning & Assessment DTO'ları
- `GenerateQuizRequestDto`: `LessonPlanId?`, `Subject`, `GradeLevel`, `Topic`, `LearningObjectives`, `MultipleChoiceCount`, `TrueFalseCount`, `ShortAnswerCount`, `TargetBloomLevels[]?`
- `QuizDetailTeacherDto`: `Id`, `Title`, `Subject`, `GradeLevel`, `Topic`, `TotalPoints`, `Status`, `BloomSummary`, `Questions[]` (`QuizQuestionTeacherDto`: `CorrectAnswer` ve `Explanation` dahil)
- `QuizDetailStudentDto`: `Id`, `AssignmentId`, `Title`, `Instructions`, `TotalPoints`, `DueDate?`, `IsSocraticAssistantAllowed`, `Questions[]` (`QuizQuestionStudentDto`: `CorrectAnswer` **YOKTUR**)
- `BloomAnalysisResultDto`: `QuizId`, `TotalQuestions`, `Distribution[]` (`BloomLevel`, `Count`, `Percentage`), `HigherOrderRatio`, `BalanceFeedback`
- `GenerateRubricRequestDto`: `QuizId?`, `LessonPlanId?`, `Topic`, `TaskDescription`, `MaxScore`, `CriteriaCount`
- `RubricDto`: `Id`, `QuizId?`, `LessonPlanId?`, `Title`, `MaxScore`, `Status`, `Criteria[]` (`Name`, `Weight`, `Levels[]`)
- `SubmitQuizRequestDto`: `Answers[]` (`QuizQuestionId`, `StudentAnswer`)
- `TeacherReviewSubmissionRequestDto`: `AnswerReviews[]` (`QuestionAnswerId`, `TeacherFinalPoints`, `TeacherFeedback?`), `OverallTeacherFeedback?`, `ApproveAndPublishResult`
- `QuizSubmissionResultDto`: `Id`, `QuizTitle`, `SubmittedAt`, `AutoScore`, `FinalScore?`, `MaxScore`, `Status`, `TeacherFeedback?`, `Answers[]` (öğrenci görünümünde yalnızca `GradedApproved` sonrası puan/geri bildirim görünür)
- `MisconceptionDto`: `Id`, `ClassroomId`, `QuizId?`, `Topic`, `MisconceptionTitle`, `Description`, `AffectedStudentCount`, `SuggestedRemediation`, `ConfidenceLevel`, `Status`, `DetectedAt`

### 3.4 Classroom Hub DTO'ları
- `CreateClassroomRequestDto` / `UpdateClassroomRequestDto`: `Name`, `Subject`, `GradeLevel`, `Description`, `IsSocraticAssistantEnabled`
- `ClassroomSummaryDto`: `Id`, `Name`, `Subject`, `GradeLevel`, `JoinCode` (sadece öğretmen), `StudentCount`, `IsSocraticAssistantEnabled`, `IsArchived`
- `JoinClassroomRequestDto`: `JoinCode`
- `PublishAssignmentRequestDto`: `Title`, `Description?`, `AssignmentType`, `ContentId`, `RubricId?`, `IsSocraticAssistantAllowed`, `DueDate?`
- `ClassroomAssignmentDto`: `Id`, `ClassroomId`, `Title`, `Description`, `AssignmentType`, `ContentId`, `IsSocraticAssistantAllowed`, `DueDate?`, `PublishedAt`, `StudentSubmissionStatus?`
- `StartSocraticSessionRequestDto`: `ClassroomId`, `ClassroomAssignmentId?`, `InitialQuestion`
- `SendSocraticMessageRequestDto`: `MessageText`
- `SocraticMessageDto`: `Id`, `SenderRole`, `MessageText`, `CreatedAt`

### 3.5 Learning Analytics DTO'ları
- `CreateExitTicketRequestDto`: `ClassroomId`, `LessonPlanId?`, `Title`, `Prompts[]`
- `SubmitExitTicketRequestDto`: `Responses[]` (`PromptIndex`, `AnswerText`), `ConfidenceRating` (1..5)
- `ClassroomAnalyticsDashboardDto`:
  - `ClassroomId`, `ClassroomName`, `ActiveStudentCount`
  - `AverageQuizScore`, `AssignmentCompletionRate`, `AverageExitTicketConfidence`
  - `ScoreTrend[]` (`DateLabel`, `QuizTitle`, `AveragePercentage`)
  - `BloomPerformance[]` (`BloomLevel`, `AverageAccuracyPercentage`, `QuestionCount`)
  - `TopMisconceptions[]` (`MisconceptionTitle`, `Topic`, `AffectedStudentCount`, `Status`)
  - `ExitTicketSummary` (`ResponseCount`, `ConfidenceDistribution[]`, `RecentHighlights[]`)
- `StudentProgressDto`: `StudentId`, `StudentDisplayName`, `CompletedAssignmentsCount`, `AverageScorePercentage`, `QuizHistory[]`, `BloomMastery[]`
- `PedagogicalRecommendationDto`: `Id`, `ClassroomId`, `SummaryMetrics`, `Recommendations[]` (`Priority`, `TargetArea`, `Finding`, `SuggestedAction`, `RecommendedInstructionalModel`), `Status`, `CreatedAt`

---

## 4. Modüller Arası Veri Akış İlişkileri

```mermaid
flowchart TD
    LP["LessonPlan (Approved)"] -->|Kaynak| TM["TeachingMaterial (Approved)"]
    LP -->|Kaynak| Q["Quiz + QuizQuestions (Approved)"]
    LP -->|Kaynak| R["Rubric (Approved)"]
    LP -->|Kaynak| ET["ExitTicket"]

    LP --> CA["ClassroomAssignment"]
    TM --> CA
    Q --> CA
    ET --> CA
    R -.->|Değerlendirme Ölçütü| CA

    CA -->|Öğrenci Erişimi| SS["SocraticSession (İzinli ise)"]
    CA -->|Öğrenci Gönderimi| QS["QuizSubmission + QuestionAnswers"]
    ET -->|Öğrenci Yanıtı| ETR["ExitTicketResponse"]

    QS -->|Anonimleştirilmiş Analiz| MR["MisconceptionRecord"]
    QS -->|Gerçek Metrikler| AN["Learning Analytics Aggregator"]
    MR -->|Gerçek Metrikler| AN
    ETR -->|Gerçek Metrikler| AN

    AN -->|Anonim Özet| PR["PedagogicalRecommendation"]
    PR -.->|Instructional Improvement| LP
```
