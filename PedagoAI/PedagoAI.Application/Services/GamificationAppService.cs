using FluentValidation;
using PedagoAI.Application.Common;
using PedagoAI.Application.DTOs.Gamification;
using PedagoAI.Business.Services.Gamification;
using PedagoAI.Entities.Enums;

namespace PedagoAI.Application.Services;

public interface IGamificationAppService
{
    Task<ApplicationResult<GamificationProfileDto>> GetMyProfileAsync(
        Guid studentId,
        CancellationToken cancellationToken = default);

    Task<ApplicationResult<GamificationActionResultDto>> CompleteOnboardingAsync(
        Guid studentId,
        CompleteOnboardingRequestDto request,
        CancellationToken cancellationToken = default);

    Task<ApplicationResult<GamificationActionResultDto>> ClaimQuestAsync(
        Guid studentId,
        Guid studentQuestId,
        CancellationToken cancellationToken = default);

    Task<ApplicationResult<GamificationActionResultDto>> UnlockRewardAsync(
        Guid studentId,
        Guid rewardItemId,
        CancellationToken cancellationToken = default);

    Task<ApplicationResult<GamificationActionResultDto>> EquipRewardAsync(
        Guid studentId,
        Guid rewardItemId,
        CancellationToken cancellationToken = default);

    Task<ApplicationResult<ClassroomLeaderboardDto>> GetClassroomLeaderboardAsync(
        Guid classroomId,
        Guid userId,
        string role,
        CancellationToken cancellationToken = default);

    Task<ApplicationResult<TeacherBonusResultDto>> AwardTeacherBonusAsync(
        Guid classroomId,
        Guid teacherId,
        AwardBonusXpRequestDto request,
        CancellationToken cancellationToken = default);

    Task<ApplicationResult<ClassroomDuelArenaDto>> GetClassroomDuelsAsync(
        Guid classroomId,
        Guid userId,
        string role,
        CancellationToken cancellationToken = default);

    Task<ApplicationResult<DuelChallengeDto>> CreateDuelAsync(
        Guid classroomId,
        Guid challengerId,
        CreateDuelRequestDto request,
        CancellationToken cancellationToken = default);

    Task<ApplicationResult<AcceptDuelResultDto>> AcceptDuelAsync(
        Guid duelId,
        Guid opponentId,
        AcceptDuelRequestDto request,
        CancellationToken cancellationToken = default);
}

public class GamificationAppService : IGamificationAppService
{
    private readonly IGamificationService _gamificationService;
    private readonly IValidator<CompleteOnboardingRequestDto> _onboardingValidator;
    private readonly IValidator<AwardBonusXpRequestDto> _bonusValidator;
    private readonly IValidator<CreateDuelRequestDto> _createDuelValidator;
    private readonly IValidator<AcceptDuelRequestDto> _acceptDuelValidator;

    public GamificationAppService(
        IGamificationService gamificationService,
        IValidator<CompleteOnboardingRequestDto> onboardingValidator,
        IValidator<AwardBonusXpRequestDto> bonusValidator,
        IValidator<CreateDuelRequestDto> createDuelValidator,
        IValidator<AcceptDuelRequestDto> acceptDuelValidator)
    {
        _gamificationService = gamificationService;
        _onboardingValidator = onboardingValidator;
        _bonusValidator = bonusValidator;
        _createDuelValidator = createDuelValidator;
        _acceptDuelValidator = acceptDuelValidator;
    }

