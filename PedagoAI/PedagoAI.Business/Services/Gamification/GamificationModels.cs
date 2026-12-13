using PedagoAI.Entities.Gamification;

namespace PedagoAI.Business.Services.Gamification;

public record GamificationProfileOutcome(
    StudentGamificationProfile Profile,
    int LevelStartXp,
    int NextLevelXpRequired,
    double LevelProgressPercentage,
    string LeagueDisplayName,
    IReadOnlyList<BadgeCatalogItemOutcome> Badges,
    IReadOnlyList<StudentQuestItemOutcome> ActiveQuests,
    IReadOnlyList<RewardCatalogItemOutcome> Rewards,
    IReadOnlyList<XpTransaction> RecentTransactions);

public record BadgeCatalogItemOutcome(
    Badge Badge,
    bool IsEarned,
    DateTime? EarnedAt);

public record StudentQuestItemOutcome(
    StudentQuest StudentQuest,
    Quest Quest);

public record RewardCatalogItemOutcome(
    RewardItem RewardItem,
    bool IsUnlocked,
    bool IsEquipped,
    DateTime? UnlockedAt,
    bool CanAfford);

public record GamificationActionOutcome(
    GamificationProfileOutcome Profile,
    int XpGained,
    int CoinsGained,
    IReadOnlyList<string> NewlyEarnedBadges);

public record LeaderboardEntryOutcome(
    int Rank,
    Guid StudentId,
    string StudentName,
    int TotalXp,
    int Coins,
    int Level,
    string Title,
    string League,
    string LeagueDisplayName,
    int CurrentStreak,
    int LongestStreak,
    int BadgeCount,
    int DuelWins,
    int DuelLosses,
    string SelectedMascotTheme,
    DateTime? LastActivityDate,
    bool IsCurrentUser);

public record ClassroomEngagementSummaryOutcome(
    int TotalStudents,
    int ActiveStudentsLast7Days,
    double AverageXp,
    double AverageLevel,
    double AverageStreak,
    int TotalBadgesEarned,
    int TotalQuestsCompleted,
    int TotalBonusXpAwarded,
    Dictionary<string, int> LeagueDistribution);

public record ClassroomLeaderboardOutcome(
    Guid ClassroomId,
    string ClassroomName,
    IReadOnlyList<LeaderboardEntryOutcome> Entries,
    ClassroomEngagementSummaryOutcome EngagementSummary);

public record TeacherBonusOutcome(
    Guid TransactionId,
    Guid ClassroomId,
    Guid StudentId,
    string StudentName,
    int XpAwarded,
    int CoinsAwarded,
    string Reason,
    int NewTotalXp,
    int NewCoins,
    int NewLevel,
    string NewLeagueDisplayName,
    DateTime AwardedAt);

public record DuelQuestionItem(
    int Index,
    string QuestionText,
    IReadOnlyList<string> Options,
    string CorrectAnswer,
    string BloomLevel,
    string? Explanation);

public record DuelChallengeOutcome(
    Guid Id,
    Guid ClassroomId,
    Guid ChallengerId,
    string ChallengerName,
    Guid OpponentId,
    string OpponentName,
    string TopicTitle,
    IReadOnlyList<DuelQuestionItem> Questions,
    int ChallengerScore,
    int ChallengerTimeSeconds,
    int? OpponentScore,
    int? OpponentTimeSeconds,
    Guid? WinnerId,
    string? WinnerName,
    int StakeXp,
    string Status,
    DateTime CreatedAt,
    DateTime? CompletedAt);

public record DuelStandingOutcome(
    int Rank,
    Guid StudentId,
    string StudentName,
    int Wins,
    int Losses,
    int Draws,
    int TotalDuels,
    double WinRate,
    int TotalXp,
    int Level,
    string LeagueDisplayName,
    string SelectedMascotTheme,
    bool IsCurrentUser);

public record DuelOpponentOptionOutcome(
    Guid StudentId,
    string StudentName,
    int TotalXp,
    int Level,
    string LeagueDisplayName,
    string SelectedMascotTheme,
    int Wins,
    int Losses);

public record ClassroomDuelArenaOutcome(
    Guid ClassroomId,
    string ClassroomName,
    IReadOnlyList<DuelChallengeOutcome> IncomingChallenges,
    IReadOnlyList<DuelChallengeOutcome> OutgoingChallenges,
    IReadOnlyList<DuelChallengeOutcome> CompletedDuels,
    IReadOnlyList<DuelStandingOutcome> Standings,
    IReadOnlyList<DuelOpponentOptionOutcome> AvailableOpponents,
    IReadOnlyList<DuelQuestionItem> SampleQuestions);

public record AcceptDuelOutcome(
    DuelChallengeOutcome Duel,
    bool IsDraw,
    int WinnerXpAwarded,
    int WinnerCoinsAwarded,
    IReadOnlyList<string> WinnerNewlyEarnedBadges);
