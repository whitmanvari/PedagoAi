using PedagoAI.Business.Common;
using PedagoAI.Entities.Socratic;

namespace PedagoAI.Business.Services.Socratic;

public record SocraticMessageExchangeOutcome(
    SocraticSession Session,
    SocraticMessage StudentMessage,
    SocraticMessage AssistantMessage,
    bool IsFallback,
    string ModelName);

public interface ISocraticBusinessService
{
    Task<BusinessResult<SocraticMessageExchangeOutcome>> StartSessionAsync(
        Guid studentId,
        Guid classroomId,
        string topicContext,
        string initialQuestion,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<SocraticMessageExchangeOutcome>> SendMessageAsync(
        Guid sessionId,
        Guid studentId,
        string messageText,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<IReadOnlyList<SocraticSession>>> GetSessionsAsync(
        Guid userId,
        string role,
        Guid? classroomId,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<SocraticSession>> GetSessionDetailAsync(
        Guid sessionId,
        Guid userId,
        string role,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<SocraticSession>> CloseSessionAsync(
        Guid sessionId,
        Guid userId,
        string role,
        CancellationToken cancellationToken = default);
}
