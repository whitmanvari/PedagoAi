using Microsoft.AspNetCore.Identity;
using PedagoAI.Business.AI;
using PedagoAI.Business.Common;
using PedagoAI.Business.Services.Gamification;
using PedagoAI.DataAccess.Repositories;
using PedagoAI.DataAccess.UnitOfWork;
using PedagoAI.Entities.Common;
using PedagoAI.Entities.Enums;
using PedagoAI.Entities.Identity;
using PedagoAI.Entities.Socratic;

namespace PedagoAI.Business.Services.Socratic;

public class SocraticBusinessService : ISocraticBusinessService
{
    private const int MaxStudentMessagesPerSession = 20;

    private readonly ISocraticRepository _socraticRepository;
    private readonly IClassroomRepository _classroomRepository;
    private readonly IAIService _aiService;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IGamificationService _gamificationService;
    private readonly IUnitOfWork _unitOfWork;

    public SocraticBusinessService(
        ISocraticRepository socraticRepository,
        IClassroomRepository classroomRepository,
        IAIService aiService,
        UserManager<ApplicationUser> userManager,
        IGamificationService gamificationService,
        IUnitOfWork unitOfWork)
    {
        _socraticRepository = socraticRepository;
        _classroomRepository = classroomRepository;
        _aiService = aiService;
        _userManager = userManager;
        _gamificationService = gamificationService;
        _unitOfWork = unitOfWork;
    }

