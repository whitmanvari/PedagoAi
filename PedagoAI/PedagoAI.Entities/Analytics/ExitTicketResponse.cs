using PedagoAI.Entities.Common;
using PedagoAI.Entities.Identity;

namespace PedagoAI.Entities.Analytics;

public class ExitTicketResponse : BaseEntity
{
    public Guid ExitTicketId { get; set; }
    public Guid StudentId { get; set; }
    public string ResponsesJson { get; set; } = "[]";
    public int ConfidenceRating { get; set; }
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;

    public ExitTicket? ExitTicket { get; set; }
    public ApplicationUser? Student { get; set; }
}
