namespace PedagoAI.Application.DTOs.Gamification;

public class GamificationProfileDto
{
    public Guid StudentId { get; set; }
    public int TotalXp { get; set; }
    public int Coins { get; set; }
    public int Level { get; set; }
    public string Title { get; set; } = string.Empty;
    public string League { get; set; } = string.Empty;
    public string LeagueDisplayName { get; set; } = string.Empty;
    public int LevelStartXp { get; set; }
    public int CurrentLevelXp { get; set; }
    public int NextLevelXpRequired { get; set; }
    public double LevelProgressPercentage { get; set; }
    public int CurrentStreak { get; set; }
    public int LongestStreak { get; set; }
    public DateTime? LastActivityDate { get; set; }
    public string? LearningGoal { get; set; }
    public string? StudyStyle { get; set; }
    public string SelectedMascotTheme { get; set; } = "default";
    public string? EquippedFrameKey { get; set; }
    public string? EquippedAccessoryKey { get; set; }
    public bool HasCompletedOnboarding { get; set; }
    public int EarnedBadgeCount { get; set; }
    public int TotalBadgeCount { get; set; }
    public List<BadgeItemDto> Badges { get; set; } = new();
    public List<StudentQuestDto> ActiveQuests { get; set; } = new();
    public List<RewardItemDto> Rewards { get; set; } = new();
    public List<XpTransactionDto> RecentTransactions { get; set; } = new();
}

