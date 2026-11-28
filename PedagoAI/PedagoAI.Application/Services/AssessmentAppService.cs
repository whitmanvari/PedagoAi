using System.Text.Json;
using FluentValidation;
using PedagoAI.Application.Common;
using PedagoAI.Application.DTOs.Assessment;
using PedagoAI.Application.DTOs.TeachingStudio;
using PedagoAI.Business.AI;
using PedagoAI.Business.Services.Assessment;
using PedagoAI.Entities.Assessment;
using PedagoAI.Entities.Common;
using PedagoAI.Entities.Enums;

namespace PedagoAI.Application.Services;

public interface IAssessmentAppService
{
    Task<ApplicationResult<QuizDto>> GenerateQuizAsync(Guid teacherId, GenerateQuizRequestDto request, CancellationToken cancellationToken = default);
    Task<ApplicationResult<IReadOnlyList<QuizDto>>> GetTeacherQuizzesAsync(Guid teacherId, string? status, CancellationToken cancellationToken = default);
    Task<ApplicationResult<IReadOnlyList<QuizDto>>> GetPublishedQuizzesByClassroomAsync(Guid classroomId, Guid userId, string role, CancellationToken cancellationToken = default);
    Task<ApplicationResult<QuizDto>> GetQuizDetailAsync(Guid quizId, Guid userId, string role, CancellationToken cancellationToken = default);
    Task<ApplicationResult<QuizDto>> CreateQuizAsync(Guid teacherId, CreateQuizRequestDto request, CancellationToken cancellationToken = default);
    Task<ApplicationResult<QuizDto>> UpdateQuizAsync(Guid quizId, Guid teacherId, UpdateQuizRequestDto request, CancellationToken cancellationToken = default);
    Task<ApplicationResult<bool>> DeleteQuizAsync(Guid quizId, Guid teacherId, CancellationToken cancellationToken = default);
    Task<ApplicationResult<QuizDto>> ApproveQuizAsync(Guid quizId, Guid teacherId, CancellationToken cancellationToken = default);
    Task<ApplicationResult<QuizDto>> PublishQuizAsync(Guid quizId, Guid teacherId, PublishContentRequestDto request, CancellationToken cancellationToken = default);

    Task<ApplicationResult<QuizSubmissionDto>> SubmitQuizAsync(Guid quizId, Guid studentId, SubmitQuizRequestDto request, CancellationToken cancellationToken = default);
    Task<ApplicationResult<QuizSubmissionDto>> GetMySubmissionAsync(Guid quizId, Guid studentId, CancellationToken cancellationToken = default);
    Task<ApplicationResult<IReadOnlyList<QuizSubmissionDto>>> GetQuizSubmissionsAsync(Guid quizId, Guid teacherId, CancellationToken cancellationToken = default);
    Task<ApplicationResult<QuizSubmissionDto>> GetSubmissionDetailAsync(Guid submissionId, Guid userId, string role, CancellationToken cancellationToken = default);
    Task<ApplicationResult<QuizSubmissionDto>> ReviewSubmissionAsync(Guid submissionId, Guid teacherId, ReviewSubmissionRequestDto request, CancellationToken cancellationToken = default);

    Task<ApplicationResult<MisconceptionAnalysisDto>> AnalyzeMisconceptionsAsync(Guid teacherId, MisconceptionAnalysisRequestDto request, CancellationToken cancellationToken = default);
    Task<ApplicationResult<MisconceptionAnalysisDto>> ApproveMisconceptionAnalysisAsync(Guid analysisId, Guid teacherId, CancellationToken cancellationToken = default);
}

