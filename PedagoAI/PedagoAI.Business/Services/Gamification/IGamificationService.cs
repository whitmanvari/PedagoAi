using PedagoAI.Business.Common;
using PedagoAI.Entities.Assessment;

namespace PedagoAI.Business.Services.Gamification;

public interface IGamificationService
{
    Task<BusinessResult<GamificationProfileOutcome>> GetMyProfileAsync(
        Guid studentId,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<GamificationActionOutcome>> CompleteOnboardingAsync(
        Guid studentId,
        string learningGoal,
        string? studyStyle,
        string? selectedMascotTheme,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<GamificationActionOutcome>> ClaimQuestAsync(
        Guid studentId,
        Guid studentQuestId,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<GamificationActionOutcome>> UnlockRewardAsync(
        Guid studentId,
        Guid rewardItemId,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<GamificationActionOutcome>> EquipRewardAsync(
        Guid studentId,
        Guid rewardItemId,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<ClassroomLeaderboardOutcome>> GetClassroomLeaderboardAsync(
        Guid classroomId,
        Guid userId,
        string role,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<TeacherBonusOutcome>> AwardTeacherBonusAsync(
        Guid classroomId,
        Guid teacherId,
        Guid studentId,
        int xpAmount,
        int coinAmount,
        string reason,
        CancellationToken cancellationToken = default);

    Task RecordQuizSubmissionAsync(
        QuizSubmission submission,
        CancellationToken cancellationToken = default);

    Task RecordSocraticInteractionAsync(
        Guid studentId,
        Guid sessionId,
        Guid classroomId,
        bool offTopicDetected,
        CancellationToken cancellationToken = default);

    Task RecordMisconceptionReviewAsync(
        Guid studentId,
        Guid misconceptionAnalysisId,
        Guid classroomId,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<ClassroomDuelArenaOutcome>> GetClassroomDuelsAsync(
        Guid classroomId,
        Guid userId,
        string role,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<DuelChallengeOutcome>> CreateDuelAsync(
        Guid classroomId,
        Guid challengerId,
        Guid opponentId,
        Guid? quizId,
        string? topicTitle,
        int challengerScore,
        int challengerTimeSeconds,
        int? stakeXp,
        IReadOnlyList<DuelQuestionItem>? providedQuestions,
        CancellationToken cancellationToken = default);

    Task<BusinessResult<AcceptDuelOutcome>> AcceptDuelAsync(
        Guid duelId,
        Guid opponentId,
        int opponentScore,
        int opponentTimeSeconds,
        CancellationToken cancellationToken = default);
}
