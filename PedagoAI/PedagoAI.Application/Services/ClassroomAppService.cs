using AutoMapper;
using FluentValidation;
using PedagoAI.Application.Common;
using PedagoAI.Application.DTOs.Classrooms;
using PedagoAI.Business.Services.Classrooms;
using PedagoAI.Entities.Common;

namespace PedagoAI.Application.Services;

public interface IClassroomAppService
{
    Task<ApplicationResult<ClassroomDetailDto>> CreateAsync(
        Guid teacherId,
        CreateClassroomRequestDto request,
        CancellationToken cancellationToken = default);

    Task<ApplicationResult<IReadOnlyList<ClassroomSummaryDto>>> GetMyClassroomsAsync(
        Guid userId,
        string role,
        bool includeArchived,
        CancellationToken cancellationToken = default);

    Task<ApplicationResult<ClassroomDetailDto>> GetDetailAsync(
        Guid classroomId,
        Guid userId,
        string role,
        CancellationToken cancellationToken = default);

    Task<ApplicationResult<ClassroomDetailDto>> UpdateAsync(
        Guid classroomId,
        Guid teacherId,
        UpdateClassroomRequestDto request,
        CancellationToken cancellationToken = default);

    Task<ApplicationResult<bool>> ArchiveAsync(
        Guid classroomId,
        Guid teacherId,
        CancellationToken cancellationToken = default);

    Task<ApplicationResult<RegenerateJoinCodeResponseDto>> RegenerateJoinCodeAsync(
        Guid classroomId,
        Guid teacherId,
        CancellationToken cancellationToken = default);

    Task<ApplicationResult<ClassroomSummaryDto>> JoinByCodeAsync(
        Guid studentId,
        JoinClassroomRequestDto request,
        CancellationToken cancellationToken = default);

    Task<ApplicationResult<IReadOnlyList<ClassroomStudentDto>>> GetStudentsAsync(
        Guid classroomId,
        Guid teacherId,
        CancellationToken cancellationToken = default);

    Task<ApplicationResult<bool>> RemoveStudentAsync(
        Guid classroomId,
        Guid studentId,
        Guid teacherId,
        CancellationToken cancellationToken = default);
}

public class ClassroomAppService : IClassroomAppService
{
    private readonly IClassroomBusinessService _classroomBusinessService;
    private readonly IValidator<CreateClassroomRequestDto> _createValidator;
    private readonly IValidator<UpdateClassroomRequestDto> _updateValidator;
    private readonly IValidator<JoinClassroomRequestDto> _joinValidator;
    private readonly IMapper _mapper;

    public ClassroomAppService(
        IClassroomBusinessService classroomBusinessService,
        IValidator<CreateClassroomRequestDto> createValidator,
        IValidator<UpdateClassroomRequestDto> updateValidator,
        IValidator<JoinClassroomRequestDto> joinValidator,
        IMapper mapper)
    {
        _classroomBusinessService = classroomBusinessService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _joinValidator = joinValidator;
        _mapper = mapper;
    }

    public async Task<ApplicationResult<ClassroomDetailDto>> CreateAsync(
        Guid teacherId,
        CreateClassroomRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _createValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return new ApplicationResult<ClassroomDetailDto>(
                400,
                ApiResponse<ClassroomDetailDto>.Fail(
                    "VALIDATION_ERROR",
                    "Girilen sınıf bilgilerinde doğrulama hataları bulunmaktadır.",
                    validation.ToDictionary()));
        }

        var result = await _classroomBusinessService.CreateAsync(
            teacherId,
            request.Name,
            request.Subject,
            request.GradeLevel,
            request.Description,
            request.IsSocraticAssistantEnabled,
            cancellationToken);

        if (!result.IsSuccess || result.Data is null)
        {
            return new ApplicationResult<ClassroomDetailDto>(
                result.StatusCode,
                ApiResponse<ClassroomDetailDto>.Fail(result.ErrorCode ?? "CREATE_FAILED", result.Message ?? "Sınıf oluşturulamadı."));
        }

