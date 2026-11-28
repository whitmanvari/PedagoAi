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
