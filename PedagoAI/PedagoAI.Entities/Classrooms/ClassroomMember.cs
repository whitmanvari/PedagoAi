using PedagoAI.Entities.Common;
using PedagoAI.Entities.Identity;

namespace PedagoAI.Entities.Classrooms;

public class ClassroomMember : BaseEntity
{
    public Guid ClassroomId { get; set; }
    public Guid StudentId { get; set; }
    public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;
    public bool IsActive { get; set; } = true;

    public Classroom? Classroom { get; set; }
    public ApplicationUser? Student { get; set; }
}
