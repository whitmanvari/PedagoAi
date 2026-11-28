using System.Text.Json;
using FluentValidation;
using PedagoAI.Application.Common;
using PedagoAI.Application.DTOs.TeachingStudio;
using PedagoAI.Business.AI;
using PedagoAI.Business.Services.TeachingStudio;
using PedagoAI.Entities.Enums;
using PedagoAI.Entities.TeachingStudio;

namespace PedagoAI.Application.Services;

public interface ITeachingStudioAppService
{
    Task<ApplicationResult<LessonPlanDto>> GenerateLessonPlanAsync(Guid teacherId, GenerateLessonPlanRequestDto request, CancellationToken cancellationToken = default);
    Task<ApplicationResult<TeachingMethodsResponseDto>> RecommendTeachingMethodsAsync(Guid teacherId, RecommendTeachingMethodsRequestDto request, CancellationToken cancellationToken = default);
    Task<ApplicationResult<ActivityDto>> GenerateActivityAsync(Guid teacherId, GenerateActivityRequestDto request, CancellationToken cancellationToken = default);
    Task<ApplicationResult<LearningMaterialDto>> GenerateMaterialAsync(Guid teacherId, GenerateMaterialRequestDto request, CancellationToken cancellationToken = default);

    Task<ApplicationResult<IReadOnlyList<LessonPlanDto>>> GetLessonPlansAsync(Guid teacherId, string? status, CancellationToken cancellationToken = default);
    Task<ApplicationResult<LessonPlanDto>> GetLessonPlanDetailAsync(Guid id, Guid userId, string role, CancellationToken cancellationToken = default);
    Task<ApplicationResult<LessonPlanDto>> CreateLessonPlanAsync(Guid teacherId, CreateLessonPlanRequestDto request, CancellationToken cancellationToken = default);
    Task<ApplicationResult<LessonPlanDto>> UpdateLessonPlanAsync(Guid id, Guid teacherId, UpdateLessonPlanRequestDto request, CancellationToken cancellationToken = default);
    Task<ApplicationResult<bool>> DeleteLessonPlanAsync(Guid id, Guid teacherId, CancellationToken cancellationToken = default);
    Task<ApplicationResult<LessonPlanDto>> ApproveLessonPlanAsync(Guid id, Guid teacherId, CancellationToken cancellationToken = default);
    Task<ApplicationResult<LessonPlanDto>> PublishLessonPlanAsync(Guid id, Guid teacherId, PublishContentRequestDto request, CancellationToken cancellationToken = default);

    Task<ApplicationResult<IReadOnlyList<ActivityDto>>> GetActivitiesAsync(Guid teacherId, string? status, CancellationToken cancellationToken = default);
    Task<ApplicationResult<ActivityDto>> GetActivityDetailAsync(Guid id, Guid userId, string role, CancellationToken cancellationToken = default);
    Task<ApplicationResult<ActivityDto>> CreateActivityAsync(Guid teacherId, CreateActivityRequestDto request, CancellationToken cancellationToken = default);
    Task<ApplicationResult<ActivityDto>> UpdateActivityAsync(Guid id, Guid teacherId, UpdateActivityRequestDto request, CancellationToken cancellationToken = default);
    Task<ApplicationResult<bool>> DeleteActivityAsync(Guid id, Guid teacherId, CancellationToken cancellationToken = default);
    Task<ApplicationResult<ActivityDto>> ApproveActivityAsync(Guid id, Guid teacherId, CancellationToken cancellationToken = default);
    Task<ApplicationResult<ActivityDto>> PublishActivityAsync(Guid id, Guid teacherId, PublishContentRequestDto request, CancellationToken cancellationToken = default);

    Task<ApplicationResult<IReadOnlyList<LearningMaterialDto>>> GetMaterialsAsync(Guid teacherId, string? status, CancellationToken cancellationToken = default);
    Task<ApplicationResult<LearningMaterialDto>> GetMaterialDetailAsync(Guid id, Guid userId, string role, CancellationToken cancellationToken = default);
    Task<ApplicationResult<LearningMaterialDto>> CreateMaterialAsync(Guid teacherId, CreateMaterialRequestDto request, CancellationToken cancellationToken = default);
    Task<ApplicationResult<LearningMaterialDto>> UpdateMaterialAsync(Guid id, Guid teacherId, UpdateMaterialRequestDto request, CancellationToken cancellationToken = default);
    Task<ApplicationResult<bool>> DeleteMaterialAsync(Guid id, Guid teacherId, CancellationToken cancellationToken = default);
    Task<ApplicationResult<LearningMaterialDto>> ApproveMaterialAsync(Guid id, Guid teacherId, CancellationToken cancellationToken = default);
    Task<ApplicationResult<LearningMaterialDto>> PublishMaterialAsync(Guid id, Guid teacherId, PublishContentRequestDto request, CancellationToken cancellationToken = default);

