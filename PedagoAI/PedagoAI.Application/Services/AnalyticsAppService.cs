using System.Text.Json;
using FluentValidation;
using PedagoAI.Application.Common;
using PedagoAI.Application.DTOs.Analytics;
using PedagoAI.Business.AI;
using PedagoAI.Business.Services.Analytics;
using PedagoAI.Entities.Analytics;
using PedagoAI.Entities.Common;
using PedagoAI.Entities.Enums;

namespace PedagoAI.Application.Services;

public interface IAnalyticsAppService
{
    Task<ApplicationResult<ExitTicketDto>> CreateExitTicketAsync(Guid teacherId, CreateExitTicketRequestDto request, CancellationToken cancellationToken = default);
    Task<ApplicationResult<ExitTicketDto>> PublishExitTicketAsync(Guid exitTicketId, Guid teacherId, CancellationToken cancellationToken = default);
    Task<ApplicationResult<ExitTicketDto>> CloseExitTicketAsync(Guid exitTicketId, Guid teacherId, CancellationToken cancellationToken = default);
    Task<ApplicationResult<IReadOnlyList<ExitTicketDto>>> GetClassroomExitTicketsAsync(Guid classroomId, Guid userId, string role, CancellationToken cancellationToken = default);
    Task<ApplicationResult<ExitTicketDto>> GetExitTicketDetailAsync(Guid exitTicketId, Guid userId, string role, CancellationToken cancellationToken = default);
    Task<ApplicationResult<ExitTicketStudentResponseDto>> SubmitExitTicketResponseAsync(Guid exitTicketId, Guid studentId, SubmitExitTicketRequestDto request, CancellationToken cancellationToken = default);

    Task<ApplicationResult<ClassroomAnalyticsDashboardDto>> GetClassroomDashboardAsync(Guid classroomId, Guid teacherId, CancellationToken cancellationToken = default);
    Task<ApplicationResult<StudentProgressDto>> GetStudentProgressForTeacherAsync(Guid classroomId, Guid studentId, Guid teacherId, CancellationToken cancellationToken = default);
    Task<ApplicationResult<StudentProgressDto>> GetMyProgressAsync(Guid studentId, CancellationToken cancellationToken = default);

    Task<ApplicationResult<PedagogicalRecommendationDto>> GeneratePedagogicalRecommendationsAsync(Guid classroomId, Guid teacherId, CancellationToken cancellationToken = default);
    Task<ApplicationResult<IReadOnlyList<PedagogicalRecommendationDto>>> GetClassroomRecommendationsAsync(Guid classroomId, Guid teacherId, CancellationToken cancellationToken = default);
    Task<ApplicationResult<PedagogicalRecommendationDto>> UpdateRecommendationStatusAsync(Guid recommendationId, Guid teacherId, UpdateRecommendationStatusRequestDto request, CancellationToken cancellationToken = default);
}

