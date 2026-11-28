using Microsoft.EntityFrameworkCore;
using PedagoAI.DataAccess.Context;
using PedagoAI.Entities.Socratic;

namespace PedagoAI.DataAccess.Repositories;

public class SocraticRepository : ISocraticRepository
{
    private readonly PedagoDbContext _context;

    public SocraticRepository(PedagoDbContext context)
    {
        _context = context;
    }

    public async Task AddSessionAsync(SocraticSession session, CancellationToken cancellationToken = default)
    {
        await _context.SocraticSessions.AddAsync(session, cancellationToken);
    }

    public async Task AddMessageAsync(SocraticMessage message, CancellationToken cancellationToken = default)
    {
        await _context.SocraticMessages.AddAsync(message, cancellationToken);
    }

    public async Task<SocraticSession?> GetSessionByIdAsync(
        Guid sessionId,
        bool includeMessages = true,
        CancellationToken cancellationToken = default)
    {
        IQueryable<SocraticSession> query = _context.SocraticSessions
            .Include(s => s.Classroom)
            .Include(s => s.Student);

        if (includeMessages)
        {
            query = query.Include(s => s.Messages.OrderBy(m => m.CreatedAt));
        }

        return await query.FirstOrDefaultAsync(s => s.Id == sessionId, cancellationToken);
    }

    public async Task<IReadOnlyList<SocraticSession>> GetSessionsByStudentAsync(
        Guid studentId,
        Guid? classroomId = null,
        CancellationToken cancellationToken = default)
    {
        IQueryable<SocraticSession> query = _context.SocraticSessions
            .AsNoTracking()
            .Include(s => s.Classroom)
            .Include(s => s.Messages)
            .Where(s => s.StudentId == studentId);

        if (classroomId.HasValue)
        {
            query = query.Where(s => s.ClassroomId == classroomId.Value);
        }

        return await query
            .OrderByDescending(s => s.LastMessageAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<SocraticSession>> GetSessionsByClassroomAsync(
        Guid classroomId,
        CancellationToken cancellationToken = default)
    {
        return await _context.SocraticSessions
            .AsNoTracking()
            .Include(s => s.Student)
            .Include(s => s.Messages)
            .Where(s => s.ClassroomId == classroomId)
            .OrderByDescending(s => s.LastMessageAt)
            .ToListAsync(cancellationToken);
    }
}