        var dto = _mapper.Map<ClassroomDetailDto>(result.Data);
        return new ApplicationResult<ClassroomDetailDto>(result.StatusCode, ApiResponse<ClassroomDetailDto>.Ok(dto, result.Message));
    }

    public async Task<ApplicationResult<IReadOnlyList<ClassroomSummaryDto>>> GetMyClassroomsAsync(
        Guid userId,
        string role,
        bool includeArchived,
        CancellationToken cancellationToken = default)
    {
        var result = await _classroomBusinessService.GetMyClassroomsAsync(userId, role, includeArchived, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
        {
            return new ApplicationResult<IReadOnlyList<ClassroomSummaryDto>>(
                result.StatusCode,
                ApiResponse<IReadOnlyList<ClassroomSummaryDto>>.Fail(
                    result.ErrorCode ?? "FETCH_FAILED",
                    result.Message ?? "Sınıflar alınamadı."));
        }

        var dtos = _mapper.Map<List<ClassroomSummaryDto>>(result.Data);
        if (!string.Equals(role, AppRoles.Teacher, StringComparison.OrdinalIgnoreCase))
        {
            foreach (var dto in dtos)
            {
                dto.JoinCode = null;
            }
        }

        return new ApplicationResult<IReadOnlyList<ClassroomSummaryDto>>(
            200,
            ApiResponse<IReadOnlyList<ClassroomSummaryDto>>.Ok(dtos));
    }

    public async Task<ApplicationResult<ClassroomDetailDto>> GetDetailAsync(
        Guid classroomId,
        Guid userId,
        string role,
        CancellationToken cancellationToken = default)
    {
        var result = await _classroomBusinessService.GetDetailAsync(classroomId, userId, role, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
        {
            return new ApplicationResult<ClassroomDetailDto>(
                result.StatusCode,
                ApiResponse<ClassroomDetailDto>.Fail(
                    result.ErrorCode ?? "CLASSROOM_NOT_FOUND",
                    result.Message ?? "Sınıf detayı alınamadı."));
        }

        var dto = _mapper.Map<ClassroomDetailDto>(result.Data);
        if (!string.Equals(role, AppRoles.Teacher, StringComparison.OrdinalIgnoreCase))
        {
            dto.JoinCode = null;
        }

        return new ApplicationResult<ClassroomDetailDto>(200, ApiResponse<ClassroomDetailDto>.Ok(dto));
    }

    public async Task<ApplicationResult<ClassroomDetailDto>> UpdateAsync(
        Guid classroomId,
        Guid teacherId,
        UpdateClassroomRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _updateValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return new ApplicationResult<ClassroomDetailDto>(
                400,
                ApiResponse<ClassroomDetailDto>.Fail(
                    "VALIDATION_ERROR",
                    "Girilen sınıf bilgilerinde doğrulama hataları bulunmaktadır.",
                    validation.ToDictionary()));
        }

        var result = await _classroomBusinessService.UpdateAsync(
            classroomId,
            teacherId,
            request.Name,
            request.Subject,
            request.GradeLevel,
            request.Description,
            request.IsSocraticAssistantEnabled,
            cancellationToken);

        if (!result.IsSuccess || result.Data is null)
        {
            return new ApplicationResult<ClassroomDetailDto>(
                result.StatusCode,
                ApiResponse<ClassroomDetailDto>.Fail(
                    result.ErrorCode ?? "UPDATE_FAILED",
                    result.Message ?? "Sınıf güncellenemedi."));
        }

        var dto = _mapper.Map<ClassroomDetailDto>(result.Data);
        return new ApplicationResult<ClassroomDetailDto>(200, ApiResponse<ClassroomDetailDto>.Ok(dto, result.Message));
    }

    public async Task<ApplicationResult<bool>> ArchiveAsync(
        Guid classroomId,
        Guid teacherId,
        CancellationToken cancellationToken = default)
    {
        var result = await _classroomBusinessService.ArchiveAsync(classroomId, teacherId, cancellationToken);
        if (!result.IsSuccess)
        {
            return new ApplicationResult<bool>(
                result.StatusCode,
                ApiResponse<bool>.Fail(result.ErrorCode ?? "ARCHIVE_FAILED", result.Message ?? "Sınıf arşivlenemedi."));
        }

        return new ApplicationResult<bool>(200, ApiResponse<bool>.Ok(true, result.Message));
    }

    public async Task<ApplicationResult<RegenerateJoinCodeResponseDto>> RegenerateJoinCodeAsync(
        Guid classroomId,
        Guid teacherId,
        CancellationToken cancellationToken = default)
    {
        var result = await _classroomBusinessService.RegenerateJoinCodeAsync(classroomId, teacherId, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
        {
            return new ApplicationResult<RegenerateJoinCodeResponseDto>(
                result.StatusCode,
                ApiResponse<RegenerateJoinCodeResponseDto>.Fail(
                    result.ErrorCode ?? "REGENERATE_FAILED",
                    result.Message ?? "Katılım kodu yenilenemedi."));
        }

        var dto = new RegenerateJoinCodeResponseDto
        {
            ClassroomId = classroomId,
            JoinCode = result.Data
        };

        return new ApplicationResult<RegenerateJoinCodeResponseDto>(
            200,
            ApiResponse<RegenerateJoinCodeResponseDto>.Ok(dto, result.Message));
    }

    public async Task<ApplicationResult<ClassroomSummaryDto>> JoinByCodeAsync(
        Guid studentId,
        JoinClassroomRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _joinValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return new ApplicationResult<ClassroomSummaryDto>(
                400,
                ApiResponse<ClassroomSummaryDto>.Fail(
                    "VALIDATION_ERROR",
                    "Geçerli bir katılım kodu giriniz.",
                    validation.ToDictionary()));
        }

        var result = await _classroomBusinessService.JoinByCodeAsync(studentId, request.JoinCode, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
        {
            return new ApplicationResult<ClassroomSummaryDto>(
                result.StatusCode,
                ApiResponse<ClassroomSummaryDto>.Fail(
                    result.ErrorCode ?? "JOIN_FAILED",
                    result.Message ?? "Sınıfa katılım sağlanamadı."));
        }

        var dto = _mapper.Map<ClassroomSummaryDto>(result.Data);
        dto.JoinCode = null;
        return new ApplicationResult<ClassroomSummaryDto>(200, ApiResponse<ClassroomSummaryDto>.Ok(dto, result.Message));
    }

    public async Task<ApplicationResult<IReadOnlyList<ClassroomStudentDto>>> GetStudentsAsync(
        Guid classroomId,
        Guid teacherId,
        CancellationToken cancellationToken = default)
    {
        var result = await _classroomBusinessService.GetStudentsAsync(classroomId, teacherId, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
        {
            return new ApplicationResult<IReadOnlyList<ClassroomStudentDto>>(
                result.StatusCode,
                ApiResponse<IReadOnlyList<ClassroomStudentDto>>.Fail(
                    result.ErrorCode ?? "FETCH_STUDENTS_FAILED",
                    result.Message ?? "Öğrenci listesi alınamadı."));
        }

        var dtos = _mapper.Map<List<ClassroomStudentDto>>(result.Data);
        return new ApplicationResult<IReadOnlyList<ClassroomStudentDto>>(
            200,
            ApiResponse<IReadOnlyList<ClassroomStudentDto>>.Ok(dtos));
    }

    public async Task<ApplicationResult<bool>> RemoveStudentAsync(
        Guid classroomId,
        Guid studentId,
        Guid teacherId,
        CancellationToken cancellationToken = default)
    {
        var result = await _classroomBusinessService.RemoveStudentAsync(classroomId, studentId, teacherId, cancellationToken);
        if (!result.IsSuccess)
        {
            return new ApplicationResult<bool>(
                result.StatusCode,
                ApiResponse<bool>.Fail(
                    result.ErrorCode ?? "REMOVE_STUDENT_FAILED",
                    result.Message ?? "Öğrenci sınıftan çıkarılamadı."));
        }

        return new ApplicationResult<bool>(200, ApiResponse<bool>.Ok(true, result.Message));
    }
}
