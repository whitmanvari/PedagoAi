using PedagoAI.Business.AI;
using PedagoAI.Business.Common;
using PedagoAI.Entities.Assessment;
using PedagoAI.Entities.Enums;

namespace PedagoAI.Business.Services.Assessment;

public record GeneratedQuizOutcome(Quiz Quiz, bool IsFallback, string ModelName);

public record QuestionDraftInput(
    string QuestionText,
    QuestionType QuestionType,
    DifficultyLevel Difficulty,
    BloomLevel BloomLevel,
    IReadOnlyList<string> Options,
    string CorrectAnswer,
    decimal Points,
    string? Explanation);

public record StudentAnswerSubmitInput(Guid QuestionId, string AnswerText);

public record AnswerReviewInput(Guid StudentAnswerId, decimal TeacherFinalPoints, string? TeacherFeedback);

public interface IAssessmentBusinessService
{
    Task<BusinessResult<GeneratedQuizOutcome>> GenerateQuizAsync(
        Guid teacherId,
        Guid? lessonPlanId,
        QuizPromptInput input,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<IReadOnlyList<Quiz>>> GetTeacherQuizzesAsync(
        Guid teacherId,
        ContentStatus? status,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<IReadOnlyList<Quiz>>> GetPublishedQuizzesByClassroomAsync(
        Guid classroomId,
        Guid userId,
        string role,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<Quiz>> GetQuizDetailAsync(
        Guid quizId,
        Guid userId,
        string role,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<Quiz>> CreateQuizAsync(
        Guid teacherId,
        Guid? lessonPlanId,
        string title,
        string subject,
        string gradeLevel,
        string topic,
        string? instructions,
        IReadOnlyList<QuestionDraftInput> questions,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<Quiz>> UpdateQuizAsync(
        Guid quizId,
        Guid teacherId,
        string title,
        string? instructions,
        IReadOnlyList<QuestionDraftInput> questions,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<bool>> DeleteQuizAsync(Guid quizId, Guid teacherId, CancellationToken cancellationToken = default);
    Task<BusinessResult<Quiz>> ApproveQuizAsync(Guid quizId, Guid teacherId, CancellationToken cancellationToken = default);
    Task<BusinessResult<Quiz>> PublishQuizAsync(Guid quizId, Guid classroomId, Guid teacherId, CancellationToken cancellationToken = default);

    Task<BusinessResult<QuizSubmission>> SubmitQuizAsync(
        Guid quizId,
        Guid studentId,
        IReadOnlyList<StudentAnswerSubmitInput> answers,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<QuizSubmission>> GetMySubmissionAsync(
        Guid quizId,
        Guid studentId,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<IReadOnlyList<QuizSubmission>>> GetQuizSubmissionsAsync(
        Guid quizId,
        Guid teacherId,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<QuizSubmission>> GetSubmissionDetailAsync(
        Guid submissionId,
        Guid userId,
        string role,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<QuizSubmission>> ReviewSubmissionAsync(
        Guid submissionId,
        Guid teacherId,
        IReadOnlyList<AnswerReviewInput> answerReviews,
        string? overallTeacherFeedback,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<MisconceptionAnalysis>> AnalyzeMisconceptionsAsync(
        Guid submissionId,
        Guid teacherId,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<MisconceptionAnalysis>> ApproveMisconceptionAnalysisAsync(
        Guid analysisId,
        Guid teacherId,
        CancellationToken cancellationToken = default);
}
