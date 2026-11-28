using System.Text.Json;
using PedagoAI.Business.AI;
using PedagoAI.Business.Common;
using PedagoAI.DataAccess.Repositories;
using PedagoAI.DataAccess.UnitOfWork;
using PedagoAI.Entities.Common;
using PedagoAI.Entities.Enums;
using PedagoAI.Entities.TeachingStudio;

namespace PedagoAI.Business.Services.TeachingStudio;

public class TeachingStudioBusinessService : ITeachingStudioBusinessService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly IAIService _aiService;
    private readonly ITeachingStudioRepository _studioRepository;
    private readonly IClassroomRepository _classroomRepository;
    private readonly IUnitOfWork _unitOfWork;

    public TeachingStudioBusinessService(
        IAIService aiService,
        ITeachingStudioRepository studioRepository,
        IClassroomRepository classroomRepository,
        IUnitOfWork unitOfWork)
    {
        _aiService = aiService;
        _studioRepository = studioRepository;
        _classroomRepository = classroomRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<BusinessResult<GeneratedItemOutcome<LessonPlan>>> GenerateLessonPlanAsync(
        Guid teacherId,
        LessonPlanPromptInput input,
        CancellationToken cancellationToken = default)
    {
        var aiResult = await _aiService.GenerateLessonPlanAsync(teacherId, input, cancellationToken);
        if (!aiResult.IsSuccess || aiResult.Data is null)
        {
            return BusinessResult<GeneratedItemOutcome<LessonPlan>>.Failure(
                aiResult.ErrorCode == "HTTP_503" ? 503 : 502,
                aiResult.ErrorCode ?? "AI_PROVIDER_ERROR",
                aiResult.ErrorMessage ?? "Ders planı taslağı üretilemedi.");
        }

        var payload = aiResult.Data;
        var lessonPlanId = Guid.NewGuid();
        var lessonPlan = new LessonPlan
        {
            Id = lessonPlanId,
            TeacherId = teacherId,
            Title = payload.Title.Trim(),
            Subject = input.Subject.Trim(),
            GradeLevel = input.GradeLevel.Trim(),
            Topic = input.Topic.Trim(),
            InstructionalModel = input.InstructionalModel,
            DurationMinutes = input.DurationMinutes,
            ContentJson = JsonSerializer.Serialize(new
            {
                summary = payload.Summary,
                phases = payload.Phases,
                assessmentStrategy = payload.AssessmentStrategy,
                differentiationNotes = payload.DifferentiationNotes
            }, JsonOptions),
            Status = ContentStatus.Draft,
            IsAiGenerated = true,
            LearningOutcomes = payload.LearningOutcomes
                .Where(o => !string.IsNullOrWhiteSpace(o))
                .Select((o, idx) => new LearningOutcome
                {
                    Id = Guid.NewGuid(),
                    LessonPlanId = lessonPlanId,
                    OrderIndex = idx + 1,
                    Description = o.Trim()
                })
                .ToList()
        };

        await _studioRepository.AddLessonPlanAsync(lessonPlan, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var saved = await _studioRepository.GetLessonPlanByIdAsync(lessonPlan.Id, cancellationToken) ?? lessonPlan;
        return BusinessResult<GeneratedItemOutcome<LessonPlan>>.Success(
            new GeneratedItemOutcome<LessonPlan>(saved, aiResult.IsFallback, aiResult.ModelName),
            201,
            "Ders planı taslağı oluşturuldu.");
    }

    public async Task<BusinessResult<GeneratedMethodsOutcome>> RecommendTeachingMethodsAsync(
        Guid teacherId,
        TeachingMethodPromptInput input,
        CancellationToken cancellationToken = default)
    {
        var aiResult = await _aiService.RecommendTeachingMethodsAsync(teacherId, input, cancellationToken);
        if (!aiResult.IsSuccess || aiResult.Data is null)
        {
            return BusinessResult<GeneratedMethodsOutcome>.Failure(
                aiResult.ErrorCode == "HTTP_503" ? 503 : 502,
                aiResult.ErrorCode ?? "AI_PROVIDER_ERROR",
                aiResult.ErrorMessage ?? "Öğretim yöntemi önerisi üretilemedi.");
        }

        return BusinessResult<GeneratedMethodsOutcome>.Success(
            new GeneratedMethodsOutcome(aiResult.Data, aiResult.IsFallback, aiResult.ModelName),
            200,
            "Öğretim yöntemi önerileri oluşturuldu.");
    }

    public async Task<BusinessResult<GeneratedItemOutcome<Activity>>> GenerateActivityAsync(
        Guid teacherId,
        Guid? lessonPlanId,
        ActivityPromptInput input,
        CancellationToken cancellationToken = default)
    {
        if (lessonPlanId.HasValue)
        {
            var lpCheck = await EnsureOwnedLessonPlanAsync(lessonPlanId.Value, teacherId, cancellationToken);
            if (!lpCheck.IsSuccess)
            {
                return BusinessResult<GeneratedItemOutcome<Activity>>.Failure(lpCheck.StatusCode, lpCheck.ErrorCode!, lpCheck.Message!);
            }
        }

        var aiResult = await _aiService.GenerateActivityAsync(teacherId, input, cancellationToken);
        if (!aiResult.IsSuccess || aiResult.Data is null)
        {
            return BusinessResult<GeneratedItemOutcome<Activity>>.Failure(
                aiResult.ErrorCode == "HTTP_503" ? 503 : 502,
                aiResult.ErrorCode ?? "AI_PROVIDER_ERROR",
                aiResult.ErrorMessage ?? "Etkinlik taslağı üretilemedi.");
        }

        var payload = aiResult.Data;
        var activity = new Activity
        {
            Id = Guid.NewGuid(),
            TeacherId = teacherId,
            LessonPlanId = lessonPlanId,
            Title = payload.Title.Trim(),
            Subject = input.Subject.Trim(),
            GradeLevel = input.GradeLevel.Trim(),
            Topic = input.Topic.Trim(),
            ActivityType = string.IsNullOrWhiteSpace(payload.ActivityType) ? input.ActivityType.Trim() : payload.ActivityType.Trim(),
            DurationMinutes = payload.DurationMinutes > 0 ? payload.DurationMinutes : input.DurationMinutes,
            ContentJson = JsonSerializer.Serialize(new
            {
                objective = payload.Objective,
                groupStructure = payload.GroupStructure,
                instructions = payload.Instructions,
                materialsNeeded = payload.MaterialsNeeded,
                assessmentCheck = payload.AssessmentCheck
            }, JsonOptions),
            Status = ContentStatus.Draft,
            IsAiGenerated = true
        };

        await _studioRepository.AddActivityAsync(activity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var saved = await _studioRepository.GetActivityByIdAsync(activity.Id, cancellationToken) ?? activity;
        return BusinessResult<GeneratedItemOutcome<Activity>>.Success(
            new GeneratedItemOutcome<Activity>(saved, aiResult.IsFallback, aiResult.ModelName),
            201,
            "Etkinlik taslağı oluşturuldu.");
    }

    public async Task<BusinessResult<GeneratedItemOutcome<LearningMaterial>>> GenerateMaterialAsync(
        Guid teacherId,
        Guid? lessonPlanId,
        MaterialPromptInput input,
        CancellationToken cancellationToken = default)
    {
        if (lessonPlanId.HasValue)
        {
            var lpCheck = await EnsureOwnedLessonPlanAsync(lessonPlanId.Value, teacherId, cancellationToken);
            if (!lpCheck.IsSuccess)
            {
                return BusinessResult<GeneratedItemOutcome<LearningMaterial>>.Failure(lpCheck.StatusCode, lpCheck.ErrorCode!, lpCheck.Message!);
            }
        }

        var aiResult = await _aiService.GenerateMaterialAsync(teacherId, input, cancellationToken);
        if (!aiResult.IsSuccess || aiResult.Data is null)
        {
            return BusinessResult<GeneratedItemOutcome<LearningMaterial>>.Failure(
                aiResult.ErrorCode == "HTTP_503" ? 503 : 502,
                aiResult.ErrorCode ?? "AI_PROVIDER_ERROR",
                aiResult.ErrorMessage ?? "Öğrenme materyali taslağı üretilemedi.");
        }

        var payload = aiResult.Data;
        var material = new LearningMaterial
        {
            Id = Guid.NewGuid(),
            TeacherId = teacherId,
            LessonPlanId = lessonPlanId,
            Title = payload.Title.Trim(),
            Subject = input.Subject.Trim(),
            GradeLevel = input.GradeLevel.Trim(),
            Topic = input.Topic.Trim(),
            MaterialType = input.MaterialType,
            ContentJson = JsonSerializer.Serialize(new
            {
                overview = payload.Overview,
                sections = payload.Sections,
                keyTakeaways = payload.KeyTakeaways,
                practiceQuestions = payload.PracticeQuestions
            }, JsonOptions),
            Status = ContentStatus.Draft,
            IsAiGenerated = true
        };

        await _studioRepository.AddMaterialAsync(material, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var saved = await _studioRepository.GetMaterialByIdAsync(material.Id, cancellationToken) ?? material;
        return BusinessResult<GeneratedItemOutcome<LearningMaterial>>.Success(
            new GeneratedItemOutcome<LearningMaterial>(saved, aiResult.IsFallback, aiResult.ModelName),
            201,
            "Öğrenme materyali taslağı oluşturuldu.");
    }

    public async Task<BusinessResult<IReadOnlyList<LessonPlan>>> GetLessonPlansAsync(
        Guid teacherId,
        ContentStatus? status,
        CancellationToken cancellationToken = default)
    {
        var list = await _studioRepository.GetLessonPlansByTeacherAsync(teacherId, status, cancellationToken);
        return BusinessResult<IReadOnlyList<LessonPlan>>.Success(list);
    }

    public async Task<BusinessResult<LessonPlan>> GetLessonPlanDetailAsync(
        Guid id,
        Guid userId,
        string role,
        CancellationToken cancellationToken = default)
    {
        var item = await _studioRepository.GetLessonPlanByIdAsync(id, cancellationToken);
        if (item is null)
        {
            return BusinessResult<LessonPlan>.Failure(404, "RESOURCE_NOT_FOUND", "Ders planı bulunamadı.");
        }

        var access = await CanAccessPublishedOrOwnedAsync(item.TeacherId, item.ClassroomId, item.Status, userId, role, cancellationToken);
        if (!access)
        {
            return BusinessResult<LessonPlan>.Failure(403, "FORBIDDEN_ACCESS", "Bu ders planına erişim yetkiniz yok.");
        }

        return BusinessResult<LessonPlan>.Success(item);
    }

    public async Task<BusinessResult<LessonPlan>> CreateLessonPlanAsync(
        Guid teacherId,
        string title,
        string subject,
        string gradeLevel,
        string topic,
        InstructionalModel model,
        int durationMinutes,
        IReadOnlyList<string> learningOutcomes,
        string contentJson,
        CancellationToken cancellationToken = default)
    {
        var id = Guid.NewGuid();
        var entity = new LessonPlan
        {
            Id = id,
            TeacherId = teacherId,
            Title = title.Trim(),
            Subject = subject.Trim(),
            GradeLevel = gradeLevel.Trim(),
            Topic = topic.Trim(),
            InstructionalModel = model,
            DurationMinutes = durationMinutes,
            ContentJson = contentJson,
            Status = ContentStatus.Draft,
            IsAiGenerated = false,
            LearningOutcomes = learningOutcomes
                .Where(o => !string.IsNullOrWhiteSpace(o))
                .Select((o, idx) => new LearningOutcome
                {
                    Id = Guid.NewGuid(),
                    LessonPlanId = id,
                    OrderIndex = idx + 1,
                    Description = o.Trim()
                })
                .ToList()
        };

        await _studioRepository.AddLessonPlanAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var saved = await _studioRepository.GetLessonPlanByIdAsync(entity.Id, cancellationToken) ?? entity;
        return BusinessResult<LessonPlan>.Success(saved, 201, "Ders planı taslağı kaydedildi.");
    }

    public async Task<BusinessResult<LessonPlan>> UpdateLessonPlanAsync(
        Guid id,
        Guid teacherId,
        string title,
        int durationMinutes,
        IReadOnlyList<string> learningOutcomes,
        string contentJson,
        CancellationToken cancellationToken = default)
    {
        var item = await _studioRepository.GetLessonPlanByIdAsync(id, cancellationToken);
        if (item is null)
            return BusinessResult<LessonPlan>.Failure(404, "RESOURCE_NOT_FOUND", "Ders planı bulunamadı.");

        if (item.TeacherId != teacherId)
            return BusinessResult<LessonPlan>.Failure(403, "FORBIDDEN_ACCESS", "Yalnızca kendi ders planlarınızı düzenleyebilirsiniz.");

        item.Title = title.Trim();
        item.DurationMinutes = durationMinutes;
        item.ContentJson = contentJson;

        var newOutcomes = learningOutcomes
            .Where(o => !string.IsNullOrWhiteSpace(o))
            .Select((o, idx) => new LearningOutcome
            {
                Id = Guid.NewGuid(),
                LessonPlanId = item.Id,
                OrderIndex = idx + 1,
                Description = o.Trim()
            });

        _studioRepository.ReplaceLessonPlanOutcomes(item, newOutcomes);
        _studioRepository.UpdateLessonPlan(item);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var updated = await _studioRepository.GetLessonPlanByIdAsync(item.Id, cancellationToken) ?? item;
        return BusinessResult<LessonPlan>.Success(updated, 200, "Ders planı güncellendi.");
    }

    public async Task<BusinessResult<bool>> DeleteLessonPlanAsync(
        Guid id,
        Guid teacherId,
        CancellationToken cancellationToken = default)
    {
        var item = await _studioRepository.GetLessonPlanByIdAsync(id, cancellationToken);
        if (item is null)
            return BusinessResult<bool>.Failure(404, "RESOURCE_NOT_FOUND", "Ders planı bulunamadı.");

        if (item.TeacherId != teacherId)
            return BusinessResult<bool>.Failure(403, "FORBIDDEN_ACCESS", "Yalnızca kendi ders planlarınızı silebilirsiniz.");

        _studioRepository.RemoveLessonPlan(item);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return BusinessResult<bool>.Success(true, 200, "Ders planı silindi.");
    }

    public async Task<BusinessResult<LessonPlan>> ApproveLessonPlanAsync(
        Guid id,
        Guid teacherId,
        CancellationToken cancellationToken = default)
    {
        var item = await _studioRepository.GetLessonPlanByIdAsync(id, cancellationToken);
        if (item is null)
            return BusinessResult<LessonPlan>.Failure(404, "RESOURCE_NOT_FOUND", "Ders planı bulunamadı.");

        if (item.TeacherId != teacherId)
            return BusinessResult<LessonPlan>.Failure(403, "FORBIDDEN_ACCESS", "Yalnızca kendi ders planlarınızı onaylayabilirsiniz.");

        if (item.Status == ContentStatus.Draft)
        {
            item.Status = ContentStatus.Approved;
            item.ApprovedAt = DateTime.UtcNow;
            _studioRepository.UpdateLessonPlan(item);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return BusinessResult<LessonPlan>.Success(item, 200, "Ders planı onaylandı.");
    }

    public async Task<BusinessResult<LessonPlan>> PublishLessonPlanAsync(
        Guid id,
        Guid classroomId,
        Guid teacherId,
        CancellationToken cancellationToken = default)
    {
        var item = await _studioRepository.GetLessonPlanByIdAsync(id, cancellationToken);
        if (item is null)
            return BusinessResult<LessonPlan>.Failure(404, "RESOURCE_NOT_FOUND", "Ders planı bulunamadı.");

        if (item.TeacherId != teacherId)
            return BusinessResult<LessonPlan>.Failure(403, "FORBIDDEN_ACCESS", "Yalnızca kendi ders planlarınızı yayınlayabilirsiniz.");

        if (item.Status == ContentStatus.Draft)
        {
            return BusinessResult<LessonPlan>.Failure(
                400,
                "CONTENT_NOT_APPROVED",
                "Taslak durumundaki ders planı öğretmen onayı olmadan yayınlanamaz.");
        }

        var classroomCheck = await EnsureOwnedActiveClassroomAsync(classroomId, teacherId, cancellationToken);
        if (!classroomCheck.IsSuccess)
            return BusinessResult<LessonPlan>.Failure(classroomCheck.StatusCode, classroomCheck.ErrorCode!, classroomCheck.Message!);

        item.ClassroomId = classroomId;
        item.Status = ContentStatus.Published;
        item.PublishedAt = DateTime.UtcNow;
        _studioRepository.UpdateLessonPlan(item);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var updated = await _studioRepository.GetLessonPlanByIdAsync(item.Id, cancellationToken) ?? item;
        return BusinessResult<LessonPlan>.Success(updated, 200, "Ders planı sınıfta yayınlandı.");
    }

    public async Task<BusinessResult<IReadOnlyList<Activity>>> GetActivitiesAsync(
        Guid teacherId,
        ContentStatus? status,
        CancellationToken cancellationToken = default)
    {
        var list = await _studioRepository.GetActivitiesByTeacherAsync(teacherId, status, cancellationToken);
        return BusinessResult<IReadOnlyList<Activity>>.Success(list);
    }

    public async Task<BusinessResult<Activity>> GetActivityDetailAsync(
        Guid id,
        Guid userId,
        string role,
        CancellationToken cancellationToken = default)
    {
        var item = await _studioRepository.GetActivityByIdAsync(id, cancellationToken);
        if (item is null)
            return BusinessResult<Activity>.Failure(404, "RESOURCE_NOT_FOUND", "Etkinlik bulunamadı.");

        var access = await CanAccessPublishedOrOwnedAsync(item.TeacherId, item.ClassroomId, item.Status, userId, role, cancellationToken);
        if (!access)
            return BusinessResult<Activity>.Failure(403, "FORBIDDEN_ACCESS", "Bu etkinliğe erişim yetkiniz yok.");

        return BusinessResult<Activity>.Success(item);
    }

    public async Task<BusinessResult<Activity>> CreateActivityAsync(
        Guid teacherId,
        Guid? lessonPlanId,
        string title,
        string subject,
        string gradeLevel,
        string topic,
        string activityType,
        int durationMinutes,
        string contentJson,
        CancellationToken cancellationToken = default)
    {
        if (lessonPlanId.HasValue)
        {
            var lpCheck = await EnsureOwnedLessonPlanAsync(lessonPlanId.Value, teacherId, cancellationToken);
            if (!lpCheck.IsSuccess)
                return BusinessResult<Activity>.Failure(lpCheck.StatusCode, lpCheck.ErrorCode!, lpCheck.Message!);
        }

        var activity = new Activity
        {
            Id = Guid.NewGuid(),
            TeacherId = teacherId,
            LessonPlanId = lessonPlanId,
            Title = title.Trim(),
            Subject = subject.Trim(),
            GradeLevel = gradeLevel.Trim(),
            Topic = topic.Trim(),
            ActivityType = activityType.Trim(),
            DurationMinutes = durationMinutes,
            ContentJson = contentJson,
            Status = ContentStatus.Draft,
            IsAiGenerated = false
        };

        await _studioRepository.AddActivityAsync(activity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var saved = await _studioRepository.GetActivityByIdAsync(activity.Id, cancellationToken) ?? activity;
        return BusinessResult<Activity>.Success(saved, 201, "Etkinlik taslağı kaydedildi.");
    }

    public async Task<BusinessResult<Activity>> UpdateActivityAsync(
        Guid id,
        Guid teacherId,
        string title,
        string activityType,
        int durationMinutes,
        string contentJson,
        CancellationToken cancellationToken = default)
    {
        var item = await _studioRepository.GetActivityByIdAsync(id, cancellationToken);
        if (item is null)
            return BusinessResult<Activity>.Failure(404, "RESOURCE_NOT_FOUND", "Etkinlik bulunamadı.");

        if (item.TeacherId != teacherId)
            return BusinessResult<Activity>.Failure(403, "FORBIDDEN_ACCESS", "Yalnızca kendi etkinliklerinizi düzenleyebilirsiniz.");

        item.Title = title.Trim();
        item.ActivityType = activityType.Trim();
        item.DurationMinutes = durationMinutes;
        item.ContentJson = contentJson;

        _studioRepository.UpdateActivity(item);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return BusinessResult<Activity>.Success(item, 200, "Etkinlik güncellendi.");
    }

    public async Task<BusinessResult<bool>> DeleteActivityAsync(
        Guid id,
        Guid teacherId,
        CancellationToken cancellationToken = default)
    {
        var item = await _studioRepository.GetActivityByIdAsync(id, cancellationToken);
        if (item is null)
            return BusinessResult<bool>.Failure(404, "RESOURCE_NOT_FOUND", "Etkinlik bulunamadı.");

        if (item.TeacherId != teacherId)
            return BusinessResult<bool>.Failure(403, "FORBIDDEN_ACCESS", "Yalnızca kendi etkinliklerinizi silebilirsiniz.");

        _studioRepository.RemoveActivity(item);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return BusinessResult<bool>.Success(true, 200, "Etkinlik silindi.");
    }

    public async Task<BusinessResult<Activity>> ApproveActivityAsync(
        Guid id,
        Guid teacherId,
        CancellationToken cancellationToken = default)
    {
        var item = await _studioRepository.GetActivityByIdAsync(id, cancellationToken);
        if (item is null)
            return BusinessResult<Activity>.Failure(404, "RESOURCE_NOT_FOUND", "Etkinlik bulunamadı.");

        if (item.TeacherId != teacherId)
            return BusinessResult<Activity>.Failure(403, "FORBIDDEN_ACCESS", "Yalnızca kendi etkinliklerinizi onaylayabilirsiniz.");

        if (item.Status == ContentStatus.Draft)
        {
            item.Status = ContentStatus.Approved;
            item.ApprovedAt = DateTime.UtcNow;
            _studioRepository.UpdateActivity(item);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return BusinessResult<Activity>.Success(item, 200, "Etkinlik onaylandı.");
    }

    public async Task<BusinessResult<Activity>> PublishActivityAsync(
        Guid id,
        Guid classroomId,
        Guid teacherId,
        CancellationToken cancellationToken = default)
    {
        var item = await _studioRepository.GetActivityByIdAsync(id, cancellationToken);
        if (item is null)
            return BusinessResult<Activity>.Failure(404, "RESOURCE_NOT_FOUND", "Etkinlik bulunamadı.");

        if (item.TeacherId != teacherId)
            return BusinessResult<Activity>.Failure(403, "FORBIDDEN_ACCESS", "Yalnızca kendi etkinliklerinizi yayınlayabilirsiniz.");

        if (item.Status == ContentStatus.Draft)
        {
            return BusinessResult<Activity>.Failure(
                400,
                "CONTENT_NOT_APPROVED",
                "Taslak durumundaki etkinlik öğretmen onayı olmadan yayınlanamaz.");
        }

        var classroomCheck = await EnsureOwnedActiveClassroomAsync(classroomId, teacherId, cancellationToken);
        if (!classroomCheck.IsSuccess)
            return BusinessResult<Activity>.Failure(classroomCheck.StatusCode, classroomCheck.ErrorCode!, classroomCheck.Message!);

        item.ClassroomId = classroomId;
        item.Status = ContentStatus.Published;
        item.PublishedAt = DateTime.UtcNow;
        _studioRepository.UpdateActivity(item);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var updated = await _studioRepository.GetActivityByIdAsync(item.Id, cancellationToken) ?? item;
        return BusinessResult<Activity>.Success(updated, 200, "Etkinlik sınıfta yayınlandı.");
    }

    public async Task<BusinessResult<IReadOnlyList<LearningMaterial>>> GetMaterialsAsync(
        Guid teacherId,
        ContentStatus? status,
        CancellationToken cancellationToken = default)
    {
        var list = await _studioRepository.GetMaterialsByTeacherAsync(teacherId, status, cancellationToken);
        return BusinessResult<IReadOnlyList<LearningMaterial>>.Success(list);
    }

    public async Task<BusinessResult<LearningMaterial>> GetMaterialDetailAsync(
        Guid id,
        Guid userId,
        string role,
        CancellationToken cancellationToken = default)
    {
        var item = await _studioRepository.GetMaterialByIdAsync(id, cancellationToken);
        if (item is null)
            return BusinessResult<LearningMaterial>.Failure(404, "RESOURCE_NOT_FOUND", "Öğrenme materyali bulunamadı.");

        var access = await CanAccessPublishedOrOwnedAsync(item.TeacherId, item.ClassroomId, item.Status, userId, role, cancellationToken);
        if (!access)
            return BusinessResult<LearningMaterial>.Failure(403, "FORBIDDEN_ACCESS", "Bu materyale erişim yetkiniz yok.");

        return BusinessResult<LearningMaterial>.Success(item);
    }

    public async Task<BusinessResult<LearningMaterial>> CreateMaterialAsync(
        Guid teacherId,
        Guid? lessonPlanId,
        string title,
        string subject,
        string gradeLevel,
        string topic,
        LearningMaterialType materialType,
        string contentJson,
        CancellationToken cancellationToken = default)
    {
        if (lessonPlanId.HasValue)
        {
            var lpCheck = await EnsureOwnedLessonPlanAsync(lessonPlanId.Value, teacherId, cancellationToken);
            if (!lpCheck.IsSuccess)
                return BusinessResult<LearningMaterial>.Failure(lpCheck.StatusCode, lpCheck.ErrorCode!, lpCheck.Message!);
        }

        var material = new LearningMaterial
        {
            Id = Guid.NewGuid(),
            TeacherId = teacherId,
            LessonPlanId = lessonPlanId,
            Title = title.Trim(),
            Subject = subject.Trim(),
            GradeLevel = gradeLevel.Trim(),
            Topic = topic.Trim(),
            MaterialType = materialType,
            ContentJson = contentJson,
            Status = ContentStatus.Draft,
            IsAiGenerated = false
        };

        await _studioRepository.AddMaterialAsync(material, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var saved = await _studioRepository.GetMaterialByIdAsync(material.Id, cancellationToken) ?? material;
        return BusinessResult<LearningMaterial>.Success(saved, 201, "Öğrenme materyali taslağı kaydedildi.");
    }

    public async Task<BusinessResult<LearningMaterial>> UpdateMaterialAsync(
        Guid id,
        Guid teacherId,
        string title,
        LearningMaterialType materialType,
        string contentJson,
        CancellationToken cancellationToken = default)
    {
        var item = await _studioRepository.GetMaterialByIdAsync(id, cancellationToken);
        if (item is null)
            return BusinessResult<LearningMaterial>.Failure(404, "RESOURCE_NOT_FOUND", "Öğrenme materyali bulunamadı.");

        if (item.TeacherId != teacherId)
            return BusinessResult<LearningMaterial>.Failure(403, "FORBIDDEN_ACCESS", "Yalnızca kendi materyallerinizi düzenleyebilirsiniz.");

        item.Title = title.Trim();
        item.MaterialType = materialType;
        item.ContentJson = contentJson;

        _studioRepository.UpdateMaterial(item);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return BusinessResult<LearningMaterial>.Success(item, 200, "Öğrenme materyali güncellendi.");
    }

    public async Task<BusinessResult<bool>> DeleteMaterialAsync(
        Guid id,
        Guid teacherId,
        CancellationToken cancellationToken = default)
    {
        var item = await _studioRepository.GetMaterialByIdAsync(id, cancellationToken);
        if (item is null)
            return BusinessResult<bool>.Failure(404, "RESOURCE_NOT_FOUND", "Öğrenme materyali bulunamadı.");

        if (item.TeacherId != teacherId)
            return BusinessResult<bool>.Failure(403, "FORBIDDEN_ACCESS", "Yalnızca kendi materyallerinizi silebilirsiniz.");

        _studioRepository.RemoveMaterial(item);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return BusinessResult<bool>.Success(true, 200, "Öğrenme materyali silindi.");
    }

    public async Task<BusinessResult<LearningMaterial>> ApproveMaterialAsync(
        Guid id,
        Guid teacherId,
        CancellationToken cancellationToken = default)
    {
        var item = await _studioRepository.GetMaterialByIdAsync(id, cancellationToken);
        if (item is null)
            return BusinessResult<LearningMaterial>.Failure(404, "RESOURCE_NOT_FOUND", "Öğrenme materyali bulunamadı.");

        if (item.TeacherId != teacherId)
            return BusinessResult<LearningMaterial>.Failure(403, "FORBIDDEN_ACCESS", "Yalnızca kendi materyallerinizi onaylayabilirsiniz.");

        if (item.Status == ContentStatus.Draft)
        {
            item.Status = ContentStatus.Approved;
            item.ApprovedAt = DateTime.UtcNow;
            _studioRepository.UpdateMaterial(item);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return BusinessResult<LearningMaterial>.Success(item, 200, "Öğrenme materyali onaylandı.");
    }

    public async Task<BusinessResult<LearningMaterial>> PublishMaterialAsync(
        Guid id,
        Guid classroomId,
        Guid teacherId,
        CancellationToken cancellationToken = default)
    {
        var item = await _studioRepository.GetMaterialByIdAsync(id, cancellationToken);
        if (item is null)
            return BusinessResult<LearningMaterial>.Failure(404, "RESOURCE_NOT_FOUND", "Öğrenme materyali bulunamadı.");

        if (item.TeacherId != teacherId)
            return BusinessResult<LearningMaterial>.Failure(403, "FORBIDDEN_ACCESS", "Yalnızca kendi materyallerinizi yayınlayabilirsiniz.");

        if (item.Status == ContentStatus.Draft)
        {
            return BusinessResult<LearningMaterial>.Failure(
                400,
                "CONTENT_NOT_APPROVED",
                "Taslak durumundaki materyal öğretmen onayı olmadan yayınlanamaz.");
        }

        var classroomCheck = await EnsureOwnedActiveClassroomAsync(classroomId, teacherId, cancellationToken);
        if (!classroomCheck.IsSuccess)
            return BusinessResult<LearningMaterial>.Failure(classroomCheck.StatusCode, classroomCheck.ErrorCode!, classroomCheck.Message!);

        item.ClassroomId = classroomId;
        item.Status = ContentStatus.Published;
        item.PublishedAt = DateTime.UtcNow;
        _studioRepository.UpdateMaterial(item);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var updated = await _studioRepository.GetMaterialByIdAsync(item.Id, cancellationToken) ?? item;
        return BusinessResult<LearningMaterial>.Success(updated, 200, "Öğrenme materyali sınıfta yayınlandı.");
    }

    public async Task<BusinessResult<ClassroomPublishedContentOutcome>> GetPublishedByClassroomAsync(
        Guid classroomId,
        Guid userId,
        string role,
        CancellationToken cancellationToken = default)
    {
        var classroom = await _classroomRepository.GetDetailByIdAsync(classroomId, cancellationToken);
        if (classroom is null)
            return BusinessResult<ClassroomPublishedContentOutcome>.Failure(404, "CLASSROOM_NOT_FOUND", "Sınıf bulunamadı.");

        if (string.Equals(role, AppRoles.Teacher, StringComparison.OrdinalIgnoreCase))
        {
            if (classroom.TeacherId != userId)
                return BusinessResult<ClassroomPublishedContentOutcome>.Failure(403, "FORBIDDEN_ACCESS", "Bu sınıfa erişim yetkiniz yok.");
        }
        else if (string.Equals(role, AppRoles.Student, StringComparison.OrdinalIgnoreCase))
        {
            var isMember = !classroom.IsArchived && classroom.Members.Any(m => m.StudentId == userId && m.IsActive);
            if (!isMember)
                return BusinessResult<ClassroomPublishedContentOutcome>.Failure(403, "FORBIDDEN_ACCESS", "Bu sınıfa kayıtlı değilsiniz.");
        }
        else
        {
            return BusinessResult<ClassroomPublishedContentOutcome>.Failure(403, "FORBIDDEN_ACCESS", "Bu sınıfa erişim yetkiniz yok.");
        }

        var lessonPlans = await _studioRepository.GetPublishedLessonPlansByClassroomAsync(classroomId, cancellationToken);
        var activities = await _studioRepository.GetPublishedActivitiesByClassroomAsync(classroomId, cancellationToken);
        var materials = await _studioRepository.GetPublishedMaterialsByClassroomAsync(classroomId, cancellationToken);

        return BusinessResult<ClassroomPublishedContentOutcome>.Success(
            new ClassroomPublishedContentOutcome(lessonPlans, activities, materials));
    }

    private async Task<BusinessResult<bool>> EnsureOwnedLessonPlanAsync(
        Guid lessonPlanId,
        Guid teacherId,
        CancellationToken cancellationToken)
    {
        var lessonPlan = await _studioRepository.GetLessonPlanByIdAsync(lessonPlanId, cancellationToken);
        if (lessonPlan is null)
            return BusinessResult<bool>.Failure(404, "RESOURCE_NOT_FOUND", "Bağlı ders planı bulunamadı.");

        if (lessonPlan.TeacherId != teacherId)
            return BusinessResult<bool>.Failure(403, "FORBIDDEN_ACCESS", "Başka bir öğretmenin ders planına bağlantı verilemez.");

        return BusinessResult<bool>.Success(true);
    }

    private async Task<BusinessResult<bool>> EnsureOwnedActiveClassroomAsync(
        Guid classroomId,
        Guid teacherId,
        CancellationToken cancellationToken)
    {
        var classroom = await _classroomRepository.GetByIdAsync(classroomId, cancellationToken);
        if (classroom is null)
            return BusinessResult<bool>.Failure(404, "CLASSROOM_NOT_FOUND", "Hedef sınıf bulunamadı.");

        if (classroom.TeacherId != teacherId)
            return BusinessResult<bool>.Failure(403, "FORBIDDEN_ACCESS", "Yalnızca kendi sınıflarınızda yayınlama yapabilirsiniz.");

        if (classroom.IsArchived)
            return BusinessResult<bool>.Failure(400, "CLASSROOM_ARCHIVED", "Arşivlenmiş bir sınıfta içerik yayınlanamaz.");

        return BusinessResult<bool>.Success(true);
    }

    private async Task<bool> CanAccessPublishedOrOwnedAsync(
        Guid ownerTeacherId,
        Guid? classroomId,
        ContentStatus status,
        Guid userId,
        string role,
        CancellationToken cancellationToken)
    {
        if (string.Equals(role, AppRoles.Teacher, StringComparison.OrdinalIgnoreCase))
            return ownerTeacherId == userId;

        if (string.Equals(role, AppRoles.Student, StringComparison.OrdinalIgnoreCase))
        {
            if (status != ContentStatus.Published || !classroomId.HasValue)
                return false;

            var member = await _classroomRepository.GetMemberAsync(classroomId.Value, userId, cancellationToken);
            return member is not null && member.IsActive;
        }

        return false;
    }
}
