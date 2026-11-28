using PedagoAI.Entities.Classrooms;
using PedagoAI.Entities.Common;
using PedagoAI.Entities.Enums;
using PedagoAI.Entities.Identity;

namespace PedagoAI.Entities.Analytics;

public class PedagogicalRecommendation : BaseEntity
{
    public Guid ClassroomId { get; set; }
    public Guid TeacherId { get; set; }
    public DateTime BasedOnPeriodStart { get; set; }
    public DateTime BasedOnPeriodEnd { get; set; }
    public string SummaryMetricsJson { get; set; } = "{}";
    public string RecommendationsJson { get; set; } = "{}";
    public RecommendationStatus Status { get; set; } = RecommendationStatus.New;
    public bool IsFallback { get; set; }
    public string ModelName { get; set; } = string.Empty;

    public Classroom? Classroom { get; set; }
    public ApplicationUser? Teacher { get; set; }
}
