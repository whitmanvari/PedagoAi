namespace PedagoAI.Application.DTOs.Analytics;

public class CreateExitTicketRequestDto
{
    public Guid ClassroomId { get; set; }
    public Guid? LessonPlanId { get; set; }
    public string Title { get; set; } = string.Empty;
    public List<string> Prompts { get; set; } = new();
}

public class ExitTicketAnswerItemDto
{
    public int PromptIndex { get; set; }
    public string AnswerText { get; set; } = string.Empty;
}

public class SubmitExitTicketRequestDto
{
    public List<ExitTicketAnswerItemDto> Responses { get; set; } = new();
    public int ConfidenceRating { get; set; }
}

public class ExitTicketStudentResponseDto
{
    public Guid Id { get; set; }
    public Guid StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public int ConfidenceRating { get; set; }
    public DateTime SubmittedAt { get; set; }
    public List<ExitTicketAnswerItemDto> Responses { get; set; } = new();
}

public class ExitTicketDto
{
    public Guid Id { get; set; }
    public Guid ClassroomId { get; set; }
    public string? ClassroomName { get; set; }
    public Guid? LessonPlanId { get; set; }
    public string Title { get; set; } = string.Empty;
    public List<string> Prompts { get; set; } = new();
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? PublishedAt { get; set; }
    public DateTime? ClosedAt { get; set; }
    public int ResponseCount { get; set; }
    public decimal AverageConfidence { get; set; }
    public bool HasCurrentStudentResponded { get; set; }
    public ExitTicketStudentResponseDto? CurrentStudentResponse { get; set; }
    public List<ExitTicketStudentResponseDto> Responses { get; set; } = new();
}

public class ScoreTrendPointDto
{
    public Guid QuizId { get; set; }
    public string QuizTitle { get; set; } = string.Empty;
    public string Topic { get; set; } = string.Empty;
    public string DateLabel { get; set; } = string.Empty;
    public DateTime PublishedAt { get; set; }
    public decimal AveragePercentage { get; set; }
    public int SubmissionCount { get; set; }
}

public class BloomPerformanceDto
{
    public string BloomLevel { get; set; } = string.Empty;
    public decimal AverageAccuracyPercentage { get; set; }
    public int QuestionCount { get; set; }
    public int AnsweredCount { get; set; }
    public int CorrectCount { get; set; }
}

public class TopMisconceptionDto
{
    public string MisconceptionTitle { get; set; } = string.Empty;
    public string Concept { get; set; } = string.Empty;
    public string Severity { get; set; } = string.Empty;
    public int AffectedCount { get; set; }
}

public class ConfidenceBucketDto
{
    public int Rating { get; set; }
    public int Count { get; set; }
}

public class ExitTicketSummaryDto
{
    public int TotalTickets { get; set; }
    public int PublishedTickets { get; set; }
    public int ResponseCount { get; set; }
    public decimal AverageConfidence { get; set; }
    public List<ConfidenceBucketDto> ConfidenceDistribution { get; set; } = new();
    public List<string> RecentHighlights { get; set; } = new();
}

public class ClassroomStudentSummaryDto
{
    public Guid StudentId { get; set; }
    public string StudentDisplayName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int CompletedQuizzesCount { get; set; }
    public int TotalPublishedQuizzesCount { get; set; }
    public decimal AverageScorePercentage { get; set; }
    public int CompletedExitTicketsCount { get; set; }
    public decimal AverageExitTicketConfidence { get; set; }
}

