using PedagoAI.Entities.Socratic;

namespace PedagoAI.DataAccess.Repositories;

public interface ISocraticRepository
{
    Task AddSessionAsync(SocraticSession session, CancellationToken cancellationToken = default);
    Task AddMessageAsync(SocraticMessage message, CancellationToken cancellationToken = default);
    Task<SocraticSession?> GetSessionByIdAsync(Guid sessionId, bool includeMessages = true, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SocraticSession>> GetSessionsByStudentAsync(Guid studentId, Guid? classroomId = null, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SocraticSession>> GetSessionsByClassroomAsync(Guid classroomId, CancellationToken cancellationToken = default);
}
