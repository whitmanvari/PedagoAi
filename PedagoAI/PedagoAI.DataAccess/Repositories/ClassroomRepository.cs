using Microsoft.EntityFrameworkCore;
using PedagoAI.DataAccess.Context;
using PedagoAI.Entities.Classrooms;

namespace PedagoAI.DataAccess.Repositories;

public class ClassroomRepository : GenericRepository<Classroom>, IClassroomRepository
{
    public ClassroomRepository(PedagoDbContext context) : base(context)
    {
    }

    public async Task<Classroom?> GetDetailByIdAsync(Guid classroomId, CancellationToken cancellationToken = default)
    {
        return await Context.Classrooms
            .Include(c => c.Teacher)
            .Include(c => c.Members.Where(m => m.IsActive))
            .FirstOrDefaultAsync(c => c.Id == classroomId, cancellationToken);
    }

    public async Task<IReadOnlyList<Classroom>> GetByTeacherIdAsync(
        Guid teacherId,
        bool includeArchived,
        CancellationToken cancellationToken = default)
    {
        var query = Context.Classrooms
            .AsNoTracking()
            .Include(c => c.Teacher)
            .Include(c => c.Members.Where(m => m.IsActive))
            .Where(c => c.TeacherId == teacherId);

        if (!includeArchived)
        {
            query = query.Where(c => !c.IsArchived);
        }

        return await query
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Classroom>> GetByStudentIdAsync(
        Guid studentId,
        CancellationToken cancellationToken = default)
    {
        return await Context.Classrooms
            .AsNoTracking()
            .Include(c => c.Teacher)
            .Include(c => c.Members.Where(m => m.IsActive))
            .Where(c => !c.IsArchived && c.Members.Any(m => m.StudentId == studentId && m.IsActive))
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Classroom?> GetByJoinCodeAsync(string joinCode, CancellationToken cancellationToken = default)
    {
        return await Context.Classrooms
            .Include(c => c.Teacher)
            .Include(c => c.Members.Where(m => m.IsActive))
            .FirstOrDefaultAsync(c => c.JoinCode == joinCode, cancellationToken);
    }

    public Task<bool> JoinCodeExistsAsync(string joinCode, CancellationToken cancellationToken = default)
    {
        return Context.Classrooms.AnyAsync(c => c.JoinCode == joinCode, cancellationToken);
    }

    public Task<ClassroomMember?> GetMemberAsync(
        Guid classroomId,
        Guid studentId,
        CancellationToken cancellationToken = default)
    {
        return Context.ClassroomMembers
            .FirstOrDefaultAsync(m => m.ClassroomId == classroomId && m.StudentId == studentId, cancellationToken);
    }

    public async Task<IReadOnlyList<ClassroomMember>> GetActiveMembersAsync(
        Guid classroomId,
        CancellationToken cancellationToken = default)
    {
        return await Context.ClassroomMembers
            .AsNoTracking()
            .Include(m => m.Student)
            .Where(m => m.ClassroomId == classroomId && m.IsActive)
            .OrderBy(m => m.Student!.FirstName)
            .ThenBy(m => m.Student!.LastName)
            .ToListAsync(cancellationToken);
    }

    public async Task AddMemberAsync(ClassroomMember member, CancellationToken cancellationToken = default)
    {
        await Context.ClassroomMembers.AddAsync(member, cancellationToken);
    }

    public void UpdateMember(ClassroomMember member)
    {
        Context.ClassroomMembers.Update(member);
    }
}
