using PedagoAI.Entities.Classrooms;
using PedagoAI.Entities.Common;
using PedagoAI.Entities.Enums;
using PedagoAI.Entities.Identity;
using PedagoAI.Entities.TeachingStudio;

namespace PedagoAI.Entities.Analytics;

public class ExitTicket : BaseEntity
{
    public Guid TeacherId { get; set; }
    public Guid ClassroomId { get; set; }
    public Guid? LessonPlanId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string PromptsJson { get; set; } = "[]";
    public ExitTicketStatus Status { get; set; } = ExitTicketStatus.Draft;
    public DateTime? PublishedAt { get; set; }
    public DateTime? ClosedAt { get; set; }

    public ApplicationUser? Teacher { get; set; }
    public Classroom? Classroom { get; set; }
    public LessonPlan? LessonPlan { get; set; }
    public ICollection<ExitTicketResponse> Responses { get; set; } = new List<ExitTicketResponse>();
}
