using PedagoAI.Entities.Enums;
using PedagoAI.Entities.TeachingStudio;

namespace PedagoAI.DataAccess.Repositories;

public interface ITeachingStudioRepository
{
    Task<IReadOnlyList<LessonPlan>> GetLessonPlansByTeacherAsync(Guid teacherId, ContentStatus? status, CancellationToken cancellationToken = default);
    Task<LessonPlan?> GetLessonPlanByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddLessonPlanAsync(LessonPlan lessonPlan, CancellationToken cancellationToken = default);
    void ReplaceLessonPlanOutcomes(LessonPlan lessonPlan, IEnumerable<LearningOutcome> newOutcomes);
    void UpdateLessonPlan(LessonPlan lessonPlan);
    void RemoveLessonPlan(LessonPlan lessonPlan);

    Task<IReadOnlyList<Activity>> GetActivitiesByTeacherAsync(Guid teacherId, ContentStatus? status, CancellationToken cancellationToken = default);
    Task<Activity?> GetActivityByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddActivityAsync(Activity activity, CancellationToken cancellationToken = default);
    void UpdateActivity(Activity activity);
    void RemoveActivity(Activity activity);

    Task<IReadOnlyList<LearningMaterial>> GetMaterialsByTeacherAsync(Guid teacherId, ContentStatus? status, CancellationToken cancellationToken = default);
    Task<LearningMaterial?> GetMaterialByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddMaterialAsync(LearningMaterial material, CancellationToken cancellationToken = default);
    void UpdateMaterial(LearningMaterial material);
    void RemoveMaterial(LearningMaterial material);

    Task<IReadOnlyList<LessonPlan>> GetPublishedLessonPlansByClassroomAsync(Guid classroomId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Activity>> GetPublishedActivitiesByClassroomAsync(Guid classroomId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<LearningMaterial>> GetPublishedMaterialsByClassroomAsync(Guid classroomId, CancellationToken cancellationToken = default);
}
