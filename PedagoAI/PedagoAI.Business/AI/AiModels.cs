using PedagoAI.Entities.Enums;

namespace PedagoAI.Business.AI;

public record LessonPlanPromptInput(
    string Subject,
    string GradeLevel,
    string Topic,
    InstructionalModel InstructionalModel,
    int DurationMinutes,
    string? TargetOutcomes);

public record TeachingMethodPromptInput(
    string Subject,
    string GradeLevel,
    string Topic,
    string? LearningObjectives,
    string? ClassContext);

public record ActivityPromptInput(
    string Subject,
    string GradeLevel,
    string Topic,
    string ActivityType,
    int DurationMinutes,
    string? AdditionalInstructions);

public record MaterialPromptInput(
    string Subject,
    string GradeLevel,
    string Topic,
    LearningMaterialType MaterialType,
    string? AdditionalInstructions);

public class LessonPlanPhasePayload
{
    public string PhaseName { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public List<string> TeacherActions { get; set; } = new();
    public List<string> StudentActions { get; set; } = new();
    public List<string> MaterialsNeeded { get; set; } = new();
}

public class LessonPlanAiPayload
{
    public string Title { get; set; } = string.Empty;
    public string Summary { get; set; } = string.Empty;
    public List<string> LearningOutcomes { get; set; } = new();
    public List<LessonPlanPhasePayload> Phases { get; set; } = new();
    public string AssessmentStrategy { get; set; } = string.Empty;
    public string DifferentiationNotes { get; set; } = string.Empty;
}

public class TeachingMethodItemPayload
{
    public string MethodName { get; set; } = string.Empty;
    public int SuitabilityScore { get; set; }
    public string PedagogicalRationale { get; set; } = string.Empty;
    public string BestForStage { get; set; } = string.Empty;
    public List<string> ClassroomApplicationTips { get; set; } = new();
}

public class TeachingMethodsAiPayload
{
    public List<TeachingMethodItemPayload> RecommendedMethods { get; set; } = new();
}

public class ActivityAiPayload
{
    public string Title { get; set; } = string.Empty;
    public string ActivityType { get; set; } = string.Empty;
    public string Objective { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public string GroupStructure { get; set; } = string.Empty;
    public List<string> Instructions { get; set; } = new();
    public List<string> MaterialsNeeded { get; set; } = new();
    public string AssessmentCheck { get; set; } = string.Empty;
}

public class MaterialSectionPayload
{
    public string Heading { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public List<string> DiscussionPrompts { get; set; } = new();
}

public class MaterialAiPayload
{
    public string Title { get; set; } = string.Empty;
    public string Overview { get; set; } = string.Empty;
    public List<MaterialSectionPayload> Sections { get; set; } = new();
    public List<string> KeyTakeaways { get; set; } = new();
    public List<string> PracticeQuestions { get; set; } = new();
}

public record AiExecutionResult<T>(
    bool IsSuccess,
    T? Data,
    bool IsFallback,
    string ModelName,
    string? ErrorCode = null,
    string? ErrorMessage = null);

public record QuizPromptInput(
    string Subject,
    string GradeLevel,
    string Topic,
    int QuestionCount,
    DifficultyLevel Difficulty,
    IReadOnlyList<QuestionType> QuestionTypes,
    IReadOnlyList<BloomLevel> BloomLevels,
    string? AdditionalInstructions);

public class QuizQuestionAiPayload
{
    public string QuestionText { get; set; } = string.Empty;
    public string QuestionType { get; set; } = "MultipleChoice";
    public string Difficulty { get; set; } = "Medium";
    public string BloomLevel { get; set; } = "Understand";
    public List<string> Options { get; set; } = new();
    public string CorrectAnswer { get; set; } = string.Empty;
    public decimal Points { get; set; } = 10;
    public string Explanation { get; set; } = string.Empty;
}

public class QuizAiPayload
{
    public string Title { get; set; } = string.Empty;
    public string Instructions { get; set; } = string.Empty;
    public List<QuizQuestionAiPayload> Questions { get; set; } = new();
}

public record MisconceptionAnswerItemInput(
    int QuestionOrder,
    string QuestionText,
    string QuestionType,
    string BloomLevel,
    string CorrectAnswer,
    string AnonymizedStudentAnswer,
    bool? IsCorrect);

public record MisconceptionPromptInput(
    string Subject,
    string GradeLevel,
    string Topic,
    IReadOnlyList<MisconceptionAnswerItemInput> Responses);

public class MisconceptionItemPayload
{
    public string Concept { get; set; } = string.Empty;
    public string MisconceptionTitle { get; set; } = string.Empty;
    public string LikelyCause { get; set; } = string.Empty;
    public string Severity { get; set; } = "Medium";
    public string TeacherRecommendation { get; set; } = string.Empty;
    public string StudentFeedback { get; set; } = string.Empty;
}

public class MisconceptionAnalysisAiPayload
{
    public string OverallSummary { get; set; } = string.Empty;
    public List<MisconceptionItemPayload> Misconceptions { get; set; } = new();
    public string StudentConstructiveFeedback { get; set; } = string.Empty;
    public List<string> TeacherActionSteps { get; set; } = new();
}

public record BloomMetricInput(
    string BloomLevel,
    decimal AverageAccuracyPercentage,
    int QuestionCount,
    int AnsweredCount);

public record MisconceptionMetricInput(
    string MisconceptionTitle,
    string Concept,
    string Severity,
    int AffectedCount);

public record PedagogicalRecommendationPromptInput(
    string Subject,
    string GradeLevel,
    int ActiveStudentCount,
    int PublishedQuizCount,
    int TotalSubmissionsCount,
    decimal AverageQuizScorePercentage,
    decimal CompletionRatePercentage,
    int ExitTicketResponseCount,
    decimal AverageExitTicketConfidence,
    IReadOnlyList<BloomMetricInput> BloomMetrics,
    IReadOnlyList<MisconceptionMetricInput> TopMisconceptions,
    IReadOnlyList<string> AnonymizedExitTicketThemes);

public class PedagogicalRecommendationItemPayload
{
    public string Priority { get; set; } = "Medium";
    public string TargetArea { get; set; } = string.Empty;
    public string EvidenceFromMetrics { get; set; } = string.Empty;
    public string SuggestedAction { get; set; } = string.Empty;
    public string RecommendedInstructionalModel { get; set; } = "FiveE";
}

public class PedagogicalRecommendationAiPayload
{
    public string OverallAssessment { get; set; } = string.Empty;
    public List<PedagogicalRecommendationItemPayload> Recommendations { get; set; } = new();
}

public record SocraticHistoryTurnInput(string Role, string Text);

public record SocraticPromptInput(
    string Subject,
    string GradeLevel,
    string TopicContext,
    string StudentMessage,
    IReadOnlyList<SocraticHistoryTurnInput> RecentHistory,
    IReadOnlyList<string>? KnownIdentifiers = null);

public class SocraticReplyAiPayload
{
    public string GuidanceMessage { get; set; } = string.Empty;
    public string GuidingQuestion { get; set; } = string.Empty;
    public int HintLevel { get; set; } = 1;
    public bool OffTopicDetected { get; set; }
}
