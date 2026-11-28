using FluentValidation;
using PedagoAI.Application.Common;
using PedagoAI.Application.DTOs.Socratic;
using PedagoAI.Business.Services.Socratic;
using PedagoAI.Entities.Socratic;

namespace PedagoAI.Application.Services;

public interface ISocraticAppService
{
    Task<ApplicationResult<SocraticSessionDto>> StartSessionAsync(Guid studentId, StartSocraticSessionRequestDto request, CancellationToken cancellationToken = default);
    Task<ApplicationResult<SocraticSessionDto>> SendMessageAsync(Guid sessionId, Guid studentId, SendSocraticMessageRequestDto request, CancellationToken cancellationToken = default);
    Task<ApplicationResult<IReadOnlyList<SocraticSessionDto>>> GetSessionsAsync(Guid userId, string role, Guid? classroomId, CancellationToken cancellationToken = default);
    Task<ApplicationResult<SocraticSessionDto>> GetSessionDetailAsync(Guid sessionId, Guid userId, string role, CancellationToken cancellationToken = default);
    Task<ApplicationResult<SocraticSessionDto>> CloseSessionAsync(Guid sessionId, Guid userId, string role, CancellationToken cancellationToken = default);
}

public class SocraticAppService : ISocraticAppService
{
    private readonly ISocraticBusinessService _businessService;
    private readonly IValidator<StartSocraticSessionRequestDto> _startValidator;
    private readonly IValidator<SendSocraticMessageRequestDto> _sendValidator;

    public SocraticAppService(
        ISocraticBusinessService businessService,
        IValidator<StartSocraticSessionRequestDto> startValidator,
        IValidator<SendSocraticMessageRequestDto> sendValidator)
    {
        _businessService = businessService;
        _startValidator = startValidator;
        _sendValidator = sendValidator;
    }

    public async Task<ApplicationResult<SocraticSessionDto>> StartSessionAsync(
        Guid studentId,
        StartSocraticSessionRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _startValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return new ApplicationResult<SocraticSessionDto>(
                400,
                ApiResponse<SocraticSessionDto>.Fail("VALIDATION_ERROR", "Girilen bilgilerde doğrulama hataları bulunuyor.", validation.ToDictionary()));
        }

        var result = await _businessService.StartSessionAsync(
            studentId,
            request.ClassroomId,
            request.TopicContext,
            request.InitialQuestion,
            cancellationToken);

        if (!result.IsSuccess || result.Data is null)
        {
            return new ApplicationResult<SocraticSessionDto>(
                result.StatusCode,
                ApiResponse<SocraticSessionDto>.Fail(result.ErrorCode ?? "ERROR", result.Message ?? "Oturum başlatılamadı."));
        }

        var dto = MapSession(result.Data.Session, includeMessages: true);
        dto.IsFallback = result.Data.IsFallback;
        dto.ModelName = result.Data.ModelName;