public class AssessmentAppService : IAssessmentAppService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    private readonly IAssessmentBusinessService _businessService;
    private readonly IValidator<GenerateQuizRequestDto> _genQuizValidator;
    private readonly IValidator<CreateQuizRequestDto> _createQuizValidator;
    private readonly IValidator<UpdateQuizRequestDto> _updateQuizValidator;
    private readonly IValidator<PublishContentRequestDto> _publishValidator;
    private readonly IValidator<SubmitQuizRequestDto> _submitValidator;
    private readonly IValidator<ReviewSubmissionRequestDto> _reviewValidator;
    private readonly IValidator<MisconceptionAnalysisRequestDto> _misconceptionValidator;

    public AssessmentAppService(
        IAssessmentBusinessService businessService,
        IValidator<GenerateQuizRequestDto> genQuizValidator,
        IValidator<CreateQuizRequestDto> createQuizValidator,
        IValidator<UpdateQuizRequestDto> updateQuizValidator,
        IValidator<PublishContentRequestDto> publishValidator,
        IValidator<SubmitQuizRequestDto> submitValidator,
        IValidator<ReviewSubmissionRequestDto> reviewValidator,
        IValidator<MisconceptionAnalysisRequestDto> misconceptionValidator)
    {
        _businessService = businessService;
        _genQuizValidator = genQuizValidator;
        _createQuizValidator = createQuizValidator;
        _updateQuizValidator = updateQuizValidator;
        _publishValidator = publishValidator;
        _submitValidator = submitValidator;
        _reviewValidator = reviewValidator;
        _misconceptionValidator = misconceptionValidator;
    }

    public async Task<ApplicationResult<QuizDto>> GenerateQuizAsync(
        Guid teacherId,
        GenerateQuizRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _genQuizValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return ValidationError<QuizDto>(validation.ToDictionary());

        var input = new QuizPromptInput(
            request.Subject,
            request.GradeLevel,
            request.Topic,
            request.QuestionCount,
            Enum.Parse<DifficultyLevel>(request.Difficulty, true),
            request.QuestionTypes.Select(t => Enum.Parse<QuestionType>(t, true)).Distinct().ToList(),
            request.BloomLevels.Select(b => Enum.Parse<BloomLevel>(b, true)).Distinct().ToList(),
            request.AdditionalInstructions);

        var result = await _businessService.GenerateQuizAsync(teacherId, request.LessonPlanId, input, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
            return Failure<QuizDto>(result.StatusCode, result.ErrorCode, result.Message);

        var dto = MapQuiz(result.Data.Quiz, includeAnswerKey: true, currentStudentId: null);
        dto.IsFallback = result.Data.IsFallback;
        dto.ModelName = result.Data.ModelName;
        return new ApplicationResult<QuizDto>(result.StatusCode, ApiResponse<QuizDto>.Ok(dto, result.Message));
    }

    public async Task<ApplicationResult<IReadOnlyList<QuizDto>>> GetTeacherQuizzesAsync(
        Guid teacherId,
        string? status,
        CancellationToken cancellationToken = default)
    {
        ContentStatus? parsedStatus = Enum.TryParse<ContentStatus>(status, true, out var s) ? s : null;
        var result = await _businessService.GetTeacherQuizzesAsync(teacherId, parsedStatus, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
            return Failure<IReadOnlyList<QuizDto>>(result.StatusCode, result.ErrorCode, result.Message);

        var dtos = result.Data.Select(q => MapQuiz(q, includeAnswerKey: true, currentStudentId: null)).ToList();
        return new ApplicationResult<IReadOnlyList<QuizDto>>(200, ApiResponse<IReadOnlyList<QuizDto>>.Ok(dtos));
    }

    public async Task<ApplicationResult<IReadOnlyList<QuizDto>>> GetPublishedQuizzesByClassroomAsync(
        Guid classroomId,
        Guid userId,
        string role,
        CancellationToken cancellationToken = default)
    {
        var result = await _businessService.GetPublishedQuizzesByClassroomAsync(classroomId, userId, role, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
            return Failure<IReadOnlyList<QuizDto>>(result.StatusCode, result.ErrorCode, result.Message);

        var isTeacher = string.Equals(role, AppRoles.Teacher, StringComparison.OrdinalIgnoreCase);
        var dtos = result.Data
            .Select(q => MapQuiz(q, includeAnswerKey: isTeacher, currentStudentId: isTeacher ? null : userId))
            .ToList();

        return new ApplicationResult<IReadOnlyList<QuizDto>>(200, ApiResponse<IReadOnlyList<QuizDto>>.Ok(dtos));
    }

    public async Task<ApplicationResult<QuizDto>> GetQuizDetailAsync(
        Guid quizId,
        Guid userId,
        string role,
        CancellationToken cancellationToken = default)
    {
        var result = await _businessService.GetQuizDetailAsync(quizId, userId, role, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
            return Failure<QuizDto>(result.StatusCode, result.ErrorCode, result.Message);

        var isTeacher = string.Equals(role, AppRoles.Teacher, StringComparison.OrdinalIgnoreCase);
        var dto = MapQuiz(result.Data, includeAnswerKey: isTeacher, currentStudentId: isTeacher ? null : userId);
        return new ApplicationResult<QuizDto>(200, ApiResponse<QuizDto>.Ok(dto));
    }

    public async Task<ApplicationResult<QuizDto>> CreateQuizAsync(
        Guid teacherId,
        CreateQuizRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _createQuizValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return ValidationError<QuizDto>(validation.ToDictionary());

        var result = await _businessService.CreateQuizAsync(
            teacherId,
            request.LessonPlanId,
            request.Title,
            request.Subject,
            request.GradeLevel,
            request.Topic,
            request.Instructions,
            MapQuestionDrafts(request.Questions),
            cancellationToken);

        if (!result.IsSuccess || result.Data is null)
            return Failure<QuizDto>(result.StatusCode, result.ErrorCode, result.Message);

        return new ApplicationResult<QuizDto>(
            result.StatusCode,
            ApiResponse<QuizDto>.Ok(MapQuiz(result.Data, includeAnswerKey: true, currentStudentId: null), result.Message));
    }

    public async Task<ApplicationResult<QuizDto>> UpdateQuizAsync(
        Guid quizId,
        Guid teacherId,
        UpdateQuizRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _updateQuizValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return ValidationError<QuizDto>(validation.ToDictionary());

        var result = await _businessService.UpdateQuizAsync(
            quizId,
            teacherId,
            request.Title,
            request.Instructions,
            MapQuestionDrafts(request.Questions),
            cancellationToken);

        if (!result.IsSuccess || result.Data is null)
            return Failure<QuizDto>(result.StatusCode, result.ErrorCode, result.Message);

        return new ApplicationResult<QuizDto>(
            200,
            ApiResponse<QuizDto>.Ok(MapQuiz(result.Data, includeAnswerKey: true, currentStudentId: null), result.Message));
    }

    public async Task<ApplicationResult<bool>> DeleteQuizAsync(Guid quizId, Guid teacherId, CancellationToken cancellationToken = default)
    {
        var result = await _businessService.DeleteQuizAsync(quizId, teacherId, cancellationToken);
        if (!result.IsSuccess)
            return Failure<bool>(result.StatusCode, result.ErrorCode, result.Message);

        return new ApplicationResult<bool>(200, ApiResponse<bool>.Ok(true, result.Message));
    }

    public async Task<ApplicationResult<QuizDto>> ApproveQuizAsync(Guid quizId, Guid teacherId, CancellationToken cancellationToken = default)
    {
        var result = await _businessService.ApproveQuizAsync(quizId, teacherId, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
            return Failure<QuizDto>(result.StatusCode, result.ErrorCode, result.Message);

        return new ApplicationResult<QuizDto>(
            200,
            ApiResponse<QuizDto>.Ok(MapQuiz(result.Data, includeAnswerKey: true, currentStudentId: null), result.Message));
    }

    public async Task<ApplicationResult<QuizDto>> PublishQuizAsync(
        Guid quizId,
        Guid teacherId,
        PublishContentRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _publishValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return ValidationError<QuizDto>(validation.ToDictionary());

        var result = await _businessService.PublishQuizAsync(quizId, request.ClassroomId, teacherId, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
            return Failure<QuizDto>(result.StatusCode, result.ErrorCode, result.Message);

        return new ApplicationResult<QuizDto>(
            200,
            ApiResponse<QuizDto>.Ok(MapQuiz(result.Data, includeAnswerKey: true, currentStudentId: null), result.Message));
    }

    public async Task<ApplicationResult<QuizSubmissionDto>> SubmitQuizAsync(
        Guid quizId,
        Guid studentId,
        SubmitQuizRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _submitValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return ValidationError<QuizSubmissionDto>(validation.ToDictionary());

        var inputs = request.Answers.Select(a => new StudentAnswerSubmitInput(a.QuestionId, a.AnswerText)).ToList();
        var result = await _businessService.SubmitQuizAsync(quizId, studentId, inputs, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
            return Failure<QuizSubmissionDto>(result.StatusCode, result.ErrorCode, result.Message);

        return new ApplicationResult<QuizSubmissionDto>(
            result.StatusCode,
            ApiResponse<QuizSubmissionDto>.Ok(MapSubmission(result.Data, isTeacherView: false), result.Message));
    }

    public async Task<ApplicationResult<QuizSubmissionDto>> GetMySubmissionAsync(
        Guid quizId,
        Guid studentId,
        CancellationToken cancellationToken = default)
    {
        var result = await _businessService.GetMySubmissionAsync(quizId, studentId, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
            return Failure<QuizSubmissionDto>(result.StatusCode, result.ErrorCode, result.Message);

        return new ApplicationResult<QuizSubmissionDto>(
            200,
            ApiResponse<QuizSubmissionDto>.Ok(MapSubmission(result.Data, isTeacherView: false)));
    }

    public async Task<ApplicationResult<IReadOnlyList<QuizSubmissionDto>>> GetQuizSubmissionsAsync(
        Guid quizId,
        Guid teacherId,
        CancellationToken cancellationToken = default)
    {
        var result = await _businessService.GetQuizSubmissionsAsync(quizId, teacherId, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
            return Failure<IReadOnlyList<QuizSubmissionDto>>(result.StatusCode, result.ErrorCode, result.Message);

        var dtos = result.Data.Select(s => MapSubmission(s, isTeacherView: true)).ToList();
        return new ApplicationResult<IReadOnlyList<QuizSubmissionDto>>(200, ApiResponse<IReadOnlyList<QuizSubmissionDto>>.Ok(dtos));
    }

    public async Task<ApplicationResult<QuizSubmissionDto>> GetSubmissionDetailAsync(
        Guid submissionId,
        Guid userId,
        string role,
        CancellationToken cancellationToken = default)
    {
        var result = await _businessService.GetSubmissionDetailAsync(submissionId, userId, role, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
            return Failure<QuizSubmissionDto>(result.StatusCode, result.ErrorCode, result.Message);

        var isTeacher = string.Equals(role, AppRoles.Teacher, StringComparison.OrdinalIgnoreCase);
        return new ApplicationResult<QuizSubmissionDto>(200, ApiResponse<QuizSubmissionDto>.Ok(MapSubmission(result.Data, isTeacher)));
    }

    public async Task<ApplicationResult<QuizSubmissionDto>> ReviewSubmissionAsync(
        Guid submissionId,
        Guid teacherId,
        ReviewSubmissionRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _reviewValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return ValidationError<QuizSubmissionDto>(validation.ToDictionary());

        var reviews = request.AnswerReviews
            .Select(r => new AnswerReviewInput(r.StudentAnswerId, r.TeacherFinalPoints, r.TeacherFeedback))
            .ToList();

        var result = await _businessService.ReviewSubmissionAsync(
            submissionId,
            teacherId,
            reviews,
            request.OverallTeacherFeedback,
            cancellationToken);

        if (!result.IsSuccess || result.Data is null)
            return Failure<QuizSubmissionDto>(result.StatusCode, result.ErrorCode, result.Message);

        return new ApplicationResult<QuizSubmissionDto>(
            200,
            ApiResponse<QuizSubmissionDto>.Ok(MapSubmission(result.Data, isTeacherView: true), result.Message));
    }

    public async Task<ApplicationResult<MisconceptionAnalysisDto>> AnalyzeMisconceptionsAsync(
        Guid teacherId,
        MisconceptionAnalysisRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _misconceptionValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return ValidationError<MisconceptionAnalysisDto>(validation.ToDictionary());

        var result = await _businessService.AnalyzeMisconceptionsAsync(request.SubmissionId, teacherId, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
            return Failure<MisconceptionAnalysisDto>(result.StatusCode, result.ErrorCode, result.Message);

        return new ApplicationResult<MisconceptionAnalysisDto>(
            result.StatusCode,
            ApiResponse<MisconceptionAnalysisDto>.Ok(MapMisconception(result.Data), result.Message));
    }

    public async Task<ApplicationResult<MisconceptionAnalysisDto>> ApproveMisconceptionAnalysisAsync(
        Guid analysisId,
        Guid teacherId,
        CancellationToken cancellationToken = default)
    {
        var result = await _businessService.ApproveMisconceptionAnalysisAsync(analysisId, teacherId, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
            return Failure<MisconceptionAnalysisDto>(result.StatusCode, result.ErrorCode, result.Message);

        return new ApplicationResult<MisconceptionAnalysisDto>(
            200,
            ApiResponse<MisconceptionAnalysisDto>.Ok(MapMisconception(result.Data), result.Message));
    }

    private static List<QuestionDraftInput> MapQuestionDrafts(List<QuestionDraftDto> drafts)
    {
        return drafts.Select(d => new QuestionDraftInput(
            d.QuestionText,
            Enum.Parse<QuestionType>(d.QuestionType, true),
            Enum.Parse<DifficultyLevel>(d.Difficulty, true),
            Enum.Parse<BloomLevel>(d.BloomLevel, true),
            d.Options,
            d.CorrectAnswer,
            d.Points,
            d.Explanation)).ToList();
    }

    private static QuizDto MapQuiz(Quiz entity, bool includeAnswerKey, Guid? currentStudentId)
    {
        var studentSub = currentStudentId.HasValue
            ? entity.Submissions.FirstOrDefault(s => s.StudentId == currentStudentId.Value)
            : null;

        return new QuizDto
        {
            Id = entity.Id,
            ClassroomId = entity.ClassroomId,
            ClassroomName = entity.Classroom?.Name,
            LessonPlanId = entity.LessonPlanId,
            LessonPlanTitle = entity.LessonPlan?.Title,
            Title = entity.Title,
            Subject = entity.Subject,
            GradeLevel = entity.GradeLevel,
            Topic = entity.Topic,
            Instructions = entity.Instructions,
            TotalPoints = entity.TotalPoints,
            Status = entity.Status.ToString(),
            IsAiGenerated = entity.IsAiGenerated,
            BloomSummary = DeserializeSafe<BloomSummary>(entity.BloomSummaryJson),
            QuestionCount = entity.Questions.Count,
            SubmissionCount = includeAnswerKey ? entity.Submissions.Count : 0,
            HasCurrentStudentSubmitted = studentSub is not null,
            CurrentStudentScore = studentSub is not null ? (studentSub.FinalScore ?? studentSub.AutoScore) : null,
            CurrentStudentSubmissionStatus = studentSub?.Status.ToString(),
            ApprovedAt = entity.ApprovedAt,
            PublishedAt = entity.PublishedAt,
            CreatedAt = entity.CreatedAt,
            Questions = entity.Questions.OrderBy(q => q.OrderIndex).Select(q => new QuestionDto
            {
                Id = q.Id,
                OrderIndex = q.OrderIndex,
                QuestionText = q.QuestionText,
                QuestionType = q.QuestionType.ToString(),
                Difficulty = q.Difficulty.ToString(),
                BloomLevel = q.BloomLevel.ToString(),
                Options = string.IsNullOrWhiteSpace(q.OptionsJson)
                    ? new List<string>()
                    : DeserializeSafe<List<string>>(q.OptionsJson),
                CorrectAnswer = includeAnswerKey ? q.CorrectAnswer : null,
                Points = q.Points,
                Explanation = includeAnswerKey ? q.Explanation : null
            }).ToList()
        };
    }

    private static QuizSubmissionDto MapSubmission(QuizSubmission entity, bool isTeacherView)
    {
        var visibleAnalysis = isTeacherView
            ? entity.MisconceptionAnalyses.OrderByDescending(m => m.AnalyzedAt).FirstOrDefault()
            : entity.MisconceptionAnalyses.Where(m => m.IsTeacherApproved).OrderByDescending(m => m.AnalyzedAt).FirstOrDefault();

        return new QuizSubmissionDto
        {
            Id = entity.Id,
            QuizId = entity.QuizId,
            QuizTitle = entity.Quiz?.Title ?? string.Empty,
            ClassroomId = entity.ClassroomId,
            StudentId = entity.StudentId,
            StudentName = entity.Student is not null
                ? $"{entity.Student.FirstName} {entity.Student.LastName}".Trim()
                : string.Empty,
            StudentEmail = entity.Student?.Email ?? string.Empty,
            SubmittedAt = entity.SubmittedAt,
            AutoScore = entity.AutoScore,
            FinalScore = entity.FinalScore,
            MaxScore = entity.MaxScore,
            Status = entity.Status.ToString(),
            TeacherFeedback = entity.TeacherFeedback,
            ApprovedAt = entity.ApprovedAt,
            Answers = entity.Answers
                .Where(a => a.Question is not null)
                .OrderBy(a => a.Question!.OrderIndex)
                .Select(a => new StudentAnswerResultDto
                {
                    Id = a.Id,
                    QuestionId = a.QuestionId,
                    OrderIndex = a.Question!.OrderIndex,
                    QuestionText = a.Question.QuestionText,
                    QuestionType = a.Question.QuestionType.ToString(),
                    BloomLevel = a.Question.BloomLevel.ToString(),
                    Difficulty = a.Question.Difficulty.ToString(),
                    Options = string.IsNullOrWhiteSpace(a.Question.OptionsJson)
                        ? new List<string>()
                        : DeserializeSafe<List<string>>(a.Question.OptionsJson),
                    CorrectAnswer = a.Question.CorrectAnswer,
                    Explanation = a.Question.Explanation,
                    MaxPoints = a.Question.Points,
                    StudentAnswer = a.AnswerText,
                    IsCorrect = a.IsCorrect,
                    AwardedPoints = a.AwardedPoints,
                    TeacherFinalPoints = a.TeacherFinalPoints,
                    TeacherFeedback = a.TeacherFeedback
                }).ToList(),
            LatestMisconceptionAnalysis = visibleAnalysis is not null ? MapMisconception(visibleAnalysis) : null
        };
    }

    private static MisconceptionAnalysisDto MapMisconception(MisconceptionAnalysis entity)
    {
        return new MisconceptionAnalysisDto
        {
            Id = entity.Id,
            QuizSubmissionId = entity.QuizSubmissionId,
            IsTeacherApproved = entity.IsTeacherApproved,
            IsFallback = entity.IsFallback,
            ModelName = entity.ModelName,
            AnalyzedAt = entity.AnalyzedAt,
            Analysis = DeserializeSafe<MisconceptionAnalysisAiPayload>(entity.AnalysisJson)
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

    private static ApplicationResult<T> ValidationError<T>(IDictionary<string, string[]> errors) =>
        new(400, ApiResponse<T>.Fail("VALIDATION_ERROR", "Girilen bilgilerde doğrulama hataları bulunmaktadır.", errors));

    private static ApplicationResult<T> Failure<T>(int statusCode, string? errorCode, string? message) =>
        new(statusCode, ApiResponse<T>.Fail(errorCode ?? "REQUEST_FAILED", message ?? "İşlem tamamlanamadı."));
}
