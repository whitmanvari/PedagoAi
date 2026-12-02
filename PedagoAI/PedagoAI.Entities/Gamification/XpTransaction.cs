using PedagoAI.Entities.Classrooms;
using PedagoAI.Entities.Common;
using PedagoAI.Entities.Enums;
using PedagoAI.Entities.Identity;

namespace PedagoAI.Entities.Gamification;

public class XpTransaction : BaseEntity
{
    public Guid StudentId { get; set; }
    public int XpDelta { get; set; }
    public int CoinDelta { get; set; }
    public XpTransactionSource SourceType { get; set; }
    public string Reason { get; set; } = string.Empty;
    public Guid? ReferenceId { get; set; }
    public Guid? AwardedByUserId { get; set; }
    public Guid? ClassroomId { get; set; }

    public ApplicationUser? Student { get; set; }
    public ApplicationUser? AwardedByUser { get; set; }
    public Classroom? Classroom { get; set; }
}