public class BadgeItemDto
{
    public Guid BadgeId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string IconKey { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int XpBonus { get; set; }
    public int CoinBonus { get; set; }
    public bool IsEarned { get; set; }
    public DateTime? EarnedAt { get; set; }
}

public class StudentQuestDto
{
    public Guid StudentQuestId { get; set; }
    public Guid QuestId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Period { get; set; } = string.Empty;
    public string PeriodKey { get; set; } = string.Empty;
    public string TriggerType { get; set; } = string.Empty;
    public int TargetCount { get; set; }
    public int CurrentCount { get; set; }
    public double ProgressPercentage { get; set; }
    public int XpReward { get; set; }
    public int CoinReward { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime? CompletedAt { get; set; }
    public bool IsClaimed { get; set; }
    public DateTime? ClaimedAt { get; set; }
}

public class RewardItemDto
{
    public Guid RewardItemId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string PreviewKey { get; set; } = string.Empty;
    public int CoinCost { get; set; }
    public bool IsUnlocked { get; set; }
    public bool IsEquipped { get; set; }
    public DateTime? UnlockedAt { get; set; }
    public bool CanAfford { get; set; }
}

public class XpTransactionDto
{
    public Guid Id { get; set; }
    public int XpDelta { get; set; }
    public int CoinDelta { get; set; }
    public string SourceType { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public string? AwardedByName { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class GamificationActionResultDto
{
    public GamificationProfileDto Profile { get; set; } = new();
    public int XpGained { get; set; }
    public int CoinsGained { get; set; }
    public List<string> NewlyEarnedBadges { get; set; } = new();
}

public class CompleteOnboardingRequestDto
{
    public string LearningGoal { get; set; } = string.Empty;
    public string? StudyStyle { get; set; }
    public string? SelectedMascotTheme { get; set; }
}

public class AwardBonusXpRequestDto
{
    public Guid StudentId { get; set; }
    public int XpAmount { get; set; } = 25;
    public int? CoinAmount { get; set; }
    public string Reason { get; set; } = string.Empty;
}

public class ClassroomLeaderboardDto
{
    public Guid ClassroomId { get; set; }
    public string ClassroomName { get; set; } = string.Empty;
    public List<LeaderboardEntryDto> Entries { get; set; } = new();
    public ClassroomEngagementSummaryDto EngagementSummary { get; set; } = new();
}

public class LeaderboardEntryDto
{
    public int Rank { get; set; }
    public Guid StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public int TotalXp { get; set; }
    public int Coins { get; set; }
    public int Level { get; set; }
    public string Title { get; set; } = string.Empty;
    public string League { get; set; } = string.Empty;
    public string LeagueDisplayName { get; set; } = string.Empty;
    public int CurrentStreak { get; set; }
    public int LongestStreak { get; set; }
    public int BadgeCount { get; set; }
    public int DuelWins { get; set; }
    public int DuelLosses { get; set; }
    public string SelectedMascotTheme { get; set; } = "default";
    public DateTime? LastActivityDate { get; set; }
    public bool IsCurrentUser { get; set; }
}

public class ClassroomEngagementSummaryDto
{
    public int TotalStudents { get; set; }
    public int ActiveStudentsLast7Days { get; set; }
    public double AverageXp { get; set; }
    public double AverageLevel { get; set; }
    public double AverageStreak { get; set; }
    public int TotalBadgesEarned { get; set; }
    public int TotalQuestsCompleted { get; set; }
    public int TotalBonusXpAwarded { get; set; }
    public Dictionary<string, int> LeagueDistribution { get; set; } = new();
}

public class TeacherBonusResultDto
{
    public Guid TransactionId { get; set; }
    public Guid ClassroomId { get; set; }
    public Guid StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public int XpAwarded { get; set; }
    public int CoinsAwarded { get; set; }
    public string Reason { get; set; } = string.Empty;
    public int NewTotalXp { get; set; }
    public int NewCoins { get; set; }
    public int NewLevel { get; set; }
    public string NewLeagueDisplayName { get; set; } = string.Empty;
    public DateTime AwardedAt { get; set; }
}

public class DuelQuestionDto
{
    public int Index { get; set; }
    public string QuestionText { get; set; } = string.Empty;
    public List<string> Options { get; set; } = new();
    public string CorrectAnswer { get; set; } = string.Empty;
    public string BloomLevel { get; set; } = string.Empty;
    public string? Explanation { get; set; }
}

public class DuelChallengeDto
{
    public Guid Id { get; set; }
    public Guid ClassroomId { get; set; }
    public Guid ChallengerId { get; set; }
    public string ChallengerName { get; set; } = string.Empty;
    public Guid OpponentId { get; set; }
    public string OpponentName { get; set; } = string.Empty;
    public string TopicTitle { get; set; } = string.Empty;
    public List<DuelQuestionDto> Questions { get; set; } = new();
    public int ChallengerScore { get; set; }
    public int ChallengerTimeSeconds { get; set; }
    public int? OpponentScore { get; set; }
    public int? OpponentTimeSeconds { get; set; }
    public Guid? WinnerId { get; set; }
    public string? WinnerName { get; set; }
    public int StakeXp { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
}

public class DuelStandingDto
{
    public int Rank { get; set; }
    public Guid StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public int Wins { get; set; }
    public int Losses { get; set; }
    public int Draws { get; set; }
    public int TotalDuels { get; set; }
    public double WinRate { get; set; }
    public int TotalXp { get; set; }
    public int Level { get; set; }
    public string LeagueDisplayName { get; set; } = string.Empty;
    public string SelectedMascotTheme { get; set; } = "default";
    public bool IsCurrentUser { get; set; }
}

public class DuelOpponentOptionDto
{
    public Guid StudentId { get; set; }
    public string StudentName { get; set; } = string.Empty;
    public int TotalXp { get; set; }
    public int Level { get; set; }
    public string LeagueDisplayName { get; set; } = string.Empty;
    public string SelectedMascotTheme { get; set; } = "default";
    public int Wins { get; set; }
    public int Losses { get; set; }
}

public class ClassroomDuelArenaDto
{
    public Guid ClassroomId { get; set; }
    public string ClassroomName { get; set; } = string.Empty;
    public List<DuelChallengeDto> IncomingChallenges { get; set; } = new();
    public List<DuelChallengeDto> OutgoingChallenges { get; set; } = new();
    public List<DuelChallengeDto> CompletedDuels { get; set; } = new();
    public List<DuelStandingDto> Standings { get; set; } = new();
    public List<DuelOpponentOptionDto> AvailableOpponents { get; set; } = new();
    public List<DuelQuestionDto> SampleQuestions { get; set; } = new();
}

public class CreateDuelRequestDto
{
    public Guid OpponentId { get; set; }
    public Guid? QuizId { get; set; }
    public string? TopicTitle { get; set; }
    public int ChallengerScore { get; set; }
    public int ChallengerTimeSeconds { get; set; }
    public int? StakeXp { get; set; }
    public List<DuelQuestionDto>? Questions { get; set; }
}

public class AcceptDuelRequestDto
{
    public int OpponentScore { get; set; }
    public int OpponentTimeSeconds { get; set; }
}

public class AcceptDuelResultDto
{
    public DuelChallengeDto Duel { get; set; } = new();
    public bool IsDraw { get; set; }
    public int WinnerXpAwarded { get; set; }
    public int WinnerCoinsAwarded { get; set; }
    public List<string> WinnerNewlyEarnedBadges { get; set; } = new();
}
