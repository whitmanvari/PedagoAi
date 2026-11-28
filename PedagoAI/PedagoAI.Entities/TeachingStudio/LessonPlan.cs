using PedagoAI.Entities.Classrooms;
using PedagoAI.Entities.Common;
using PedagoAI.Entities.Enums;
using PedagoAI.Entities.Identity;

namespace PedagoAI.Entities.TeachingStudio;

public class LessonPlan : BaseEntity
{
    public Guid TeacherId { get; set; }
    public Guid? ClassroomId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string GradeLevel { get; set; } = string.Empty;
    public string Topic { get; set; } = string.Empty;
    public InstructionalModel InstructionalModel { get; set; }
    public int DurationMinutes { get; set; }
    public string ContentJson { get; set; } = "{}";
    public ContentStatus Status { get; set; } = ContentStatus.Draft;
    public bool IsAiGenerated { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public DateTime? PublishedAt { get; set; }

    public ApplicationUser? Teacher { get; set; }
    public Classroom? Classroom { get; set; }
    public ICollection<LearningOutcome> LearningOutcomes { get; set; } = new List<LearningOutcome>();
    public ICollection<Activity> Activities { get; set; } = new List<Activity>();
    public ICollection<LearningMaterial> Materials { get; set; } = new List<LearningMaterial>();
}
