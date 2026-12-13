using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PedagoAI.Entities.Enums;
using PedagoAI.Entities.Gamification;

namespace PedagoAI.DataAccess.Configurations;

public class QuestConfiguration : IEntityTypeConfiguration<Quest>
{
    private static readonly DateTime SeedDate = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public void Configure(EntityTypeBuilder<Quest> builder)
    {
        builder.ToTable("Quests");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Code)
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(x => x.Title)
            .HasMaxLength(150)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(x => x.Period)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(x => x.TriggerType)
            .HasConversion<string>()
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(x => x.IsActive)
            .HasDefaultValue(true);

        builder.HasIndex(x => x.Code)
            .IsUnique();

        builder.HasData(
            new Quest
            {
                Id = Guid.Parse("c1000000-0000-0000-0000-000000000001"),
                Code = "DAILY_QUIZ_1",
                Title = "1 Quiz Çöz",
                Description = "Bugün sınıfta yayınlanan en az 1 quizi tamamla.",
                Period = QuestPeriod.Daily,
                TriggerType = QuestTriggerType.QuizSubmitted,
                TargetCount = 1,
                XpReward = 40,
                CoinReward = 20,
                DisplayOrder = 1,
                IsActive = true,
                CreatedAt = SeedDate
            },
            new Quest
            {
                Id = Guid.Parse("c1000000-0000-0000-0000-000000000002"),
                Code = "DAILY_SOCRATIC_WORK",
                Title = "Sokratik Asistanla Çalış",
                Description = "Sokratik Asistan ile en az 2 yönlendirici soru-cevap etkileşimi yap.",
                Period = QuestPeriod.Daily,
                TriggerType = QuestTriggerType.SocraticInteraction,
                TargetCount = 2,
                XpReward = 35,
                CoinReward = 15,
                DisplayOrder = 2,
                IsActive = true,
                CreatedAt = SeedDate
            },
            new Quest
            {
                Id = Guid.Parse("c1000000-0000-0000-0000-000000000003"),
                Code = "DAILY_MISCONCEPTION_REVIEW",
                Title = "Kavram Yanılgısı Geri Bildirimini İncele",
                Description = "Öğretmen onaylı bir kavram yanılgısı geri bildirimini incele.",
                Period = QuestPeriod.Daily,
                TriggerType = QuestTriggerType.MisconceptionReviewed,
                TargetCount = 1,
                XpReward = 30,
                CoinReward = 15,
                DisplayOrder = 3,
                IsActive = true,
                CreatedAt = SeedDate
            },
            new Quest
            {
                Id = Guid.Parse("c1000000-0000-0000-0000-000000000004"),
                Code = "WEEKLY_HIGHER_BLOOM",
                Title = "Üst Düzey Bloom Sorusu Doğru Yap",
                Description = "Bu hafta Analiz, Değerlendirme veya Yaratma düzeyinde 3 soruyu doğru yanıtla.",
                Period = QuestPeriod.Weekly,
                TriggerType = QuestTriggerType.HigherOrderBloomCorrect,
                TargetCount = 3,
                XpReward = 80,
                CoinReward = 40,
                DisplayOrder = 4,
                IsActive = true,
                CreatedAt = SeedDate
            },
            new Quest
            {
                Id = Guid.Parse("c1000000-0000-0000-0000-000000000005"),
                Code = "WEEKLY_QUIZ_MARATHON",
                Title = "Haftalık Quiz Maratonu",
                Description = "Bu hafta toplam 3 quizi tamamlayarak bilgini pekiştir.",
                Period = QuestPeriod.Weekly,
                TriggerType = QuestTriggerType.QuizSubmitted,
                TargetCount = 3,
                XpReward = 100,
                CoinReward = 50,
                DisplayOrder = 5,
                IsActive = true,
                CreatedAt = SeedDate
            },
            new Quest
            {
                Id = Guid.Parse("c1000000-0000-0000-0000-000000000006"),
                Code = "WEEKLY_DUEL_WIN",
                Title = "Arena Galibi",
                Description = "1 Bilgi Düellosu kazanarak haftalık arena görevini tamamla.",
                Period = QuestPeriod.Weekly,
                TriggerType = QuestTriggerType.DuelWon,
                TargetCount = 1,
                XpReward = 45,
                CoinReward = 20,
                DisplayOrder = 6,
                IsActive = true,
                CreatedAt = SeedDate
            });
    }
}
