using PedagoAI.Entities.Classrooms;
using PedagoAI.Entities.Common;

namespace PedagoAI.Entities.Assessment;

public class MisconceptionAnalysis : BaseEntity
{
    public Guid QuizSubmissionId { get; set; }
    public Guid QuizId { get; set; }
    public Guid ClassroomId { get; set; }
    public string AnalysisJson { get; set; } = "{}";
    public bool IsTeacherApproved { get; set; }
    public bool IsFallback { get; set; }
    public string ModelName { get; set; } = string.Empty;
    public DateTime AnalyzedAt { get; set; } = DateTime.UtcNow;

    public QuizSubmission? QuizSubmission { get; set; }
    public Quiz? Quiz { get; set; }
    public Classroom? Classroom { get; set; }
}