        return new ApplicationResult<SocraticSessionDto>(
            result.StatusCode,
            ApiResponse<SocraticSessionDto>.Ok(dto, result.Message));
    }

    public async Task<ApplicationResult<SocraticSessionDto>> SendMessageAsync(
        Guid sessionId,
        Guid studentId,
        SendSocraticMessageRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _sendValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
        {
            return new ApplicationResult<SocraticSessionDto>(
                400,
                ApiResponse<SocraticSessionDto>.Fail("VALIDATION_ERROR", "Mesaj doğrulanamadı.", validation.ToDictionary()));
        }

        var result = await _businessService.SendMessageAsync(sessionId, studentId, request.MessageText, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
        {
            return new ApplicationResult<SocraticSessionDto>(
                result.StatusCode,
                ApiResponse<SocraticSessionDto>.Fail(result.ErrorCode ?? "ERROR", result.Message ?? "Mesaj gönderilemedi."));
        }

        var dto = MapSession(result.Data.Session, includeMessages: true);
        dto.IsFallback = result.Data.IsFallback;
        dto.ModelName = result.Data.ModelName;

        return new ApplicationResult<SocraticSessionDto>(
            200,
            ApiResponse<SocraticSessionDto>.Ok(dto));
    }

    public async Task<ApplicationResult<IReadOnlyList<SocraticSessionDto>>> GetSessionsAsync(
        Guid userId,
        string role,
        Guid? classroomId,
        CancellationToken cancellationToken = default)
    {
        var result = await _businessService.GetSessionsAsync(userId, role, classroomId, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
        {
            return new ApplicationResult<IReadOnlyList<SocraticSessionDto>>(
                result.StatusCode,
                ApiResponse<IReadOnlyList<SocraticSessionDto>>.Fail(result.ErrorCode ?? "ERROR", result.Message ?? "Oturumlar listelenemedi."));
        }

        var dtos = result.Data.Select(s => MapSession(s, includeMessages: false)).ToList();
        return new ApplicationResult<IReadOnlyList<SocraticSessionDto>>(
            200,
            ApiResponse<IReadOnlyList<SocraticSessionDto>>.Ok(dtos));
    }

    public async Task<ApplicationResult<SocraticSessionDto>> GetSessionDetailAsync(
        Guid sessionId,
        Guid userId,
        string role,
        CancellationToken cancellationToken = default)
    {
        var result = await _businessService.GetSessionDetailAsync(sessionId, userId, role, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
        {
            return new ApplicationResult<SocraticSessionDto>(
                result.StatusCode,
                ApiResponse<SocraticSessionDto>.Fail(result.ErrorCode ?? "ERROR", result.Message ?? "Oturum bulunamadı."));
        }

        return new ApplicationResult<SocraticSessionDto>(
            200,
            ApiResponse<SocraticSessionDto>.Ok(MapSession(result.Data, includeMessages: true)));
    }

    public async Task<ApplicationResult<SocraticSessionDto>> CloseSessionAsync(
        Guid sessionId,
        Guid userId,
        string role,
        CancellationToken cancellationToken = default)
    {
        var result = await _businessService.CloseSessionAsync(sessionId, userId, role, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
        {
            return new ApplicationResult<SocraticSessionDto>(
                result.StatusCode,
                ApiResponse<SocraticSessionDto>.Fail(result.ErrorCode ?? "ERROR", result.Message ?? "Oturum kapatılamadı."));
        }

        return new ApplicationResult<SocraticSessionDto>(
            200,
            ApiResponse<SocraticSessionDto>.Ok(MapSession(result.Data, includeMessages: true), result.Message));
    }

    private static SocraticSessionDto MapSession(SocraticSession entity, bool includeMessages)
    {
        var studentName = entity.Student is not null
            ? $"{entity.Student.FirstName} {entity.Student.LastName}".Trim()
            : "Öğrenci";

        var messages = entity.Messages?.OrderBy(m => m.CreatedAt).ToList() ?? new List<SocraticMessage>();

        return new SocraticSessionDto
        {
            Id = entity.Id,
            ClassroomId = entity.ClassroomId,
            ClassroomName = entity.Classroom?.Name ?? string.Empty,
            Subject = entity.Classroom?.Subject ?? string.Empty,
            StudentId = entity.StudentId,
            StudentName = studentName,
            TopicContext = entity.TopicContext,
            StartedAt = entity.StartedAt,
            LastMessageAt = entity.LastMessageAt,
            IsClosed = entity.IsClosed,
            MessageCount = messages.Count,
            Messages = includeMessages
                ? messages.Select(m => new SocraticMessageDto
                {
                    Id = m.Id,
                    SenderRole = m.SenderRole.ToString(),
                    MessageText = m.MessageText,
                    GuidingQuestion = m.GuidingQuestion,
                    HintLevel = m.HintLevel,
                    OffTopicDetected = m.OffTopicDetected,
                    CreatedAt = m.CreatedAt
                }).ToList()
                : new List<SocraticMessageDto>()
        };
    }
}
