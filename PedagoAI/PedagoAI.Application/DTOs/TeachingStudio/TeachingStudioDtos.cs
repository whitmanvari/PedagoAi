using PedagoAI.Business.AI;

namespace PedagoAI.Application.DTOs.TeachingStudio;

public class GenerateLessonPlanRequestDto
{
    public string Subject { get; set; } = string.Empty;
    public string GradeLevel { get; set; } = string.Empty;
    public string Topic { get; set; } = string.Empty;
    public string InstructionalModel { get; set; } = "FiveE";
    public int DurationMinutes { get; set; } = 40;
    public string? TargetOutcomes { get; set; }
}

public class LessonPlanContentDto
{
    public string Summary { get; set; } = string.Empty;
    public List<LessonPlanPhasePayload> Phases { get; set; } = new();
    public string AssessmentStrategy { get; set; } = string.Empty;
    public string DifferentiationNotes { get; set; } = string.Empty;
}

public class CreateLessonPlanRequestDto
{
    public string Title { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string GradeLevel { get; set; } = string.Empty;
    public string Topic { get; set; } = string.Empty;
    public string InstructionalModel { get; set; } = "FiveE";
    public int DurationMinutes { get; set; } = 40;
    public List<string> LearningOutcomes { get; set; } = new();
    public LessonPlanContentDto Content { get; set; } = new();
}

public class UpdateLessonPlanRequestDto
{
    public string Title { get; set; } = string.Empty;
    public int DurationMinutes { get; set; } = 40;
    public List<string> LearningOutcomes { get; set; } = new();
    public LessonPlanContentDto Content { get; set; } = new();
}

public class LessonPlanDto
{
    public Guid Id { get; set; }
    public Guid? ClassroomId { get; set; }
    public string? ClassroomName { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string GradeLevel { get; set; } = string.Empty;
    public string Topic { get; set; } = string.Empty;
    public string InstructionalModel { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public List<string> LearningOutcomes { get; set; } = new();
    public LessonPlanContentDto Content { get; set; } = new();
    public string Status { get; set; } = string.Empty;
    public bool IsAiGenerated { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public DateTime? PublishedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsFallback { get; set; }
    public string? ModelName { get; set; }
}

public class RecommendTeachingMethodsRequestDto
{
    public string Subject { get; set; } = string.Empty;
    public string GradeLevel { get; set; } = string.Empty;
    public string Topic { get; set; } = string.Empty;
    public string? LearningObjectives { get; set; }
    public string? ClassContext { get; set; }
}

public class TeachingMethodsResponseDto
{
    public List<TeachingMethodItemPayload> RecommendedMethods { get; set; } = new();
    public bool IsFallback { get; set; }
    public string ModelName { get; set; } = string.Empty;
}

public class GenerateActivityRequestDto
{
    public Guid? LessonPlanId { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string GradeLevel { get; set; } = string.Empty;
    public string Topic { get; set; } = string.Empty;
    public string ActivityType { get; set; } = string.Empty;
    public int DurationMinutes { get; set; } = 20;
    public string? AdditionalInstructions { get; set; }
}

public class ActivityContentDto
{
    public string Objective { get; set; } = string.Empty;
    public string GroupStructure { get; set; } = string.Empty;
    public List<string> Instructions { get; set; } = new();
    public List<string> MaterialsNeeded { get; set; } = new();
    public string AssessmentCheck { get; set; } = string.Empty;
}

public class CreateActivityRequestDto
{
    public Guid? LessonPlanId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string GradeLevel { get; set; } = string.Empty;
    public string Topic { get; set; } = string.Empty;
    public string ActivityType { get; set; } = string.Empty;
    public int DurationMinutes { get; set; } = 20;
    public ActivityContentDto Content { get; set; } = new();
}

public class UpdateActivityRequestDto
{
    public string Title { get; set; } = string.Empty;
    public string ActivityType { get; set; } = string.Empty;
    public int DurationMinutes { get; set; } = 20;
    public ActivityContentDto Content { get; set; } = new();
}

public class ActivityDto
{
    public Guid Id { get; set; }
    public Guid? LessonPlanId { get; set; }
    public string? LessonPlanTitle { get; set; }
    public Guid? ClassroomId { get; set; }
    public string? ClassroomName { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string GradeLevel { get; set; } = string.Empty;
    public string Topic { get; set; } = string.Empty;
    public string ActivityType { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public ActivityContentDto Content { get; set; } = new();
    public string Status { get; set; } = string.Empty;
    public bool IsAiGenerated { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public DateTime? PublishedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsFallback { get; set; }
    public string? ModelName { get; set; }
}

public class GenerateMaterialRequestDto
{
    public Guid? LessonPlanId { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string GradeLevel { get; set; } = string.Empty;
    public string Topic { get; set; } = string.Empty;
    public string MaterialType { get; set; } = "Worksheet";
    public string? AdditionalInstructions { get; set; }
}

public class MaterialContentDto
{
    public string Overview { get; set; } = string.Empty;
    public List<MaterialSectionPayload> Sections { get; set; } = new();
    public List<string> KeyTakeaways { get; set; } = new();
    public List<string> PracticeQuestions { get; set; } = new();
}

public class CreateMaterialRequestDto
{
    public Guid? LessonPlanId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string GradeLevel { get; set; } = string.Empty;
    public string Topic { get; set; } = string.Empty;
    public string MaterialType { get; set; } = "Worksheet";
    public MaterialContentDto Content { get; set; } = new();
}

public class UpdateMaterialRequestDto
{
    public string Title { get; set; } = string.Empty;
    public string MaterialType { get; set; } = "Worksheet";
    public MaterialContentDto Content { get; set; } = new();
}

public class LearningMaterialDto
{
    public Guid Id { get; set; }
    public Guid? LessonPlanId { get; set; }
    public string? LessonPlanTitle { get; set; }
    public Guid? ClassroomId { get; set; }
    public string? ClassroomName { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string GradeLevel { get; set; } = string.Empty;
    public string Topic { get; set; } = string.Empty;
    public string MaterialType { get; set; } = string.Empty;
    public MaterialContentDto Content { get; set; } = new();
    public string Status { get; set; } = string.Empty;
    public bool IsAiGenerated { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public DateTime? PublishedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsFallback { get; set; }
    public string? ModelName { get; set; }
}

public class PublishContentRequestDto
{
    public Guid ClassroomId { get; set; }
}

public class ClassroomPublishedContentDto
{
    public List<LessonPlanDto> LessonPlans { get; set; } = new();
    public List<ActivityDto> Activities { get; set; } = new();
    public List<LearningMaterialDto> Materials { get; set; } = new();
}
