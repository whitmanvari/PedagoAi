using PedagoAI.Entities.Assessment;
using PedagoAI.Entities.Enums;

namespace PedagoAI.DataAccess.Repositories;

public interface IAssessmentRepository
{
    Task<IReadOnlyList<Quiz>> GetQuizzesByTeacherAsync(Guid teacherId, ContentStatus? status, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Quiz>> GetPublishedQuizzesByClassroomAsync(Guid classroomId, CancellationToken cancellationToken = default);
    Task<Quiz?> GetQuizDetailByIdAsync(Guid quizId, CancellationToken cancellationToken = default);
    Task AddQuizAsync(Quiz quiz, CancellationToken cancellationToken = default);
    void ReplaceQuestions(Quiz quiz, IEnumerable<Question> newQuestions);
    void UpdateQuiz(Quiz quiz);
    void RemoveQuiz(Quiz quiz);

    Task<QuizSubmission?> GetSubmissionByQuizAndStudentAsync(Guid quizId, Guid studentId, CancellationToken cancellationToken = default);
    Task<QuizSubmission?> GetSubmissionDetailByIdAsync(Guid submissionId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<QuizSubmission>> GetSubmissionsByQuizAsync(Guid quizId, CancellationToken cancellationToken = default);
    Task AddSubmissionAsync(QuizSubmission submission, CancellationToken cancellationToken = default);
    void UpdateSubmission(QuizSubmission submission);

    Task<MisconceptionAnalysis?> GetMisconceptionAnalysisByIdAsync(Guid analysisId, CancellationToken cancellationToken = default);
    Task AddMisconceptionAnalysisAsync(MisconceptionAnalysis analysis, CancellationToken cancellationToken = default);
    void UpdateMisconceptionAnalysis(MisconceptionAnalysis analysis);
}