    Task<ApplicationResult<ClassroomPublishedContentDto>> GetPublishedByClassroomAsync(Guid classroomId, Guid userId, string role, CancellationToken cancellationToken = default);
}

public class TeachingStudioAppService : ITeachingStudioAppService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    private readonly ITeachingStudioBusinessService _businessService;
    private readonly IValidator<GenerateLessonPlanRequestDto> _genLpValidator;
    private readonly IValidator<CreateLessonPlanRequestDto> _createLpValidator;
    private readonly IValidator<UpdateLessonPlanRequestDto> _updateLpValidator;
    private readonly IValidator<RecommendTeachingMethodsRequestDto> _methodsValidator;
    private readonly IValidator<GenerateActivityRequestDto> _genActValidator;
    private readonly IValidator<CreateActivityRequestDto> _createActValidator;
    private readonly IValidator<UpdateActivityRequestDto> _updateActValidator;
    private readonly IValidator<GenerateMaterialRequestDto> _genMatValidator;
    private readonly IValidator<CreateMaterialRequestDto> _createMatValidator;
    private readonly IValidator<UpdateMaterialRequestDto> _updateMatValidator;
    private readonly IValidator<PublishContentRequestDto> _publishValidator;

    public TeachingStudioAppService(
        ITeachingStudioBusinessService businessService,
        IValidator<GenerateLessonPlanRequestDto> genLpValidator,
        IValidator<CreateLessonPlanRequestDto> createLpValidator,
        IValidator<UpdateLessonPlanRequestDto> updateLpValidator,
        IValidator<RecommendTeachingMethodsRequestDto> methodsValidator,
        IValidator<GenerateActivityRequestDto> genActValidator,
        IValidator<CreateActivityRequestDto> createActValidator,
        IValidator<UpdateActivityRequestDto> updateActValidator,
        IValidator<GenerateMaterialRequestDto> genMatValidator,
        IValidator<CreateMaterialRequestDto> createMatValidator,
        IValidator<UpdateMaterialRequestDto> updateMatValidator,
        IValidator<PublishContentRequestDto> publishValidator)
    {
        _businessService = businessService;
        _genLpValidator = genLpValidator;
        _createLpValidator = createLpValidator;
        _updateLpValidator = updateLpValidator;
        _methodsValidator = methodsValidator;
        _genActValidator = genActValidator;
        _createActValidator = createActValidator;
        _updateActValidator = updateActValidator;
        _genMatValidator = genMatValidator;
        _createMatValidator = createMatValidator;
        _updateMatValidator = updateMatValidator;
        _publishValidator = publishValidator;
    }

    public async Task<ApplicationResult<LessonPlanDto>> GenerateLessonPlanAsync(
        Guid teacherId,
        GenerateLessonPlanRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _genLpValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return ValidationError<LessonPlanDto>(validation.ToDictionary());

        var model = Enum.Parse<InstructionalModel>(request.InstructionalModel, true);
        var input = new LessonPlanPromptInput(
            request.Subject,
            request.GradeLevel,
            request.Topic,
            model,
            request.DurationMinutes,
            request.TargetOutcomes);

        var result = await _businessService.GenerateLessonPlanAsync(teacherId, input, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
            return Failure<LessonPlanDto>(result.StatusCode, result.ErrorCode, result.Message);

        var dto = MapLessonPlan(result.Data.Entity);
        dto.IsFallback = result.Data.IsFallback;
        dto.ModelName = result.Data.ModelName;
        return new ApplicationResult<LessonPlanDto>(result.StatusCode, ApiResponse<LessonPlanDto>.Ok(dto, result.Message));
    }

    public async Task<ApplicationResult<TeachingMethodsResponseDto>> RecommendTeachingMethodsAsync(
        Guid teacherId,
        RecommendTeachingMethodsRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _methodsValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return ValidationError<TeachingMethodsResponseDto>(validation.ToDictionary());

        var input = new TeachingMethodPromptInput(
            request.Subject,
            request.GradeLevel,
            request.Topic,
            request.LearningObjectives,
            request.ClassContext);

        var result = await _businessService.RecommendTeachingMethodsAsync(teacherId, input, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
            return Failure<TeachingMethodsResponseDto>(result.StatusCode, result.ErrorCode, result.Message);

        var dto = new TeachingMethodsResponseDto
        {
            RecommendedMethods = result.Data.Payload.RecommendedMethods,
            IsFallback = result.Data.IsFallback,
            ModelName = result.Data.ModelName
        };

        return new ApplicationResult<TeachingMethodsResponseDto>(200, ApiResponse<TeachingMethodsResponseDto>.Ok(dto, result.Message));
    }

    public async Task<ApplicationResult<ActivityDto>> GenerateActivityAsync(
        Guid teacherId,
        GenerateActivityRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _genActValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return ValidationError<ActivityDto>(validation.ToDictionary());

        var input = new ActivityPromptInput(
            request.Subject,
            request.GradeLevel,
            request.Topic,
            request.ActivityType,
            request.DurationMinutes,
            request.AdditionalInstructions);

        var result = await _businessService.GenerateActivityAsync(teacherId, request.LessonPlanId, input, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
            return Failure<ActivityDto>(result.StatusCode, result.ErrorCode, result.Message);

        var dto = MapActivity(result.Data.Entity);
        dto.IsFallback = result.Data.IsFallback;
        dto.ModelName = result.Data.ModelName;
        return new ApplicationResult<ActivityDto>(result.StatusCode, ApiResponse<ActivityDto>.Ok(dto, result.Message));
    }

    public async Task<ApplicationResult<LearningMaterialDto>> GenerateMaterialAsync(
        Guid teacherId,
        GenerateMaterialRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _genMatValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return ValidationError<LearningMaterialDto>(validation.ToDictionary());

        var materialType = Enum.Parse<LearningMaterialType>(request.MaterialType, true);
        var input = new MaterialPromptInput(
            request.Subject,
            request.GradeLevel,
            request.Topic,
            materialType,
            request.AdditionalInstructions);

        var result = await _businessService.GenerateMaterialAsync(teacherId, request.LessonPlanId, input, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
            return Failure<LearningMaterialDto>(result.StatusCode, result.ErrorCode, result.Message);

        var dto = MapMaterial(result.Data.Entity);
        dto.IsFallback = result.Data.IsFallback;
        dto.ModelName = result.Data.ModelName;
        return new ApplicationResult<LearningMaterialDto>(result.StatusCode, ApiResponse<LearningMaterialDto>.Ok(dto, result.Message));
    }

    public async Task<ApplicationResult<IReadOnlyList<LessonPlanDto>>> GetLessonPlansAsync(
        Guid teacherId,
        string? status,
        CancellationToken cancellationToken = default)
    {
        var parsedStatus = ParseOptionalStatus(status);
        var result = await _businessService.GetLessonPlansAsync(teacherId, parsedStatus, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
            return Failure<IReadOnlyList<LessonPlanDto>>(result.StatusCode, result.ErrorCode, result.Message);

        var dtos = result.Data.Select(MapLessonPlan).ToList();
        return new ApplicationResult<IReadOnlyList<LessonPlanDto>>(200, ApiResponse<IReadOnlyList<LessonPlanDto>>.Ok(dtos));
    }

    public async Task<ApplicationResult<LessonPlanDto>> GetLessonPlanDetailAsync(
        Guid id,
        Guid userId,
        string role,
        CancellationToken cancellationToken = default)
    {
        var result = await _businessService.GetLessonPlanDetailAsync(id, userId, role, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
            return Failure<LessonPlanDto>(result.StatusCode, result.ErrorCode, result.Message);

        return new ApplicationResult<LessonPlanDto>(200, ApiResponse<LessonPlanDto>.Ok(MapLessonPlan(result.Data)));
    }

    public async Task<ApplicationResult<LessonPlanDto>> CreateLessonPlanAsync(
        Guid teacherId,
        CreateLessonPlanRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _createLpValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return ValidationError<LessonPlanDto>(validation.ToDictionary());

        var model = Enum.Parse<InstructionalModel>(request.InstructionalModel, true);
        var contentJson = JsonSerializer.Serialize(request.Content, JsonOptions);

        var result = await _businessService.CreateLessonPlanAsync(
            teacherId,
            request.Title,
            request.Subject,
            request.GradeLevel,
            request.Topic,
            model,
            request.DurationMinutes,
            request.LearningOutcomes,
            contentJson,
            cancellationToken);

        if (!result.IsSuccess || result.Data is null)
            return Failure<LessonPlanDto>(result.StatusCode, result.ErrorCode, result.Message);

        return new ApplicationResult<LessonPlanDto>(result.StatusCode, ApiResponse<LessonPlanDto>.Ok(MapLessonPlan(result.Data), result.Message));
    }

    public async Task<ApplicationResult<LessonPlanDto>> UpdateLessonPlanAsync(
        Guid id,
        Guid teacherId,
        UpdateLessonPlanRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _updateLpValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return ValidationError<LessonPlanDto>(validation.ToDictionary());

        var contentJson = JsonSerializer.Serialize(request.Content, JsonOptions);
        var result = await _businessService.UpdateLessonPlanAsync(
            id,
            teacherId,
            request.Title,
            request.DurationMinutes,
            request.LearningOutcomes,
            contentJson,
            cancellationToken);

        if (!result.IsSuccess || result.Data is null)
            return Failure<LessonPlanDto>(result.StatusCode, result.ErrorCode, result.Message);

        return new ApplicationResult<LessonPlanDto>(200, ApiResponse<LessonPlanDto>.Ok(MapLessonPlan(result.Data), result.Message));
    }

    public async Task<ApplicationResult<bool>> DeleteLessonPlanAsync(Guid id, Guid teacherId, CancellationToken cancellationToken = default)
    {
        var result = await _businessService.DeleteLessonPlanAsync(id, teacherId, cancellationToken);
        if (!result.IsSuccess)
            return Failure<bool>(result.StatusCode, result.ErrorCode, result.Message);

        return new ApplicationResult<bool>(200, ApiResponse<bool>.Ok(true, result.Message));
    }

    public async Task<ApplicationResult<LessonPlanDto>> ApproveLessonPlanAsync(Guid id, Guid teacherId, CancellationToken cancellationToken = default)
    {
        var result = await _businessService.ApproveLessonPlanAsync(id, teacherId, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
            return Failure<LessonPlanDto>(result.StatusCode, result.ErrorCode, result.Message);

        return new ApplicationResult<LessonPlanDto>(200, ApiResponse<LessonPlanDto>.Ok(MapLessonPlan(result.Data), result.Message));
    }

    public async Task<ApplicationResult<LessonPlanDto>> PublishLessonPlanAsync(
        Guid id,
        Guid teacherId,
        PublishContentRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _publishValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return ValidationError<LessonPlanDto>(validation.ToDictionary());

        var result = await _businessService.PublishLessonPlanAsync(id, request.ClassroomId, teacherId, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
            return Failure<LessonPlanDto>(result.StatusCode, result.ErrorCode, result.Message);

        return new ApplicationResult<LessonPlanDto>(200, ApiResponse<LessonPlanDto>.Ok(MapLessonPlan(result.Data), result.Message));
    }

    public async Task<ApplicationResult<IReadOnlyList<ActivityDto>>> GetActivitiesAsync(
        Guid teacherId,
        string? status,
        CancellationToken cancellationToken = default)
    {
        var parsedStatus = ParseOptionalStatus(status);
        var result = await _businessService.GetActivitiesAsync(teacherId, parsedStatus, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
            return Failure<IReadOnlyList<ActivityDto>>(result.StatusCode, result.ErrorCode, result.Message);

        var dtos = result.Data.Select(MapActivity).ToList();
        return new ApplicationResult<IReadOnlyList<ActivityDto>>(200, ApiResponse<IReadOnlyList<ActivityDto>>.Ok(dtos));
    }

    public async Task<ApplicationResult<ActivityDto>> GetActivityDetailAsync(Guid id, Guid userId, string role, CancellationToken cancellationToken = default)
    {
        var result = await _businessService.GetActivityDetailAsync(id, userId, role, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
            return Failure<ActivityDto>(result.StatusCode, result.ErrorCode, result.Message);

        return new ApplicationResult<ActivityDto>(200, ApiResponse<ActivityDto>.Ok(MapActivity(result.Data)));
    }

    public async Task<ApplicationResult<ActivityDto>> CreateActivityAsync(
        Guid teacherId,
        CreateActivityRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _createActValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return ValidationError<ActivityDto>(validation.ToDictionary());

        var contentJson = JsonSerializer.Serialize(request.Content, JsonOptions);
        var result = await _businessService.CreateActivityAsync(
            teacherId,
            request.LessonPlanId,
            request.Title,
            request.Subject,
            request.GradeLevel,
            request.Topic,
            request.ActivityType,
            request.DurationMinutes,
            contentJson,
            cancellationToken);

        if (!result.IsSuccess || result.Data is null)
            return Failure<ActivityDto>(result.StatusCode, result.ErrorCode, result.Message);

        return new ApplicationResult<ActivityDto>(result.StatusCode, ApiResponse<ActivityDto>.Ok(MapActivity(result.Data), result.Message));
    }

    public async Task<ApplicationResult<ActivityDto>> UpdateActivityAsync(
        Guid id,
        Guid teacherId,
        UpdateActivityRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _updateActValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return ValidationError<ActivityDto>(validation.ToDictionary());

        var contentJson = JsonSerializer.Serialize(request.Content, JsonOptions);
        var result = await _businessService.UpdateActivityAsync(
            id,
            teacherId,
            request.Title,
            request.ActivityType,
            request.DurationMinutes,
            contentJson,
            cancellationToken);

        if (!result.IsSuccess || result.Data is null)
            return Failure<ActivityDto>(result.StatusCode, result.ErrorCode, result.Message);

        return new ApplicationResult<ActivityDto>(200, ApiResponse<ActivityDto>.Ok(MapActivity(result.Data), result.Message));
    }

    public async Task<ApplicationResult<bool>> DeleteActivityAsync(Guid id, Guid teacherId, CancellationToken cancellationToken = default)
    {
        var result = await _businessService.DeleteActivityAsync(id, teacherId, cancellationToken);
        if (!result.IsSuccess)
            return Failure<bool>(result.StatusCode, result.ErrorCode, result.Message);

        return new ApplicationResult<bool>(200, ApiResponse<bool>.Ok(true, result.Message));
    }

    public async Task<ApplicationResult<ActivityDto>> ApproveActivityAsync(Guid id, Guid teacherId, CancellationToken cancellationToken = default)
    {
        var result = await _businessService.ApproveActivityAsync(id, teacherId, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
            return Failure<ActivityDto>(result.StatusCode, result.ErrorCode, result.Message);

        return new ApplicationResult<ActivityDto>(200, ApiResponse<ActivityDto>.Ok(MapActivity(result.Data), result.Message));
    }

    public async Task<ApplicationResult<ActivityDto>> PublishActivityAsync(
        Guid id,
        Guid teacherId,
        PublishContentRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _publishValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return ValidationError<ActivityDto>(validation.ToDictionary());

        var result = await _businessService.PublishActivityAsync(id, request.ClassroomId, teacherId, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
            return Failure<ActivityDto>(result.StatusCode, result.ErrorCode, result.Message);

        return new ApplicationResult<ActivityDto>(200, ApiResponse<ActivityDto>.Ok(MapActivity(result.Data), result.Message));
    }

    public async Task<ApplicationResult<IReadOnlyList<LearningMaterialDto>>> GetMaterialsAsync(
        Guid teacherId,
        string? status,
        CancellationToken cancellationToken = default)
    {
        var parsedStatus = ParseOptionalStatus(status);
        var result = await _businessService.GetMaterialsAsync(teacherId, parsedStatus, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
            return Failure<IReadOnlyList<LearningMaterialDto>>(result.StatusCode, result.ErrorCode, result.Message);

        var dtos = result.Data.Select(MapMaterial).ToList();
        return new ApplicationResult<IReadOnlyList<LearningMaterialDto>>(200, ApiResponse<IReadOnlyList<LearningMaterialDto>>.Ok(dtos));
    }

    public async Task<ApplicationResult<LearningMaterialDto>> GetMaterialDetailAsync(Guid id, Guid userId, string role, CancellationToken cancellationToken = default)
    {
        var result = await _businessService.GetMaterialDetailAsync(id, userId, role, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
            return Failure<LearningMaterialDto>(result.StatusCode, result.ErrorCode, result.Message);

        return new ApplicationResult<LearningMaterialDto>(200, ApiResponse<LearningMaterialDto>.Ok(MapMaterial(result.Data)));
    }

    public async Task<ApplicationResult<LearningMaterialDto>> CreateMaterialAsync(
        Guid teacherId,
        CreateMaterialRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _createMatValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return ValidationError<LearningMaterialDto>(validation.ToDictionary());

        var materialType = Enum.Parse<LearningMaterialType>(request.MaterialType, true);
        var contentJson = JsonSerializer.Serialize(request.Content, JsonOptions);
        var result = await _businessService.CreateMaterialAsync(
            teacherId,
            request.LessonPlanId,
            request.Title,
            request.Subject,
            request.GradeLevel,
            request.Topic,
            materialType,
            contentJson,
            cancellationToken);

        if (!result.IsSuccess || result.Data is null)
            return Failure<LearningMaterialDto>(result.StatusCode, result.ErrorCode, result.Message);

        return new ApplicationResult<LearningMaterialDto>(result.StatusCode, ApiResponse<LearningMaterialDto>.Ok(MapMaterial(result.Data), result.Message));
    }

    public async Task<ApplicationResult<LearningMaterialDto>> UpdateMaterialAsync(
        Guid id,
        Guid teacherId,
        UpdateMaterialRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _updateMatValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return ValidationError<LearningMaterialDto>(validation.ToDictionary());

        var materialType = Enum.Parse<LearningMaterialType>(request.MaterialType, true);
        var contentJson = JsonSerializer.Serialize(request.Content, JsonOptions);
        var result = await _businessService.UpdateMaterialAsync(
            id,
            teacherId,
            request.Title,
            materialType,
            contentJson,
            cancellationToken);

        if (!result.IsSuccess || result.Data is null)
            return Failure<LearningMaterialDto>(result.StatusCode, result.ErrorCode, result.Message);

        return new ApplicationResult<LearningMaterialDto>(200, ApiResponse<LearningMaterialDto>.Ok(MapMaterial(result.Data), result.Message));
    }

    public async Task<ApplicationResult<bool>> DeleteMaterialAsync(Guid id, Guid teacherId, CancellationToken cancellationToken = default)
    {
        var result = await _businessService.DeleteMaterialAsync(id, teacherId, cancellationToken);
        if (!result.IsSuccess)
            return Failure<bool>(result.StatusCode, result.ErrorCode, result.Message);

        return new ApplicationResult<bool>(200, ApiResponse<bool>.Ok(true, result.Message));
    }

    public async Task<ApplicationResult<LearningMaterialDto>> ApproveMaterialAsync(Guid id, Guid teacherId, CancellationToken cancellationToken = default)
    {
        var result = await _businessService.ApproveMaterialAsync(id, teacherId, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
            return Failure<LearningMaterialDto>(result.StatusCode, result.ErrorCode, result.Message);

        return new ApplicationResult<LearningMaterialDto>(200, ApiResponse<LearningMaterialDto>.Ok(MapMaterial(result.Data), result.Message));
    }

    public async Task<ApplicationResult<LearningMaterialDto>> PublishMaterialAsync(
        Guid id,
        Guid teacherId,
        PublishContentRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _publishValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return ValidationError<LearningMaterialDto>(validation.ToDictionary());

        var result = await _businessService.PublishMaterialAsync(id, request.ClassroomId, teacherId, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
            return Failure<LearningMaterialDto>(result.StatusCode, result.ErrorCode, result.Message);

        return new ApplicationResult<LearningMaterialDto>(200, ApiResponse<LearningMaterialDto>.Ok(MapMaterial(result.Data), result.Message));
    }

    public async Task<ApplicationResult<ClassroomPublishedContentDto>> GetPublishedByClassroomAsync(
        Guid classroomId,
        Guid userId,
        string role,
        CancellationToken cancellationToken = default)
    {
        var result = await _businessService.GetPublishedByClassroomAsync(classroomId, userId, role, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
            return Failure<ClassroomPublishedContentDto>(result.StatusCode, result.ErrorCode, result.Message);

        var dto = new ClassroomPublishedContentDto
        {
            LessonPlans = result.Data.LessonPlans.Select(MapLessonPlan).ToList(),
            Activities = result.Data.Activities.Select(MapActivity).ToList(),
            Materials = result.Data.Materials.Select(MapMaterial).ToList()
        };

        return new ApplicationResult<ClassroomPublishedContentDto>(200, ApiResponse<ClassroomPublishedContentDto>.Ok(dto));
    }

    private static LessonPlanDto MapLessonPlan(LessonPlan entity)
    {
        var content = DeserializeSafe<LessonPlanContentDto>(entity.ContentJson);
        return new LessonPlanDto
        {
            Id = entity.Id,
            ClassroomId = entity.ClassroomId,
            ClassroomName = entity.Classroom?.Name,
            Title = entity.Title,
            Subject = entity.Subject,
            GradeLevel = entity.GradeLevel,
            Topic = entity.Topic,
            InstructionalModel = entity.InstructionalModel.ToString(),
            DurationMinutes = entity.DurationMinutes,
            LearningOutcomes = entity.LearningOutcomes.OrderBy(o => o.OrderIndex).Select(o => o.Description).ToList(),
            Content = content,
            Status = entity.Status.ToString(),
            IsAiGenerated = entity.IsAiGenerated,
            ApprovedAt = entity.ApprovedAt,
            PublishedAt = entity.PublishedAt,
            CreatedAt = entity.CreatedAt
        };
    }

    private static ActivityDto MapActivity(Activity entity)
    {
        var content = DeserializeSafe<ActivityContentDto>(entity.ContentJson);
        return new ActivityDto
        {
            Id = entity.Id,
            LessonPlanId = entity.LessonPlanId,
            LessonPlanTitle = entity.LessonPlan?.Title,
            ClassroomId = entity.ClassroomId,
            ClassroomName = entity.Classroom?.Name,
            Title = entity.Title,
            Subject = entity.Subject,
            GradeLevel = entity.GradeLevel,
            Topic = entity.Topic,
            ActivityType = entity.ActivityType,
            DurationMinutes = entity.DurationMinutes,
            Content = content,
            Status = entity.Status.ToString(),
            IsAiGenerated = entity.IsAiGenerated,
            ApprovedAt = entity.ApprovedAt,
            PublishedAt = entity.PublishedAt,
            CreatedAt = entity.CreatedAt
        };
    }

    private static LearningMaterialDto MapMaterial(LearningMaterial entity)
    {
        var content = DeserializeSafe<MaterialContentDto>(entity.ContentJson);
        return new LearningMaterialDto
        {
            Id = entity.Id,
            LessonPlanId = entity.LessonPlanId,
            LessonPlanTitle = entity.LessonPlan?.Title,
            ClassroomId = entity.ClassroomId,
            ClassroomName = entity.Classroom?.Name,
            Title = entity.Title,
            Subject = entity.Subject,
            GradeLevel = entity.GradeLevel,
            Topic = entity.Topic,
            MaterialType = entity.MaterialType.ToString(),
            Content = content,
            Status = entity.Status.ToString(),
            IsAiGenerated = entity.IsAiGenerated,
            ApprovedAt = entity.ApprovedAt,
            PublishedAt = entity.PublishedAt,
            CreatedAt = entity.CreatedAt
        };
    }

    private static T DeserializeSafe<T>(string json) where T : new()
    {
        try
        {
            return JsonSerializer.Deserialize<T>(json, JsonOptions) ?? new T();
        }
        catch
        {
            return new T();
        }
    }

    private static ContentStatus? ParseOptionalStatus(string? status)
    {
        if (string.IsNullOrWhiteSpace(status)) return null;
        return Enum.TryParse<ContentStatus>(status, true, out var parsed) ? parsed : null;
    }

    private static ApplicationResult<T> ValidationError<T>(IDictionary<string, string[]> errors) =>
        new(400, ApiResponse<T>.Fail("VALIDATION_ERROR", "Girilen bilgilerde doğrulama hataları bulunmaktadır.", errors));

    private static ApplicationResult<T> Failure<T>(int statusCode, string? errorCode, string? message) =>
        new(statusCode, ApiResponse<T>.Fail(errorCode ?? "REQUEST_FAILED", message ?? "İşlem tamamlanamadı."));
}
