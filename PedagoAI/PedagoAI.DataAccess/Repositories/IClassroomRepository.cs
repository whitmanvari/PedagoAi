using PedagoAI.Entities.Classrooms;

namespace PedagoAI.DataAccess.Repositories;

public interface IClassroomRepository : IGenericRepository<Classroom>
{
    Task<Classroom?> GetDetailByIdAsync(Guid classroomId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Classroom>> GetByTeacherIdAsync(Guid teacherId, bool includeArchived, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Classroom>> GetByStudentIdAsync(Guid studentId, CancellationToken cancellationToken = default);
    Task<Classroom?> GetByJoinCodeAsync(string joinCode, CancellationToken cancellationToken = default);
    Task<bool> JoinCodeExistsAsync(string joinCode, CancellationToken cancellationToken = default);
    Task<ClassroomMember?> GetMemberAsync(Guid classroomId, Guid studentId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ClassroomMember>> GetActiveMembersAsync(Guid classroomId, CancellationToken cancellationToken = default);
    Task AddMemberAsync(ClassroomMember member, CancellationToken cancellationToken = default);
    void UpdateMember(ClassroomMember member);
}
