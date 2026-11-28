using Microsoft.EntityFrameworkCore;
using PedagoAI.DataAccess.Context;
using PedagoAI.Entities.Enums;
using PedagoAI.Entities.TeachingStudio;

namespace PedagoAI.DataAccess.Repositories;

public class TeachingStudioRepository : ITeachingStudioRepository
{
    private readonly PedagoDbContext _context;

    public TeachingStudioRepository(PedagoDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<LessonPlan>> GetLessonPlansByTeacherAsync(
        Guid teacherId,
        ContentStatus? status,
        CancellationToken cancellationToken = default)
    {
        var query = _context.LessonPlans
            .AsNoTracking()
            .Include(x => x.Classroom)
            .Include(x => x.LearningOutcomes.OrderBy(o => o.OrderIndex))
            .Where(x => x.TeacherId == teacherId);

        if (status.HasValue)
        {
            query = query.Where(x => x.Status == status.Value);
        }

        return await query.OrderByDescending(x => x.CreatedAt).ToListAsync(cancellationToken);
    }

    public Task<LessonPlan?> GetLessonPlanByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _context.LessonPlans
            .Include(x => x.Classroom)
            .Include(x => x.LearningOutcomes.OrderBy(o => o.OrderIndex))
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task AddLessonPlanAsync(LessonPlan lessonPlan, CancellationToken cancellationToken = default)
    {
        await _context.LessonPlans.AddAsync(lessonPlan, cancellationToken);
    }

    public void ReplaceLessonPlanOutcomes(LessonPlan lessonPlan, IEnumerable<LearningOutcome> newOutcomes)
    {
        if (lessonPlan.LearningOutcomes.Count > 0)
        {
            _context.LearningOutcomes.RemoveRange(lessonPlan.LearningOutcomes);
            lessonPlan.LearningOutcomes.Clear();
        }

        foreach (var outcome in newOutcomes)
        {
            lessonPlan.LearningOutcomes.Add(outcome);
        }
    }

    public void UpdateLessonPlan(LessonPlan lessonPlan)
    {
        _context.LessonPlans.Update(lessonPlan);
    }

    public void RemoveLessonPlan(LessonPlan lessonPlan)
    {
        _context.LessonPlans.Remove(lessonPlan);
    }

    public async Task<IReadOnlyList<Activity>> GetActivitiesByTeacherAsync(
        Guid teacherId,
        ContentStatus? status,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Activities
            .AsNoTracking()
            .Include(x => x.Classroom)
            .Include(x => x.LessonPlan)
            .Where(x => x.TeacherId == teacherId);

        if (status.HasValue)
        {
            query = query.Where(x => x.Status == status.Value);
        }

        return await query.OrderByDescending(x => x.CreatedAt).ToListAsync(cancellationToken);
    }

    public Task<Activity?> GetActivityByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _context.Activities
            .Include(x => x.Classroom)
            .Include(x => x.LessonPlan)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task AddActivityAsync(Activity activity, CancellationToken cancellationToken = default)
    {
        await _context.Activities.AddAsync(activity, cancellationToken);
    }

    public void UpdateActivity(Activity activity)
    {
        _context.Activities.Update(activity);
    }

    public void RemoveActivity(Activity activity)
    {
        _context.Activities.Remove(activity);
    }

    public async Task<IReadOnlyList<LearningMaterial>> GetMaterialsByTeacherAsync(
        Guid teacherId,
        ContentStatus? status,
        CancellationToken cancellationToken = default)
    {
        var query = _context.LearningMaterials
            .AsNoTracking()
            .Include(x => x.Classroom)
            .Include(x => x.LessonPlan)
            .Where(x => x.TeacherId == teacherId);

        if (status.HasValue)
        {
            query = query.Where(x => x.Status == status.Value);
        }

        return await query.OrderByDescending(x => x.CreatedAt).ToListAsync(cancellationToken);
    }

    public Task<LearningMaterial?> GetMaterialByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _context.LearningMaterials
            .Include(x => x.Classroom)
            .Include(x => x.LessonPlan)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task AddMaterialAsync(LearningMaterial material, CancellationToken cancellationToken = default)
    {
        await _context.LearningMaterials.AddAsync(material, cancellationToken);
    }

    public void UpdateMaterial(LearningMaterial material)
    {
        _context.LearningMaterials.Update(material);
    }

    public void RemoveMaterial(LearningMaterial material)
    {
        _context.LearningMaterials.Remove(material);
    }

    public async Task<IReadOnlyList<LessonPlan>> GetPublishedLessonPlansByClassroomAsync(
        Guid classroomId,
        CancellationToken cancellationToken = default)
    {
        return await _context.LessonPlans
            .AsNoTracking()
            .Include(x => x.Classroom)
            .Include(x => x.LearningOutcomes.OrderBy(o => o.OrderIndex))
            .Where(x => x.ClassroomId == classroomId && x.Status == ContentStatus.Published)
            .OrderByDescending(x => x.PublishedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Activity>> GetPublishedActivitiesByClassroomAsync(
        Guid classroomId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Activities
            .AsNoTracking()
            .Include(x => x.Classroom)
            .Include(x => x.LessonPlan)
            .Where(x => x.ClassroomId == classroomId && x.Status == ContentStatus.Published)
            .OrderByDescending(x => x.PublishedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<LearningMaterial>> GetPublishedMaterialsByClassroomAsync(
        Guid classroomId,
        CancellationToken cancellationToken = default)
    {
        return await _context.LearningMaterials
            .AsNoTracking()
            .Include(x => x.Classroom)
            .Include(x => x.LessonPlan)
            .Where(x => x.ClassroomId == classroomId && x.Status == ContentStatus.Published)
            .OrderByDescending(x => x.PublishedAt)
            .ToListAsync(cancellationToken);
    }
}
