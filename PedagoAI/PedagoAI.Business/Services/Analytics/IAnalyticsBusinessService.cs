using PedagoAI.Business.Common;
using PedagoAI.Entities.Analytics;
using PedagoAI.Entities.Enums;

namespace PedagoAI.Business.Services.Analytics;

public record ExitTicketAnswerItemInput(int PromptIndex, string AnswerText);

public record ScoreTrendPointModel(
    Guid QuizId,
    string QuizTitle,
    string Topic,
    string DateLabel,
    DateTime PublishedAt,
    decimal AveragePercentage,
    int SubmissionCount);

public record BloomPerformanceModel(
    string BloomLevel,
    decimal AverageAccuracyPercentage,
    int QuestionCount,
    int AnsweredCount,
    int CorrectCount);

public record TopMisconceptionModel(
    string MisconceptionTitle,
    string Concept,
    string Severity,
    int AffectedCount);

public record ConfidenceBucketModel(int Rating, int Count);

public record ExitTicketSummaryModel(
    int TotalTickets,
    int PublishedTickets,
    int ResponseCount,
    decimal AverageConfidence,
    IReadOnlyList<ConfidenceBucketModel> ConfidenceDistribution,
    IReadOnlyList<string> RecentHighlights);

public record ClassroomStudentSummaryModel(
    Guid StudentId,
    string StudentDisplayName,
    string Email,
    int CompletedQuizzesCount,
    int TotalPublishedQuizzesCount,
    decimal AverageScorePercentage,
    int CompletedExitTicketsCount,
    decimal AverageExitTicketConfidence);

public record ClassroomAnalyticsDashboardModel(
    Guid ClassroomId,
    string ClassroomName,
    string Subject,
    string GradeLevel,
    int ActiveStudentCount,
    int PublishedQuizCount,
    int TotalSubmissionsCount,
    decimal AverageQuizScorePercentage,
    decimal AssignmentCompletionRatePercentage,
    decimal AverageExitTicketConfidence,
    IReadOnlyList<ScoreTrendPointModel> ScoreTrend,
    IReadOnlyList<BloomPerformanceModel> BloomPerformance,
    IReadOnlyList<TopMisconceptionModel> TopMisconceptions,
    ExitTicketSummaryModel ExitTicketSummary,
    IReadOnlyList<ClassroomStudentSummaryModel> StudentSummaries);

public record StudentQuizHistoryModel(
    Guid QuizId,
    string QuizTitle,
    string Topic,
    Guid ClassroomId,
    string ClassroomName,
    DateTime SubmittedAt,
    decimal Score,
    decimal MaxScore,
    decimal Percentage,
    string Status);

public record StudentExitTicketHistoryModel(
    Guid ExitTicketId,
    string Title,
    Guid ClassroomId,
    string ClassroomName,
    DateTime SubmittedAt,
    int ConfidenceRating);

public record StudentClassroomBreakdownModel(
    Guid ClassroomId,
    string ClassroomName,
    string Subject,
    int CompletedQuizzesCount,
    decimal AverageScorePercentage,
    int CompletedExitTicketsCount,
    decimal AverageExitTicketConfidence);

public record StudentProgressModel(
    Guid StudentId,
    string StudentDisplayName,
    Guid? ClassroomId,
    string? ClassroomName,
    int EnrolledClassroomsCount,
    int CompletedQuizzesCount,
    int TotalPublishedQuizzesCount,
    int CompletedExitTicketsCount,
    decimal AverageScorePercentage,
    decimal AverageExitTicketConfidence,
    IReadOnlyList<StudentQuizHistoryModel> QuizHistory,
    IReadOnlyList<BloomPerformanceModel> BloomMastery,
    IReadOnlyList<StudentExitTicketHistoryModel> ExitTicketHistory,
    IReadOnlyList<StudentClassroomBreakdownModel> ClassroomBreakdown);

public interface IAnalyticsBusinessService
{
    Task<BusinessResult<ExitTicket>> CreateExitTicketAsync(
        Guid teacherId,
        Guid classroomId,
        Guid? lessonPlanId,
        string title,
        IReadOnlyList<string> prompts,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<ExitTicket>> PublishExitTicketAsync(
        Guid exitTicketId,
        Guid teacherId,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<ExitTicket>> CloseExitTicketAsync(
        Guid exitTicketId,
        Guid teacherId,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<IReadOnlyList<ExitTicket>>> GetClassroomExitTicketsAsync(
        Guid classroomId,
        Guid userId,
        string role,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<ExitTicket>> GetExitTicketDetailAsync(
        Guid exitTicketId,
        Guid userId,
        string role,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<ExitTicketResponse>> SubmitExitTicketResponseAsync(
        Guid exitTicketId,
        Guid studentId,
        IReadOnlyList<ExitTicketAnswerItemInput> responses,
        int confidenceRating,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<ClassroomAnalyticsDashboardModel>> GetClassroomDashboardAsync(
        Guid classroomId,
        Guid teacherId,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<StudentProgressModel>> GetStudentProgressForTeacherAsync(
        Guid classroomId,
        Guid studentId,
        Guid teacherId,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<StudentProgressModel>> GetMyProgressAsync(
        Guid studentId,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<PedagogicalRecommendation>> GeneratePedagogicalRecommendationsAsync(
        Guid classroomId,
        Guid teacherId,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<IReadOnlyList<PedagogicalRecommendation>>> GetClassroomRecommendationsAsync(
        Guid classroomId,
        Guid teacherId,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<PedagogicalRecommendation>> UpdateRecommendationStatusAsync(
        Guid recommendationId,
        Guid teacherId,
        RecommendationStatus status,
        CancellationToken cancellationToken = default);
}
