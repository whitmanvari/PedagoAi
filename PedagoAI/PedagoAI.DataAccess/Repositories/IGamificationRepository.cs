using PedagoAI.Entities.Enums;
using PedagoAI.Entities.Gamification;

namespace PedagoAI.DataAccess.Repositories;

public interface IGamificationRepository
{
    Task<StudentGamificationProfile?> GetProfileByStudentIdAsync(Guid studentId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<StudentGamificationProfile>> GetProfilesByStudentIdsAsync(IEnumerable<Guid> studentIds, CancellationToken cancellationToken = default);
    Task AddProfileAsync(StudentGamificationProfile profile, CancellationToken cancellationToken = default);
    void UpdateProfile(StudentGamificationProfile profile);

    Task<IReadOnlyList<Badge>> GetActiveBadgesAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<StudentBadge>> GetStudentBadgesAsync(Guid studentId, CancellationToken cancellationToken = default);
    Task<Dictionary<Guid, int>> GetBadgeCountsByStudentIdsAsync(IEnumerable<Guid> studentIds, CancellationToken cancellationToken = default);
    Task AddStudentBadgeAsync(StudentBadge studentBadge, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Quest>> GetActiveQuestsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<StudentQuest>> GetStudentQuestsForPeriodsAsync(Guid studentId, IEnumerable<string> periodKeys, CancellationToken cancellationToken = default);
    Task<StudentQuest?> GetStudentQuestByIdAsync(Guid studentQuestId, CancellationToken cancellationToken = default);
    Task<int> GetCompletedQuestCountByStudentIdsAsync(IEnumerable<Guid> studentIds, CancellationToken cancellationToken = default);
    Task AddStudentQuestsAsync(IEnumerable<StudentQuest> studentQuests, CancellationToken cancellationToken = default);
    void UpdateStudentQuest(StudentQuest studentQuest);

    Task<IReadOnlyList<RewardItem>> GetActiveRewardItemsAsync(CancellationToken cancellationToken = default);
    Task<RewardItem?> GetRewardItemByIdAsync(Guid rewardItemId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<StudentReward>> GetStudentRewardsAsync(Guid studentId, CancellationToken cancellationToken = default);
    Task AddStudentRewardAsync(StudentReward studentReward, CancellationToken cancellationToken = default);
    void UpdateStudentReward(StudentReward studentReward);

    Task AddXpTransactionAsync(XpTransaction transaction, CancellationToken cancellationToken = default);
    Task<bool> HasTransactionAsync(Guid studentId, XpTransactionSource sourceType, Guid referenceId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<XpTransaction>> GetRecentTransactionsAsync(Guid studentId, int take = 15, CancellationToken cancellationToken = default);
    Task<int> GetTotalTeacherBonusXpForClassroomAsync(Guid classroomId, CancellationToken cancellationToken = default);

    Task<int> CountHigherOrderBloomCorrectAnswersAsync(Guid studentId, CancellationToken cancellationToken = default);
    Task<int> CountStudentSocraticMessagesAsync(Guid studentId, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<DuelChallenge>> GetDuelsByClassroomAsync(Guid classroomId, CancellationToken cancellationToken = default);
    Task<DuelChallenge?> GetDuelByIdAsync(Guid duelId, CancellationToken cancellationToken = default);
    Task AddDuelAsync(DuelChallenge duel, CancellationToken cancellationToken = default);
    Task<Dictionary<Guid, (int Wins, int Losses)>> GetClassroomDuelRecordsAsync(Guid classroomId, CancellationToken cancellationToken = default);
}
