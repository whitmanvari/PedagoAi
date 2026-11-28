using PedagoAI.Entities.Classrooms;
using PedagoAI.Entities.Common;
using PedagoAI.Entities.Enums;
using PedagoAI.Entities.Identity;

namespace PedagoAI.Entities.Assessment;

public class QuizSubmission : BaseEntity
{
    public Guid QuizId { get; set; }
    public Guid ClassroomId { get; set; }
    public Guid StudentId { get; set; }
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    public decimal AutoScore { get; set; }
    public decimal? FinalScore { get; set; }
    public decimal MaxScore { get; set; }
    public SubmissionStatus Status { get; set; } = SubmissionStatus.AutoGraded;
    public string? TeacherFeedback { get; set; }
    public DateTime? ApprovedAt { get; set; }

    public Quiz? Quiz { get; set; }
    public Classroom? Classroom { get; set; }
    public ApplicationUser? Student { get; set; }
    public ICollection<StudentAnswer> Answers { get; set; } = new List<StudentAnswer>();
    public ICollection<MisconceptionAnalysis> MisconceptionAnalyses { get; set; } = new List<MisconceptionAnalysis>();
}
