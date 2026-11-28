using PedagoAI.Business.AI;
using PedagoAI.Business.Services.Assessment;

namespace PedagoAI.Application.DTOs.Assessment;

public class GenerateQuizRequestDto
{
    public Guid? LessonPlanId { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string GradeLevel { get; set; } = string.Empty;
    public string Topic { get; set; } = string.Empty;
    public int QuestionCount { get; set; } = 5;
    public string Difficulty { get; set; } = "Medium";
    public List<string> QuestionTypes { get; set; } = ["MultipleChoice"];
    public List<string> BloomLevels { get; set; } = ["Remember", "Understand", "Apply"];
    public string? AdditionalInstructions { get; set; }
}

public class QuestionDraftDto
{
    public string QuestionText { get; set; } = string.Empty;
    public string QuestionType { get; set; } = "MultipleChoice";
    public string Difficulty { get; set; } = "Medium";
    public string BloomLevel { get; set; } = "Understand";
    public List<string> Options { get; set; } = new();
    public string CorrectAnswer { get; set; } = string.Empty;
    public decimal Points { get; set; } = 10;
    public string? Explanation { get; set; }
}

public class CreateQuizRequestDto
{
    public Guid? LessonPlanId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string GradeLevel { get; set; } = string.Empty;
    public string Topic { get; set; } = string.Empty;
    public string? Instructions { get; set; }
    public List<QuestionDraftDto> Questions { get; set; } = new();
}

public class UpdateQuizRequestDto
{
    public string Title { get; set; } = string.Empty;
    public string? Instructions { get; set; }
    public List<QuestionDraftDto> Questions { get; set; } = new();
}

public class QuestionDto
{
    public Guid Id { get; set; }
    public int OrderIndex { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public string QuestionType { get; set; } = string.Empty;
    public string Difficulty { get; set; } = string.Empty;
    public string BloomLevel { get; set; } = string.Empty;
    public List<string> Options { get; set; } = new();
    public string? CorrectAnswer { get; set; }
    public decimal Points { get; set; }
    public string? Explanation { get; set; }
}

public class QuizDto
{
    public Guid Id { get; set; }
    public Guid? ClassroomId { get; set; }
    public string? ClassroomName { get; set; }
    public Guid? LessonPlanId { get; set; }
    public string? LessonPlanTitle { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string GradeLevel { get; set; } = string.Empty;
    public string Topic { get; set; } = string.Empty;
    public string? Instructions { get; set; }
    public decimal TotalPoints { get; set; }
    public string Status { get; set; } = string.Empty;
    public bool IsAiGenerated { get; set; }
    public BloomSummary BloomSummary { get; set; } = new();
    public int QuestionCount { get; set; }
    public int SubmissionCount { get; set; }
    public bool HasCurrentStudentSubmitted { get; set; }
    public decimal? CurrentStudentScore { get; set; }
    public string? CurrentStudentSubmissionStatus { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public DateTime? PublishedAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<QuestionDto> Questions { get; set; } = new();
    public bool IsFallback { get; set; }
    public string? ModelName { get; set; }
}

public class SubmitAnswerDto
{
    public Guid QuestionId { get; set; }
    public string AnswerText { get; set; } = string.Empty;
}

public class SubmitQuizRequestDto
{
    public List<SubmitAnswerDto> Answers { get; set; } = new();
}

public class AnswerReviewItemDto
{
    public Guid StudentAnswerId { get; set; }
    public decimal TeacherFinalPoints { get; set; }
    public string? TeacherFeedback { get; set; }
}

public class ReviewSubmissionRequestDto
{
    public List<AnswerReviewItemDto> AnswerReviews { get; set; } = new();
    public string? OverallTeacherFeedback { get; set; }
}

public class MisconceptionAnalysisRequestDto
{
    public Guid SubmissionId { get; set; }
}

public class StudentAnswerResultDto
{
    public Guid Id { get; set; }
    public Guid QuestionId { get; set; }
    public int OrderIndex { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public string QuestionType { get; set; } = string.Empty;
    public string BloomLevel { get; set; } = string.Empty;
    public string Difficulty { get; set; } = string.Empty;
    public List<string> Options { get; set; } = new();
    public string CorrectAnswer { get; set; } = string.Empty;
    public string? Explanation { get; set; }
    public decimal MaxPoints { get; set; }
    public string StudentAnswer { get; set; } = string.Empty;
    public bool? IsCorrect { get; set; }
    public decimal AwardedPoints { get; set; }
    public decimal? TeacherFinalPoints { get; set; }
    public string? TeacherFeedback { get; set; }
}

public class MisconceptionAnalysisDto
{
    public Guid Id { get; set; }
    public Guid QuizSubmissionId { get; set; }
    public bool IsTeacherApproved { get; set; }
    public bool IsFallback { get; set; }
    public string ModelName { get; set; } = string.Empty;
    public DateTime AnalyzedAt { get; set; }
    public MisconceptionAnalysisAiPayload Analysis { get; set; } = new();
}

public class QuizSubmissionDto
{
    public Guid Id { get; set; }
    public Guid QuizId { get; set; }
    public string QuizTitle { get; set; } = string.Empty;
    public Guid ClassroomId { get; set; }
    public Guid StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public string StudentEmail { get; set; } = string.Empty;
    public DateTime SubmittedAt { get; set; }
    public decimal AutoScore { get; set; }
    public decimal? FinalScore { get; set; }
    public decimal MaxScore { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? TeacherFeedback { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public List<StudentAnswerResultDto> Answers { get; set; } = new();
    public MisconceptionAnalysisDto? LatestMisconceptionAnalysis { get; set; }
}
