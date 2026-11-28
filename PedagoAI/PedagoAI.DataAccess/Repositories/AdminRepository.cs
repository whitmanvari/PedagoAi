using Microsoft.EntityFrameworkCore;
using PedagoAI.DataAccess.Context;
using PedagoAI.Entities.Governance;

namespace PedagoAI.DataAccess.Repositories;

public class AdminRepository : IAdminRepository
{
    private readonly PedagoDbContext _context;

    public AdminRepository(PedagoDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<AIRequestLog>> GetAllAiRequestLogsAsync(CancellationToken cancellationToken = default)
    {
        return await _context.AIRequestLogs
            .AsNoTracking()
            .OrderByDescending(l => l.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<AdminSystemCounts> GetSystemCountsAsync(CancellationToken cancellationToken = default)
    {
        var totalClassrooms = await _context.Classrooms.CountAsync(cancellationToken);
        var activeClassrooms = await _context.Classrooms.CountAsync(c => !c.IsArchived, cancellationToken);
        var totalLessonPlans = await _context.LessonPlans.CountAsync(cancellationToken);
        var totalQuizzes = await _context.Quizzes.CountAsync(cancellationToken);
        var totalQuizSubmissions = await _context.QuizSubmissions.CountAsync(cancellationToken);
        var totalExitTickets = await _context.ExitTickets.CountAsync(cancellationToken);
        var totalSocraticSessions = await _context.SocraticSessions.CountAsync(cancellationToken);
        var totalAiRequests = await _context.AIRequestLogs.CountAsync(cancellationToken);

        return new AdminSystemCounts(
            totalClassrooms,
            activeClassrooms,
            totalLessonPlans,
            totalQuizzes,
            totalQuizSubmissions,
            totalExitTickets,
            totalSocraticSessions,
            totalAiRequests);
    }
}
