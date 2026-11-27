using PedagoAI.Entities.Common;
using PedagoAI.Entities.Identity;

namespace PedagoAI.Entities.Classrooms;

public class Classroom : BaseEntity
{
    public Guid TeacherId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string GradeLevel { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string JoinCode { get; set; } = string.Empty;
    public bool IsSocraticAssistantEnabled { get; set; }
    public bool IsArchived { get; set; }

    public ApplicationUser? Teacher { get; set; }
    public ICollection<ClassroomMember> Members { get; set; } = new List<ClassroomMember>();
}
