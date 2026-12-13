using Microsoft.EntityFrameworkCore;
using PedagoAI.DataAccess.Context;
using PedagoAI.Entities.Enums;
using PedagoAI.Entities.Gamification;

namespace PedagoAI.DataAccess.Repositories;

public class GamificationRepository : IGamificationRepository
{
    private readonly PedagoDbContext _context;

    public GamificationRepository(PedagoDbContext context)
    {
        _context = context;
    }

    public Task<StudentGamificationProfile?> GetProfileByStudentIdAsync(
        Guid studentId,
        CancellationToken cancellationToken = default)
    {
        return _context.StudentGamificationProfiles
            .Include(p => p.Student)
            .FirstOrDefaultAsync(p => p.StudentId == studentId, cancellationToken);
    }

    public async Task<IReadOnlyList<StudentGamificationProfile>> GetProfilesByStudentIdsAsync(
        IEnumerable<Guid> studentIds,
        CancellationToken cancellationToken = default)
    {
        var ids = studentIds.Distinct().ToList();
        if (ids.Count == 0)
            return Array.Empty<StudentGamificationProfile>();

        return await _context.StudentGamificationProfiles
            .AsNoTracking()
            .Include(p => p.Student)
            .Where(p => ids.Contains(p.StudentId))
            .ToListAsync(cancellationToken);
    }

    public async Task AddProfileAsync(StudentGamificationProfile profile, CancellationToken cancellationToken = default)
    {
        await _context.StudentGamificationProfiles.AddAsync(profile, cancellationToken);
    }

    public void UpdateProfile(StudentGamificationProfile profile)
    {
        _context.StudentGamificationProfiles.Update(profile);
    }

