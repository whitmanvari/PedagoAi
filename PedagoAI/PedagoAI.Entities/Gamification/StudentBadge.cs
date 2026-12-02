using PedagoAI.Entities.Common;
using PedagoAI.Entities.Identity;

namespace PedagoAI.Entities.Gamification;

public class StudentBadge : BaseEntity
{
    public Guid StudentId { get; set; }
    public Guid BadgeId { get; set; }
    public DateTime EarnedAt { get; set; } = DateTime.UtcNow;

    public ApplicationUser? Student { get; set; }
    public Badge? Badge { get; set; }
}
