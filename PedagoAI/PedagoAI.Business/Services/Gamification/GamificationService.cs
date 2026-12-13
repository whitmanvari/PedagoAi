using System.Globalization;
using System.Text.Json;
using PedagoAI.Business.Common;
using PedagoAI.DataAccess.Repositories;
using PedagoAI.DataAccess.UnitOfWork;
using PedagoAI.Entities.Assessment;
using PedagoAI.Entities.Common;
using PedagoAI.Entities.Enums;
using PedagoAI.Entities.Gamification;

namespace PedagoAI.Business.Services.Gamification;

public class GamificationService : IGamificationService
{
    private const int OnboardingWelcomeXp = 25;
    private const int OnboardingWelcomeCoins = 15;
    private const int QuizBaseXp = 30;
    private const int QuizBaseCoins = 15;
    private const int SocraticInteractionXp = 15;
    private const int SocraticInteractionCoins = 5;
    private const int MisconceptionReviewXp = 20;
    private const int MisconceptionReviewCoins = 10;
    private const int DefaultDuelStakeXp = 40;
    private const int DuelWinnerCoins = 20;
    private const int DuelQuestionCount = 5;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    private static readonly HashSet<string> StarterMascotThemes = new(StringComparer.OrdinalIgnoreCase)
    {
        "default",
        "classic",
        "explorer",
        "owl"
    };

    private static readonly IReadOnlyList<DuelQuestionItem> BuiltInBoteQuestionPool =
    [
        new(
            1,
            "Bloom Taksonomisi'nin en üst bilişsel basamağı aşağıdakilerden hangisidir?",
            ["Hatırlama", "Uygulama", "Analiz", "Yaratma"],
            "Yaratma",
            "Remember",
            "Yenilenmiş Bloom Taksonomisi'nde bilişsel basamaklar Hatırlama'dan Yaratma'ya doğru sıralanır."),
        new(
            2,
            "Sokratik öğretim yönteminde yapay zeka asistanının temel yaklaşımı ne olmalıdır?",
            ["Doğrudan nihai cevabı vermek", "Yönlendirici sorularla öğrencinin keşfetmesini sağlamak", "Yalnızca tanım ezberletmek", "Öğrenci sorularını yanıtsız bırakmak"],
            "Yönlendirici sorularla öğrencinin keşfetmesini sağlamak",
            "Understand",
            "Sokratik yaklaşım, öğrencinin üstbilişsel düşünme becerilerini aşamalı sorularla harekete geçirir."),
        new(
            3,
            "Bir algoritmanın zaman karmaşıklığı O(log n) ise aşağıdaki hangi arama yöntemi bu karmaşıklığa örnektir?",
            ["Doğrusal arama (Linear Search)", "İkili arama (Binary Search)", "Kabarcık sıralama (Bubble Sort)", "Seçmeli sıralama (Selection Sort)"],
            "İkili arama (Binary Search)",
            "Apply",
            "Sıralı bir dizide her adımda arama uzayını yarıya indiren ikili arama O(log n) karmaşıklığındadır."),
        new(
            4,
            "Öğretim tasarımında biçimlendirici değerlendirmenin (formative assessment) temel amacı nedir?",
            ["Dönem sonu yalnızca karne notu vermek", "Öğrenme süreci devam ederken kavram yanılgılarını tespit edip geri bildirim sunmak", "Öğrencileri sadece sıralamak", "Ders süresini kısaltmak"],
            "Öğrenme süreci devam ederken kavram yanılgılarını tespit edip geri bildirim sunmak",
            "Analyze",
            "Biçimlendirici değerlendirme, öğretimi süreç içinde iyileştirmek ve öğrenme boşluklarını kapatmak için yapılır."),
        new(
            5,
            "Eğitim verilerinde öğrenci gizliliğini korumak için yapay zeka modellerine veri göndermeden önce hangi işlem uygulanmalıdır?",
            ["Verileri şifresiz paylaşmak", "Kişisel tanımlayıcı verileri (PII) anonimleştirmek", "Öğrenci e-postalarını prompt içine eklemek", "Tüm yanıtları herkese açık yayınlamak"],
            "Kişisel tanımlayıcı verileri (PII) anonimleştirmek",
            "Evaluate",
            "Kişisel verilerin korunması kapsamında ad, soyad ve e-posta gibi tanımlayıcılar model çağrısı öncesinde maskelenmelidir.")
    ];

    private readonly IGamificationRepository _gamificationRepository;
    private readonly IClassroomRepository _classroomRepository;
    private readonly IAssessmentRepository _assessmentRepository;
    private readonly IUnitOfWork _unitOfWork;