    public async Task<BusinessResult<SocraticMessageExchangeOutcome>> StartSessionAsync(
        Guid studentId,
        Guid classroomId,
        string topicContext,
        string initialQuestion,
        CancellationToken cancellationToken = default)
    {
        var classroom = await _classroomRepository.GetByIdAsync(classroomId, cancellationToken: cancellationToken);
        if (classroom is null)
            return BusinessResult<SocraticMessageExchangeOutcome>.Failure(404, "CLASSROOM_NOT_FOUND", "Sınıf bulunamadı.");

        if (classroom.IsArchived)
            return BusinessResult<SocraticMessageExchangeOutcome>.Failure(400, "CLASSROOM_ARCHIVED", "Arşivlenmiş sınıfta Sokratik oturum başlatılamaz.");

        var member = await _classroomRepository.GetMemberAsync(classroomId, studentId, cancellationToken);
        if (member is null || !member.IsActive)
            return BusinessResult<SocraticMessageExchangeOutcome>.Failure(403, "FORBIDDEN", "Bu sınıfa aktif kaydınız bulunmuyor.");

        if (!classroom.IsSocraticAssistantEnabled)
        {
            return BusinessResult<SocraticMessageExchangeOutcome>.Failure(
                403,
                "SOCRATIC_DISABLED",
                "Öğretmen bu sınıf için Sokratik AI Öğrenme Asistanını henüz etkinleştirmemiş.");
        }

        var identifiers = await GetStudentIdentifiersAsync(studentId);
        var cleanTopic = topicContext.Trim();
        var cleanQuestion = initialQuestion.Trim();

        var aiResult = await _aiService.GenerateSocraticReplyAsync(
            studentId,
            new SocraticPromptInput(
                classroom.Subject,
                classroom.GradeLevel,
                cleanTopic,
                cleanQuestion,
                Array.Empty<SocraticHistoryTurnInput>(),
                identifiers),
            cancellationToken);

        if (!aiResult.IsSuccess || aiResult.Data is null)
        {
            return BusinessResult<SocraticMessageExchangeOutcome>.Failure(
                502,
                aiResult.ErrorCode ?? "AI_GENERATION_FAILED",
                aiResult.ErrorMessage ?? "Sokratik asistan şu anda yanıt üretemedi.");
        }

        var now = DateTime.UtcNow;
        var session = new SocraticSession
        {
            ClassroomId = classroomId,
            StudentId = studentId,
            TopicContext = cleanTopic,
            StartedAt = now,
            LastMessageAt = now,
            IsClosed = false
        };

        var studentMsg = new SocraticMessage
        {
            SocraticSessionId = session.Id,
            SenderRole = SocraticSenderRole.Student,
            MessageText = cleanQuestion
        };

        var assistantMsg = new SocraticMessage
        {
            SocraticSessionId = session.Id,
            SenderRole = SocraticSenderRole.Assistant,
            MessageText = aiResult.Data.GuidanceMessage.Trim(),
            GuidingQuestion = aiResult.Data.GuidingQuestion.Trim(),
            HintLevel = aiResult.Data.HintLevel,
            OffTopicDetected = aiResult.Data.OffTopicDetected
        };

        session.Messages.Add(studentMsg);
        session.Messages.Add(assistantMsg);

        await _socraticRepository.AddSessionAsync(session, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _gamificationService.RecordSocraticInteractionAsync(
            studentId,
            session.Id,
            classroomId,
            assistantMsg.OffTopicDetected,
            cancellationToken);

        session.Classroom = classroom;
        return BusinessResult<SocraticMessageExchangeOutcome>.Success(
            new SocraticMessageExchangeOutcome(session, studentMsg, assistantMsg, aiResult.IsFallback, aiResult.ModelName),
            201,
            "Sokratik öğrenme oturumu başlatıldı.");
    }

    public async Task<BusinessResult<SocraticMessageExchangeOutcome>> SendMessageAsync(
        Guid sessionId,
        Guid studentId,
        string messageText,
        CancellationToken cancellationToken = default)
    {
        var session = await _socraticRepository.GetSessionByIdAsync(sessionId, includeMessages: true, cancellationToken);
        if (session is null)
            return BusinessResult<SocraticMessageExchangeOutcome>.Failure(404, "SESSION_NOT_FOUND", "Sokratik oturum bulunamadı.");

        if (session.StudentId != studentId)
            return BusinessResult<SocraticMessageExchangeOutcome>.Failure(403, "FORBIDDEN", "Bu Sokratik oturuma mesaj gönderme yetkiniz yok.");

        if (session.IsClosed)
            return BusinessResult<SocraticMessageExchangeOutcome>.Failure(400, "SESSION_CLOSED", "Bu oturum kapatılmıştır. Yeni bir oturum başlatabilirsiniz.");

        if (session.Classroom is null || session.Classroom.IsArchived || !session.Classroom.IsSocraticAssistantEnabled)
        {
            return BusinessResult<SocraticMessageExchangeOutcome>.Failure(
                403,
                "SOCRATIC_DISABLED",
                "Bu sınıf için Sokratik AI Öğrenme Asistanı şu anda kapalı.");
        }

        var member = await _classroomRepository.GetMemberAsync(session.ClassroomId, studentId, cancellationToken);
        if (member is null || !member.IsActive)
            return BusinessResult<SocraticMessageExchangeOutcome>.Failure(403, "FORBIDDEN", "Bu sınıfa aktif kaydınız bulunmuyor.");

        var studentMsgCount = session.Messages.Count(m => m.SenderRole == SocraticSenderRole.Student);
        if (studentMsgCount >= MaxStudentMessagesPerSession)
        {
            return BusinessResult<SocraticMessageExchangeOutcome>.Failure(
                429,
                "SESSION_MESSAGE_LIMIT",
                $"Bir Sokratik oturumda en fazla {MaxStudentMessagesPerSession} öğrenci mesajı gönderilebilir. Yeni bir oturum başlatabilirsiniz.");
        }

        var history = session.Messages
            .OrderBy(m => m.CreatedAt)
            .TakeLast(8)
            .Select(m => new SocraticHistoryTurnInput(
                m.SenderRole.ToString(),
                string.IsNullOrWhiteSpace(m.GuidingQuestion)
                    ? m.MessageText
                    : $"{m.MessageText} {m.GuidingQuestion}"))
            .ToList();

        var identifiers = await GetStudentIdentifiersAsync(studentId);
        var cleanMessage = messageText.Trim();

        var aiResult = await _aiService.GenerateSocraticReplyAsync(
            studentId,
            new SocraticPromptInput(
                session.Classroom.Subject,
                session.Classroom.GradeLevel,
                session.TopicContext,
                cleanMessage,
                history,
                identifiers),
            cancellationToken);

        if (!aiResult.IsSuccess || aiResult.Data is null)
        {
            return BusinessResult<SocraticMessageExchangeOutcome>.Failure(
                502,
                aiResult.ErrorCode ?? "AI_GENERATION_FAILED",
                aiResult.ErrorMessage ?? "Sokratik asistan şu anda yanıt üretemedi.");
        }

        var studentMsg = new SocraticMessage
        {
            SocraticSessionId = session.Id,
            SenderRole = SocraticSenderRole.Student,
            MessageText = cleanMessage
        };

        var assistantMsg = new SocraticMessage
        {
            SocraticSessionId = session.Id,
            SenderRole = SocraticSenderRole.Assistant,
            MessageText = aiResult.Data.GuidanceMessage.Trim(),
            GuidingQuestion = aiResult.Data.GuidingQuestion.Trim(),
            HintLevel = aiResult.Data.HintLevel,
            OffTopicDetected = aiResult.Data.OffTopicDetected
        };

        await _socraticRepository.AddMessageAsync(studentMsg, cancellationToken);
        await _socraticRepository.AddMessageAsync(assistantMsg, cancellationToken);
        session.LastMessageAt = DateTime.UtcNow;
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _gamificationService.RecordSocraticInteractionAsync(
            studentId,
            session.Id,
            session.ClassroomId,
            assistantMsg.OffTopicDetected,
            cancellationToken);

        session.Messages.Add(studentMsg);
        session.Messages.Add(assistantMsg);

        return BusinessResult<SocraticMessageExchangeOutcome>.Success(
            new SocraticMessageExchangeOutcome(session, studentMsg, assistantMsg, aiResult.IsFallback, aiResult.ModelName));
    }

    public async Task<BusinessResult<IReadOnlyList<SocraticSession>>> GetSessionsAsync(
        Guid userId,
        string role,
        Guid? classroomId,
        CancellationToken cancellationToken = default)
    {
        if (role == AppRoles.Student)
        {
            var sessions = await _socraticRepository.GetSessionsByStudentAsync(userId, classroomId, cancellationToken);
            return BusinessResult<IReadOnlyList<SocraticSession>>.Success(sessions);
        }

        if (role == AppRoles.Teacher)
        {
            if (!classroomId.HasValue)
                return BusinessResult<IReadOnlyList<SocraticSession>>.Failure(400, "CLASSROOM_REQUIRED", "Öğretmen görünümü için sınıf seçimi zorunludur.");

            var classroom = await _classroomRepository.GetByIdAsync(classroomId.Value, cancellationToken: cancellationToken);
            if (classroom is null)
                return BusinessResult<IReadOnlyList<SocraticSession>>.Failure(404, "CLASSROOM_NOT_FOUND", "Sınıf bulunamadı.");

            if (classroom.TeacherId != userId)
                return BusinessResult<IReadOnlyList<SocraticSession>>.Failure(403, "FORBIDDEN", "Bu sınıfın Sokratik oturumlarına erişim yetkiniz yok.");

            var sessions = await _socraticRepository.GetSessionsByClassroomAsync(classroomId.Value, cancellationToken);
            return BusinessResult<IReadOnlyList<SocraticSession>>.Success(sessions);
        }

        return BusinessResult<IReadOnlyList<SocraticSession>>.Failure(403, "FORBIDDEN", "Bu kaynağa erişim yetkiniz yok.");
    }

    public async Task<BusinessResult<SocraticSession>> GetSessionDetailAsync(
        Guid sessionId,
        Guid userId,
        string role,
        CancellationToken cancellationToken = default)
    {
        var session = await _socraticRepository.GetSessionByIdAsync(sessionId, includeMessages: true, cancellationToken);
        if (session is null)
            return BusinessResult<SocraticSession>.Failure(404, "SESSION_NOT_FOUND", "Sokratik oturum bulunamadı.");

        if (role == AppRoles.Student && session.StudentId != userId)
            return BusinessResult<SocraticSession>.Failure(403, "FORBIDDEN", "Bu oturumu görüntüleme yetkiniz yok.");

        if (role == AppRoles.Teacher && (session.Classroom is null || session.Classroom.TeacherId != userId))
            return BusinessResult<SocraticSession>.Failure(403, "FORBIDDEN", "Bu sınıfın oturumunu görüntüleme yetkiniz yok.");

        return BusinessResult<SocraticSession>.Success(session);
    }

    public async Task<BusinessResult<SocraticSession>> CloseSessionAsync(
        Guid sessionId,
        Guid userId,
        string role,
        CancellationToken cancellationToken = default)
    {
        var session = await _socraticRepository.GetSessionByIdAsync(sessionId, includeMessages: true, cancellationToken);
        if (session is null)
            return BusinessResult<SocraticSession>.Failure(404, "SESSION_NOT_FOUND", "Sokratik oturum bulunamadı.");

        if (role == AppRoles.Student && session.StudentId != userId)
            return BusinessResult<SocraticSession>.Failure(403, "FORBIDDEN", "Bu oturumu kapatma yetkiniz yok.");

        if (role == AppRoles.Teacher && (session.Classroom is null || session.Classroom.TeacherId != userId))
            return BusinessResult<SocraticSession>.Failure(403, "FORBIDDEN", "Bu oturumu kapatma yetkiniz yok.");

        session.IsClosed = true;
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return BusinessResult<SocraticSession>.Success(session, 200, "Sokratik oturum kapatıldı.");
    }

    private async Task<IReadOnlyList<string>> GetStudentIdentifiersAsync(Guid studentId)
    {
        var user = await _userManager.FindByIdAsync(studentId.ToString());
        if (user is null)
            return [studentId.ToString()];

        var list = new List<string> { studentId.ToString() };
        if (!string.IsNullOrWhiteSpace(user.FirstName)) list.Add(user.FirstName);
        if (!string.IsNullOrWhiteSpace(user.LastName)) list.Add(user.LastName);
        if (!string.IsNullOrWhiteSpace(user.Email)) list.Add(user.Email);
        return list;
    }
}
