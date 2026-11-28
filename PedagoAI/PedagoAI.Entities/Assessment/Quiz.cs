using PedagoAI.Entities.Classrooms;
using PedagoAI.Entities.Common;
using PedagoAI.Entities.Enums;
using PedagoAI.Entities.Identity;
using PedagoAI.Entities.TeachingStudio;

namespace PedagoAI.Entities.Assessment;

public class Quiz : BaseEntity
{
    public Guid TeacherId { get; set; }
    public Guid? ClassroomId { get; set; }
    public Guid? LessonPlanId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string GradeLevel { get; set; } = string.Empty;
    public string Topic { get; set; } = string.Empty;
    public string? Instructions { get; set; }
    public decimal TotalPoints { get; set; }
    public ContentStatus Status { get; set; } = ContentStatus.Draft;
    public bool IsAiGenerated { get; set; }
    public string BloomSummaryJson { get; set; } = "{}";
    public DateTime? ApprovedAt { get; set; }
    public DateTime? PublishedAt { get; set; }

    public ApplicationUser? Teacher { get; set; }
    public Classroom? Classroom { get; set; }
    public LessonPlan? LessonPlan { get; set; }
    public ICollection<Question> Questions { get; set; } = new List<Question>();
    public ICollection<QuizSubmission> Submissions { get; set; } = new List<QuizSubmission>();
}
