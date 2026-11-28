using Microsoft.EntityFrameworkCore;
using PedagoAI.DataAccess.Context;
using PedagoAI.Entities.Assessment;
using PedagoAI.Entities.Enums;

namespace PedagoAI.DataAccess.Repositories;

public class AssessmentRepository : IAssessmentRepository
{
    private readonly PedagoDbContext _context;

    public AssessmentRepository(PedagoDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Quiz>> GetQuizzesByTeacherAsync(
        Guid teacherId,
        ContentStatus? status,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Quizzes
            .AsNoTracking()
            .Include(x => x.Classroom)
            .Include(x => x.LessonPlan)
            .Include(x => x.Questions.OrderBy(q => q.OrderIndex))
            .Include(x => x.Submissions)
            .Where(x => x.TeacherId == teacherId);

        if (status.HasValue)
        {
            query = query.Where(x => x.Status == status.Value);
        }

        return await query.OrderByDescending(x => x.CreatedAt).ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Quiz>> GetPublishedQuizzesByClassroomAsync(
        Guid classroomId,
        CancellationToken cancellationToken = default)
    {
        return await _context.Quizzes
            .AsNoTracking()
            .Include(x => x.Classroom)
            .Include(x => x.Questions.OrderBy(q => q.OrderIndex))
            .Include(x => x.Submissions)
            .Where(x => x.ClassroomId == classroomId && x.Status == ContentStatus.Published)
            .OrderByDescending(x => x.PublishedAt)
            .ToListAsync(cancellationToken);
    }

    public Task<Quiz?> GetQuizDetailByIdAsync(Guid quizId, CancellationToken cancellationToken = default)
    {
        return _context.Quizzes
            .Include(x => x.Classroom)
            .Include(x => x.LessonPlan)
            .Include(x => x.Questions.OrderBy(q => q.OrderIndex))
            .Include(x => x.Submissions)
            .FirstOrDefaultAsync(x => x.Id == quizId, cancellationToken);
    }

    public async Task AddQuizAsync(Quiz quiz, CancellationToken cancellationToken = default)
    {
        await _context.Quizzes.AddAsync(quiz, cancellationToken);
    }

    public void ReplaceQuestions(Quiz quiz, IEnumerable<Question> newQuestions)
    {
        if (quiz.Questions.Count > 0)
        {
            _context.Questions.RemoveRange(quiz.Questions);
            quiz.Questions.Clear();
        }

        foreach (var q in newQuestions)
        {
            quiz.Questions.Add(q);
        }
    }

    public void UpdateQuiz(Quiz quiz)
    {
        _context.Quizzes.Update(quiz);
    }

    public void RemoveQuiz(Quiz quiz)
    {
        _context.Quizzes.Remove(quiz);
    }

    public Task<QuizSubmission?> GetSubmissionByQuizAndStudentAsync(
        Guid quizId,
        Guid studentId,
        CancellationToken cancellationToken = default)
    {
        return _context.QuizSubmissions
            .Include(s => s.Quiz)
            .Include(s => s.Student)
            .Include(s => s.Answers)
                .ThenInclude(a => a.Question)
            .Include(s => s.MisconceptionAnalyses.OrderByDescending(m => m.AnalyzedAt))
            .FirstOrDefaultAsync(s => s.QuizId == quizId && s.StudentId == studentId, cancellationToken);
    }

    public Task<QuizSubmission?> GetSubmissionDetailByIdAsync(
        Guid submissionId,
        CancellationToken cancellationToken = default)
    {
        return _context.QuizSubmissions
            .Include(s => s.Quiz)
            .Include(s => s.Classroom)
            .Include(s => s.Student)
            .Include(s => s.Answers)
                .ThenInclude(a => a.Question)
            .Include(s => s.MisconceptionAnalyses.OrderByDescending(m => m.AnalyzedAt))
            .FirstOrDefaultAsync(s => s.Id == submissionId, cancellationToken);
    }

    public async Task<IReadOnlyList<QuizSubmission>> GetSubmissionsByQuizAsync(
        Guid quizId,
        CancellationToken cancellationToken = default)
    {
        return await _context.QuizSubmissions
            .AsNoTracking()
            .Include(s => s.Quiz)
            .Include(s => s.Student)
            .Include(s => s.Answers)
                .ThenInclude(a => a.Question)
            .Include(s => s.MisconceptionAnalyses.OrderByDescending(m => m.AnalyzedAt))
            .Where(s => s.QuizId == quizId)
            .OrderByDescending(s => s.SubmittedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task AddSubmissionAsync(QuizSubmission submission, CancellationToken cancellationToken = default)
    {
        await _context.QuizSubmissions.AddAsync(submission, cancellationToken);
    }

    public void UpdateSubmission(QuizSubmission submission)
    {
        _context.QuizSubmissions.Update(submission);
    }

    public Task<MisconceptionAnalysis?> GetMisconceptionAnalysisByIdAsync(
        Guid analysisId,
        CancellationToken cancellationToken = default)
    {
        return _context.MisconceptionAnalyses
            .Include(m => m.Quiz)
            .Include(m => m.QuizSubmission)
            .FirstOrDefaultAsync(m => m.Id == analysisId, cancellationToken);
    }

    public async Task AddMisconceptionAnalysisAsync(
        MisconceptionAnalysis analysis,
        CancellationToken cancellationToken = default)
    {
        await _context.MisconceptionAnalyses.AddAsync(analysis, cancellationToken);
    }

    public void UpdateMisconceptionAnalysis(MisconceptionAnalysis analysis)
    {
        _context.MisconceptionAnalyses.Update(analysis);
    }
}
