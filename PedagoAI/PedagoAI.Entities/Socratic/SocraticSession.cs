using PedagoAI.Entities.Classrooms;
using PedagoAI.Entities.Common;
using PedagoAI.Entities.Identity;

namespace PedagoAI.Entities.Socratic;

public class SocraticSession : BaseEntity
{
    public Guid ClassroomId { get; set; }
    public Guid StudentId { get; set; }
    public string TopicContext { get; set; } = string.Empty;
    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public DateTime LastMessageAt { get; set; } = DateTime.UtcNow;
    public bool IsClosed { get; set; }

    public Classroom? Classroom { get; set; }
    public ApplicationUser? Student { get; set; }
    public ICollection<SocraticMessage> Messages { get; set; } = new List<SocraticMessage>();
}
