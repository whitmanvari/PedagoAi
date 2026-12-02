using System.Text.Json;
using PedagoAI.Business.AI;
using PedagoAI.Business.Common;
using PedagoAI.Business.Privacy;
using PedagoAI.Business.Services.Gamification;
using PedagoAI.DataAccess.Repositories;
using PedagoAI.DataAccess.UnitOfWork;
using PedagoAI.Entities.Assessment;
using PedagoAI.Entities.Common;
using PedagoAI.Entities.Enums;

namespace PedagoAI.Business.Services.Assessment;

public class AssessmentBusinessService : IAssessmentBusinessService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly IAIService _aiService;
    private readonly IAssessmentRepository _assessmentRepository;
    private readonly IClassroomRepository _classroomRepository;
    private readonly ITeachingStudioRepository _studioRepository;
    private readonly DeterministicGradingEngine _gradingEngine;
    private readonly IPiiSanitizerService _piiSanitizer;
    private readonly IGamificationService _gamificationService;
    private readonly IUnitOfWork _unitOfWork;

    public AssessmentBusinessService(
        IAIService aiService,
        IAssessmentRepository assessmentRepository,
        IClassroomRepository classroomRepository,
        ITeachingStudioRepository studioRepository,
        DeterministicGradingEngine gradingEngine,
        IPiiSanitizerService piiSanitizer,
        IGamificationService gamificationService,
        IUnitOfWork unitOfWork)
    {
        _aiService = aiService;
        _assessmentRepository = assessmentRepository;
        _classroomRepository = classroomRepository;
        _studioRepository = studioRepository;
        _gradingEngine = gradingEngine;
        _piiSanitizer = piiSanitizer;
        _gamificationService = gamificationService;
        _unitOfWork = unitOfWork;
    }

    public async Task<BusinessResult<GeneratedQuizOutcome>> GenerateQuizAsync(
        Guid teacherId,
        Guid? lessonPlanId,
        QuizPromptInput input,
        CancellationToken cancellationToken = default)
    {
        if (lessonPlanId.HasValue)
        {
            var lp = await _studioRepository.GetLessonPlanByIdAsync(lessonPlanId.Value, cancellationToken);
            if (lp is null)
                return BusinessResult<GeneratedQuizOutcome>.Failure(404, "RESOURCE_NOT_FOUND", "Bağlı ders planı bulunamadı.");
            if (lp.TeacherId != teacherId)
                return BusinessResult<GeneratedQuizOutcome>.Failure(403, "FORBIDDEN_ACCESS", "Başka bir öğretmenin ders planına bağlantı verilemez.");
        }

        var aiResult = await _aiService.GenerateQuizAsync(teacherId, input, cancellationToken);
        if (!aiResult.IsSuccess || aiResult.Data is null)
        {
            return BusinessResult<GeneratedQuizOutcome>.Failure(
                aiResult.ErrorCode == "HTTP_503" ? 503 : 502,
                aiResult.ErrorCode ?? "AI_PROVIDER_ERROR",
                aiResult.ErrorMessage ?? "Quiz taslağı üretilemedi.");
        }

        var payload = aiResult.Data;
        var quizId = Guid.NewGuid();
        var questions = payload.Questions.Select((q, idx) =>
        {
            var qType = Enum.Parse<QuestionType>(q.QuestionType, true);
            var diff = Enum.Parse<DifficultyLevel>(q.Difficulty, true);
            var bloom = Enum.Parse<BloomLevel>(q.BloomLevel, true);

            return new Question
            {
                Id = Guid.NewGuid(),
                QuizId = quizId,
                OrderIndex = idx + 1,
                QuestionText = q.QuestionText.Trim(),
                QuestionType = qType,
                Difficulty = diff,
                BloomLevel = bloom,
                OptionsJson = qType == QuestionType.ShortAnswer ? null : JsonSerializer.Serialize(q.Options, JsonOptions),
                CorrectAnswer = q.CorrectAnswer.Trim(),
                Points = q.Points > 0 ? q.Points : 10,
                Explanation = string.IsNullOrWhiteSpace(q.Explanation) ? null : q.Explanation.Trim()
            };
        }).ToList();

        var quiz = new Quiz
        {
            Id = quizId,
            TeacherId = teacherId,
            LessonPlanId = lessonPlanId,
            Title = payload.Title.Trim(),
            Subject = input.Subject.Trim(),
            GradeLevel = input.GradeLevel.Trim(),
            Topic = input.Topic.Trim(),
            Instructions = string.IsNullOrWhiteSpace(payload.Instructions) ? null : payload.Instructions.Trim(),
            TotalPoints = questions.Sum(q => q.Points),
            Status = ContentStatus.Draft,
            IsAiGenerated = true,
            BloomSummaryJson = _gradingEngine.SerializeBloomSummary(questions),
            Questions = questions
        };

        await _assessmentRepository.AddQuizAsync(quiz, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var saved = await _assessmentRepository.GetQuizDetailByIdAsync(quiz.Id, cancellationToken) ?? quiz;
        return BusinessResult<GeneratedQuizOutcome>.Success(
            new GeneratedQuizOutcome(saved, aiResult.IsFallback, aiResult.ModelName),
            201,
            "Quiz taslağı oluşturuldu.");
    }

    public async Task<BusinessResult<IReadOnlyList<Quiz>>> GetTeacherQuizzesAsync(
        Guid teacherId,
        ContentStatus? status,
        CancellationToken cancellationToken = default)
    {
        var list = await _assessmentRepository.GetQuizzesByTeacherAsync(teacherId, status, cancellationToken);
        return BusinessResult<IReadOnlyList<Quiz>>.Success(list);
    }

    public async Task<BusinessResult<IReadOnlyList<Quiz>>> GetPublishedQuizzesByClassroomAsync(
        Guid classroomId,
        Guid userId,
        string role,
        CancellationToken cancellationToken = default)
    {
        var classroom = await _classroomRepository.GetDetailByIdAsync(classroomId, cancellationToken);
        if (classroom is null)
            return BusinessResult<IReadOnlyList<Quiz>>.Failure(404, "CLASSROOM_NOT_FOUND", "Sınıf bulunamadı.");

        if (string.Equals(role, AppRoles.Teacher, StringComparison.OrdinalIgnoreCase))
        {
            if (classroom.TeacherId != userId)
                return BusinessResult<IReadOnlyList<Quiz>>.Failure(403, "FORBIDDEN_ACCESS", "Bu sınıfa erişim yetkiniz yok.");
        }
        else if (string.Equals(role, AppRoles.Student, StringComparison.OrdinalIgnoreCase))
        {
            var enrolled = !classroom.IsArchived && classroom.Members.Any(m => m.StudentId == userId && m.IsActive);
            if (!enrolled)
                return BusinessResult<IReadOnlyList<Quiz>>.Failure(403, "FORBIDDEN_ACCESS", "Bu sınıfa kayıtlı değilsiniz.");
        }
        else
        {
            return BusinessResult<IReadOnlyList<Quiz>>.Failure(403, "FORBIDDEN_ACCESS", "Bu sınıfa erişim yetkiniz yok.");
        }

        var quizzes = await _assessmentRepository.GetPublishedQuizzesByClassroomAsync(classroomId, cancellationToken);
        return BusinessResult<IReadOnlyList<Quiz>>.Success(quizzes);
    }

    public async Task<BusinessResult<Quiz>> GetQuizDetailAsync(
        Guid quizId,
        Guid userId,
        string role,
        CancellationToken cancellationToken = default)
    {
        var quiz = await _assessmentRepository.GetQuizDetailByIdAsync(quizId, cancellationToken);
        if (quiz is null)
            return BusinessResult<Quiz>.Failure(404, "RESOURCE_NOT_FOUND", "Quiz bulunamadı.");

        if (string.Equals(role, AppRoles.Teacher, StringComparison.OrdinalIgnoreCase))
        {
            if (quiz.TeacherId != userId)
                return BusinessResult<Quiz>.Failure(403, "FORBIDDEN_ACCESS", "Bu quize erişim yetkiniz yok.");
            return BusinessResult<Quiz>.Success(quiz);
        }

        if (string.Equals(role, AppRoles.Student, StringComparison.OrdinalIgnoreCase))
        {
            if (quiz.Status != ContentStatus.Published || !quiz.ClassroomId.HasValue)
                return BusinessResult<Quiz>.Failure(403, "FORBIDDEN_ACCESS", "Bu quiz henüz yayınlanmamış.");

            var member = await _classroomRepository.GetMemberAsync(quiz.ClassroomId.Value, userId, cancellationToken);
            if (member is null || !member.IsActive)
                return BusinessResult<Quiz>.Failure(403, "FORBIDDEN_ACCESS", "Bu quize erişim yetkiniz yok.");

            return BusinessResult<Quiz>.Success(quiz);
        }

        return BusinessResult<Quiz>.Failure(403, "FORBIDDEN_ACCESS", "Bu quize erişim yetkiniz yok.");
    }

    public async Task<BusinessResult<Quiz>> CreateQuizAsync(
        Guid teacherId,
        Guid? lessonPlanId,
        string title,
        string subject,
        string gradeLevel,
        string topic,
        string? instructions,
        IReadOnlyList<QuestionDraftInput> questions,
        CancellationToken cancellationToken = default)
    {
        if (lessonPlanId.HasValue)
        {
            var lp = await _studioRepository.GetLessonPlanByIdAsync(lessonPlanId.Value, cancellationToken);
            if (lp is null)
                return BusinessResult<Quiz>.Failure(404, "RESOURCE_NOT_FOUND", "Bağlı ders planı bulunamadı.");
            if (lp.TeacherId != teacherId)
                return BusinessResult<Quiz>.Failure(403, "FORBIDDEN_ACCESS", "Başka bir öğretmenin ders planına bağlantı verilemez.");
        }

        var quizId = Guid.NewGuid();
        var entities = MapQuestionEntities(quizId, questions);

        var quiz = new Quiz
        {
            Id = quizId,
            TeacherId = teacherId,
            LessonPlanId = lessonPlanId,
            Title = title.Trim(),
            Subject = subject.Trim(),
            GradeLevel = gradeLevel.Trim(),
            Topic = topic.Trim(),
            Instructions = string.IsNullOrWhiteSpace(instructions) ? null : instructions.Trim(),
            TotalPoints = entities.Sum(q => q.Points),
            Status = ContentStatus.Draft,
            IsAiGenerated = false,
            BloomSummaryJson = _gradingEngine.SerializeBloomSummary(entities),
            Questions = entities
        };

        await _assessmentRepository.AddQuizAsync(quiz, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var saved = await _assessmentRepository.GetQuizDetailByIdAsync(quiz.Id, cancellationToken) ?? quiz;
        return BusinessResult<Quiz>.Success(saved, 201, "Quiz taslağı oluşturuldu.");
    }

    public async Task<BusinessResult<Quiz>> UpdateQuizAsync(
        Guid quizId,
        Guid teacherId,
        string title,
        string? instructions,
        IReadOnlyList<QuestionDraftInput> questions,
        CancellationToken cancellationToken = default)
    {
        var quiz = await _assessmentRepository.GetQuizDetailByIdAsync(quizId, cancellationToken);
        if (quiz is null)
            return BusinessResult<Quiz>.Failure(404, "RESOURCE_NOT_FOUND", "Quiz bulunamadı.");

        if (quiz.TeacherId != teacherId)
            return BusinessResult<Quiz>.Failure(403, "FORBIDDEN_ACCESS", "Yalnızca kendi quizlerinizi düzenleyebilirsiniz.");

        if (quiz.Submissions.Count > 0)
            return BusinessResult<Quiz>.Failure(400, "QUIZ_HAS_SUBMISSIONS", "Öğrenci gönderimi bulunan bir quizin soruları değiştirilemez.");

        quiz.Title = title.Trim();
        quiz.Instructions = string.IsNullOrWhiteSpace(instructions) ? null : instructions.Trim();

        var newQuestions = MapQuestionEntities(quiz.Id, questions);
        _assessmentRepository.ReplaceQuestions(quiz, newQuestions);
        quiz.TotalPoints = newQuestions.Sum(q => q.Points);
        quiz.BloomSummaryJson = _gradingEngine.SerializeBloomSummary(newQuestions);

        _assessmentRepository.UpdateQuiz(quiz);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var updated = await _assessmentRepository.GetQuizDetailByIdAsync(quiz.Id, cancellationToken) ?? quiz;
        return BusinessResult<Quiz>.Success(updated, 200, "Quiz güncellendi.");
    }

    public async Task<BusinessResult<bool>> DeleteQuizAsync(Guid quizId, Guid teacherId, CancellationToken cancellationToken = default)
    {
        var quiz = await _assessmentRepository.GetQuizDetailByIdAsync(quizId, cancellationToken);
        if (quiz is null)
            return BusinessResult<bool>.Failure(404, "RESOURCE_NOT_FOUND", "Quiz bulunamadı.");

        if (quiz.TeacherId != teacherId)
            return BusinessResult<bool>.Failure(403, "FORBIDDEN_ACCESS", "Yalnızca kendi quizlerinizi silebilirsiniz.");

        if (quiz.Submissions.Count > 0)
            return BusinessResult<bool>.Failure(400, "QUIZ_HAS_SUBMISSIONS", "Öğrenci gönderimi bulunan bir quiz silinemez.");

        _assessmentRepository.RemoveQuiz(quiz);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return BusinessResult<bool>.Success(true, 200, "Quiz silindi.");
    }

    public async Task<BusinessResult<Quiz>> ApproveQuizAsync(Guid quizId, Guid teacherId, CancellationToken cancellationToken = default)
    {
        var quiz = await _assessmentRepository.GetQuizDetailByIdAsync(quizId, cancellationToken);
        if (quiz is null)
            return BusinessResult<Quiz>.Failure(404, "RESOURCE_NOT_FOUND", "Quiz bulunamadı.");

        if (quiz.TeacherId != teacherId)
            return BusinessResult<Quiz>.Failure(403, "FORBIDDEN_ACCESS", "Yalnızca kendi quizlerinizi onaylayabilirsiniz.");

        if (quiz.Questions.Count == 0)
            return BusinessResult<Quiz>.Failure(400, "EMPTY_QUIZ", "Sorusu olmayan bir quiz onaylanamaz.");

        if (quiz.Status == ContentStatus.Draft)
        {
            quiz.Status = ContentStatus.Approved;
            quiz.ApprovedAt = DateTime.UtcNow;
            _assessmentRepository.UpdateQuiz(quiz);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return BusinessResult<Quiz>.Success(quiz, 200, "Quiz onaylandı.");
    }

    public async Task<BusinessResult<Quiz>> PublishQuizAsync(
        Guid quizId,
        Guid classroomId,
        Guid teacherId,
        CancellationToken cancellationToken = default)
    {
        var quiz = await _assessmentRepository.GetQuizDetailByIdAsync(quizId, cancellationToken);
        if (quiz is null)
            return BusinessResult<Quiz>.Failure(404, "RESOURCE_NOT_FOUND", "Quiz bulunamadı.");

        if (quiz.TeacherId != teacherId)
            return BusinessResult<Quiz>.Failure(403, "FORBIDDEN_ACCESS", "Yalnızca kendi quizlerinizi yayınlayabilirsiniz.");

        if (quiz.Status == ContentStatus.Draft)
            return BusinessResult<Quiz>.Failure(400, "CONTENT_NOT_APPROVED", "Taslak durumundaki quiz öğretmen onayı olmadan yayınlanamaz.");

        var classroom = await _classroomRepository.GetByIdAsync(classroomId, cancellationToken);
        if (classroom is null)
            return BusinessResult<Quiz>.Failure(404, "CLASSROOM_NOT_FOUND", "Hedef sınıf bulunamadı.");

        if (classroom.TeacherId != teacherId)
            return BusinessResult<Quiz>.Failure(403, "FORBIDDEN_ACCESS", "Yalnızca kendi sınıflarınızda yayınlama yapabilirsiniz.");

        if (classroom.IsArchived)
            return BusinessResult<Quiz>.Failure(400, "CLASSROOM_ARCHIVED", "Arşivlenmiş bir sınıfta quiz yayınlanamaz.");

        quiz.ClassroomId = classroomId;
        quiz.Status = ContentStatus.Published;
        quiz.PublishedAt = DateTime.UtcNow;
        _assessmentRepository.UpdateQuiz(quiz);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var updated = await _assessmentRepository.GetQuizDetailByIdAsync(quiz.Id, cancellationToken) ?? quiz;
        return BusinessResult<Quiz>.Success(updated, 200, "Quiz sınıfta yayınlandı.");
    }

    public async Task<BusinessResult<QuizSubmission>> SubmitQuizAsync(
        Guid quizId,
        Guid studentId,
        IReadOnlyList<StudentAnswerSubmitInput> answers,
        CancellationToken cancellationToken = default)
    {
        var quiz = await _assessmentRepository.GetQuizDetailByIdAsync(quizId, cancellationToken);
        if (quiz is null)
            return BusinessResult<QuizSubmission>.Failure(404, "RESOURCE_NOT_FOUND", "Quiz bulunamadı.");

        if (quiz.Status != ContentStatus.Published || !quiz.ClassroomId.HasValue)
            return BusinessResult<QuizSubmission>.Failure(400, "QUIZ_NOT_PUBLISHED", "Bu quiz şu anda çözüme açık değil.");

        var member = await _classroomRepository.GetMemberAsync(quiz.ClassroomId.Value, studentId, cancellationToken);
        if (member is null || !member.IsActive)
            return BusinessResult<QuizSubmission>.Failure(403, "FORBIDDEN_ACCESS", "Bu sınıfın kayıtlı öğrencisi değilsiniz.");

        var existingSubmission = await _assessmentRepository.GetSubmissionByQuizAndStudentAsync(quizId, studentId, cancellationToken);
        if (existingSubmission is not null)
            return BusinessResult<QuizSubmission>.Failure(409, "DUPLICATE_SUBMISSION", "Bu quizi daha önce gönderdiniz.");

        var answerLookup = answers
            .GroupBy(a => a.QuestionId)
            .ToDictionary(g => g.Key, g => g.Last().AnswerText?.Trim() ?? string.Empty);

        var submissionId = Guid.NewGuid();
        var answerEntities = new List<StudentAnswer>();
        var autoScore = 0m;
        var hasOpenEnded = false;

        foreach (var question in quiz.Questions.OrderBy(q => q.OrderIndex))
        {
            answerLookup.TryGetValue(question.Id, out var studentText);
            studentText ??= string.Empty;

            var graded = _gradingEngine.GradeAnswer(question, studentText);
            autoScore += graded.AwardedPoints;
            if (question.QuestionType == QuestionType.ShortAnswer)
            {
                hasOpenEnded = true;
            }

            answerEntities.Add(new StudentAnswer
            {
                Id = Guid.NewGuid(),
                QuizSubmissionId = submissionId,
                QuestionId = question.Id,
                AnswerText = studentText,
                IsCorrect = graded.IsCorrect,
                AwardedPoints = graded.AwardedPoints
            });
        }

        var submission = new QuizSubmission
        {
            Id = submissionId,
            QuizId = quiz.Id,
            ClassroomId = quiz.ClassroomId.Value,
            StudentId = studentId,
            SubmittedAt = DateTime.UtcNow,
            AutoScore = autoScore,
            FinalScore = hasOpenEnded ? null : autoScore,
            MaxScore = quiz.TotalPoints,
            Status = hasOpenEnded ? SubmissionStatus.PendingTeacherReview : SubmissionStatus.AutoGraded,
            Answers = answerEntities
        };

        await _assessmentRepository.AddSubmissionAsync(submission, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var saved = await _assessmentRepository.GetSubmissionDetailByIdAsync(submission.Id, cancellationToken) ?? submission;
        await _gamificationService.RecordQuizSubmissionAsync(saved, cancellationToken);

        return BusinessResult<QuizSubmission>.Success(saved, 201, "Quiz yanıtlarınız kaydedildi.");
    }

    public async Task<BusinessResult<QuizSubmission>> GetMySubmissionAsync(
        Guid quizId,
        Guid studentId,
        CancellationToken cancellationToken = default)
    {
        var submission = await _assessmentRepository.GetSubmissionByQuizAndStudentAsync(quizId, studentId, cancellationToken);
        if (submission is null)
            return BusinessResult<QuizSubmission>.Failure(404, "SUBMISSION_NOT_FOUND", "Bu quiz için henüz bir gönderiminiz bulunmuyor.");

        var approvedMisconception = submission.MisconceptionAnalyses
            .Where(m => m.IsTeacherApproved)
            .OrderByDescending(m => m.AnalyzedAt)
            .FirstOrDefault();

        if (approvedMisconception is not null)
        {
            await _gamificationService.RecordMisconceptionReviewAsync(
                studentId,
                approvedMisconception.Id,
                submission.ClassroomId,
                cancellationToken);
        }

        return BusinessResult<QuizSubmission>.Success(submission);
    }

    public async Task<BusinessResult<IReadOnlyList<QuizSubmission>>> GetQuizSubmissionsAsync(
        Guid quizId,
        Guid teacherId,
        CancellationToken cancellationToken = default)
    {
        var quiz = await _assessmentRepository.GetQuizDetailByIdAsync(quizId, cancellationToken);
        if (quiz is null)
            return BusinessResult<IReadOnlyList<QuizSubmission>>.Failure(404, "RESOURCE_NOT_FOUND", "Quiz bulunamadı.");

        if (quiz.TeacherId != teacherId)
            return BusinessResult<IReadOnlyList<QuizSubmission>>.Failure(403, "FORBIDDEN_ACCESS", "Yalnızca kendi quizlerinizin gönderimlerini inceleyebilirsiniz.");

        var submissions = await _assessmentRepository.GetSubmissionsByQuizAsync(quizId, cancellationToken);
        return BusinessResult<IReadOnlyList<QuizSubmission>>.Success(submissions);
    }

    public async Task<BusinessResult<QuizSubmission>> GetSubmissionDetailAsync(
        Guid submissionId,
        Guid userId,
        string role,
        CancellationToken cancellationToken = default)
    {
        var submission = await _assessmentRepository.GetSubmissionDetailByIdAsync(submissionId, cancellationToken);
        if (submission is null)
            return BusinessResult<QuizSubmission>.Failure(404, "SUBMISSION_NOT_FOUND", "Gönderim bulunamadı.");

        if (string.Equals(role, AppRoles.Teacher, StringComparison.OrdinalIgnoreCase))
        {
            if (submission.Quiz?.TeacherId != userId)
                return BusinessResult<QuizSubmission>.Failure(403, "FORBIDDEN_ACCESS", "Bu gönderime erişim yetkiniz yok.");
            return BusinessResult<QuizSubmission>.Success(submission);
        }

        if (string.Equals(role, AppRoles.Student, StringComparison.OrdinalIgnoreCase))
        {
            if (submission.StudentId != userId)
                return BusinessResult<QuizSubmission>.Failure(403, "FORBIDDEN_ACCESS", "Yalnızca kendi gönderiminizi görüntüleyebilirsiniz.");

            var approvedMisconception = submission.MisconceptionAnalyses
                .Where(m => m.IsTeacherApproved)
                .OrderByDescending(m => m.AnalyzedAt)
                .FirstOrDefault();

            if (approvedMisconception is not null)
            {
                await _gamificationService.RecordMisconceptionReviewAsync(
                    userId,
                    approvedMisconception.Id,
                    submission.ClassroomId,
                    cancellationToken);
            }

            return BusinessResult<QuizSubmission>.Success(submission);
        }

        return BusinessResult<QuizSubmission>.Failure(403, "FORBIDDEN_ACCESS", "Bu gönderime erişim yetkiniz yok.");
    }

    public async Task<BusinessResult<QuizSubmission>> ReviewSubmissionAsync(
        Guid submissionId,
        Guid teacherId,
        IReadOnlyList<AnswerReviewInput> answerReviews,
        string? overallTeacherFeedback,
        CancellationToken cancellationToken = default)
    {
        var submission = await _assessmentRepository.GetSubmissionDetailByIdAsync(submissionId, cancellationToken);
        if (submission is null)
            return BusinessResult<QuizSubmission>.Failure(404, "SUBMISSION_NOT_FOUND", "Gönderim bulunamadı.");

        if (submission.Quiz?.TeacherId != teacherId)
            return BusinessResult<QuizSubmission>.Failure(403, "FORBIDDEN_ACCESS", "Yalnızca kendi quizlerinizin gönderimlerini değerlendirebilirsiniz.");

        var reviewMap = answerReviews.ToDictionary(r => r.StudentAnswerId, r => r);

        foreach (var answer in submission.Answers)
        {
            if (reviewMap.TryGetValue(answer.Id, out var review))
            {
                var maxPoints = answer.Question?.Points ?? 100m;
                if (review.TeacherFinalPoints < 0 || review.TeacherFinalPoints > maxPoints)
                {
                    return BusinessResult<QuizSubmission>.Failure(
                        400,
                        "INVALID_POINTS",
                        $"Verilen puan 0 ile {maxPoints} arasında olmalıdır.");
                }

                answer.TeacherFinalPoints = review.TeacherFinalPoints;
                answer.TeacherFeedback = string.IsNullOrWhiteSpace(review.TeacherFeedback) ? null : review.TeacherFeedback.Trim();
                if (answer.Question?.QuestionType == QuestionType.ShortAnswer)
                {
                    answer.IsCorrect = review.TeacherFinalPoints >= maxPoints * 0.5m;
                }
            }
        }

        submission.FinalScore = submission.Answers.Sum(a => a.TeacherFinalPoints ?? a.AwardedPoints);
        submission.TeacherFeedback = string.IsNullOrWhiteSpace(overallTeacherFeedback) ? null : overallTeacherFeedback.Trim();
        submission.Status = SubmissionStatus.GradedApproved;
        submission.ApprovedAt = DateTime.UtcNow;

        _assessmentRepository.UpdateSubmission(submission);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var updated = await _assessmentRepository.GetSubmissionDetailByIdAsync(submission.Id, cancellationToken) ?? submission;
        return BusinessResult<QuizSubmission>.Success(updated, 200, "Değerlendirme onaylandı ve öğrenciyle paylaşıldı.");
    }

    public async Task<BusinessResult<MisconceptionAnalysis>> AnalyzeMisconceptionsAsync(
        Guid submissionId,
        Guid teacherId,
        CancellationToken cancellationToken = default)
    {
        var submission = await _assessmentRepository.GetSubmissionDetailByIdAsync(submissionId, cancellationToken);
        if (submission is null || submission.Quiz is null)
            return BusinessResult<MisconceptionAnalysis>.Failure(404, "SUBMISSION_NOT_FOUND", "Gönderim bulunamadı.");

        if (submission.Quiz.TeacherId != teacherId)
            return BusinessResult<MisconceptionAnalysis>.Failure(403, "FORBIDDEN_ACCESS", "Yalnızca kendi quizlerinizin gönderimlerini analiz edebilirsiniz.");

        var studentIdentifiers = new List<string>();
        if (submission.Student is not null)
        {
            studentIdentifiers.Add(submission.Student.FirstName);
            studentIdentifiers.Add(submission.Student.LastName);
            if (!string.IsNullOrWhiteSpace(submission.Student.Email))
                studentIdentifiers.Add(submission.Student.Email);
        }

        var targetAnswers = submission.Answers
            .Where(a => a.Question is not null && (a.IsCorrect == false || a.Question.QuestionType == QuestionType.ShortAnswer))
            .OrderBy(a => a.Question!.OrderIndex)
            .ToList();

        if (targetAnswers.Count == 0)
        {
            targetAnswers = submission.Answers
                .Where(a => a.Question is not null)
                .OrderBy(a => a.Question!.OrderIndex)
                .ToList();
        }

        var anonymizedItems = targetAnswers.Select(a => new MisconceptionAnswerItemInput(
            a.Question!.OrderIndex,
            a.Question.QuestionText,
            a.Question.QuestionType.ToString(),
            a.Question.BloomLevel.ToString(),
            a.Question.CorrectAnswer,
            _piiSanitizer.SanitizeText(
                string.IsNullOrWhiteSpace(a.AnswerText) ? "(Boş bırakıldı)" : a.AnswerText,
                studentIdentifiers),
            a.IsCorrect)).ToList();

        var promptInput = new MisconceptionPromptInput(
            submission.Quiz.Subject,
            submission.Quiz.GradeLevel,
            submission.Quiz.Topic,
            anonymizedItems);

        var aiResult = await _aiService.AnalyzeMisconceptionsAsync(teacherId, promptInput, cancellationToken);
        if (!aiResult.IsSuccess || aiResult.Data is null)
        {
            return BusinessResult<MisconceptionAnalysis>.Failure(
                aiResult.ErrorCode == "HTTP_503" ? 503 : 502,
                aiResult.ErrorCode ?? "AI_PROVIDER_ERROR",
                aiResult.ErrorMessage ?? "Kavram yanılgısı analizi üretilemedi.");
        }

        var analysis = new MisconceptionAnalysis
        {
            Id = Guid.NewGuid(),
            QuizSubmissionId = submission.Id,
            QuizId = submission.QuizId,
            ClassroomId = submission.ClassroomId,
            AnalysisJson = JsonSerializer.Serialize(aiResult.Data, JsonOptions),
            IsTeacherApproved = false,
            IsFallback = aiResult.IsFallback,
            ModelName = aiResult.ModelName,
            AnalyzedAt = DateTime.UtcNow
        };

        await _assessmentRepository.AddMisconceptionAnalysisAsync(analysis, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return BusinessResult<MisconceptionAnalysis>.Success(analysis, 201, "Kavram yanılgısı analizi oluşturuldu.");
    }

    public async Task<BusinessResult<MisconceptionAnalysis>> ApproveMisconceptionAnalysisAsync(
        Guid analysisId,
        Guid teacherId,
        CancellationToken cancellationToken = default)
    {
        var analysis = await _assessmentRepository.GetMisconceptionAnalysisByIdAsync(analysisId, cancellationToken);
        if (analysis is null)
            return BusinessResult<MisconceptionAnalysis>.Failure(404, "RESOURCE_NOT_FOUND", "Analiz kaydı bulunamadı.");

        if (analysis.Quiz?.TeacherId != teacherId)
            return BusinessResult<MisconceptionAnalysis>.Failure(403, "FORBIDDEN_ACCESS", "Yalnızca kendi analizlerinizi onaylayabilirsiniz.");

        analysis.IsTeacherApproved = true;
        _assessmentRepository.UpdateMisconceptionAnalysis(analysis);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return BusinessResult<MisconceptionAnalysis>.Success(analysis, 200, "Kavram yanılgısı geri bildirimi öğrenciyle paylaşıldı.");
    }

    private static List<Question> MapQuestionEntities(Guid quizId, IReadOnlyList<QuestionDraftInput> inputs)
    {
        return inputs.Select((q, idx) => new Question
        {
            Id = Guid.NewGuid(),
            QuizId = quizId,
            OrderIndex = idx + 1,
            QuestionText = q.QuestionText.Trim(),
            QuestionType = q.QuestionType,
            Difficulty = q.Difficulty,
            BloomLevel = q.BloomLevel,
            OptionsJson = q.QuestionType == QuestionType.ShortAnswer
                ? null
                : JsonSerializer.Serialize(q.Options.Select(o => o.Trim()).Where(o => o.Length > 0).ToList(), JsonOptions),
            CorrectAnswer = q.CorrectAnswer.Trim(),
            Points = q.Points > 0 ? q.Points : 10,
            Explanation = string.IsNullOrWhiteSpace(q.Explanation) ? null : q.Explanation.Trim()
        }).ToList();
    }
}
