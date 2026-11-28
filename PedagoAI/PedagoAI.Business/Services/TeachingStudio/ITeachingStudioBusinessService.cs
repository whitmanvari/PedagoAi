using PedagoAI.Business.AI;
using PedagoAI.Business.Common;
using PedagoAI.Entities.Enums;
using PedagoAI.Entities.TeachingStudio;

namespace PedagoAI.Business.Services.TeachingStudio;

public record GeneratedItemOutcome<TEntity>(TEntity Entity, bool IsFallback, string ModelName);
public record GeneratedMethodsOutcome(TeachingMethodsAiPayload Payload, bool IsFallback, string ModelName);
public record ClassroomPublishedContentOutcome(
    IReadOnlyList<LessonPlan> LessonPlans,
    IReadOnlyList<Activity> Activities,
    IReadOnlyList<LearningMaterial> Materials);

public interface ITeachingStudioBusinessService
{
    Task<BusinessResult<GeneratedItemOutcome<LessonPlan>>> GenerateLessonPlanAsync(
        Guid teacherId,
        LessonPlanPromptInput input,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<GeneratedMethodsOutcome>> RecommendTeachingMethodsAsync(
        Guid teacherId,
        TeachingMethodPromptInput input,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<GeneratedItemOutcome<Activity>>> GenerateActivityAsync(
        Guid teacherId,
        Guid? lessonPlanId,
        ActivityPromptInput input,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<GeneratedItemOutcome<LearningMaterial>>> GenerateMaterialAsync(
        Guid teacherId,
        Guid? lessonPlanId,
        MaterialPromptInput input,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<IReadOnlyList<LessonPlan>>> GetLessonPlansAsync(Guid teacherId, ContentStatus? status, CancellationToken cancellationToken = default);
    Task<BusinessResult<LessonPlan>> GetLessonPlanDetailAsync(Guid id, Guid userId, string role, CancellationToken cancellationToken = default);
    Task<BusinessResult<LessonPlan>> CreateLessonPlanAsync(
        Guid teacherId,
        string title,
        string subject,
        string gradeLevel,
        string topic,
        InstructionalModel model,
        int durationMinutes,
        IReadOnlyList<string> learningOutcomes,
        string contentJson,
        CancellationToken cancellationToken = default);
    Task<BusinessResult<LessonPlan>> UpdateLessonPlanAsync(
        Guid id,
        Guid teacherId,
        string title,
        int durationMinutes,
        IReadOnlyList<string> learningOutcomes,
        string contentJson,
        CancellationToken cancellationToken = default);
    Task<BusinessResult<bool>> DeleteLessonPlanAsync(Guid id, Guid teacherId, CancellationToken cancellationToken = default);
    Task<BusinessResult<LessonPlan>> ApproveLessonPlanAsync(Guid id, Guid teacherId, CancellationToken cancellationToken = default);
    Task<BusinessResult<LessonPlan>> PublishLessonPlanAsync(Guid id, Guid classroomId, Guid teacherId, CancellationToken cancellationToken = default);

    Task<BusinessResult<IReadOnlyList<Activity>>> GetActivitiesAsync(Guid teacherId, ContentStatus? status, CancellationToken cancellationToken = default);
    Task<BusinessResult<Activity>> GetActivityDetailAsync(Guid id, Guid userId, string role, CancellationToken cancellationToken = default);
    Task<BusinessResult<Activity>> CreateActivityAsync(
        Guid teacherId,
        Guid? lessonPlanId,
        string title,
        string subject,
        string gradeLevel,
        string topic,
        string activityType,
        int durationMinutes,
        string contentJson,
        CancellationToken cancellationToken = default);
    Task<BusinessResult<Activity>> UpdateActivityAsync(
        Guid id,
        Guid teacherId,
        string title,
        string activityType,
        int durationMinutes,
        string contentJson,
        CancellationToken cancellationToken = default);
    Task<BusinessResult<bool>> DeleteActivityAsync(Guid id, Guid teacherId, CancellationToken cancellationToken = default);
    Task<BusinessResult<Activity>> ApproveActivityAsync(Guid id, Guid teacherId, CancellationToken cancellationToken = default);
    Task<BusinessResult<Activity>> PublishActivityAsync(Guid id, Guid classroomId, Guid teacherId, CancellationToken cancellationToken = default);

    Task<BusinessResult<IReadOnlyList<LearningMaterial>>> GetMaterialsAsync(Guid teacherId, ContentStatus? status, CancellationToken cancellationToken = default);
    Task<BusinessResult<LearningMaterial>> GetMaterialDetailAsync(Guid id, Guid userId, string role, CancellationToken cancellationToken = default);
    Task<BusinessResult<LearningMaterial>> CreateMaterialAsync(
        Guid teacherId,
        Guid? lessonPlanId,
        string title,
        string subject,
        string gradeLevel,
        string topic,
        LearningMaterialType materialType,
        string contentJson,
        CancellationToken cancellationToken = default);
    Task<BusinessResult<LearningMaterial>> UpdateMaterialAsync(
        Guid id,
        Guid teacherId,
        string title,
        LearningMaterialType materialType,
        string contentJson,
        CancellationToken cancellationToken = default);
    Task<BusinessResult<bool>> DeleteMaterialAsync(Guid id, Guid teacherId, CancellationToken cancellationToken = default);
    Task<BusinessResult<LearningMaterial>> ApproveMaterialAsync(Guid id, Guid teacherId, CancellationToken cancellationToken = default);
    Task<BusinessResult<LearningMaterial>> PublishMaterialAsync(Guid id, Guid classroomId, Guid teacherId, CancellationToken cancellationToken = default);

    Task<BusinessResult<ClassroomPublishedContentOutcome>> GetPublishedByClassroomAsync(
        Guid classroomId,
        Guid userId,
        string role,
        CancellationToken cancellationToken = default);
}
