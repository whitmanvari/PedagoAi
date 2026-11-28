using PedagoAI.Entities.Common;

namespace PedagoAI.Entities.TeachingStudio;

public class LearningOutcome : BaseEntity
{
    public Guid LessonPlanId { get; set; }
    public int OrderIndex { get; set; }
    public string Description { get; set; } = string.Empty;

    public LessonPlan? LessonPlan { get; set; }
}
