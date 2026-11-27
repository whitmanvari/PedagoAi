using PedagoAI.Business.Common;
using PedagoAI.Entities.Classrooms;

namespace PedagoAI.Business.Services.Classrooms;

public interface IClassroomBusinessService
{
    Task<BusinessResult<Classroom>> CreateAsync(
        Guid teacherId,
        string name,
        string subject,
        string gradeLevel,
        string? description,
        bool isSocraticAssistantEnabled,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<IReadOnlyList<Classroom>>> GetMyClassroomsAsync(
        Guid userId,
        string role,
        bool includeArchived,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<Classroom>> GetDetailAsync(
        Guid classroomId,
        Guid userId,
        string role,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<Classroom>> UpdateAsync(
        Guid classroomId,
        Guid teacherId,
        string name,
        string subject,
        string gradeLevel,
        string? description,
        bool isSocraticAssistantEnabled,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<bool>> ArchiveAsync(
        Guid classroomId,
        Guid teacherId,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<string>> RegenerateJoinCodeAsync(
        Guid classroomId,
        Guid teacherId,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<Classroom>> JoinByCodeAsync(
        Guid studentId,
        string joinCode,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<IReadOnlyList<ClassroomMember>>> GetStudentsAsync(
        Guid classroomId,
        Guid teacherId,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<bool>> RemoveStudentAsync(
        Guid classroomId,
        Guid studentId,
        Guid teacherId,
        CancellationToken cancellationToken = default);
}