    public GamificationService(
        IGamificationRepository gamificationRepository,
        IClassroomRepository classroomRepository,
        IAssessmentRepository assessmentRepository,
        IUnitOfWork unitOfWork)
    {
        _gamificationRepository = gamificationRepository;
        _classroomRepository = classroomRepository;
        _assessmentRepository = assessmentRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<BusinessResult<GamificationProfileOutcome>> GetMyProfileAsync(
        Guid studentId,
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var profile = await GetOrCreateProfileAsync(studentId, cancellationToken);
        await EnsureActiveQuestsAsync(studentId, now, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var outcome = await BuildProfileOutcomeAsync(profile, now, cancellationToken);
        return BusinessResult<GamificationProfileOutcome>.Success(outcome);
    }

    public async Task<BusinessResult<GamificationActionOutcome>> CompleteOnboardingAsync(
        Guid studentId,
        string learningGoal,
        string? studyStyle,
        string? selectedMascotTheme,
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var profile = await GetOrCreateProfileAsync(studentId, cancellationToken);
        await EnsureActiveQuestsAsync(studentId, now, cancellationToken);

        profile.LearningGoal = learningGoal.Trim();
        profile.StudyStyle = string.IsNullOrWhiteSpace(studyStyle) ? null : studyStyle.Trim();

        if (!string.IsNullOrWhiteSpace(selectedMascotTheme))
        {
            var trimmedTheme = selectedMascotTheme.Trim();
            if (StarterMascotThemes.Contains(trimmedTheme))
            {
                profile.SelectedMascotTheme = trimmedTheme;
            }
            else
            {
                var ownedRewards = await _gamificationRepository.GetStudentRewardsAsync(studentId, cancellationToken);
                var matchingOwnedTheme = ownedRewards.FirstOrDefault(r =>
                    r.RewardItem is not null
                    && r.RewardItem.Category == RewardCategory.MascotTheme
                    && string.Equals(r.RewardItem.PreviewKey, trimmedTheme, StringComparison.OrdinalIgnoreCase));

                if (matchingOwnedTheme?.RewardItem is not null)
                {
                    profile.SelectedMascotTheme = matchingOwnedTheme.RewardItem.PreviewKey;
                }
            }
        }

        var xpGained = 0;
        var coinsGained = 0;
        var newlyEarnedBadges = new List<string>();

        if (!profile.HasCompletedOnboarding)
        {
            profile.HasCompletedOnboarding = true;
            xpGained = OnboardingWelcomeXp;
            coinsGained = OnboardingWelcomeCoins;

            ApplyXpAndCoins(profile, xpGained, coinsGained);
            UpdateStreak(profile, now);

            await _gamificationRepository.AddXpTransactionAsync(new XpTransaction
            {
                StudentId = studentId,
                XpDelta = xpGained,
                CoinDelta = coinsGained,
                SourceType = XpTransactionSource.Onboarding,
                Reason = "Öğrenme hedefi seçimi hoş geldin bonusu"
            }, cancellationToken);

            newlyEarnedBadges = await EvaluateBadgesAsync(
                profile,
                now,
                isLearningActivity: false,
                quizAccuracyRatio: null,
                checkedHigherOrderBloom: false,
                checkedMisconceptionReview: false,
                checkedSocratic: false,
                cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var profileOutcome = await BuildProfileOutcomeAsync(profile, now, cancellationToken);
        var message = xpGained > 0
            ? $"Hoş geldin! Hedefin kaydedildi ve +{xpGained} XP kazandın."
            : "Öğrenme tercihlerin güncellendi.";

        return BusinessResult<GamificationActionOutcome>.Success(
            new GamificationActionOutcome(profileOutcome, xpGained, coinsGained, newlyEarnedBadges),
            200,
            message);
    }

    public async Task<BusinessResult<GamificationActionOutcome>> ClaimQuestAsync(
        Guid studentId,
        Guid studentQuestId,
        CancellationToken cancellationToken = default)
    {
        var studentQuest = await _gamificationRepository.GetStudentQuestByIdAsync(studentQuestId, cancellationToken);
        if (studentQuest is null)
            return BusinessResult<GamificationActionOutcome>.Failure(404, "QUEST_NOT_FOUND", "Görev bulunamadı.");

        if (studentQuest.StudentId != studentId)
            return BusinessResult<GamificationActionOutcome>.Failure(403, "FORBIDDEN_ACCESS", "Bu göreve erişim yetkiniz yok.");

        if (!studentQuest.IsCompleted)
            return BusinessResult<GamificationActionOutcome>.Failure(400, "QUEST_NOT_COMPLETED", "Ödül toplamak için önce görevi tamamlamalısınız.");

        if (studentQuest.IsClaimed)
            return BusinessResult<GamificationActionOutcome>.Failure(409, "QUEST_ALREADY_CLAIMED", "Bu görevin ödülü zaten toplandı.");

        var now = DateTime.UtcNow;
        var profile = await GetOrCreateProfileAsync(studentId, cancellationToken);

        studentQuest.IsClaimed = true;
        studentQuest.ClaimedAt = now;

        ApplyXpAndCoins(profile, studentQuest.XpReward, studentQuest.CoinReward);

        var questTitle = studentQuest.Quest?.Title ?? "Görev";
        await _gamificationRepository.AddXpTransactionAsync(new XpTransaction
        {
            StudentId = studentId,
            XpDelta = studentQuest.XpReward,
            CoinDelta = studentQuest.CoinReward,
            SourceType = XpTransactionSource.QuestClaim,
            Reason = $"'{questTitle}' görevi ödülü toplandı.",
            ReferenceId = studentQuest.Id
        }, cancellationToken);

        var newlyEarnedBadges = await EvaluateBadgesAsync(
            profile,
            now,
            isLearningActivity: false,
            quizAccuracyRatio: null,
            checkedHigherOrderBloom: false,
            checkedMisconceptionReview: false,
            checkedSocratic: false,
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await EnsureActiveQuestsAsync(studentId, now, cancellationToken);

        var profileOutcome = await BuildProfileOutcomeAsync(profile, now, cancellationToken);
        return BusinessResult<GamificationActionOutcome>.Success(
            new GamificationActionOutcome(profileOutcome, studentQuest.XpReward, studentQuest.CoinReward, newlyEarnedBadges),
            200,
            $"'{questTitle}' ödülü toplandı: +{studentQuest.XpReward} XP, +{studentQuest.CoinReward} PedagoPuan.");
    }

    public async Task<BusinessResult<GamificationActionOutcome>> UnlockRewardAsync(
        Guid studentId,
        Guid rewardItemId,
        CancellationToken cancellationToken = default)
    {
        var rewardItem = await _gamificationRepository.GetRewardItemByIdAsync(rewardItemId, cancellationToken);
        if (rewardItem is null || !rewardItem.IsActive)
            return BusinessResult<GamificationActionOutcome>.Failure(404, "REWARD_NOT_FOUND", "Ödül öğesi bulunamadı.");

        var now = DateTime.UtcNow;
        var profile = await GetOrCreateProfileAsync(studentId, cancellationToken);
        var ownedRewards = await _gamificationRepository.GetStudentRewardsAsync(studentId, cancellationToken);

        if (ownedRewards.Any(r => r.RewardItemId == rewardItemId))
            return BusinessResult<GamificationActionOutcome>.Failure(409, "REWARD_ALREADY_UNLOCKED", "Bu ödülü zaten açtınız.");

        if (profile.Coins < rewardItem.CoinCost)
        {
            return BusinessResult<GamificationActionOutcome>.Failure(
                400,
                "INSUFFICIENT_COINS",
                $"Bu ödül için {rewardItem.CoinCost} PedagoPuan gerekiyor; mevcut bakiyeniz {profile.Coins} PedagoPuan.");
        }

        profile.Coins -= rewardItem.CoinCost;

        await _gamificationRepository.AddStudentRewardAsync(new StudentReward
        {
            StudentId = studentId,
            RewardItemId = rewardItem.Id,
            UnlockedAt = now,
            IsEquipped = false
        }, cancellationToken);

        await _gamificationRepository.AddXpTransactionAsync(new XpTransaction
        {
            StudentId = studentId,
            XpDelta = 0,
            CoinDelta = -rewardItem.CoinCost,
            SourceType = XpTransactionSource.RewardPurchase,
            Reason = $"'{rewardItem.Name}' ödülü açıldı.",
            ReferenceId = rewardItem.Id
        }, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await EnsureActiveQuestsAsync(studentId, now, cancellationToken);

        var profileOutcome = await BuildProfileOutcomeAsync(profile, now, cancellationToken);
        return BusinessResult<GamificationActionOutcome>.Success(
            new GamificationActionOutcome(profileOutcome, 0, -rewardItem.CoinCost, Array.Empty<string>()),
            200,
            $"'{rewardItem.Name}' başarıyla açıldı.");
    }

    public async Task<BusinessResult<GamificationActionOutcome>> EquipRewardAsync(
        Guid studentId,
        Guid rewardItemId,
        CancellationToken cancellationToken = default)
    {
        var rewardItem = await _gamificationRepository.GetRewardItemByIdAsync(rewardItemId, cancellationToken);
        if (rewardItem is null || !rewardItem.IsActive)
            return BusinessResult<GamificationActionOutcome>.Failure(404, "REWARD_NOT_FOUND", "Ödül öğesi bulunamadı.");

        var now = DateTime.UtcNow;
        var profile = await GetOrCreateProfileAsync(studentId, cancellationToken);
        var ownedRewards = await _gamificationRepository.GetStudentRewardsAsync(studentId, cancellationToken);

        var targetReward = ownedRewards.FirstOrDefault(r => r.RewardItemId == rewardItemId);
        if (targetReward is null)
            return BusinessResult<GamificationActionOutcome>.Failure(400, "REWARD_NOT_UNLOCKED", "Bu ödülü kuşanmadan önce PedagoPuan ile açmalısınız.");

        foreach (var reward in ownedRewards)
        {
            if (reward.RewardItem?.Category == rewardItem.Category)
            {
                reward.IsEquipped = reward.RewardItemId == rewardItemId;
            }
        }

        if (rewardItem.Category == RewardCategory.MascotTheme)
        {
            profile.SelectedMascotTheme = rewardItem.PreviewKey;
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await EnsureActiveQuestsAsync(studentId, now, cancellationToken);

        var profileOutcome = await BuildProfileOutcomeAsync(profile, now, cancellationToken);
        return BusinessResult<GamificationActionOutcome>.Success(
            new GamificationActionOutcome(profileOutcome, 0, 0, Array.Empty<string>()),
            200,
            $"'{rewardItem.Name}' profilinde etkinleştirildi.");
    }

    public async Task<BusinessResult<ClassroomLeaderboardOutcome>> GetClassroomLeaderboardAsync(
        Guid classroomId,
        Guid userId,
        string role,
        CancellationToken cancellationToken = default)
    {
        var classroom = await _classroomRepository.GetDetailByIdAsync(classroomId, cancellationToken);
        if (classroom is null)
            return BusinessResult<ClassroomLeaderboardOutcome>.Failure(404, "CLASSROOM_NOT_FOUND", "Sınıf bulunamadı.");

        if (string.Equals(role, AppRoles.Teacher, StringComparison.OrdinalIgnoreCase))
        {
            if (classroom.TeacherId != userId)
                return BusinessResult<ClassroomLeaderboardOutcome>.Failure(403, "FORBIDDEN_ACCESS", "Bu sınıfın liderlik tablosuna erişim yetkiniz yok.");
        }
        else if (string.Equals(role, AppRoles.Student, StringComparison.OrdinalIgnoreCase))
        {
            var isMember = !classroom.IsArchived && classroom.Members.Any(m => m.StudentId == userId && m.IsActive);
            if (!isMember)
                return BusinessResult<ClassroomLeaderboardOutcome>.Failure(403, "FORBIDDEN_ACCESS", "Bu sınıfa aktif kaydınız bulunmuyor.");
        }
        else
        {
            return BusinessResult<ClassroomLeaderboardOutcome>.Failure(403, "FORBIDDEN_ACCESS", "Bu kaynağa erişim yetkiniz yok.");
        }

        var activeMembers = await _classroomRepository.GetActiveMembersAsync(classroomId, cancellationToken);
        var studentIds = activeMembers.Select(m => m.StudentId).ToList();

        var profiles = await _gamificationRepository.GetProfilesByStudentIdsAsync(studentIds, cancellationToken);
        var profileByStudent = profiles.ToDictionary(p => p.StudentId);
        var badgeCounts = await _gamificationRepository.GetBadgeCountsByStudentIdsAsync(studentIds, cancellationToken);
        var duelRecords = await _gamificationRepository.GetClassroomDuelRecordsAsync(classroomId, cancellationToken);
        var completedQuests = await _gamificationRepository.GetCompletedQuestCountByStudentIdsAsync(studentIds, cancellationToken);
        var totalBonusXp = await _gamificationRepository.GetTotalTeacherBonusXpForClassroomAsync(classroomId, cancellationToken);

        var rawEntries = activeMembers.Select(member =>
        {
            profileByStudent.TryGetValue(member.StudentId, out var profile);
            badgeCounts.TryGetValue(member.StudentId, out var badgeCount);
            duelRecords.TryGetValue(member.StudentId, out var duelRecord);

            var studentName = member.Student is not null
                ? $"{member.Student.FirstName} {member.Student.LastName}".Trim()
                : "Öğrenci";

            var league = profile?.League ?? GamificationLeague.Kasif;
            return new
            {
                member.StudentId,
                StudentName = studentName,
                TotalXp = profile?.TotalXp ?? 0,
                Coins = profile?.Coins ?? 0,
                Level = profile?.Level ?? 1,
                Title = profile?.Title ?? "Meraklı Kaşif",
                League = league,
                CurrentStreak = profile?.CurrentStreak ?? 0,
                LongestStreak = profile?.LongestStreak ?? 0,
                BadgeCount = badgeCount,
                DuelWins = duelRecord.Wins,
                DuelLosses = duelRecord.Losses,
                SelectedMascotTheme = profile?.SelectedMascotTheme ?? "default",
                LastActivityDate = profile?.LastActivityDate
            };
        })
        .OrderByDescending(x => x.TotalXp)
        .ThenByDescending(x => x.CurrentStreak)
        .ThenBy(x => x.StudentName, StringComparer.OrdinalIgnoreCase)
        .ToList();

        var rankedEntries = rawEntries
            .Select((entry, index) => new LeaderboardEntryOutcome(
                index + 1,
                entry.StudentId,
                entry.StudentName,
                entry.TotalXp,
                entry.Coins,
                entry.Level,
                entry.Title,
                entry.League.ToString(),
                GetLeagueDisplayName(entry.League),
                entry.CurrentStreak,
                entry.LongestStreak,
                entry.BadgeCount,
                entry.DuelWins,
                entry.DuelLosses,
                entry.SelectedMascotTheme,
                entry.LastActivityDate,
                entry.StudentId == userId))
            .ToList();

        var activeCutoff = DateTime.UtcNow.AddDays(-7);
        var leagueDistribution = new Dictionary<string, int>
        {
            [GetLeagueDisplayName(GamificationLeague.Kasif)] = 0,
            [GetLeagueDisplayName(GamificationLeague.Bilgin)] = 0,
            [GetLeagueDisplayName(GamificationLeague.Usta)] = 0,
            [GetLeagueDisplayName(GamificationLeague.Efsane)] = 0
        };

        foreach (var entry in rawEntries)
        {
            var displayName = GetLeagueDisplayName(entry.League);
            leagueDistribution[displayName] = leagueDistribution.GetValueOrDefault(displayName) + 1;
        }

        var totalStudents = rawEntries.Count;
        var engagementSummary = new ClassroomEngagementSummaryOutcome(
            totalStudents,
            rawEntries.Count(e => e.LastActivityDate.HasValue && e.LastActivityDate.Value >= activeCutoff),
            totalStudents > 0 ? Math.Round(rawEntries.Average(e => e.TotalXp), 1) : 0,
            totalStudents > 0 ? Math.Round(rawEntries.Average(e => e.Level), 1) : 1,
            totalStudents > 0 ? Math.Round(rawEntries.Average(e => e.CurrentStreak), 1) : 0,
            rawEntries.Sum(e => e.BadgeCount),
            completedQuests,
            totalBonusXp,
            leagueDistribution);

        return BusinessResult<ClassroomLeaderboardOutcome>.Success(
            new ClassroomLeaderboardOutcome(classroom.Id, classroom.Name, rankedEntries, engagementSummary));
    }

    public async Task<BusinessResult<TeacherBonusOutcome>> AwardTeacherBonusAsync(
        Guid classroomId,
        Guid teacherId,
        Guid studentId,
        int xpAmount,
        int coinAmount,
        string reason,
        CancellationToken cancellationToken = default)
    {
        var classroom = await _classroomRepository.GetDetailByIdAsync(classroomId, cancellationToken);
        if (classroom is null)
            return BusinessResult<TeacherBonusOutcome>.Failure(404, "CLASSROOM_NOT_FOUND", "Sınıf bulunamadı.");

        if (classroom.TeacherId != teacherId)
            return BusinessResult<TeacherBonusOutcome>.Failure(403, "FORBIDDEN_ACCESS", "Yalnızca kendi sınıfınızdaki öğrencilere bonus XP verebilirsiniz.");

        if (classroom.IsArchived)
            return BusinessResult<TeacherBonusOutcome>.Failure(400, "CLASSROOM_ARCHIVED", "Arşivlenmiş sınıfta bonus XP verilemez.");

        var activeMembers = await _classroomRepository.GetActiveMembersAsync(classroomId, cancellationToken);
        var targetMember = activeMembers.FirstOrDefault(m => m.StudentId == studentId);
        if (targetMember is null)
            return BusinessResult<TeacherBonusOutcome>.Failure(404, "STUDENT_NOT_IN_CLASSROOM", "Seçilen öğrenci bu sınıfta aktif kayıtlı değil.");

        var now = DateTime.UtcNow;
        var profile = await GetOrCreateProfileAsync(studentId, cancellationToken);

        ApplyXpAndCoins(profile, xpAmount, coinAmount);

        var transaction = new XpTransaction
        {
            StudentId = studentId,
            XpDelta = xpAmount,
            CoinDelta = coinAmount,
            SourceType = XpTransactionSource.TeacherBonus,
            Reason = reason.Trim(),
            ReferenceId = classroomId,
            AwardedByUserId = teacherId,
            ClassroomId = classroomId
        };

        await _gamificationRepository.AddXpTransactionAsync(transaction, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var studentName = targetMember.Student is not null
            ? $"{targetMember.Student.FirstName} {targetMember.Student.LastName}".Trim()
            : "Öğrenci";

        return BusinessResult<TeacherBonusOutcome>.Success(
            new TeacherBonusOutcome(
                transaction.Id,
                classroomId,
                studentId,
                studentName,
                xpAmount,
                coinAmount,
                transaction.Reason,
                profile.TotalXp,
                profile.Coins,
                profile.Level,
                GetLeagueDisplayName(profile.League),
                now),
            200,
            $"{studentName} için +{xpAmount} XP bonus verildi.");
    }

    public async Task RecordQuizSubmissionAsync(
        QuizSubmission submission,
        CancellationToken cancellationToken = default)
    {
        var alreadyRecorded = await _gamificationRepository.HasTransactionAsync(
            submission.StudentId,
            XpTransactionSource.QuizSubmission,
            submission.Id,
            cancellationToken);

        if (alreadyRecorded)
            return;

        var now = DateTime.UtcNow;
        var profile = await GetOrCreateProfileAsync(submission.StudentId, cancellationToken);
        await EnsureActiveQuestsAsync(submission.StudentId, now, cancellationToken);

        var achievedScore = submission.FinalScore ?? submission.AutoScore;
        var accuracyRatio = submission.MaxScore > 0 ? achievedScore / submission.MaxScore : 0m;

        var higherOrderCorrectCount = submission.Answers.Count(a =>
            a.IsCorrect == true
            && a.Question is not null
            && (a.Question.BloomLevel == BloomLevel.Analyze
                || a.Question.BloomLevel == BloomLevel.Evaluate
                || a.Question.BloomLevel == BloomLevel.Create));

        var xpGained = QuizBaseXp;
        var coinsGained = QuizBaseCoins;

        if (accuracyRatio >= 0.85m)
        {
            xpGained += 20;
            coinsGained += 10;
        }
        else if (accuracyRatio >= 0.60m)
        {
            xpGained += 10;
            coinsGained += 5;
        }

        if (higherOrderCorrectCount > 0)
        {
            xpGained += higherOrderCorrectCount * 10;
            coinsGained += higherOrderCorrectCount * 5;
        }

        ApplyXpAndCoins(profile, xpGained, coinsGained);
        UpdateStreak(profile, now);

        var quizTitle = submission.Quiz?.Title ?? "Quiz";
        await _gamificationRepository.AddXpTransactionAsync(new XpTransaction
        {
            StudentId = submission.StudentId,
            XpDelta = xpGained,
            CoinDelta = coinsGained,
            SourceType = XpTransactionSource.QuizSubmission,
            Reason = $"'{quizTitle}' quiz gönderimi tamamlandı.",
            ReferenceId = submission.Id,
            ClassroomId = submission.ClassroomId
        }, cancellationToken);

        await IncrementQuestProgressAsync(submission.StudentId, now, QuestTriggerType.QuizSubmitted, 1, cancellationToken);
        if (higherOrderCorrectCount > 0)
        {
            await IncrementQuestProgressAsync(
                submission.StudentId,
                now,
                QuestTriggerType.HigherOrderBloomCorrect,
                higherOrderCorrectCount,
                cancellationToken);
        }

        await EvaluateBadgesAsync(
            profile,
            now,
            isLearningActivity: true,
            quizAccuracyRatio: accuracyRatio,
            checkedHigherOrderBloom: higherOrderCorrectCount > 0,
            checkedMisconceptionReview: false,
            checkedSocratic: false,
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task RecordSocraticInteractionAsync(
        Guid studentId,
        Guid sessionId,
        Guid classroomId,
        bool offTopicDetected,
        CancellationToken cancellationToken = default)
    {
        if (offTopicDetected)
            return;

        var now = DateTime.UtcNow;
        var profile = await GetOrCreateProfileAsync(studentId, cancellationToken);
        await EnsureActiveQuestsAsync(studentId, now, cancellationToken);

        ApplyXpAndCoins(profile, SocraticInteractionXp, SocraticInteractionCoins);
        UpdateStreak(profile, now);

        await _gamificationRepository.AddXpTransactionAsync(new XpTransaction
        {
            StudentId = studentId,
            XpDelta = SocraticInteractionXp,
            CoinDelta = SocraticInteractionCoins,
            SourceType = XpTransactionSource.SocraticInteraction,
            Reason = "Sokratik Asistan ile sorgulama adımı tamamlandı.",
            ReferenceId = sessionId,
            ClassroomId = classroomId
        }, cancellationToken);

        await IncrementQuestProgressAsync(studentId, now, QuestTriggerType.SocraticInteraction, 1, cancellationToken);

        await EvaluateBadgesAsync(
            profile,
            now,
            isLearningActivity: true,
            quizAccuracyRatio: null,
            checkedHigherOrderBloom: false,
            checkedMisconceptionReview: false,
            checkedSocratic: true,
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task RecordMisconceptionReviewAsync(
        Guid studentId,
        Guid misconceptionAnalysisId,
        Guid classroomId,
        CancellationToken cancellationToken = default)
    {
        var alreadyReviewed = await _gamificationRepository.HasTransactionAsync(
            studentId,
            XpTransactionSource.MisconceptionReview,
            misconceptionAnalysisId,
            cancellationToken);

        if (alreadyReviewed)
            return;

        var now = DateTime.UtcNow;
        var profile = await GetOrCreateProfileAsync(studentId, cancellationToken);
        await EnsureActiveQuestsAsync(studentId, now, cancellationToken);

        ApplyXpAndCoins(profile, MisconceptionReviewXp, MisconceptionReviewCoins);
        UpdateStreak(profile, now);

        await _gamificationRepository.AddXpTransactionAsync(new XpTransaction
        {
            StudentId = studentId,
            XpDelta = MisconceptionReviewXp,
            CoinDelta = MisconceptionReviewCoins,
            SourceType = XpTransactionSource.MisconceptionReview,
            Reason = "Kavram yanılgısı geri bildirimi incelendi.",
            ReferenceId = misconceptionAnalysisId,
            ClassroomId = classroomId
        }, cancellationToken);

        await IncrementQuestProgressAsync(studentId, now, QuestTriggerType.MisconceptionReviewed, 1, cancellationToken);

        await EvaluateBadgesAsync(
            profile,
            now,
            isLearningActivity: true,
            quizAccuracyRatio: null,
            checkedHigherOrderBloom: false,
            checkedMisconceptionReview: true,
            checkedSocratic: false,
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<BusinessResult<ClassroomDuelArenaOutcome>> GetClassroomDuelsAsync(
        Guid classroomId,
        Guid userId,
        string role,
        CancellationToken cancellationToken = default)
    {
        var classroom = await _classroomRepository.GetDetailByIdAsync(classroomId, cancellationToken);
        if (classroom is null)
            return BusinessResult<ClassroomDuelArenaOutcome>.Failure(404, "CLASSROOM_NOT_FOUND", "Sınıf bulunamadı.");

        if (string.Equals(role, AppRoles.Teacher, StringComparison.OrdinalIgnoreCase))
        {
            if (classroom.TeacherId != userId)
                return BusinessResult<ClassroomDuelArenaOutcome>.Failure(403, "FORBIDDEN_ACCESS", "Bu sınıfın düello arenasına erişim yetkiniz yok.");
        }
        else if (string.Equals(role, AppRoles.Student, StringComparison.OrdinalIgnoreCase))
        {
            var isMember = !classroom.IsArchived && classroom.Members.Any(m => m.StudentId == userId && m.IsActive);
            if (!isMember)
                return BusinessResult<ClassroomDuelArenaOutcome>.Failure(403, "FORBIDDEN_ACCESS", "Bu sınıfa aktif kaydınız bulunmuyor.");
        }
        else
        {
            return BusinessResult<ClassroomDuelArenaOutcome>.Failure(403, "FORBIDDEN_ACCESS", "Bu kaynağa erişim yetkiniz yok.");
        }

        var activeMembers = await _classroomRepository.GetActiveMembersAsync(classroomId, cancellationToken);
        var studentIds = activeMembers.Select(m => m.StudentId).ToList();
        var profiles = await _gamificationRepository.GetProfilesByStudentIdsAsync(studentIds, cancellationToken);
        var profileByStudent = profiles.ToDictionary(p => p.StudentId);

        var duels = await _gamificationRepository.GetDuelsByClassroomAsync(classroomId, cancellationToken);

        var incoming = duels
            .Where(d => d.Status == DuelStatus.Pending && d.OpponentId == userId)
            .OrderByDescending(d => d.CreatedAt)
            .Select(MapDuelOutcome)
            .ToList();

        var outgoing = duels
            .Where(d => d.Status == DuelStatus.Pending && d.ChallengerId == userId)
            .OrderByDescending(d => d.CreatedAt)
            .Select(MapDuelOutcome)
            .ToList();

        var completed = duels
            .Where(d => d.Status == DuelStatus.Completed)
            .OrderByDescending(d => d.CompletedAt ?? d.CreatedAt)
            .Take(20)
            .Select(MapDuelOutcome)
            .ToList();

        var winsMap = new Dictionary<Guid, int>();
        var lossesMap = new Dictionary<Guid, int>();
        var drawsMap = new Dictionary<Guid, int>();

        foreach (var duel in duels.Where(d => d.Status == DuelStatus.Completed))
        {
            if (duel.WinnerId.HasValue)
            {
                var winnerId = duel.WinnerId.Value;
                var loserId = winnerId == duel.ChallengerId ? duel.OpponentId : duel.ChallengerId;
                winsMap[winnerId] = winsMap.GetValueOrDefault(winnerId) + 1;
                lossesMap[loserId] = lossesMap.GetValueOrDefault(loserId) + 1;
            }
            else
            {
                drawsMap[duel.ChallengerId] = drawsMap.GetValueOrDefault(duel.ChallengerId) + 1;
                drawsMap[duel.OpponentId] = drawsMap.GetValueOrDefault(duel.OpponentId) + 1;
            }
        }

        var rawStandings = activeMembers.Select(member =>
        {
            profileByStudent.TryGetValue(member.StudentId, out var profile);
            var wins = winsMap.GetValueOrDefault(member.StudentId);
            var losses = lossesMap.GetValueOrDefault(member.StudentId);
            var draws = drawsMap.GetValueOrDefault(member.StudentId);
            var totalDuels = wins + losses + draws;
            var winRate = totalDuels > 0 ? Math.Round(wins * 100.0 / totalDuels, 1) : 0;
            var name = member.Student is not null
                ? $"{member.Student.FirstName} {member.Student.LastName}".Trim()
                : "Öğrenci";
            var league = profile?.League ?? GamificationLeague.Kasif;

            return new
            {
                member.StudentId,
                StudentName = name,
                Wins = wins,
                Losses = losses,
                Draws = draws,
                TotalDuels = totalDuels,
                WinRate = winRate,
                TotalXp = profile?.TotalXp ?? 0,
                Level = profile?.Level ?? 1,
                LeagueDisplayName = GetLeagueDisplayName(league),
                SelectedMascotTheme = profile?.SelectedMascotTheme ?? "default"
            };
        })
        .OrderByDescending(x => x.Wins)
        .ThenBy(x => x.Losses)
        .ThenByDescending(x => x.TotalXp)
        .ThenBy(x => x.StudentName, StringComparer.OrdinalIgnoreCase)
        .ToList();

        var standings = rawStandings
            .Select((s, idx) => new DuelStandingOutcome(
                idx + 1,
                s.StudentId,
                s.StudentName,
                s.Wins,
                s.Losses,
                s.Draws,
                s.TotalDuels,
                s.WinRate,
                s.TotalXp,
                s.Level,
                s.LeagueDisplayName,
                s.SelectedMascotTheme,
                s.StudentId == userId))
            .ToList();

        var availableOpponents = rawStandings
            .Where(s => s.StudentId != userId)
            .Select(s => new DuelOpponentOptionOutcome(
                s.StudentId,
                s.StudentName,
                s.TotalXp,
                s.Level,
                s.LeagueDisplayName,
                s.SelectedMascotTheme,
                s.Wins,
                s.Losses))
            .ToList();

        var (sampleQuestions, _) = await BuildDuelQuestionPackAsync(classroomId, null, cancellationToken);

        return BusinessResult<ClassroomDuelArenaOutcome>.Success(
            new ClassroomDuelArenaOutcome(
                classroom.Id,
                classroom.Name,
                incoming,
                outgoing,
                completed,
                standings,
                availableOpponents,
                sampleQuestions));
    }

    public async Task<BusinessResult<DuelChallengeOutcome>> CreateDuelAsync(
        Guid classroomId,
        Guid challengerId,
        Guid opponentId,
        Guid? quizId,
        string? topicTitle,
        int challengerScore,
        int challengerTimeSeconds,
        int? stakeXp,
        IReadOnlyList<DuelQuestionItem>? providedQuestions,
        CancellationToken cancellationToken = default)
    {
        if (challengerId == opponentId)
            return BusinessResult<DuelChallengeOutcome>.Failure(400, "INVALID_OPPONENT", "Kendinize meydan okuyamazsınız.");

        var classroom = await _classroomRepository.GetDetailByIdAsync(classroomId, cancellationToken);
        if (classroom is null)
            return BusinessResult<DuelChallengeOutcome>.Failure(404, "CLASSROOM_NOT_FOUND", "Sınıf bulunamadı.");

        if (classroom.IsArchived)
            return BusinessResult<DuelChallengeOutcome>.Failure(400, "CLASSROOM_ARCHIVED", "Arşivlenmiş sınıfta bilgi düellosu başlatılamaz.");

        var activeMembers = await _classroomRepository.GetActiveMembersAsync(classroomId, cancellationToken);
        var challengerMember = activeMembers.FirstOrDefault(m => m.StudentId == challengerId);
        if (challengerMember is null)
            return BusinessResult<DuelChallengeOutcome>.Failure(403, "FORBIDDEN_ACCESS", "Bu sınıfa aktif kaydınız bulunmuyor.");

        var opponentMember = activeMembers.FirstOrDefault(m => m.StudentId == opponentId);
        if (opponentMember is null)
            return BusinessResult<DuelChallengeOutcome>.Failure(404, "OPPONENT_NOT_IN_CLASSROOM", "Seçilen rakip öğrenci bu sınıfta aktif kayıtlı değil.");

        IReadOnlyList<DuelQuestionItem> questions;
        string? resolvedTopicFromQuiz = null;

        if (providedQuestions is not null && providedQuestions.Count == DuelQuestionCount)
        {
            questions = providedQuestions
                .Select((q, i) => new DuelQuestionItem(
                    i + 1,
                    q.QuestionText.Trim(),
                    q.Options.Select(o => o.Trim()).Where(o => o.Length > 0).ToList(),
                    q.CorrectAnswer.Trim(),
                    string.IsNullOrWhiteSpace(q.BloomLevel) ? "Understand" : q.BloomLevel.Trim(),
                    string.IsNullOrWhiteSpace(q.Explanation) ? null : q.Explanation.Trim()))
                .ToList();
        }
        else
        {
            var pack = await BuildDuelQuestionPackAsync(classroomId, quizId, cancellationToken);
            questions = pack.Questions;
            resolvedTopicFromQuiz = pack.TopicTitle;
        }

        var finalTopic = !string.IsNullOrWhiteSpace(topicTitle)
            ? topicTitle.Trim()
            : !string.IsNullOrWhiteSpace(resolvedTopicFromQuiz)
                ? resolvedTopicFromQuiz
                : $"{classroom.Subject} Bilgi Düellosu";

        if (finalTopic.Length > 200)
            finalTopic = finalTopic[..200];

        var duel = new DuelChallenge
        {
            ClassroomId = classroomId,
            ChallengerId = challengerId,
            OpponentId = opponentId,
            TopicTitle = finalTopic,
            QuestionsJson = JsonSerializer.Serialize(questions, JsonOptions),
            ChallengerScore = Math.Clamp(challengerScore, 0, DuelQuestionCount),
            ChallengerTimeSeconds = Math.Max(1, challengerTimeSeconds),
            StakeXp = stakeXp ?? DefaultDuelStakeXp,
            Status = DuelStatus.Pending
        };

        await _gamificationRepository.AddDuelAsync(duel, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var saved = await _gamificationRepository.GetDuelByIdAsync(duel.Id, cancellationToken) ?? duel;
        return BusinessResult<DuelChallengeOutcome>.Success(
            MapDuelOutcome(saved),
            201,
            "1v1 bilgi düellosu meydan okuması gönderildi.");
    }

    public async Task<BusinessResult<AcceptDuelOutcome>> AcceptDuelAsync(
        Guid duelId,
        Guid opponentId,
        int opponentScore,
        int opponentTimeSeconds,
        CancellationToken cancellationToken = default)
    {
        var duel = await _gamificationRepository.GetDuelByIdAsync(duelId, cancellationToken);
        if (duel is null)
            return BusinessResult<AcceptDuelOutcome>.Failure(404, "DUEL_NOT_FOUND", "Düello kaydı bulunamadı.");

        if (duel.OpponentId != opponentId)
            return BusinessResult<AcceptDuelOutcome>.Failure(403, "FORBIDDEN_ACCESS", "Yalnızca size gönderilen meydan okumaları kabul edebilirsiniz.");

        if (duel.Status != DuelStatus.Pending)
            return BusinessResult<AcceptDuelOutcome>.Failure(409, "DUEL_ALREADY_COMPLETED", "Bu düello daha önce tamamlandı.");

        if (duel.Classroom is null || duel.Classroom.IsArchived)
            return BusinessResult<AcceptDuelOutcome>.Failure(400, "CLASSROOM_ARCHIVED", "Arşivlenmiş sınıftaki düello tamamlanamaz.");

        var member = await _classroomRepository.GetMemberAsync(duel.ClassroomId, opponentId, cancellationToken);
        if (member is null || !member.IsActive)
            return BusinessResult<AcceptDuelOutcome>.Failure(403, "FORBIDDEN_ACCESS", "Bu sınıfa aktif kaydınız bulunmuyor.");

        var now = DateTime.UtcNow;
        var clampedScore = Math.Clamp(opponentScore, 0, DuelQuestionCount);
        var clampedTime = Math.Max(1, opponentTimeSeconds);

        duel.OpponentScore = clampedScore;
        duel.OpponentTimeSeconds = clampedTime;
        duel.Status = DuelStatus.Completed;
        duel.CompletedAt = now;

        Guid? winnerId = null;
        if (duel.ChallengerScore > clampedScore)
        {
            winnerId = duel.ChallengerId;
        }
        else if (clampedScore > duel.ChallengerScore)
        {
            winnerId = duel.OpponentId;
        }
        else if (duel.ChallengerTimeSeconds < clampedTime)
        {
            winnerId = duel.ChallengerId;
        }
        else if (clampedTime < duel.ChallengerTimeSeconds)
        {
            winnerId = duel.OpponentId;
        }

        duel.WinnerId = winnerId;

        var winnerXpAwarded = 0;
        var winnerCoinsAwarded = 0;
        var newlyEarnedBadges = new List<string>();

        if (winnerId.HasValue)
        {
            winnerXpAwarded = duel.StakeXp > 0 ? duel.StakeXp : DefaultDuelStakeXp;
            winnerCoinsAwarded = DuelWinnerCoins;

            var winnerProfile = await GetOrCreateProfileAsync(winnerId.Value, cancellationToken);
            await EnsureActiveQuestsAsync(winnerId.Value, now, cancellationToken);

            ApplyXpAndCoins(winnerProfile, winnerXpAwarded, winnerCoinsAwarded);
            UpdateStreak(winnerProfile, now);

            await _gamificationRepository.AddXpTransactionAsync(new XpTransaction
            {
                StudentId = winnerId.Value,
                XpDelta = winnerXpAwarded,
                CoinDelta = winnerCoinsAwarded,
                SourceType = XpTransactionSource.DuelVictory,
                Reason = $"'{duel.TopicTitle}' 1v1 bilgi düellosunu kazandın.",
                ReferenceId = duel.Id,
                ClassroomId = duel.ClassroomId
            }, cancellationToken);

            await IncrementQuestProgressAsync(winnerId.Value, now, QuestTriggerType.DuelWon, 1, cancellationToken);

            newlyEarnedBadges = await EvaluateBadgesAsync(
                winnerProfile,
                now,
                isLearningActivity: true,
                quizAccuracyRatio: null,
                checkedHigherOrderBloom: false,
                checkedMisconceptionReview: false,
                checkedSocratic: false,
                cancellationToken,
                checkedDuelWin: true);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var completedDuel = await _gamificationRepository.GetDuelByIdAsync(duel.Id, cancellationToken) ?? duel;
        var isDraw = !winnerId.HasValue;
        var message = isDraw
            ? "Düello berabere tamamlandı! İki oyuncu da aynı skor ve sürede bitirdi."
            : winnerId == opponentId
                ? $"Tebrikler! Düelloyu kazandın ve +{winnerXpAwarded} XP, +{winnerCoinsAwarded} PedagoPuan elde ettin."
                : "Düello tamamlandı! Rakibin bu karşılaşmayı kazandı.";

        return BusinessResult<AcceptDuelOutcome>.Success(
            new AcceptDuelOutcome(
                MapDuelOutcome(completedDuel),
                isDraw,
                winnerXpAwarded,
                winnerCoinsAwarded,
                newlyEarnedBadges),
            200,
            message);
    }

    private async Task<StudentGamificationProfile> GetOrCreateProfileAsync(
        Guid studentId,
        CancellationToken cancellationToken)
    {
        var profile = await _gamificationRepository.GetProfileByStudentIdAsync(studentId, cancellationToken);
        if (profile is not null)
            return profile;

        profile = new StudentGamificationProfile
        {
            StudentId = studentId,
            TotalXp = 0,
            Coins = 0,
            Level = 1,
            Title = ResolveTitle(1),
            League = GamificationLeague.Kasif,
            CurrentStreak = 0,
            LongestStreak = 0,
            SelectedMascotTheme = "default",
            HasCompletedOnboarding = false
        };

        await _gamificationRepository.AddProfileAsync(profile, cancellationToken);
        return profile;
    }

    private async Task EnsureActiveQuestsAsync(
        Guid studentId,
        DateTime utcNow,
        CancellationToken cancellationToken)
    {
        var dailyKey = GetDailyPeriodKey(utcNow);
        var weeklyKey = GetWeeklyPeriodKey(utcNow);
        var periodKeys = new[] { dailyKey, weeklyKey };

        var activeQuests = await _gamificationRepository.GetActiveQuestsAsync(cancellationToken);
        var existingQuests = await _gamificationRepository.GetStudentQuestsForPeriodsAsync(studentId, periodKeys, cancellationToken);

        var existingKeys = existingQuests
            .Select(sq => (sq.QuestId, sq.PeriodKey))
            .ToHashSet();

        var newStudentQuests = new List<StudentQuest>();

        foreach (var quest in activeQuests)
        {
            var periodKey = quest.Period == QuestPeriod.Daily ? dailyKey : weeklyKey;
            if (!existingKeys.Contains((quest.Id, periodKey)))
            {
                newStudentQuests.Add(new StudentQuest
                {
                    StudentId = studentId,
                    QuestId = quest.Id,
                    PeriodKey = periodKey,
                    TargetCount = quest.TargetCount,
                    CurrentCount = 0,
                    XpReward = quest.XpReward,
                    CoinReward = quest.CoinReward,
                    IsCompleted = false,
                    IsClaimed = false
                });
            }
        }

        if (newStudentQuests.Count > 0)
        {
            await _gamificationRepository.AddStudentQuestsAsync(newStudentQuests, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }

    private async Task IncrementQuestProgressAsync(
        Guid studentId,
        DateTime utcNow,
        QuestTriggerType triggerType,
        int incrementBy,
        CancellationToken cancellationToken)
    {
        if (incrementBy <= 0)
            return;

        var periodKeys = new[] { GetDailyPeriodKey(utcNow), GetWeeklyPeriodKey(utcNow) };
        var studentQuests = await _gamificationRepository.GetStudentQuestsForPeriodsAsync(studentId, periodKeys, cancellationToken);

        foreach (var sq in studentQuests)
        {
            if (sq.Quest is null || sq.Quest.TriggerType != triggerType || sq.IsCompleted)
                continue;

            sq.CurrentCount = Math.Min(sq.TargetCount, sq.CurrentCount + incrementBy);
            if (sq.CurrentCount >= sq.TargetCount)
            {
                sq.IsCompleted = true;
                sq.CompletedAt = utcNow;
            }
        }
    }

    private async Task<List<string>> EvaluateBadgesAsync(
        StudentGamificationProfile profile,
        DateTime utcNow,
        bool isLearningActivity,
        decimal? quizAccuracyRatio,
        bool checkedHigherOrderBloom,
        bool checkedMisconceptionReview,
        bool checkedSocratic,
        CancellationToken cancellationToken,
        bool checkedDuelWin = false)
    {
        var activeBadges = await _gamificationRepository.GetActiveBadgesAsync(cancellationToken);
        var earnedBadges = await _gamificationRepository.GetStudentBadgesAsync(profile.StudentId, cancellationToken);
        var earnedCodes = earnedBadges
            .Where(sb => sb.Badge is not null)
            .Select(sb => sb.Badge!.Code)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var eligibleCodes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        if (isLearningActivity && !earnedCodes.Contains("FIRST_STEP"))
            eligibleCodes.Add("FIRST_STEP");

        if (quizAccuracyRatio.HasValue && quizAccuracyRatio.Value >= 0.85m && !earnedCodes.Contains("SHARP_MIND"))
            eligibleCodes.Add("SHARP_MIND");

        if (checkedHigherOrderBloom && !earnedCodes.Contains("BLOOM_MASTER"))
        {
            var higherOrderTotal = await _gamificationRepository.CountHigherOrderBloomCorrectAnswersAsync(
                profile.StudentId,
                cancellationToken);
            if (higherOrderTotal >= 3)
                eligibleCodes.Add("BLOOM_MASTER");
        }

        if (checkedMisconceptionReview && !earnedCodes.Contains("CONCEPT_DETECTIVE"))
            eligibleCodes.Add("CONCEPT_DETECTIVE");

        if (checkedSocratic && !earnedCodes.Contains("SOCRATIC_THINKER"))
        {
            var socraticMessages = await _gamificationRepository.CountStudentSocraticMessagesAsync(
                profile.StudentId,
                cancellationToken);
            if (socraticMessages >= 3)
                eligibleCodes.Add("SOCRATIC_THINKER");
        }

        if (profile.CurrentStreak >= 3 && !earnedCodes.Contains("STREAK_3"))
            eligibleCodes.Add("STREAK_3");

        if (checkedDuelWin && !earnedCodes.Contains("DUEL_CHAMPION"))
            eligibleCodes.Add("DUEL_CHAMPION");

        var newlyEarnedNames = new List<string>();
        foreach (var badge in activeBadges)
        {
            if (!eligibleCodes.Contains(badge.Code))
                continue;

            await _gamificationRepository.AddStudentBadgeAsync(new StudentBadge
            {
                StudentId = profile.StudentId,
                BadgeId = badge.Id,
                EarnedAt = utcNow
            }, cancellationToken);

            if (badge.XpBonus > 0 || badge.CoinBonus > 0)
            {
                ApplyXpAndCoins(profile, badge.XpBonus, badge.CoinBonus);
                await _gamificationRepository.AddXpTransactionAsync(new XpTransaction
                {
                    StudentId = profile.StudentId,
                    XpDelta = badge.XpBonus,
                    CoinDelta = badge.CoinBonus,
                    SourceType = XpTransactionSource.BadgeBonus,
                    Reason = $"'{badge.Name}' rozetini kazandın.",
                    ReferenceId = badge.Id
                }, cancellationToken);
            }

            newlyEarnedNames.Add(badge.Name);
        }

        return newlyEarnedNames;
    }

    private async Task<GamificationProfileOutcome> BuildProfileOutcomeAsync(
        StudentGamificationProfile profile,
        DateTime utcNow,
        CancellationToken cancellationToken)
    {
        var periodKeys = new[] { GetDailyPeriodKey(utcNow), GetWeeklyPeriodKey(utcNow) };

        var allBadges = await _gamificationRepository.GetActiveBadgesAsync(cancellationToken);
        var earnedBadges = await _gamificationRepository.GetStudentBadgesAsync(profile.StudentId, cancellationToken);
        var earnedByBadgeId = earnedBadges.ToDictionary(sb => sb.BadgeId);

        var badgeOutcomes = allBadges
            .Select(b =>
            {
                var hasEarned = earnedByBadgeId.TryGetValue(b.Id, out var studentBadge);
                return new BadgeCatalogItemOutcome(b, hasEarned, studentBadge?.EarnedAt);
            })
            .ToList();

        var studentQuests = await _gamificationRepository.GetStudentQuestsForPeriodsAsync(
            profile.StudentId,
            periodKeys,
            cancellationToken);

        var questOutcomes = studentQuests
            .Where(sq => sq.Quest is not null)
            .Select(sq => new StudentQuestItemOutcome(sq, sq.Quest!))
            .ToList();

        var allRewards = await _gamificationRepository.GetActiveRewardItemsAsync(cancellationToken);
        var ownedRewards = await _gamificationRepository.GetStudentRewardsAsync(profile.StudentId, cancellationToken);
        var ownedByItemId = ownedRewards.ToDictionary(sr => sr.RewardItemId);

        var rewardOutcomes = allRewards
            .Select(item =>
            {
                var isUnlocked = ownedByItemId.TryGetValue(item.Id, out var studentReward);
                return new RewardCatalogItemOutcome(
                    item,
                    isUnlocked,
                    studentReward?.IsEquipped ?? false,
                    studentReward?.UnlockedAt,
                    !isUnlocked && profile.Coins >= item.CoinCost);
            })
            .ToList();

        var recentTransactions = await _gamificationRepository.GetRecentTransactionsAsync(
            profile.StudentId,
            15,
            cancellationToken);

        var (level, levelStartXp, nextLevelXpRequired) = CalculateLevelProgress(profile.TotalXp);
        var progressInLevel = Math.Max(0, profile.TotalXp - levelStartXp);
        var progressPercent = nextLevelXpRequired > 0
            ? Math.Clamp(Math.Round(progressInLevel * 100.0 / nextLevelXpRequired, 1), 0, 100)
            : 100;

        if (profile.Level != level)
        {
            profile.Level = level;
            profile.Title = ResolveTitle(level);
            profile.League = ResolveLeague(profile.TotalXp);
        }

        return new GamificationProfileOutcome(
            profile,
            levelStartXp,
            nextLevelXpRequired,
            progressPercent,
            GetLeagueDisplayName(profile.League),
            badgeOutcomes,
            questOutcomes,
            rewardOutcomes,
            recentTransactions);
    }

    private static void ApplyXpAndCoins(StudentGamificationProfile profile, int xpDelta, int coinDelta)
    {
        profile.TotalXp = Math.Max(0, profile.TotalXp + xpDelta);
        profile.Coins = Math.Max(0, profile.Coins + coinDelta);

        var (level, _, _) = CalculateLevelProgress(profile.TotalXp);
        profile.Level = level;
        profile.Title = ResolveTitle(level);
        profile.League = ResolveLeague(profile.TotalXp);
    }

    private static void UpdateStreak(StudentGamificationProfile profile, DateTime utcNow)
    {
        var today = utcNow.Date;

        if (!profile.LastActivityDate.HasValue)
        {
            profile.CurrentStreak = 1;
        }
        else
        {
            var lastDate = profile.LastActivityDate.Value.Date;
            if (lastDate == today.AddDays(-1))
            {
                profile.CurrentStreak += 1;
            }
            else if (lastDate < today.AddDays(-1))
            {
                profile.CurrentStreak = 1;
            }
            else if (profile.CurrentStreak == 0)
            {
                profile.CurrentStreak = 1;
            }
        }

        if (profile.CurrentStreak > profile.LongestStreak)
        {
            profile.LongestStreak = profile.CurrentStreak;
        }

        profile.LastActivityDate = utcNow;
    }

    private static (int Level, int LevelStartXp, int NextLevelXpRequired) CalculateLevelProgress(int totalXp)
    {
        var safeXp = Math.Max(0, totalXp);
        var level = 1;
        var levelStart = 0;
        var step = 100;

        while (safeXp >= levelStart + step)
        {
            levelStart += step;
            level++;
            step = 100 + (level - 1) * 50;
        }

        return (level, levelStart, step);
    }

    private static GamificationLeague ResolveLeague(int totalXp) => totalXp switch
    {
        >= 1500 => GamificationLeague.Efsane,
        >= 750 => GamificationLeague.Usta,
        >= 250 => GamificationLeague.Bilgin,
        _ => GamificationLeague.Kasif
    };

    private static string ResolveTitle(int level) => level switch
    {
        >= 10 => "Pedago Efsanesi",
        >= 7 => "Bloom Ustası",
        >= 5 => "Genç Bilgin",
        >= 3 => "Kavram Avcısı",
        _ => "Meraklı Kaşif"
    };

    private static string GetLeagueDisplayName(GamificationLeague league) => league switch
    {
        GamificationLeague.Kasif => "Kaşif",
        GamificationLeague.Bilgin => "Bilgin",
        GamificationLeague.Usta => "Usta",
        GamificationLeague.Efsane => "Efsane",
        _ => "Kaşif"
    };

    private static string GetDailyPeriodKey(DateTime utcNow) =>
        utcNow.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static string GetWeeklyPeriodKey(DateTime utcNow)
    {
        var isoYear = ISOWeek.GetYear(utcNow);
        var isoWeek = ISOWeek.GetWeekOfYear(utcNow);
        return $"{isoYear}-W{isoWeek:D2}";
    }

    private async Task<(IReadOnlyList<DuelQuestionItem> Questions, string? TopicTitle)> BuildDuelQuestionPackAsync(
        Guid classroomId,
        Guid? quizId,
        CancellationToken cancellationToken)
    {
        var quizzes = await _assessmentRepository.GetPublishedQuizzesByClassroomAsync(classroomId, cancellationToken);
        var candidateQuizzes = quizzes.AsEnumerable();
        string? resolvedTopic = null;

        if (quizId.HasValue)
        {
            var selectedQuiz = quizzes.FirstOrDefault(q => q.Id == quizId.Value);
            if (selectedQuiz is not null)
            {
                resolvedTopic = string.IsNullOrWhiteSpace(selectedQuiz.Topic) ? selectedQuiz.Title : selectedQuiz.Topic;
                candidateQuizzes = new[] { selectedQuiz }.Concat(quizzes.Where(q => q.Id != selectedQuiz.Id));
            }
        }
        else if (quizzes.Count > 0)
        {
            var latestQuiz = quizzes[0];
            resolvedTopic = string.IsNullOrWhiteSpace(latestQuiz.Topic) ? latestQuiz.Title : latestQuiz.Topic;
        }

        var selectedQuestions = new List<DuelQuestionItem>();
        foreach (var quiz in candidateQuizzes)
        {
            foreach (var question in quiz.Questions.OrderBy(q => q.OrderIndex))
            {
                if (question.QuestionType == QuestionType.ShortAnswer)
                    continue;

                var options = DeserializeOptions(question.OptionsJson);
                if (options.Count < 2)
                    continue;

                selectedQuestions.Add(new DuelQuestionItem(
                    selectedQuestions.Count + 1,
                    question.QuestionText,
                    options,
                    question.CorrectAnswer,
                    question.BloomLevel.ToString(),
                    question.Explanation));

                if (selectedQuestions.Count == DuelQuestionCount)
                    break;
            }

            if (selectedQuestions.Count == DuelQuestionCount)
                break;
        }

        if (selectedQuestions.Count < DuelQuestionCount)
        {
            foreach (var fallback in BuiltInBoteQuestionPool)
            {
                if (selectedQuestions.Count == DuelQuestionCount)
                    break;

                selectedQuestions.Add(new DuelQuestionItem(
                    selectedQuestions.Count + 1,
                    fallback.QuestionText,
                    fallback.Options,
                    fallback.CorrectAnswer,
                    fallback.BloomLevel,
                    fallback.Explanation));
            }
        }

        return (selectedQuestions, resolvedTopic);
    }

    private static DuelChallengeOutcome MapDuelOutcome(DuelChallenge entity)
    {
        var challengerName = entity.Challenger is not null
            ? $"{entity.Challenger.FirstName} {entity.Challenger.LastName}".Trim()
            : "Öğrenci";
        var opponentName = entity.Opponent is not null
            ? $"{entity.Opponent.FirstName} {entity.Opponent.LastName}".Trim()
            : "Öğrenci";
        var winnerName = entity.Winner is not null
            ? $"{entity.Winner.FirstName} {entity.Winner.LastName}".Trim()
            : entity.WinnerId.HasValue
                ? (entity.WinnerId == entity.ChallengerId ? challengerName : opponentName)
                : null;

        return new DuelChallengeOutcome(
            entity.Id,
            entity.ClassroomId,
            entity.ChallengerId,
            challengerName,
            entity.OpponentId,
            opponentName,
            entity.TopicTitle,
            DeserializeDuelQuestions(entity.QuestionsJson),
            entity.ChallengerScore,
            entity.ChallengerTimeSeconds,
            entity.OpponentScore,
            entity.OpponentTimeSeconds,
            entity.WinnerId,
            winnerName,
            entity.StakeXp,
            entity.Status.ToString(),
            entity.CreatedAt,
            entity.CompletedAt);
    }

    private static List<string> DeserializeOptions(string? optionsJson)
    {
        if (string.IsNullOrWhiteSpace(optionsJson))
            return new List<string>();

        try
        {
            return JsonSerializer.Deserialize<List<string>>(optionsJson, JsonOptions) ?? new List<string>();
        }
        catch
        {
            return new List<string>();
        }
    }

    private static IReadOnlyList<DuelQuestionItem> DeserializeDuelQuestions(string? questionsJson)
    {
        if (string.IsNullOrWhiteSpace(questionsJson))
            return Array.Empty<DuelQuestionItem>();

        try
        {
            return JsonSerializer.Deserialize<List<DuelQuestionItem>>(questionsJson, JsonOptions) ?? new List<DuelQuestionItem>();
        }
        catch
        {
            return Array.Empty<DuelQuestionItem>();
        }
    }
}
