using System.Globalization;
using System.Text.Json;
using PedagoAI.Business.AI;
using PedagoAI.Business.Common;
using PedagoAI.Business.Privacy;
using PedagoAI.DataAccess.Repositories;
using PedagoAI.DataAccess.UnitOfWork;
using PedagoAI.Entities.Analytics;
using PedagoAI.Entities.Assessment;
using PedagoAI.Entities.Classrooms;
using PedagoAI.Entities.Common;
using PedagoAI.Entities.Enums;

namespace PedagoAI.Business.Services.Analytics;

public class AnalyticsBusinessService : IAnalyticsBusinessService
{
    private static readonly BloomLevel[] OrderedBloomLevels =
    [
        BloomLevel.Remember,
        BloomLevel.Understand,
        BloomLevel.Apply,
        BloomLevel.Analyze,
        BloomLevel.Evaluate,
        BloomLevel.Create
    ];

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    private readonly IAnalyticsRepository _analyticsRepository;
    private readonly IClassroomRepository _classroomRepository;
    private readonly ITeachingStudioRepository _studioRepository;
    private readonly IAIService _aiService;
    private readonly IPiiSanitizerService _piiSanitizer;
    private readonly IUnitOfWork _unitOfWork;

    public AnalyticsBusinessService(
        IAnalyticsRepository analyticsRepository,
        IClassroomRepository classroomRepository,
        ITeachingStudioRepository studioRepository,
        IAIService aiService,
        IPiiSanitizerService piiSanitizer,
        IUnitOfWork unitOfWork)
    {
        _analyticsRepository = analyticsRepository;
        _classroomRepository = classroomRepository;
        _studioRepository = studioRepository;
        _aiService = aiService;
        _piiSanitizer = piiSanitizer;
        _unitOfWork = unitOfWork;
    }

