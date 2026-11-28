using PedagoAI.Entities.Classrooms;
using PedagoAI.Entities.Common;
using PedagoAI.Entities.Enums;
using PedagoAI.Entities.Identity;

namespace PedagoAI.Entities.TeachingStudio;

public class Activity : BaseEntity
{
    public Guid TeacherId { get; set; }
    public Guid? LessonPlanId { get; set; }
    public Guid? ClassroomId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string GradeLevel { get; set; } = string.Empty;
    public string Topic { get; set; } = string.Empty;
    public string ActivityType { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public string ContentJson { get; set; } = "{}";
    public ContentStatus Status { get; set; } = ContentStatus.Draft;
    public bool IsAiGenerated { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public DateTime? PublishedAt { get; set; }

    public ApplicationUser? Teacher { get; set; }
    public LessonPlan? LessonPlan { get; set; }
    public Classroom? Classroom { get; set; }
}
