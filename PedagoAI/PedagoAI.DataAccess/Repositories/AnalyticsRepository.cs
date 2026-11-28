using Microsoft.EntityFrameworkCore;
using PedagoAI.DataAccess.Context;
using PedagoAI.Entities.Analytics;
using PedagoAI.Entities.Assessment;
using PedagoAI.Entities.Classrooms;
using PedagoAI.Entities.Enums;

namespace PedagoAI.DataAccess.Repositories;

public class AnalyticsRepository : IAnalyticsRepository
{
    private readonly PedagoDbContext _context;

    public AnalyticsRepository(PedagoDbContext context)
    {
        _context = context;
    }

    public async Task AddExitTicketAsync(ExitTicket ticket, CancellationToken cancellationToken = default)
    {
        await _context.ExitTickets.AddAsync(ticket, cancellationToken);
    }

    public async Task<ExitTicket?> GetExitTicketByIdAsync(
        Guid exitTicketId,
        bool includeResponses = false,
        CancellationToken cancellationToken = default)
    {
        IQueryable<ExitTicket> query = _context.ExitTickets
            .Include(t => t.Classroom);

        if (includeResponses)
        {
            query = query
                .Include(t => t.Responses)
                .ThenInclude(r => r.Student);
        }

        return await query.FirstOrDefaultAsync(t => t.Id == exitTicketId, cancellationToken);
    }

    public async Task<IReadOnlyList<ExitTicket>> GetExitTicketsByClassroomAsync(
        Guid classroomId,
        bool includeResponses = false,
        CancellationToken cancellationToken = default)
    {
        IQueryable<ExitTicket> query = _context.ExitTickets
            .AsNoTracking()
            .Where(t => t.ClassroomId == classroomId);

        if (includeResponses)
        {
            query = query
                .Include(t => t.Responses)
                .ThenInclude(r => r.Student);
        }

        return await query
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task AddExitTicketResponseAsync(ExitTicketResponse response, CancellationToken cancellationToken = default)
    {
        await _context.ExitTicketResponses.AddAsync(response, cancellationToken);
    }

    public async Task<ExitTicketResponse?> GetExitTicketResponseAsync(
        Guid exitTicketId,
        Guid studentId,
        CancellationToken cancellationToken = default)
    {
        return await _context.ExitTicketResponses
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.ExitTicketId == exitTicketId && r.StudentId == studentId, cancellationToken);
    }

    public async Task<IReadOnlyList<ExitTicketResponse>> GetExitTicketResponsesByStudentAsync(
        Guid studentId,
        Guid? classroomId = null,
        CancellationToken cancellationToken = default)
    {
        IQueryable<ExitTicketResponse> query = _context.ExitTicketResponses
            .AsNoTracking()
            .Include(r => r.ExitTicket)
            .ThenInclude(t => t!.Classroom)
            .Where(r => r.StudentId == studentId);

        if (classroomId.HasValue)
        {
            query = query.Where(r => r.ExitTicket != null && r.ExitTicket.ClassroomId == classroomId.Value);
        }

        return await query
            .OrderByDescending(r => r.SubmittedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task AddRecommendationAsync(PedagogicalRecommendation recommendation, CancellationToken cancellationToken = default)
    {
        await _context.PedagogicalRecommendations.AddAsync(recommendation, cancellationToken);
    }

    public async Task<PedagogicalRecommendation?> GetRecommendationByIdAsync(
        Guid recommendationId,
        CancellationToken cancellationToken = default)
    {
        return await _context.PedagogicalRecommendations
            .Include(r => r.Classroom)
            .FirstOrDefaultAsync(r => r.Id == recommendationId, cancellationToken);
    }

    public async Task<IReadOnlyList<PedagogicalRecommendation>> GetRecommendationsByClassroomAsync(
        Guid classroomId,
        CancellationToken cancellationToken = default)
    {
        return await _context.PedagogicalRecommendations
            .AsNoTracking()
            .Where(r => r.ClassroomId == classroomId)
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Quiz>> GetPublishedQuizzesWithDetailsByClassroomAsync(
        Guid classroomId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Quizzes
            .AsNoTracking()
            .Include(q => q.Questions)
            .Where(q => q.ClassroomId == classroomId && q.Status == ContentStatus.Published)
            .OrderBy(q => q.PublishedAt ?? q.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<QuizSubmission>> GetSubmissionsWithAnswersByClassroomAsync(
        Guid classroomId,
        CancellationToken cancellationToken = default)
    {
        return await _context.QuizSubmissions
            .AsNoTracking()
            .Include(s => s.Quiz)
            .Include(s => s.Student)
            .Include(s => s.Answers)
            .ThenInclude(a => a.Question)
            .Where(s => s.ClassroomId == classroomId)
            .OrderBy(s => s.SubmittedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<QuizSubmission>> GetSubmissionsWithAnswersByStudentAsync(
        Guid studentId,
        Guid? classroomId = null,
        CancellationToken cancellationToken = default)
    {
        IQueryable<QuizSubmission> query = _context.QuizSubmissions
            .AsNoTracking()
            .Include(s => s.Quiz)
            .Include(s => s.Classroom)
            .Include(s => s.Answers)
            .ThenInclude(a => a.Question)
            .Where(s => s.StudentId == studentId);

        if (classroomId.HasValue)
        {
            query = query.Where(s => s.ClassroomId == classroomId.Value);
        }

        return await query
            .OrderBy(s => s.SubmittedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<MisconceptionAnalysis>> GetMisconceptionAnalysesByClassroomAsync(
        Guid classroomId,
        CancellationToken cancellationToken = default)
    {
        return await _context.MisconceptionAnalyses
            .AsNoTracking()
            .Include(m => m.Quiz)
            .Where(m => m.ClassroomId == classroomId)
            .OrderByDescending(m => m.AnalyzedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ClassroomMember>> GetActiveMembersWithUsersAsync(
        Guid classroomId,
        CancellationToken cancellationToken = default)
    {
        return await _context.ClassroomMembers
            .AsNoTracking()
            .Include(m => m.Student)
            .Where(m => m.ClassroomId == classroomId && m.IsActive)
            .OrderBy(m => m.Student != null ? m.Student.FirstName : string.Empty)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ClassroomMember>> GetStudentEnrolledClassroomsAsync(
        Guid studentId,
        CancellationToken cancellationToken = default)
    {
        return await _context.ClassroomMembers
            .AsNoTracking()
            .Include(m => m.Classroom)
            .Where(m => m.StudentId == studentId && m.IsActive && m.Classroom != null)
            .OrderByDescending(m => m.EnrolledAt)
            .ToListAsync(cancellationToken);
    }
}