    public async Task<BusinessResult<ExitTicket>> CreateExitTicketAsync(
        Guid teacherId,
        Guid classroomId,
        Guid? lessonPlanId,
        string title,
        IReadOnlyList<string> prompts,
        CancellationToken cancellationToken = default)
    {
        var classroom = await _classroomRepository.GetByIdAsync(classroomId, cancellationToken: cancellationToken);
        if (classroom is null)
            return BusinessResult<ExitTicket>.Failure(404, "CLASSROOM_NOT_FOUND", "Sınıf bulunamadı.");

        if (classroom.TeacherId != teacherId)
            return BusinessResult<ExitTicket>.Failure(403, "FORBIDDEN", "Bu sınıfta Exit Ticket oluşturma yetkiniz yok.");

        if (classroom.IsArchived)
            return BusinessResult<ExitTicket>.Failure(400, "CLASSROOM_ARCHIVED", "Arşivlenmiş sınıfta yeni Exit Ticket oluşturulamaz.");

        if (lessonPlanId.HasValue)
        {
            var lessonPlan = await _studioRepository.GetLessonPlanByIdAsync(lessonPlanId.Value, cancellationToken: cancellationToken);
            if (lessonPlan is null || lessonPlan.TeacherId != teacherId)
                return BusinessResult<ExitTicket>.Failure(404, "LESSON_PLAN_NOT_FOUND", "Bağlanmak istenen ders planı bulunamadı.");
        }

        var cleanedPrompts = prompts
            .Where(p => !string.IsNullOrWhiteSpace(p))
            .Select(p => p.Trim())
            .Take(3)
            .ToList();

        if (cleanedPrompts.Count == 0)
            return BusinessResult<ExitTicket>.Failure(400, "INVALID_PROMPTS", "En az 1 Exit Ticket sorusu girmelisiniz.");

        var ticket = new ExitTicket
        {
            TeacherId = teacherId,
            ClassroomId = classroomId,
            LessonPlanId = lessonPlanId,
            Title = title.Trim(),
            PromptsJson = JsonSerializer.Serialize(cleanedPrompts, JsonOptions),
            Status = ExitTicketStatus.Draft
        };

        await _analyticsRepository.AddExitTicketAsync(ticket, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return BusinessResult<ExitTicket>.Success(ticket, 201, "Exit Ticket taslağı oluşturuldu.");
    }

    public async Task<BusinessResult<ExitTicket>> PublishExitTicketAsync(
        Guid exitTicketId,
        Guid teacherId,
        CancellationToken cancellationToken = default)
    {
        var ticket = await _analyticsRepository.GetExitTicketByIdAsync(exitTicketId, includeResponses: true, cancellationToken);
        if (ticket is null)
            return BusinessResult<ExitTicket>.Failure(404, "EXIT_TICKET_NOT_FOUND", "Exit Ticket bulunamadı.");

        if (ticket.TeacherId != teacherId)
            return BusinessResult<ExitTicket>.Failure(403, "FORBIDDEN", "Bu Exit Ticket üzerinde işlem yapma yetkiniz yok.");

        if (ticket.Status == ExitTicketStatus.Closed)
            return BusinessResult<ExitTicket>.Failure(400, "EXIT_TICKET_CLOSED", "Kapatılmış bir Exit Ticket yeniden yayınlanamaz.");

        ticket.Status = ExitTicketStatus.Published;
        ticket.PublishedAt ??= DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return BusinessResult<ExitTicket>.Success(ticket, 200, "Exit Ticket sınıfta yayınlandı.");
    }

    public async Task<BusinessResult<ExitTicket>> CloseExitTicketAsync(
        Guid exitTicketId,
        Guid teacherId,
        CancellationToken cancellationToken = default)
    {
        var ticket = await _analyticsRepository.GetExitTicketByIdAsync(exitTicketId, includeResponses: true, cancellationToken);
        if (ticket is null)
            return BusinessResult<ExitTicket>.Failure(404, "EXIT_TICKET_NOT_FOUND", "Exit Ticket bulunamadı.");

        if (ticket.TeacherId != teacherId)
            return BusinessResult<ExitTicket>.Failure(403, "FORBIDDEN", "Bu Exit Ticket üzerinde işlem yapma yetkiniz yok.");

        if (ticket.Status != ExitTicketStatus.Published)
            return BusinessResult<ExitTicket>.Failure(400, "EXIT_TICKET_NOT_PUBLISHED", "Yalnızca yayınlanmış bir Exit Ticket kapatılabilir.");

        ticket.Status = ExitTicketStatus.Closed;
        ticket.ClosedAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return BusinessResult<ExitTicket>.Success(ticket, 200, "Exit Ticket yanıt alımına kapatıldı.");
    }

    public async Task<BusinessResult<IReadOnlyList<ExitTicket>>> GetClassroomExitTicketsAsync(
        Guid classroomId,
        Guid userId,
        string role,
        CancellationToken cancellationToken = default)
    {
        var classroom = await _classroomRepository.GetByIdAsync(classroomId, cancellationToken: cancellationToken);
        if (classroom is null)
            return BusinessResult<IReadOnlyList<ExitTicket>>.Failure(404, "CLASSROOM_NOT_FOUND", "Sınıf bulunamadı.");

        if (role == AppRoles.Teacher)
        {
            if (classroom.TeacherId != userId)
                return BusinessResult<IReadOnlyList<ExitTicket>>.Failure(403, "FORBIDDEN", "Bu sınıfın Exit Ticket listesine erişim yetkiniz yok.");

            var teacherTickets = await _analyticsRepository.GetExitTicketsByClassroomAsync(classroomId, includeResponses: true, cancellationToken);
            return BusinessResult<IReadOnlyList<ExitTicket>>.Success(teacherTickets);
        }

        var membership = await _classroomRepository.GetMemberAsync(classroomId, userId, cancellationToken);
        if (membership is null || !membership.IsActive)
            return BusinessResult<IReadOnlyList<ExitTicket>>.Failure(403, "FORBIDDEN", "Bu sınıfa aktif kaydınız bulunmuyor.");

        var allTickets = await _analyticsRepository.GetExitTicketsByClassroomAsync(classroomId, includeResponses: true, cancellationToken);
        var visibleTickets = allTickets
            .Where(t => t.Status == ExitTicketStatus.Published || t.Status == ExitTicketStatus.Closed)
            .ToList();

        return BusinessResult<IReadOnlyList<ExitTicket>>.Success(visibleTickets);
    }

    public async Task<BusinessResult<ExitTicket>> GetExitTicketDetailAsync(
        Guid exitTicketId,
        Guid userId,
        string role,
        CancellationToken cancellationToken = default)
    {
        var ticket = await _analyticsRepository.GetExitTicketByIdAsync(exitTicketId, includeResponses: true, cancellationToken);
        if (ticket is null)
            return BusinessResult<ExitTicket>.Failure(404, "EXIT_TICKET_NOT_FOUND", "Exit Ticket bulunamadı.");

        if (role == AppRoles.Teacher)
        {
            if (ticket.TeacherId != userId)
                return BusinessResult<ExitTicket>.Failure(403, "FORBIDDEN", "Bu Exit Ticket kaydına erişim yetkiniz yok.");

            return BusinessResult<ExitTicket>.Success(ticket);
        }

        var membership = await _classroomRepository.GetMemberAsync(ticket.ClassroomId, userId, cancellationToken);
        if (membership is null || !membership.IsActive)
            return BusinessResult<ExitTicket>.Failure(403, "FORBIDDEN", "Bu sınıfa aktif kaydınız bulunmuyor.");

        if (ticket.Status == ExitTicketStatus.Draft)
            return BusinessResult<ExitTicket>.Failure(403, "EXIT_TICKET_NOT_PUBLISHED", "Bu Exit Ticket henüz yayınlanmamıştır.");

        return BusinessResult<ExitTicket>.Success(ticket);
    }

    public async Task<BusinessResult<ExitTicketResponse>> SubmitExitTicketResponseAsync(
        Guid exitTicketId,
        Guid studentId,
        IReadOnlyList<ExitTicketAnswerItemInput> responses,
        int confidenceRating,
        CancellationToken cancellationToken = default)
    {
        var ticket = await _analyticsRepository.GetExitTicketByIdAsync(exitTicketId, includeResponses: false, cancellationToken);
        if (ticket is null)
            return BusinessResult<ExitTicketResponse>.Failure(404, "EXIT_TICKET_NOT_FOUND", "Exit Ticket bulunamadı.");

        var membership = await _classroomRepository.GetMemberAsync(ticket.ClassroomId, studentId, cancellationToken);
        if (membership is null || !membership.IsActive)
            return BusinessResult<ExitTicketResponse>.Failure(403, "FORBIDDEN", "Bu sınıfa aktif kaydınız bulunmuyor.");

        if (ticket.Status != ExitTicketStatus.Published)
            return BusinessResult<ExitTicketResponse>.Failure(400, "EXIT_TICKET_NOT_OPEN", "Bu Exit Ticket şu anda yanıt alımına açık değil.");

        var existing = await _analyticsRepository.GetExitTicketResponseAsync(exitTicketId, studentId, cancellationToken);
        if (existing is not null)
            return BusinessResult<ExitTicketResponse>.Failure(409, "ALREADY_SUBMITTED", "Bu Exit Ticket için zaten yanıt gönderdiniz.");

        var cleanedResponses = responses
            .OrderBy(r => r.PromptIndex)
            .Select(r => new ExitTicketAnswerItemInput(r.PromptIndex, (r.AnswerText ?? string.Empty).Trim()))
            .ToList();

        var entity = new ExitTicketResponse
        {
            ExitTicketId = exitTicketId,
            StudentId = studentId,
            ResponsesJson = JsonSerializer.Serialize(cleanedResponses, JsonOptions),
            ConfidenceRating = Math.Clamp(confidenceRating, 1, 5),
            SubmittedAt = DateTime.UtcNow
        };

        await _analyticsRepository.AddExitTicketResponseAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return BusinessResult<ExitTicketResponse>.Success(entity, 201, "Exit Ticket yanıtınız kaydedildi.");
    }

    public async Task<BusinessResult<ClassroomAnalyticsDashboardModel>> GetClassroomDashboardAsync(
        Guid classroomId,
        Guid teacherId,
        CancellationToken cancellationToken = default)
    {
        var classroom = await _classroomRepository.GetByIdAsync(classroomId, cancellationToken: cancellationToken);
        if (classroom is null)
            return BusinessResult<ClassroomAnalyticsDashboardModel>.Failure(404, "CLASSROOM_NOT_FOUND", "Sınıf bulunamadı.");

        if (classroom.TeacherId != teacherId)
            return BusinessResult<ClassroomAnalyticsDashboardModel>.Failure(403, "FORBIDDEN", "Bu sınıfın analitik verilerine erişim yetkiniz yok.");

        var dashboard = await BuildClassroomDashboardCoreAsync(classroom, cancellationToken);
        return BusinessResult<ClassroomAnalyticsDashboardModel>.Success(dashboard);
    }

    public async Task<BusinessResult<StudentProgressModel>> GetStudentProgressForTeacherAsync(
        Guid classroomId,
        Guid studentId,
        Guid teacherId,
        CancellationToken cancellationToken = default)
    {
        var classroom = await _classroomRepository.GetByIdAsync(classroomId, cancellationToken: cancellationToken);
        if (classroom is null)
            return BusinessResult<StudentProgressModel>.Failure(404, "CLASSROOM_NOT_FOUND", "Sınıf bulunamadı.");

        if (classroom.TeacherId != teacherId)
            return BusinessResult<StudentProgressModel>.Failure(403, "FORBIDDEN", "Bu sınıfın öğrenci gelişim verilerine erişim yetkiniz yok.");

        var members = await _analyticsRepository.GetActiveMembersWithUsersAsync(classroomId, cancellationToken);
        var member = members.FirstOrDefault(m => m.StudentId == studentId);
        if (member is null)
            return BusinessResult<StudentProgressModel>.Failure(404, "STUDENT_NOT_FOUND", "Öğrenci bu sınıfta aktif olarak kayıtlı değil.");

        var publishedQuizzes = await _analyticsRepository.GetPublishedQuizzesWithDetailsByClassroomAsync(classroomId, cancellationToken);
        var submissions = await _analyticsRepository.GetSubmissionsWithAnswersByStudentAsync(studentId, classroomId, cancellationToken);
        var exitTicketResponses = await _analyticsRepository.GetExitTicketResponsesByStudentAsync(studentId, classroomId, cancellationToken);

        var studentName = member.Student is not null
            ? $"{member.Student.FirstName} {member.Student.LastName}".Trim()
            : "Öğrenci";

        var model = BuildStudentProgressModel(
            studentId,
            studentName,
            classroom.Id,
            classroom.Name,
            enrolledClassroomsCount: 1,
            publishedQuizzes.Count,
            submissions,
            exitTicketResponses,
            [new ClassroomInfo(classroom.Id, classroom.Name, classroom.Subject)]);

        return BusinessResult<StudentProgressModel>.Success(model);
    }

    public async Task<BusinessResult<StudentProgressModel>> GetMyProgressAsync(
        Guid studentId,
        CancellationToken cancellationToken = default)
    {
        var enrolled = await _analyticsRepository.GetStudentEnrolledClassroomsAsync(studentId, cancellationToken);
        var classroomIds = enrolled.Select(e => e.ClassroomId).Distinct().ToList();

        var totalPublishedQuizzes = 0;
        foreach (var cid in classroomIds)
        {
            var quizzes = await _analyticsRepository.GetPublishedQuizzesWithDetailsByClassroomAsync(cid, cancellationToken);
            totalPublishedQuizzes += quizzes.Count;
        }

        var submissions = await _analyticsRepository.GetSubmissionsWithAnswersByStudentAsync(studentId, classroomId: null, cancellationToken);
        var exitTicketResponses = await _analyticsRepository.GetExitTicketResponsesByStudentAsync(studentId, classroomId: null, cancellationToken);

        var classrooms = enrolled
            .Where(e => e.Classroom is not null)
            .Select(e => new ClassroomInfo(e.ClassroomId, e.Classroom!.Name, e.Classroom!.Subject))
            .ToList();

        var model = BuildStudentProgressModel(
            studentId,
            string.Empty,
            classroomId: null,
            classroomName: null,
            enrolledClassroomsCount: classrooms.Count,
            totalPublishedQuizzesCount: totalPublishedQuizzes,
            submissions: submissions,
            exitTicketResponses: exitTicketResponses,
            classrooms: classrooms);

        return BusinessResult<StudentProgressModel>.Success(model);
    }

    public async Task<BusinessResult<PedagogicalRecommendation>> GeneratePedagogicalRecommendationsAsync(
        Guid classroomId,
        Guid teacherId,
        CancellationToken cancellationToken = default)
    {
        var classroom = await _classroomRepository.GetByIdAsync(classroomId, cancellationToken: cancellationToken);
        if (classroom is null)
            return BusinessResult<PedagogicalRecommendation>.Failure(404, "CLASSROOM_NOT_FOUND", "Sınıf bulunamadı.");

        if (classroom.TeacherId != teacherId)
            return BusinessResult<PedagogicalRecommendation>.Failure(403, "FORBIDDEN", "Bu sınıf için pedagojik öneri üretme yetkiniz yok.");

        var dashboard = await BuildClassroomDashboardCoreAsync(classroom, cancellationToken);

        var promptInput = new PedagogicalRecommendationPromptInput(
            classroom.Subject,
            classroom.GradeLevel,
            dashboard.ActiveStudentCount,
            dashboard.PublishedQuizCount,
            dashboard.TotalSubmissionsCount,
            dashboard.AverageQuizScorePercentage,
            dashboard.AssignmentCompletionRatePercentage,
            dashboard.ExitTicketSummary.ResponseCount,
            dashboard.AverageExitTicketConfidence,
            dashboard.BloomPerformance
                .Select(b => new BloomMetricInput(b.BloomLevel, b.AverageAccuracyPercentage, b.QuestionCount, b.AnsweredCount))
                .ToList(),
            dashboard.TopMisconceptions
                .Select(m => new MisconceptionMetricInput(m.MisconceptionTitle, m.Concept, m.Severity, m.AffectedCount))
                .ToList(),
            dashboard.ExitTicketSummary.RecentHighlights);

        var aiResult = await _aiService.GeneratePedagogicalRecommendationsAsync(teacherId, promptInput, cancellationToken);
        if (!aiResult.IsSuccess || aiResult.Data is null)
        {
            return BusinessResult<PedagogicalRecommendation>.Failure(
                502,
                aiResult.ErrorCode ?? "AI_GENERATION_FAILED",
                aiResult.ErrorMessage ?? "AI pedagojik önerisi üretilemedi.");
        }

        var now = DateTime.UtcNow;
        var periodStart = dashboard.ScoreTrend.Count > 0
            ? dashboard.ScoreTrend.Min(t => t.PublishedAt)
            : now.AddDays(-30);

        var summarySnapshot = new
        {
            dashboard.ActiveStudentCount,
            dashboard.PublishedQuizCount,
            dashboard.TotalSubmissionsCount,
            dashboard.AverageQuizScorePercentage,
            dashboard.AssignmentCompletionRatePercentage,
            dashboard.AverageExitTicketConfidence,
            ExitTicketResponseCount = dashboard.ExitTicketSummary.ResponseCount
        };

        var entity = new PedagogicalRecommendation
        {
            ClassroomId = classroomId,
            TeacherId = teacherId,
            BasedOnPeriodStart = periodStart,
            BasedOnPeriodEnd = now,
            SummaryMetricsJson = JsonSerializer.Serialize(summarySnapshot, JsonOptions),
            RecommendationsJson = JsonSerializer.Serialize(aiResult.Data, JsonOptions),
            Status = RecommendationStatus.New,
            IsFallback = aiResult.IsFallback,
            ModelName = aiResult.ModelName
        };

        await _analyticsRepository.AddRecommendationAsync(entity, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return BusinessResult<PedagogicalRecommendation>.Success(entity, 201, "Gerçek sınıf verilerine dayalı pedagojik öneriler üretildi.");
    }

    public async Task<BusinessResult<IReadOnlyList<PedagogicalRecommendation>>> GetClassroomRecommendationsAsync(
        Guid classroomId,
        Guid teacherId,
        CancellationToken cancellationToken = default)
    {
        var classroom = await _classroomRepository.GetByIdAsync(classroomId, cancellationToken: cancellationToken);
        if (classroom is null)
            return BusinessResult<IReadOnlyList<PedagogicalRecommendation>>.Failure(404, "CLASSROOM_NOT_FOUND", "Sınıf bulunamadı.");

        if (classroom.TeacherId != teacherId)
            return BusinessResult<IReadOnlyList<PedagogicalRecommendation>>.Failure(403, "FORBIDDEN", "Bu sınıfın pedagojik önerilerine erişim yetkiniz yok.");

        var list = await _analyticsRepository.GetRecommendationsByClassroomAsync(classroomId, cancellationToken);
        return BusinessResult<IReadOnlyList<PedagogicalRecommendation>>.Success(list);
    }

    public async Task<BusinessResult<PedagogicalRecommendation>> UpdateRecommendationStatusAsync(
        Guid recommendationId,
        Guid teacherId,
        RecommendationStatus status,
        CancellationToken cancellationToken = default)
    {
        var rec = await _analyticsRepository.GetRecommendationByIdAsync(recommendationId, cancellationToken);
        if (rec is null)
            return BusinessResult<PedagogicalRecommendation>.Failure(404, "RECOMMENDATION_NOT_FOUND", "Pedagojik öneri bulunamadı.");

        if (rec.TeacherId != teacherId)
            return BusinessResult<PedagogicalRecommendation>.Failure(403, "FORBIDDEN", "Bu öneriyi güncelleme yetkiniz yok.");

        rec.Status = status;
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return BusinessResult<PedagogicalRecommendation>.Success(rec, 200, "Öneri durumu güncellendi.");
    }

    private async Task<ClassroomAnalyticsDashboardModel> BuildClassroomDashboardCoreAsync(
        Classroom classroom,
        CancellationToken cancellationToken)
    {
        var members = await _analyticsRepository.GetActiveMembersWithUsersAsync(classroom.Id, cancellationToken);
        var publishedQuizzes = await _analyticsRepository.GetPublishedQuizzesWithDetailsByClassroomAsync(classroom.Id, cancellationToken);
        var submissions = await _analyticsRepository.GetSubmissionsWithAnswersByClassroomAsync(classroom.Id, cancellationToken);
        var misconceptions = await _analyticsRepository.GetMisconceptionAnalysesByClassroomAsync(classroom.Id, cancellationToken);
        var exitTickets = await _analyticsRepository.GetExitTicketsByClassroomAsync(classroom.Id, includeResponses: true, cancellationToken);

        var activeStudentCount = members.Count;
        var publishedQuizCount = publishedQuizzes.Count;
        var totalSubmissionsCount = submissions.Count;

        var submissionPercentages = submissions
            .Select(CalculateSubmissionPercentage)
            .ToList();

        var averageQuizScore = submissionPercentages.Count > 0
            ? Math.Round(submissionPercentages.Average(), 1)
            : 0m;

        var expectedTotalSubmissions = activeStudentCount * publishedQuizCount;
        var completionRate = expectedTotalSubmissions > 0
            ? Math.Round(Math.Min(100m, (decimal)totalSubmissionsCount / expectedTotalSubmissions * 100m), 1)
            : 0m;

        var scoreTrend = publishedQuizzes
            .Select(quiz =>
            {
                var quizSubs = submissions.Where(s => s.QuizId == quiz.Id).ToList();
                var avgPct = quizSubs.Count > 0
                    ? Math.Round(quizSubs.Select(CalculateSubmissionPercentage).Average(), 1)
                    : 0m;
                var refDate = quiz.PublishedAt ?? quiz.CreatedAt;
                return new ScoreTrendPointModel(
                    quiz.Id,
                    quiz.Title,
                    quiz.Topic,
                    refDate.ToString("dd MMM", new CultureInfo("tr-TR")),
                    refDate,
                    avgPct,
                    quizSubs.Count);
            })
            .ToList();

        var allQuestions = publishedQuizzes.SelectMany(q => q.Questions).ToList();
        var allAnswers = submissions.SelectMany(s => s.Answers).ToList();
        var bloomPerformance = CalculateBloomPerformance(allQuestions, allAnswers);

        var topMisconceptions = AggregateMisconceptions(misconceptions);

        var allExitResponses = exitTickets.SelectMany(t => t.Responses).OrderByDescending(r => r.SubmittedAt).ToList();
        var avgConfidence = allExitResponses.Count > 0
            ? Math.Round((decimal)allExitResponses.Average(r => r.ConfidenceRating), 2)
            : 0m;

        var confidenceBuckets = Enumerable.Range(1, 5)
            .Select(rating => new ConfidenceBucketModel(rating, allExitResponses.Count(r => r.ConfidenceRating == rating)))
            .ToList();

        var knownNames = members
            .Where(m => m.Student is not null)
            .SelectMany(m => new[] { m.Student!.FirstName, m.Student!.LastName, m.Student!.Email ?? string.Empty })
            .Where(v => !string.IsNullOrWhiteSpace(v))
            .ToList();

        var recentHighlights = ExtractSanitizedExitHighlights(allExitResponses, knownNames, maxItems: 6);

        var exitTicketSummary = new ExitTicketSummaryModel(
            exitTickets.Count,
            exitTickets.Count(t => t.Status == ExitTicketStatus.Published),
            allExitResponses.Count,
            avgConfidence,
            confidenceBuckets,
            recentHighlights);

        var studentSummaries = members.Select(m =>
        {
            var studentSubs = submissions.Where(s => s.StudentId == m.StudentId).ToList();
            var studentAvg = studentSubs.Count > 0
                ? Math.Round(studentSubs.Select(CalculateSubmissionPercentage).Average(), 1)
                : 0m;

            var studentExitResps = allExitResponses.Where(r => r.StudentId == m.StudentId).ToList();
            var studentConf = studentExitResps.Count > 0
                ? Math.Round((decimal)studentExitResps.Average(r => r.ConfidenceRating), 2)
                : 0m;

            var displayName = m.Student is not null
                ? $"{m.Student.FirstName} {m.Student.LastName}".Trim()
                : "Öğrenci";

            return new ClassroomStudentSummaryModel(
                m.StudentId,
                displayName,
                m.Student?.Email ?? string.Empty,
                studentSubs.Count,
                publishedQuizCount,
                studentAvg,
                studentExitResps.Count,
                studentConf);
        }).ToList();

        return new ClassroomAnalyticsDashboardModel(
            classroom.Id,
            classroom.Name,
            classroom.Subject,
            classroom.GradeLevel,
            activeStudentCount,
            publishedQuizCount,
            totalSubmissionsCount,
            averageQuizScore,
            completionRate,
            avgConfidence,
            scoreTrend,
            bloomPerformance,
            topMisconceptions,
            exitTicketSummary,
            studentSummaries);
    }

    private static StudentProgressModel BuildStudentProgressModel(
        Guid studentId,
        string studentDisplayName,
        Guid? classroomId,
        string? classroomName,
        int enrolledClassroomsCount,
        int totalPublishedQuizzesCount,
        IReadOnlyList<QuizSubmission> submissions,
        IReadOnlyList<ExitTicketResponse> exitTicketResponses,
        IReadOnlyList<ClassroomInfo> classrooms)
    {
        var quizHistory = submissions
            .OrderBy(s => s.SubmittedAt)
            .Select(s =>
            {
                var score = s.FinalScore ?? s.AutoScore;
                var pct = CalculateSubmissionPercentage(s);
                return new StudentQuizHistoryModel(
                    s.QuizId,
                    s.Quiz?.Title ?? "Quiz",
                    s.Quiz?.Topic ?? string.Empty,
                    s.ClassroomId,
                    s.Classroom?.Name ?? classroomName ?? string.Empty,
                    s.SubmittedAt,
                    score,
                    s.MaxScore,
                    pct,
                    s.Status.ToString());
            })
            .ToList();

        var avgScore = quizHistory.Count > 0
            ? Math.Round(quizHistory.Average(q => q.Percentage), 1)
            : 0m;

        var avgConfidence = exitTicketResponses.Count > 0
            ? Math.Round((decimal)exitTicketResponses.Average(r => r.ConfidenceRating), 2)
            : 0m;

        var allAnswers = submissions.SelectMany(s => s.Answers).ToList();
        var answeredQuestions = allAnswers
            .Where(a => a.Question is not null)
            .Select(a => a.Question!)
            .GroupBy(q => q.Id)
            .Select(g => g.First())
            .ToList();

        var bloomMastery = CalculateBloomPerformance(answeredQuestions, allAnswers);

        var exitHistory = exitTicketResponses
            .OrderByDescending(r => r.SubmittedAt)
            .Select(r => new StudentExitTicketHistoryModel(
                r.ExitTicketId,
                r.ExitTicket?.Title ?? "Exit Ticket",
                r.ExitTicket?.ClassroomId ?? Guid.Empty,
                r.ExitTicket?.Classroom?.Name ?? classroomName ?? string.Empty,
                r.SubmittedAt,
                r.ConfidenceRating))
            .ToList();

        var classroomBreakdown = classrooms
            .Select(c =>
            {
                var cSubs = submissions.Where(s => s.ClassroomId == c.Id).ToList();
                var cAvg = cSubs.Count > 0
                    ? Math.Round(cSubs.Select(CalculateSubmissionPercentage).Average(), 1)
                    : 0m;
                var cExits = exitTicketResponses.Where(r => r.ExitTicket?.ClassroomId == c.Id).ToList();
                var cConf = cExits.Count > 0
                    ? Math.Round((decimal)cExits.Average(r => r.ConfidenceRating), 2)
                    : 0m;

                return new StudentClassroomBreakdownModel(
                    c.Id,
                    c.Name,
                    c.Subject,
                    cSubs.Count,
                    cAvg,
                    cExits.Count,
                    cConf);
            })
            .ToList();

        return new StudentProgressModel(
            studentId,
            studentDisplayName,
            classroomId,
            classroomName,
            enrolledClassroomsCount,
            submissions.Count,
            totalPublishedQuizzesCount,
            exitTicketResponses.Count,
            avgScore,
            avgConfidence,
            quizHistory,
            bloomMastery,
            exitHistory,
            classroomBreakdown);
    }

    private static decimal CalculateSubmissionPercentage(QuizSubmission submission)
    {
        if (submission.MaxScore <= 0)
            return 0m;

        var effectiveScore = submission.FinalScore ?? submission.AutoScore;
        return Math.Round(Math.Clamp(effectiveScore / submission.MaxScore * 100m, 0m, 100m), 1);
    }

    private static IReadOnlyList<BloomPerformanceModel> CalculateBloomPerformance(
        IReadOnlyList<Question> questions,
        IReadOnlyList<StudentAnswer> answers)
    {
        return OrderedBloomLevels.Select(level =>
        {
            var levelQuestionCount = questions.Count(q => q.BloomLevel == level);
            var levelAnswers = answers.Where(a => a.Question is not null && a.Question.BloomLevel == level).ToList();

            if (levelAnswers.Count == 0)
            {
                return new BloomPerformanceModel(level.ToString(), 0m, levelQuestionCount, 0, 0);
            }

            decimal totalEarned = 0m;
            decimal totalPossible = 0m;
            var correctCount = 0;

            foreach (var ans in levelAnswers)
            {
                var maxPts = ans.Question!.Points > 0 ? ans.Question.Points : 10m;
                var earned = ans.TeacherFinalPoints ?? ans.AwardedPoints;
                totalEarned += Math.Clamp(earned, 0m, maxPts);
                totalPossible += maxPts;

                if (ans.IsCorrect == true || (ans.TeacherFinalPoints.HasValue && ans.TeacherFinalPoints.Value >= maxPts * 0.6m))
                {
                    correctCount++;
                }
            }

            var accuracy = totalPossible > 0
                ? Math.Round(totalEarned / totalPossible * 100m, 1)
                : 0m;

            return new BloomPerformanceModel(
                level.ToString(),
                accuracy,
                levelQuestionCount,
                levelAnswers.Count,
                correctCount);
        }).ToList();
    }

    private static IReadOnlyList<TopMisconceptionModel> AggregateMisconceptions(
        IReadOnlyList<MisconceptionAnalysis> analyses)
    {
        var map = new Dictionary<string, (string Title, string Concept, string Severity, int Count)>(StringComparer.OrdinalIgnoreCase);

        foreach (var analysis in analyses)
        {
            if (string.IsNullOrWhiteSpace(analysis.AnalysisJson))
                continue;

            try
            {
                var parsed = JsonSerializer.Deserialize<MisconceptionAnalysisAiPayload>(analysis.AnalysisJson, JsonOptions);
                if (parsed?.Misconceptions is null)
                    continue;

                foreach (var item in parsed.Misconceptions)
                {
                    var title = (item.MisconceptionTitle ?? string.Empty).Trim();
                    if (string.IsNullOrWhiteSpace(title))
                        continue;

                    var concept = string.IsNullOrWhiteSpace(item.Concept)
                        ? analysis.Quiz?.Topic ?? "Genel"
                        : item.Concept.Trim();
                    var severity = string.IsNullOrWhiteSpace(item.Severity) ? "Medium" : item.Severity.Trim();

                    var key = $"{title}|{concept}";
                    if (map.TryGetValue(key, out var existing))
                    {
                        map[key] = (existing.Title, existing.Concept, PickHigherSeverity(existing.Severity, severity), existing.Count + 1);
                    }
                    else
                    {
                        map[key] = (title, concept, severity, 1);
                    }
                }
            }
            catch (JsonException)
            {
                continue;
            }
        }

        return map.Values
            .OrderByDescending(v => v.Count)
            .ThenByDescending(v => SeverityRank(v.Severity))
            .Take(8)
            .Select(v => new TopMisconceptionModel(v.Title, v.Concept, v.Severity, v.Count))
            .ToList();
    }

    private static string PickHigherSeverity(string current, string candidate)
    {
        return SeverityRank(candidate) > SeverityRank(current) ? candidate : current;
    }

    private static int SeverityRank(string severity)
    {
        if (severity.Equals("High", StringComparison.OrdinalIgnoreCase)) return 3;
        if (severity.Equals("Medium", StringComparison.OrdinalIgnoreCase)) return 2;
        return 1;
    }

    private IReadOnlyList<string> ExtractSanitizedExitHighlights(
        IReadOnlyList<ExitTicketResponse> responses,
        IReadOnlyList<string> knownNames,
        int maxItems)
    {
        var highlights = new List<string>();

        foreach (var response in responses)
        {
            if (highlights.Count >= maxItems)
                break;

            try
            {
                var items = JsonSerializer.Deserialize<List<ExitTicketAnswerItemInput>>(response.ResponsesJson, JsonOptions);
                if (items is null) continue;

                foreach (var item in items)
                {
                    if (string.IsNullOrWhiteSpace(item.AnswerText)) continue;

                    var sanitized = _piiSanitizer.SanitizeText(item.AnswerText.Trim());
                    foreach (var token in knownNames)
                    {
                        if (token.Length >= 3)
                        {
                            sanitized = sanitized.Replace(token, "[ÖĞRENCİ]", StringComparison.OrdinalIgnoreCase);
                        }
                    }

                    if (sanitized.Length > 180)
                    {
                        sanitized = sanitized[..177] + "...";
                    }

                    highlights.Add(sanitized);
                    if (highlights.Count >= maxItems)
                        break;
                }
            }
            catch (JsonException)
            {
                continue;
            }
        }

        return highlights;
    }

    private sealed record ClassroomInfo(Guid Id, string Name, string Subject);
}
