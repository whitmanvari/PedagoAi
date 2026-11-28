using PedagoAI.Entities.Common;

namespace PedagoAI.Entities.Assessment;

public class StudentAnswer : BaseEntity
{
    public Guid QuizSubmissionId { get; set; }
    public Guid QuestionId { get; set; }
    public string AnswerText { get; set; } = string.Empty;
    public bool? IsCorrect { get; set; }
    public decimal AwardedPoints { get; set; }
    public decimal? TeacherFinalPoints { get; set; }
    public string? TeacherFeedback { get; set; }

    public QuizSubmission? QuizSubmission { get; set; }
    public Question? Question { get; set; }
}