    public async Task<ApplicationResult<GamificationProfileDto>> GetMyProfileAsync(
        Guid studentId,
        CancellationToken cancellationToken = default)
    {
        var result = await _gamificationService.GetMyProfileAsync(studentId, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
            return Failure<GamificationProfileDto>(result.StatusCode, result.ErrorCode, result.Message);

        return new ApplicationResult<GamificationProfileDto>(
            result.StatusCode,
            ApiResponse<GamificationProfileDto>.Ok(MapProfile(result.Data), result.Message));
    }

    public async Task<ApplicationResult<GamificationActionResultDto>> CompleteOnboardingAsync(
        Guid studentId,
        CompleteOnboardingRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _onboardingValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return ValidationError<GamificationActionResultDto>(validation.ToDictionary());

        var result = await _gamificationService.CompleteOnboardingAsync(
            studentId,
            request.LearningGoal,
            request.StudyStyle,
            request.SelectedMascotTheme,
            cancellationToken);

        if (!result.IsSuccess || result.Data is null)
            return Failure<GamificationActionResultDto>(result.StatusCode, result.ErrorCode, result.Message);

        return new ApplicationResult<GamificationActionResultDto>(
            result.StatusCode,
            ApiResponse<GamificationActionResultDto>.Ok(MapAction(result.Data), result.Message));
    }

    public async Task<ApplicationResult<GamificationActionResultDto>> ClaimQuestAsync(
        Guid studentId,
        Guid studentQuestId,
        CancellationToken cancellationToken = default)
    {
        var result = await _gamificationService.ClaimQuestAsync(studentId, studentQuestId, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
            return Failure<GamificationActionResultDto>(result.StatusCode, result.ErrorCode, result.Message);

        return new ApplicationResult<GamificationActionResultDto>(
            result.StatusCode,
            ApiResponse<GamificationActionResultDto>.Ok(MapAction(result.Data), result.Message));
    }

    public async Task<ApplicationResult<GamificationActionResultDto>> UnlockRewardAsync(
        Guid studentId,
        Guid rewardItemId,
        CancellationToken cancellationToken = default)
    {
        var result = await _gamificationService.UnlockRewardAsync(studentId, rewardItemId, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
            return Failure<GamificationActionResultDto>(result.StatusCode, result.ErrorCode, result.Message);

        return new ApplicationResult<GamificationActionResultDto>(
            result.StatusCode,
            ApiResponse<GamificationActionResultDto>.Ok(MapAction(result.Data), result.Message));
    }

    public async Task<ApplicationResult<GamificationActionResultDto>> EquipRewardAsync(
        Guid studentId,
        Guid rewardItemId,
        CancellationToken cancellationToken = default)
    {
        var result = await _gamificationService.EquipRewardAsync(studentId, rewardItemId, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
            return Failure<GamificationActionResultDto>(result.StatusCode, result.ErrorCode, result.Message);

        return new ApplicationResult<GamificationActionResultDto>(
            result.StatusCode,
            ApiResponse<GamificationActionResultDto>.Ok(MapAction(result.Data), result.Message));
    }

    public async Task<ApplicationResult<ClassroomLeaderboardDto>> GetClassroomLeaderboardAsync(
        Guid classroomId,
        Guid userId,
        string role,
        CancellationToken cancellationToken = default)
    {
        var result = await _gamificationService.GetClassroomLeaderboardAsync(classroomId, userId, role, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
            return Failure<ClassroomLeaderboardDto>(result.StatusCode, result.ErrorCode, result.Message);

        var data = result.Data;
        var dto = new ClassroomLeaderboardDto
        {
            ClassroomId = data.ClassroomId,
            ClassroomName = data.ClassroomName,
            Entries = data.Entries.Select(e => new LeaderboardEntryDto
            {
                Rank = e.Rank,
                StudentId = e.StudentId,
                StudentName = e.StudentName,
                TotalXp = e.TotalXp,
                Coins = e.Coins,
                Level = e.Level,
                Title = e.Title,
                League = e.League,
                LeagueDisplayName = e.LeagueDisplayName,
                CurrentStreak = e.CurrentStreak,
                LongestStreak = e.LongestStreak,
                BadgeCount = e.BadgeCount,
                DuelWins = e.DuelWins,
                DuelLosses = e.DuelLosses,
                SelectedMascotTheme = e.SelectedMascotTheme,
                LastActivityDate = e.LastActivityDate,
                IsCurrentUser = e.IsCurrentUser
            }).ToList(),
            EngagementSummary = new ClassroomEngagementSummaryDto
            {
                TotalStudents = data.EngagementSummary.TotalStudents,
                ActiveStudentsLast7Days = data.EngagementSummary.ActiveStudentsLast7Days,
                AverageXp = data.EngagementSummary.AverageXp,
                AverageLevel = data.EngagementSummary.AverageLevel,
                AverageStreak = data.EngagementSummary.AverageStreak,
                TotalBadgesEarned = data.EngagementSummary.TotalBadgesEarned,
                TotalQuestsCompleted = data.EngagementSummary.TotalQuestsCompleted,
                TotalBonusXpAwarded = data.EngagementSummary.TotalBonusXpAwarded,
                LeagueDistribution = data.EngagementSummary.LeagueDistribution
            }
        };

        return new ApplicationResult<ClassroomLeaderboardDto>(200, ApiResponse<ClassroomLeaderboardDto>.Ok(dto));
    }

    public async Task<ApplicationResult<TeacherBonusResultDto>> AwardTeacherBonusAsync(
        Guid classroomId,
        Guid teacherId,
        AwardBonusXpRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _bonusValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return ValidationError<TeacherBonusResultDto>(validation.ToDictionary());

        var coinAmount = request.CoinAmount ?? Math.Max(0, request.XpAmount / 2);
        var result = await _gamificationService.AwardTeacherBonusAsync(
            classroomId,
            teacherId,
            request.StudentId,
            request.XpAmount,
            coinAmount,
            request.Reason,
            cancellationToken);

        if (!result.IsSuccess || result.Data is null)
            return Failure<TeacherBonusResultDto>(result.StatusCode, result.ErrorCode, result.Message);

        var data = result.Data;
        var dto = new TeacherBonusResultDto
        {
            TransactionId = data.TransactionId,
            ClassroomId = data.ClassroomId,
            StudentId = data.StudentId,
            StudentName = data.StudentName,
            XpAwarded = data.XpAwarded,
            CoinsAwarded = data.CoinsAwarded,
            Reason = data.Reason,
            NewTotalXp = data.NewTotalXp,
            NewCoins = data.NewCoins,
            NewLevel = data.NewLevel,
            NewLeagueDisplayName = data.NewLeagueDisplayName,
            AwardedAt = data.AwardedAt
        };

        return new ApplicationResult<TeacherBonusResultDto>(
            result.StatusCode,
            ApiResponse<TeacherBonusResultDto>.Ok(dto, result.Message));
    }

    public async Task<ApplicationResult<ClassroomDuelArenaDto>> GetClassroomDuelsAsync(
        Guid classroomId,
        Guid userId,
        string role,
        CancellationToken cancellationToken = default)
    {
        var result = await _gamificationService.GetClassroomDuelsAsync(classroomId, userId, role, cancellationToken);
        if (!result.IsSuccess || result.Data is null)
            return Failure<ClassroomDuelArenaDto>(result.StatusCode, result.ErrorCode, result.Message);

        var data = result.Data;
        var dto = new ClassroomDuelArenaDto
        {
            ClassroomId = data.ClassroomId,
            ClassroomName = data.ClassroomName,
            IncomingChallenges = data.IncomingChallenges.Select(MapDuel).ToList(),
            OutgoingChallenges = data.OutgoingChallenges.Select(MapDuel).ToList(),
            CompletedDuels = data.CompletedDuels.Select(MapDuel).ToList(),
            Standings = data.Standings.Select(s => new DuelStandingDto
            {
                Rank = s.Rank,
                StudentId = s.StudentId,
                StudentName = s.StudentName,
                Wins = s.Wins,
                Losses = s.Losses,
                Draws = s.Draws,
                TotalDuels = s.TotalDuels,
                WinRate = s.WinRate,
                TotalXp = s.TotalXp,
                Level = s.Level,
                LeagueDisplayName = s.LeagueDisplayName,
                SelectedMascotTheme = s.SelectedMascotTheme,
                IsCurrentUser = s.IsCurrentUser
            }).ToList(),
            AvailableOpponents = data.AvailableOpponents.Select(o => new DuelOpponentOptionDto
            {
                StudentId = o.StudentId,
                StudentName = o.StudentName,
                TotalXp = o.TotalXp,
                Level = o.Level,
                LeagueDisplayName = o.LeagueDisplayName,
                SelectedMascotTheme = o.SelectedMascotTheme,
                Wins = o.Wins,
                Losses = o.Losses
            }).ToList(),
            SampleQuestions = data.SampleQuestions.Select(MapDuelQuestion).ToList()
        };

        return new ApplicationResult<ClassroomDuelArenaDto>(200, ApiResponse<ClassroomDuelArenaDto>.Ok(dto));
    }

    public async Task<ApplicationResult<DuelChallengeDto>> CreateDuelAsync(
        Guid classroomId,
        Guid challengerId,
        CreateDuelRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _createDuelValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return ValidationError<DuelChallengeDto>(validation.ToDictionary());

        var providedQuestions = request.Questions?
            .Select(q => new DuelQuestionItem(
                q.Index,
                q.QuestionText,
                q.Options,
                q.CorrectAnswer,
                q.BloomLevel,
                q.Explanation))
            .ToList();

        var result = await _gamificationService.CreateDuelAsync(
            classroomId,
            challengerId,
            request.OpponentId,
            request.QuizId,
            request.TopicTitle,
            request.ChallengerScore,
            request.ChallengerTimeSeconds,
            request.StakeXp,
            providedQuestions,
            cancellationToken);

        if (!result.IsSuccess || result.Data is null)
            return Failure<DuelChallengeDto>(result.StatusCode, result.ErrorCode, result.Message);

        return new ApplicationResult<DuelChallengeDto>(
            result.StatusCode,
            ApiResponse<DuelChallengeDto>.Ok(MapDuel(result.Data), result.Message));
    }

    public async Task<ApplicationResult<AcceptDuelResultDto>> AcceptDuelAsync(
        Guid duelId,
        Guid opponentId,
        AcceptDuelRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var validation = await _acceptDuelValidator.ValidateAsync(request, cancellationToken);
        if (!validation.IsValid)
            return ValidationError<AcceptDuelResultDto>(validation.ToDictionary());

        var result = await _gamificationService.AcceptDuelAsync(
            duelId,
            opponentId,
            request.OpponentScore,
            request.OpponentTimeSeconds,
            cancellationToken);

        if (!result.IsSuccess || result.Data is null)
            return Failure<AcceptDuelResultDto>(result.StatusCode, result.ErrorCode, result.Message);

        var data = result.Data;
        var dto = new AcceptDuelResultDto
        {
            Duel = MapDuel(data.Duel),
            IsDraw = data.IsDraw,
            WinnerXpAwarded = data.WinnerXpAwarded,
            WinnerCoinsAwarded = data.WinnerCoinsAwarded,
            WinnerNewlyEarnedBadges = data.WinnerNewlyEarnedBadges.ToList()
        };

        return new ApplicationResult<AcceptDuelResultDto>(
            result.StatusCode,
            ApiResponse<AcceptDuelResultDto>.Ok(dto, result.Message));
    }

    private static DuelChallengeDto MapDuel(DuelChallengeOutcome d)
    {
        return new DuelChallengeDto
        {
            Id = d.Id,
            ClassroomId = d.ClassroomId,
            ChallengerId = d.ChallengerId,
            ChallengerName = d.ChallengerName,
            OpponentId = d.OpponentId,
            OpponentName = d.OpponentName,
            TopicTitle = d.TopicTitle,
            Questions = d.Questions.Select(MapDuelQuestion).ToList(),
            ChallengerScore = d.ChallengerScore,
            ChallengerTimeSeconds = d.ChallengerTimeSeconds,
            OpponentScore = d.OpponentScore,
            OpponentTimeSeconds = d.OpponentTimeSeconds,
            WinnerId = d.WinnerId,
            WinnerName = d.WinnerName,
            StakeXp = d.StakeXp,
            Status = d.Status,
            CreatedAt = d.CreatedAt,
            CompletedAt = d.CompletedAt
        };
    }

    private static DuelQuestionDto MapDuelQuestion(DuelQuestionItem q)
    {
        return new DuelQuestionDto
        {
            Index = q.Index,
            QuestionText = q.QuestionText,
            Options = q.Options.ToList(),
            CorrectAnswer = q.CorrectAnswer,
            BloomLevel = q.BloomLevel,
            Explanation = q.Explanation
        };
    }

    private static GamificationActionResultDto MapAction(GamificationActionOutcome outcome)
    {
        return new GamificationActionResultDto
        {
            Profile = MapProfile(outcome.Profile),
            XpGained = outcome.XpGained,
            CoinsGained = outcome.CoinsGained,
            NewlyEarnedBadges = outcome.NewlyEarnedBadges.ToList()
        };
    }

    private static GamificationProfileDto MapProfile(GamificationProfileOutcome outcome)
    {
        var p = outcome.Profile;
        var equippedFrame = outcome.Rewards
            .FirstOrDefault(r => r.IsEquipped && r.RewardItem.Category == RewardCategory.ProfileFrame)
            ?.RewardItem.PreviewKey;
        var equippedAccessory = outcome.Rewards
            .FirstOrDefault(r => r.IsEquipped && r.RewardItem.Category == RewardCategory.Accessory)
            ?.RewardItem.PreviewKey;

        return new GamificationProfileDto
        {
            StudentId = p.StudentId,
            TotalXp = p.TotalXp,
            Coins = p.Coins,
            Level = p.Level,
            Title = p.Title,
            League = p.League.ToString(),
            LeagueDisplayName = outcome.LeagueDisplayName,
            LevelStartXp = outcome.LevelStartXp,
            CurrentLevelXp = Math.Max(0, p.TotalXp - outcome.LevelStartXp),
            NextLevelXpRequired = outcome.NextLevelXpRequired,
            LevelProgressPercentage = outcome.LevelProgressPercentage,
            CurrentStreak = p.CurrentStreak,
            LongestStreak = p.LongestStreak,
            LastActivityDate = p.LastActivityDate,
            LearningGoal = p.LearningGoal,
            StudyStyle = p.StudyStyle,
            SelectedMascotTheme = p.SelectedMascotTheme,
            EquippedFrameKey = equippedFrame,
            EquippedAccessoryKey = equippedAccessory,
            HasCompletedOnboarding = p.HasCompletedOnboarding,
            EarnedBadgeCount = outcome.Badges.Count(b => b.IsEarned),
            TotalBadgeCount = outcome.Badges.Count,
            Badges = outcome.Badges.Select(b => new BadgeItemDto
            {
                BadgeId = b.Badge.Id,
                Code = b.Badge.Code,
                Name = b.Badge.Name,
                Description = b.Badge.Description,
                IconKey = b.Badge.IconKey,
                Category = b.Badge.Category,
                XpBonus = b.Badge.XpBonus,
                CoinBonus = b.Badge.CoinBonus,
                IsEarned = b.IsEarned,
                EarnedAt = b.EarnedAt
            }).ToList(),
            ActiveQuests = outcome.ActiveQuests.Select(q => new StudentQuestDto
            {
                StudentQuestId = q.StudentQuest.Id,
                QuestId = q.Quest.Id,
                Code = q.Quest.Code,
                Title = q.Quest.Title,
                Description = q.Quest.Description,
                Period = q.Quest.Period.ToString(),
                PeriodKey = q.StudentQuest.PeriodKey,
                TriggerType = q.Quest.TriggerType.ToString(),
                TargetCount = q.StudentQuest.TargetCount,
                CurrentCount = q.StudentQuest.CurrentCount,
                ProgressPercentage = q.StudentQuest.TargetCount > 0
                    ? Math.Clamp(Math.Round(q.StudentQuest.CurrentCount * 100.0 / q.StudentQuest.TargetCount, 1), 0, 100)
                    : 100,
                XpReward = q.StudentQuest.XpReward,
                CoinReward = q.StudentQuest.CoinReward,
                IsCompleted = q.StudentQuest.IsCompleted,
                CompletedAt = q.StudentQuest.CompletedAt,
                IsClaimed = q.StudentQuest.IsClaimed,
                ClaimedAt = q.StudentQuest.ClaimedAt
            }).ToList(),
            Rewards = outcome.Rewards.Select(r => new RewardItemDto
            {
                RewardItemId = r.RewardItem.Id,
                Code = r.RewardItem.Code,
                Name = r.RewardItem.Name,
                Description = r.RewardItem.Description,
                Category = r.RewardItem.Category.ToString(),
                PreviewKey = r.RewardItem.PreviewKey,
                CoinCost = r.RewardItem.CoinCost,
                IsUnlocked = r.IsUnlocked,
                IsEquipped = r.IsEquipped,
                UnlockedAt = r.UnlockedAt,
                CanAfford = r.CanAfford
            }).ToList(),
            RecentTransactions = outcome.RecentTransactions.Select(t => new XpTransactionDto
            {
                Id = t.Id,
                XpDelta = t.XpDelta,
                CoinDelta = t.CoinDelta,
                SourceType = t.SourceType.ToString(),
                Reason = t.Reason,
                AwardedByName = t.AwardedByUser is not null
                    ? $"{t.AwardedByUser.FirstName} {t.AwardedByUser.LastName}".Trim()
                    : null,
                CreatedAt = t.CreatedAt
            }).ToList()
        };
    }

    private static ApplicationResult<T> ValidationError<T>(IDictionary<string, string[]> errors) =>
        new(400, ApiResponse<T>.Fail("VALIDATION_ERROR", "Girilen bilgilerde doğrulama hataları bulunmaktadır.", errors));

    private static ApplicationResult<T> Failure<T>(int statusCode, string? errorCode, string? message) =>
        new(statusCode, ApiResponse<T>.Fail(errorCode ?? "REQUEST_FAILED", message ?? "İşlem tamamlanamadı."));
}