public class AnalyticsAppService : IAnalyticsAppService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    private readonly IAnalyticsBusinessService _businessService;
    private readonly IValidator<CreateExitTicketRequestDto> _createTicketValidator;
    private readonly IValidator<SubmitExitTicketRequestDto> _submitTicketValidator;
    private readonly IValidator<UpdateRecommendationStatusRequestDto> _updateStatusValidator;

    public AnalyticsAppService(
        IAnalyticsBusinessService businessService,
        IValidator<CreateExitTicketRequestDto> createTicketValidator,
        IValidator<SubmitExitTicketRequestDto> submitTicketValidator,
        IValidator<UpdateRecommendationStatusRequestDto> updateStatusValidator)
    {
        _businessService = businessService;
        _createTicketValidator = createTicketValidator;
        _submitTicketValidator = submitTicketValidator;
        _updateStatusValidator = updateStatusValidator;
    }

    public async Task<ApplicationResult<ExitTicketDto>> CreateExitTicketAsync(
        Guid teacherId,
        CreateExitTicketRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _createTicketValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return ValidationError<ExitTicketDto>(validation.ToDictionary());

        var result = await _businessService.CreateExitTicketAsync(
            teacherId,
            request.ClassroomId,
            request.LessonPlanId,
            request.Title,
            request.Prompts,
            cancellationToken);

        if (!result.IsSuccess || result.Data is null)
            return Failure<ExitTicketDto>(result.StatusCode, result.ErrorCode, result.Message);

        return new ApplicationResult<ExitTicketDto>(
            result.StatusCode,
            ApiResponse<ExitTicketDto>.Ok(MapExitTicket(result.Data, isTeacher: true, currentStudentId: null), result.Message));
    }

    public async Task<ApplicationResult<ExitTicketDto>> PublishExitTicketAsync(
        Guid exitTicketId,
        Guid teacherId,
        CancellationToken cancellationToken = default)
    {
        var result = await _businessService.PublishExitTicketAsync(exitTicketId, teacherId, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
            return Failure<ExitTicketDto>(result.StatusCode, result.ErrorCode, result.Message);

        return new ApplicationResult<ExitTicketDto>(
            result.StatusCode,
            ApiResponse<ExitTicketDto>.Ok(MapExitTicket(result.Data, isTeacher: true, currentStudentId: null), result.Message));
    }

    public async Task<ApplicationResult<ExitTicketDto>> CloseExitTicketAsync(
        Guid exitTicketId,
        Guid teacherId,
        CancellationToken cancellationToken = default)
    {
        var result = await _businessService.CloseExitTicketAsync(exitTicketId, teacherId, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
            return Failure<ExitTicketDto>(result.StatusCode, result.ErrorCode, result.Message);

        return new ApplicationResult<ExitTicketDto>(
            result.StatusCode,
            ApiResponse<ExitTicketDto>.Ok(MapExitTicket(result.Data, isTeacher: true, currentStudentId: null), result.Message));
    }

    public async Task<ApplicationResult<IReadOnlyList<ExitTicketDto>>> GetClassroomExitTicketsAsync(
        Guid classroomId,
        Guid userId,
        string role,
        CancellationToken cancellationToken = default)
    {
        var result = await _businessService.GetClassroomExitTicketsAsync(classroomId, userId, role, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
            return Failure<IReadOnlyList<ExitTicketDto>>(result.StatusCode, result.ErrorCode, result.Message);

        var isTeacher = role == AppRoles.Teacher;
        var dtos = result.Data
            .Select(t => MapExitTicket(t, isTeacher, isTeacher ? null : userId))
            .ToList();

        return new ApplicationResult<IReadOnlyList<ExitTicketDto>>(200, ApiResponse<IReadOnlyList<ExitTicketDto>>.Ok(dtos));
    }

    public async Task<ApplicationResult<ExitTicketDto>> GetExitTicketDetailAsync(
        Guid exitTicketId,
        Guid userId,
        string role,
        CancellationToken cancellationToken = default)
    {
        var result = await _businessService.GetExitTicketDetailAsync(exitTicketId, userId, role, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
            return Failure<ExitTicketDto>(result.StatusCode, result.ErrorCode, result.Message);

        var isTeacher = role == AppRoles.Teacher;
        return new ApplicationResult<ExitTicketDto>(
            200,
            ApiResponse<ExitTicketDto>.Ok(MapExitTicket(result.Data, isTeacher, isTeacher ? null : userId)));
    }

    public async Task<ApplicationResult<ExitTicketStudentResponseDto>> SubmitExitTicketResponseAsync(
        Guid exitTicketId,
        Guid studentId,
        SubmitExitTicketRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _submitTicketValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return ValidationError<ExitTicketStudentResponseDto>(validation.ToDictionary());

        var inputs = request.Responses
            .Select(r => new ExitTicketAnswerItemInput(r.PromptIndex, r.AnswerText))
            .ToList();

        var result = await _businessService.SubmitExitTicketResponseAsync(
            exitTicketId,
            studentId,
            inputs,
            request.ConfidenceRating,
            cancellationToken);

        if (!result.IsSuccess || result.Data is null)
            return Failure<ExitTicketStudentResponseDto>(result.StatusCode, result.ErrorCode, result.Message);

        return new ApplicationResult<ExitTicketStudentResponseDto>(
            result.StatusCode,
            ApiResponse<ExitTicketStudentResponseDto>.Ok(MapExitTicketResponse(result.Data), result.Message));
    }

    public async Task<ApplicationResult<ClassroomAnalyticsDashboardDto>> GetClassroomDashboardAsync(
        Guid classroomId,
        Guid teacherId,
        CancellationToken cancellationToken = default)
    {
        var result = await _businessService.GetClassroomDashboardAsync(classroomId, teacherId, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
            return Failure<ClassroomAnalyticsDashboardDto>(result.StatusCode, result.ErrorCode, result.Message);

        return new ApplicationResult<ClassroomAnalyticsDashboardDto>(
            200,
            ApiResponse<ClassroomAnalyticsDashboardDto>.Ok(MapDashboard(result.Data)));
    }

    public async Task<ApplicationResult<StudentProgressDto>> GetStudentProgressForTeacherAsync(
        Guid classroomId,
        Guid studentId,
        Guid teacherId,
        CancellationToken cancellationToken = default)
    {
        var result = await _businessService.GetStudentProgressForTeacherAsync(classroomId, studentId, teacherId, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
            return Failure<StudentProgressDto>(result.StatusCode, result.ErrorCode, result.Message);

        return new ApplicationResult<StudentProgressDto>(
            200,
            ApiResponse<StudentProgressDto>.Ok(MapStudentProgress(result.Data)));
    }

    public async Task<ApplicationResult<StudentProgressDto>> GetMyProgressAsync(
        Guid studentId,
        CancellationToken cancellationToken = default)
    {
        var result = await _businessService.GetMyProgressAsync(studentId, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
            return Failure<StudentProgressDto>(result.StatusCode, result.ErrorCode, result.Message);

        return new ApplicationResult<StudentProgressDto>(
            200,
            ApiResponse<StudentProgressDto>.Ok(MapStudentProgress(result.Data)));
    }

    public async Task<ApplicationResult<PedagogicalRecommendationDto>> GeneratePedagogicalRecommendationsAsync(
        Guid classroomId,
        Guid teacherId,
        CancellationToken cancellationToken = default)
    {
        var result = await _businessService.GeneratePedagogicalRecommendationsAsync(classroomId, teacherId, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
            return Failure<PedagogicalRecommendationDto>(result.StatusCode, result.ErrorCode, result.Message);

        return new ApplicationResult<PedagogicalRecommendationDto>(
            result.StatusCode,
            ApiResponse<PedagogicalRecommendationDto>.Ok(MapRecommendation(result.Data), result.Message));
    }

    public async Task<ApplicationResult<IReadOnlyList<PedagogicalRecommendationDto>>> GetClassroomRecommendationsAsync(
        Guid classroomId,
        Guid teacherId,
        CancellationToken cancellationToken = default)
    {
        var result = await _businessService.GetClassroomRecommendationsAsync(classroomId, teacherId, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
            return Failure<IReadOnlyList<PedagogicalRecommendationDto>>(result.StatusCode, result.ErrorCode, result.Message);

        var dtos = result.Data.Select(MapRecommendation).ToList();
        return new ApplicationResult<IReadOnlyList<PedagogicalRecommendationDto>>(
            200,
            ApiResponse<IReadOnlyList<PedagogicalRecommendationDto>>.Ok(dtos));
    }

    public async Task<ApplicationResult<PedagogicalRecommendationDto>> UpdateRecommendationStatusAsync(
        Guid recommendationId,
        Guid teacherId,
        UpdateRecommendationStatusRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _updateStatusValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return ValidationError<PedagogicalRecommendationDto>(validation.ToDictionary());

        var parsedStatus = Enum.Parse<RecommendationStatus>(request.Status, true);
        var result = await _businessService.UpdateRecommendationStatusAsync(recommendationId, teacherId, parsedStatus, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
            return Failure<PedagogicalRecommendationDto>(result.StatusCode, result.ErrorCode, result.Message);

        return new ApplicationResult<PedagogicalRecommendationDto>(
            result.StatusCode,
            ApiResponse<PedagogicalRecommendationDto>.Ok(MapRecommendation(result.Data), result.Message));
    }

    private static ExitTicketDto MapExitTicket(ExitTicket entity, bool isTeacher, Guid? currentStudentId)
    {
        var prompts = DeserializeOrDefault(entity.PromptsJson, new List<string>());
        var allResponses = entity.Responses?.OrderByDescending(r => r.SubmittedAt).ToList() ?? new List<ExitTicketResponse>();
        var avgConfidence = allResponses.Count > 0
            ? Math.Round((decimal)allResponses.Average(r => r.ConfidenceRating), 2)
            : 0m;

        var studentOwn = currentStudentId.HasValue
            ? allResponses.FirstOrDefault(r => r.StudentId == currentStudentId.Value)
            : null;

        return new ExitTicketDto
        {
            Id = entity.Id,
            ClassroomId = entity.ClassroomId,
            ClassroomName = entity.Classroom?.Name,
            LessonPlanId = entity.LessonPlanId,
            Title = entity.Title,
            Prompts = prompts,
            Status = entity.Status.ToString(),
            CreatedAt = entity.CreatedAt,
            PublishedAt = entity.PublishedAt,
            ClosedAt = entity.ClosedAt,
            ResponseCount = allResponses.Count,
            AverageConfidence = avgConfidence,
            HasCurrentStudentResponded = studentOwn is not null,
            CurrentStudentResponse = studentOwn is not null ? MapExitTicketResponse(studentOwn) : null,
            Responses = isTeacher ? allResponses.Select(MapExitTicketResponse).ToList() : new List<ExitTicketStudentResponseDto>()
        };
    }

    private static ExitTicketStudentResponseDto MapExitTicketResponse(ExitTicketResponse entity)
    {
        var answers = DeserializeOrDefault(entity.ResponsesJson, new List<ExitTicketAnswerItemDto>());
        var studentName = entity.Student is not null
            ? $"{entity.Student.FirstName} {entity.Student.LastName}".Trim()
            : "Öğrenci";

        return new ExitTicketStudentResponseDto
        {
            Id = entity.Id,
            StudentId = entity.StudentId,
            StudentName = studentName,
            ConfidenceRating = entity.ConfidenceRating,
            SubmittedAt = entity.SubmittedAt,
            Responses = answers
        };
    }

    private static ClassroomAnalyticsDashboardDto MapDashboard(ClassroomAnalyticsDashboardModel model)
    {
        return new ClassroomAnalyticsDashboardDto
        {
            ClassroomId = model.ClassroomId,
            ClassroomName = model.ClassroomName,
            Subject = model.Subject,
            GradeLevel = model.GradeLevel,
            ActiveStudentCount = model.ActiveStudentCount,
            PublishedQuizCount = model.PublishedQuizCount,
            TotalSubmissionsCount = model.TotalSubmissionsCount,
            AverageQuizScorePercentage = model.AverageQuizScorePercentage,
            AssignmentCompletionRatePercentage = model.AssignmentCompletionRatePercentage,
            AverageExitTicketConfidence = model.AverageExitTicketConfidence,
            ScoreTrend = model.ScoreTrend.Select(t => new ScoreTrendPointDto
            {
                QuizId = t.QuizId,
                QuizTitle = t.QuizTitle,
                Topic = t.Topic,
                DateLabel = t.DateLabel,
                PublishedAt = t.PublishedAt,
                AveragePercentage = t.AveragePercentage,
                SubmissionCount = t.SubmissionCount
            }).ToList(),
            BloomPerformance = model.BloomPerformance.Select(b => new BloomPerformanceDto
            {
                BloomLevel = b.BloomLevel,
                AverageAccuracyPercentage = b.AverageAccuracyPercentage,
                QuestionCount = b.QuestionCount,
                AnsweredCount = b.AnsweredCount,
                CorrectCount = b.CorrectCount
            }).ToList(),
            TopMisconceptions = model.TopMisconceptions.Select(m => new TopMisconceptionDto
            {
                MisconceptionTitle = m.MisconceptionTitle,
                Concept = m.Concept,
                Severity = m.Severity,
                AffectedCount = m.AffectedCount
            }).ToList(),
            ExitTicketSummary = new ExitTicketSummaryDto
            {
                TotalTickets = model.ExitTicketSummary.TotalTickets,
                PublishedTickets = model.ExitTicketSummary.PublishedTickets,
                ResponseCount = model.ExitTicketSummary.ResponseCount,
                AverageConfidence = model.ExitTicketSummary.AverageConfidence,
                ConfidenceDistribution = model.ExitTicketSummary.ConfidenceDistribution
                    .Select(c => new ConfidenceBucketDto { Rating = c.Rating, Count = c.Count })
                    .ToList(),
                RecentHighlights = model.ExitTicketSummary.RecentHighlights.ToList()
            },
            StudentSummaries = model.StudentSummaries.Select(s => new ClassroomStudentSummaryDto
            {
                StudentId = s.StudentId,
                StudentDisplayName = s.StudentDisplayName,
                Email = s.Email,
                CompletedQuizzesCount = s.CompletedQuizzesCount,
                TotalPublishedQuizzesCount = s.TotalPublishedQuizzesCount,
                AverageScorePercentage = s.AverageScorePercentage,
                CompletedExitTicketsCount = s.CompletedExitTicketsCount,
                AverageExitTicketConfidence = s.AverageExitTicketConfidence
            }).ToList()
        };
    }

    private static StudentProgressDto MapStudentProgress(StudentProgressModel model)
    {
        return new StudentProgressDto
        {
            StudentId = model.StudentId,
            StudentDisplayName = model.StudentDisplayName,
            ClassroomId = model.ClassroomId,
            ClassroomName = model.ClassroomName,
            EnrolledClassroomsCount = model.EnrolledClassroomsCount,
            CompletedQuizzesCount = model.CompletedQuizzesCount,
            TotalPublishedQuizzesCount = model.TotalPublishedQuizzesCount,
            CompletedExitTicketsCount = model.CompletedExitTicketsCount,
            AverageScorePercentage = model.AverageScorePercentage,
            AverageExitTicketConfidence = model.AverageExitTicketConfidence,
            QuizHistory = model.QuizHistory.Select(q => new StudentQuizHistoryDto
            {
                QuizId = q.QuizId,
                QuizTitle = q.QuizTitle,
                Topic = q.Topic,
                ClassroomId = q.ClassroomId,
                ClassroomName = q.ClassroomName,
                SubmittedAt = q.SubmittedAt,
                Score = q.Score,
                MaxScore = q.MaxScore,
                Percentage = q.Percentage,
                Status = q.Status
            }).ToList(),
            BloomMastery = model.BloomMastery.Select(b => new BloomPerformanceDto
            {
                BloomLevel = b.BloomLevel,
                AverageAccuracyPercentage = b.AverageAccuracyPercentage,
                QuestionCount = b.QuestionCount,
                AnsweredCount = b.AnsweredCount,
                CorrectCount = b.CorrectCount
            }).ToList(),
            ExitTicketHistory = model.ExitTicketHistory.Select(e => new StudentExitTicketHistoryDto
            {
                ExitTicketId = e.ExitTicketId,
                Title = e.Title,
                ClassroomId = e.ClassroomId,
                ClassroomName = e.ClassroomName,
                SubmittedAt = e.SubmittedAt,
                ConfidenceRating = e.ConfidenceRating
            }).ToList(),
            ClassroomBreakdown = model.ClassroomBreakdown.Select(c => new StudentClassroomBreakdownDto
            {
                ClassroomId = c.ClassroomId,
                ClassroomName = c.ClassroomName,
                Subject = c.Subject,
                CompletedQuizzesCount = c.CompletedQuizzesCount,
                AverageScorePercentage = c.AverageScorePercentage,
                CompletedExitTicketsCount = c.CompletedExitTicketsCount,
                AverageExitTicketConfidence = c.AverageExitTicketConfidence
            }).ToList()
        };
    }

    private static PedagogicalRecommendationDto MapRecommendation(PedagogicalRecommendation entity)
    {
        var summary = DeserializeOrDefault(entity.SummaryMetricsJson, new RecommendationSummarySnapshotDto());
        var payload = DeserializeOrDefault(entity.RecommendationsJson, new PedagogicalRecommendationAiPayload());

        return new PedagogicalRecommendationDto
        {
            Id = entity.Id,
            ClassroomId = entity.ClassroomId,
            BasedOnPeriodStart = entity.BasedOnPeriodStart,
            BasedOnPeriodEnd = entity.BasedOnPeriodEnd,
            SummaryMetrics = summary,
            OverallAssessment = payload.OverallAssessment,
            Recommendations = payload.Recommendations.Select(r => new PedagogicalRecommendationItemDto
            {
                Priority = r.Priority,
                TargetArea = r.TargetArea,
                EvidenceFromMetrics = r.EvidenceFromMetrics,
                SuggestedAction = r.SuggestedAction,
                RecommendedInstructionalModel = r.RecommendedInstructionalModel
            }).ToList(),
            Status = entity.Status.ToString(),
            IsFallback = entity.IsFallback,
            ModelName = entity.ModelName,
            CreatedAt = entity.CreatedAt
        };
    }

    private static T DeserializeOrDefault<T>(string? json, T fallback)
    {
        if (string.IsNullOrWhiteSpace(json))
            return fallback;

        try
        {
            return JsonSerializer.Deserialize<T>(json, JsonOptions) ?? fallback;
        }
        catch (JsonException)
        {
            return fallback;
        }
    }

    private static ApplicationResult<T> ValidationError<T>(IDictionary<string, string[]> errors)
    {
        return new ApplicationResult<T>(
            400,
            ApiResponse<T>.Fail("VALIDATION_ERROR", "Girilen bilgilerde doğrulama hataları bulunuyor.", errors));
    }

    private static ApplicationResult<T> Failure<T>(int statusCode, string? errorCode, string? message)
    {
        return new ApplicationResult<T>(
            statusCode,
            ApiResponse<T>.Fail(errorCode ?? "ERROR", message ?? "İşlem başarısız."));
    }
}