    public async Task<IReadOnlyList<Badge>> GetActiveBadgesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Badges
            .AsNoTracking()
            .Where(b => b.IsActive)
            .OrderBy(b => b.DisplayOrder)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<StudentBadge>> GetStudentBadgesAsync(
        Guid studentId,
        CancellationToken cancellationToken = default)
    {
        return await _context.StudentBadges
            .Include(sb => sb.Badge)
            .Where(sb => sb.StudentId == studentId)
            .OrderByDescending(sb => sb.EarnedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Dictionary<Guid, int>> GetBadgeCountsByStudentIdsAsync(
        IEnumerable<Guid> studentIds,
        CancellationToken cancellationToken = default)
    {
        var ids = studentIds.Distinct().ToList();
        if (ids.Count == 0)
            return new Dictionary<Guid, int>();

        return await _context.StudentBadges
            .AsNoTracking()
            .Where(sb => ids.Contains(sb.StudentId))
            .GroupBy(sb => sb.StudentId)
            .Select(g => new { StudentId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.StudentId, x => x.Count, cancellationToken);
    }

    public async Task AddStudentBadgeAsync(StudentBadge studentBadge, CancellationToken cancellationToken = default)
    {
        await _context.StudentBadges.AddAsync(studentBadge, cancellationToken);
    }

    public async Task<IReadOnlyList<Quest>> GetActiveQuestsAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Quests
            .AsNoTracking()
            .Where(q => q.IsActive)
            .OrderBy(q => q.DisplayOrder)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<StudentQuest>> GetStudentQuestsForPeriodsAsync(
        Guid studentId,
        IEnumerable<string> periodKeys,
        CancellationToken cancellationToken = default)
    {
        var keys = periodKeys.Distinct().ToList();
        if (keys.Count == 0)
            return Array.Empty<StudentQuest>();

        return await _context.StudentQuests
            .Include(sq => sq.Quest)
            .Where(sq => sq.StudentId == studentId && keys.Contains(sq.PeriodKey))
            .OrderBy(sq => sq.Quest != null ? sq.Quest.DisplayOrder : 999)
            .ToListAsync(cancellationToken);
    }

    public Task<StudentQuest?> GetStudentQuestByIdAsync(
        Guid studentQuestId,
        CancellationToken cancellationToken = default)
    {
        return _context.StudentQuests
            .Include(sq => sq.Quest)
            .FirstOrDefaultAsync(sq => sq.Id == studentQuestId, cancellationToken);
    }

    public async Task<int> GetCompletedQuestCountByStudentIdsAsync(
        IEnumerable<Guid> studentIds,
        CancellationToken cancellationToken = default)
    {
        var ids = studentIds.Distinct().ToList();
        if (ids.Count == 0)
            return 0;

        return await _context.StudentQuests
            .AsNoTracking()
            .CountAsync(sq => ids.Contains(sq.StudentId) && sq.IsCompleted, cancellationToken);
    }

    public async Task AddStudentQuestsAsync(
        IEnumerable<StudentQuest> studentQuests,
        CancellationToken cancellationToken = default)
    {
        await _context.StudentQuests.AddRangeAsync(studentQuests, cancellationToken);
    }

    public void UpdateStudentQuest(StudentQuest studentQuest)
    {
        _context.StudentQuests.Update(studentQuest);
    }

    public async Task<IReadOnlyList<RewardItem>> GetActiveRewardItemsAsync(CancellationToken cancellationToken = default)
    {
        return await _context.RewardItems
            .AsNoTracking()
            .Where(r => r.IsActive)
            .OrderBy(r => r.DisplayOrder)
            .ToListAsync(cancellationToken);
    }

    public Task<RewardItem?> GetRewardItemByIdAsync(
        Guid rewardItemId,
        CancellationToken cancellationToken = default)
    {
        return _context.RewardItems
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == rewardItemId, cancellationToken);
    }

    public async Task<IReadOnlyList<StudentReward>> GetStudentRewardsAsync(
        Guid studentId,
        CancellationToken cancellationToken = default)
    {
        return await _context.StudentRewards
            .Include(sr => sr.RewardItem)
            .Where(sr => sr.StudentId == studentId)
            .OrderByDescending(sr => sr.UnlockedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task AddStudentRewardAsync(StudentReward studentReward, CancellationToken cancellationToken = default)
    {
        await _context.StudentRewards.AddAsync(studentReward, cancellationToken);
    }

    public void UpdateStudentReward(StudentReward studentReward)
    {
        _context.StudentRewards.Update(studentReward);
    }

    public async Task AddXpTransactionAsync(XpTransaction transaction, CancellationToken cancellationToken = default)
    {
        await _context.XpTransactions.AddAsync(transaction, cancellationToken);
    }

    public Task<bool> HasTransactionAsync(
        Guid studentId,
        XpTransactionSource sourceType,
        Guid referenceId,
        CancellationToken cancellationToken = default)
    {
        return _context.XpTransactions
            .AsNoTracking()
            .AnyAsync(t => t.StudentId == studentId && t.SourceType == sourceType && t.ReferenceId == referenceId, cancellationToken);
    }

    public async Task<IReadOnlyList<XpTransaction>> GetRecentTransactionsAsync(
        Guid studentId,
        int take = 15,
        CancellationToken cancellationToken = default)
    {
        return await _context.XpTransactions
            .AsNoTracking()
            .Include(t => t.AwardedByUser)
            .Where(t => t.StudentId == studentId)
            .OrderByDescending(t => t.CreatedAt)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetTotalTeacherBonusXpForClassroomAsync(
        Guid classroomId,
        CancellationToken cancellationToken = default)
    {
        return await _context.XpTransactions
            .AsNoTracking()
            .Where(t => t.ClassroomId == classroomId && t.SourceType == XpTransactionSource.TeacherBonus)
            .SumAsync(t => (int?)t.XpDelta, cancellationToken) ?? 0;
    }

    public Task<int> CountHigherOrderBloomCorrectAnswersAsync(
        Guid studentId,
        CancellationToken cancellationToken = default)
    {
        return _context.StudentAnswers
            .AsNoTracking()
            .Where(a => a.QuizSubmission != null
                        && a.QuizSubmission.StudentId == studentId
                        && a.IsCorrect == true
                        && a.Question != null
                        && (a.Question.BloomLevel == BloomLevel.Analyze
                            || a.Question.BloomLevel == BloomLevel.Evaluate
                            || a.Question.BloomLevel == BloomLevel.Create))
            .CountAsync(cancellationToken);
    }

    public Task<int> CountStudentSocraticMessagesAsync(
        Guid studentId,
        CancellationToken cancellationToken = default)
    {
        return _context.SocraticMessages
            .AsNoTracking()
            .Where(m => m.SocraticSession != null
                        && m.SocraticSession.StudentId == studentId
                        && m.SenderRole == SocraticSenderRole.Student)
            .CountAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<DuelChallenge>> GetDuelsByClassroomAsync(
        Guid classroomId,
        CancellationToken cancellationToken = default)
    {
        return await _context.DuelChallenges
            .AsNoTracking()
            .Include(d => d.Challenger)
            .Include(d => d.Opponent)
            .Include(d => d.Winner)
            .Where(d => d.ClassroomId == classroomId)
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public Task<DuelChallenge?> GetDuelByIdAsync(
        Guid duelId,
        CancellationToken cancellationToken = default)
    {
        return _context.DuelChallenges
            .Include(d => d.Classroom)
            .Include(d => d.Challenger)
            .Include(d => d.Opponent)
            .Include(d => d.Winner)
            .FirstOrDefaultAsync(d => d.Id == duelId, cancellationToken);
    }

    public async Task AddDuelAsync(DuelChallenge duel, CancellationToken cancellationToken = default)
    {
        await _context.DuelChallenges.AddAsync(duel, cancellationToken);
    }

    public async Task<Dictionary<Guid, (int Wins, int Losses)>> GetClassroomDuelRecordsAsync(
        Guid classroomId,
        CancellationToken cancellationToken = default)
    {
        var completed = await _context.DuelChallenges
            .AsNoTracking()
            .Where(d => d.ClassroomId == classroomId && d.Status == DuelStatus.Completed && d.WinnerId != null)
            .Select(d => new { d.ChallengerId, d.OpponentId, WinnerId = d.WinnerId!.Value })
            .ToListAsync(cancellationToken);

        var stats = new Dictionary<Guid, (int Wins, int Losses)>();

        foreach (var duel in completed)
        {
            var loserId = duel.WinnerId == duel.ChallengerId ? duel.OpponentId : duel.ChallengerId;

            if (stats.TryGetValue(duel.WinnerId, out var w))
                stats[duel.WinnerId] = (w.Wins + 1, w.Losses);
            else
                stats[duel.WinnerId] = (1, 0);

            if (stats.TryGetValue(loserId, out var l))
                stats[loserId] = (l.Wins, l.Losses + 1);
            else
                stats[loserId] = (0, 1);
        }

        return stats;
    }
}