public class ClassroomAnalyticsDashboardDto
{
    public Guid ClassroomId { get; set; }
    public string ClassroomName { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string GradeLevel { get; set; } = string.Empty;
    public int ActiveStudentCount { get; set; }
    public int PublishedQuizCount { get; set; }
    public int TotalSubmissionsCount { get; set; }
    public decimal AverageQuizScorePercentage { get; set; }
    public decimal AssignmentCompletionRatePercentage { get; set; }
    public decimal AverageExitTicketConfidence { get; set; }
    public List<ScoreTrendPointDto> ScoreTrend { get; set; } = new();
    public List<BloomPerformanceDto> BloomPerformance { get; set; } = new();
    public List<TopMisconceptionDto> TopMisconceptions { get; set; } = new();
    public ExitTicketSummaryDto ExitTicketSummary { get; set; } = new();
    public List<ClassroomStudentSummaryDto> StudentSummaries { get; set; } = new();
}

public class StudentQuizHistoryDto
{
    public Guid QuizId { get; set; }
    public string QuizTitle { get; set; } = string.Empty;
    public string Topic { get; set; } = string.Empty;
    public Guid ClassroomId { get; set; }
    public string ClassroomName { get; set; } = string.Empty;
    public DateTime SubmittedAt { get; set; }
    public decimal Score { get; set; }
    public decimal MaxScore { get; set; }
    public decimal Percentage { get; set; }
    public string Status { get; set; } = string.Empty;
}

public class StudentExitTicketHistoryDto
{
    public Guid ExitTicketId { get; set; }
    public string Title { get; set; } = string.Empty;
    public Guid ClassroomId { get; set; }
    public string ClassroomName { get; set; } = string.Empty;
    public DateTime SubmittedAt { get; set; }
    public int ConfidenceRating { get; set; }
}

public class StudentClassroomBreakdownDto
{
    public Guid ClassroomId { get; set; }
    public string ClassroomName { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public int CompletedQuizzesCount { get; set; }
    public decimal AverageScorePercentage { get; set; }
    public int CompletedExitTicketsCount { get; set; }
    public decimal AverageExitTicketConfidence { get; set; }
}

public class StudentProgressDto
{
    public Guid StudentId { get; set; }
    public string StudentDisplayName { get; set; } = string.Empty;
    public Guid? ClassroomId { get; set; }
    public string? ClassroomName { get; set; }
    public int EnrolledClassroomsCount { get; set; }
    public int CompletedQuizzesCount { get; set; }
    public int TotalPublishedQuizzesCount { get; set; }
    public int CompletedExitTicketsCount { get; set; }
    public decimal AverageScorePercentage { get; set; }
    public decimal AverageExitTicketConfidence { get; set; }
    public List<StudentQuizHistoryDto> QuizHistory { get; set; } = new();
    public List<BloomPerformanceDto> BloomMastery { get; set; } = new();
    public List<StudentExitTicketHistoryDto> ExitTicketHistory { get; set; } = new();
    public List<StudentClassroomBreakdownDto> ClassroomBreakdown { get; set; } = new();
}

public class RecommendationSummarySnapshotDto
{
    public int ActiveStudentCount { get; set; }
    public int PublishedQuizCount { get; set; }
    public int TotalSubmissionsCount { get; set; }
    public decimal AverageQuizScorePercentage { get; set; }
    public decimal AssignmentCompletionRatePercentage { get; set; }
    public decimal AverageExitTicketConfidence { get; set; }
    public int ExitTicketResponseCount { get; set; }
}

public class PedagogicalRecommendationItemDto
{
    public string Priority { get; set; } = "Medium";
    public string TargetArea { get; set; } = string.Empty;
    public string EvidenceFromMetrics { get; set; } = string.Empty;
    public string SuggestedAction { get; set; } = string.Empty;
    public string RecommendedInstructionalModel { get; set; } = "FiveE";
}

public class PedagogicalRecommendationDto
{
    public Guid Id { get; set; }
    public Guid ClassroomId { get; set; }
    public DateTime BasedOnPeriodStart { get; set; }
    public DateTime BasedOnPeriodEnd { get; set; }
    public RecommendationSummarySnapshotDto SummaryMetrics { get; set; } = new();
    public string OverallAssessment { get; set; } = string.Empty;
    public List<PedagogicalRecommendationItemDto> Recommendations { get; set; } = new();
    public string Status { get; set; } = string.Empty;
    public bool IsFallback { get; set; }
    public string ModelName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class UpdateRecommendationStatusRequestDto
{
    public string Status { get; set; } = string.Empty;
}
