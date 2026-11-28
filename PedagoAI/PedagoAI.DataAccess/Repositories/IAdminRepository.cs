using PedagoAI.Entities.Governance;

namespace PedagoAI.DataAccess.Repositories;

public record AdminSystemCounts(
    int TotalClassrooms,
    int ActiveClassrooms,
    int TotalLessonPlans,
    int TotalQuizzes,
    int TotalQuizSubmissions,
    int TotalExitTickets,
    int TotalSocraticSessions,
    int TotalAiRequests);

public interface IAdminRepository
{
    Task<IReadOnlyList<AIRequestLog>> GetAllAiRequestLogsAsync(CancellationToken cancellationToken = default);
    Task<AdminSystemCounts> GetSystemCountsAsync(CancellationToken cancellationToken = default);
}
