using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PedagoAI.Entities.Gamification;

namespace PedagoAI.DataAccess.Configurations;

public class BadgeConfiguration : IEntityTypeConfiguration<Badge>
{
    private static readonly DateTime SeedDate = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public void Configure(EntityTypeBuilder<Badge> builder)
    {
        builder.ToTable("Badges");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Code)
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(x => x.Name)
            .HasMaxLength(120)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(x => x.IconKey)
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(x => x.Category)
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(x => x.IsActive)
            .HasDefaultValue(true);

        builder.HasIndex(x => x.Code)
            .IsUnique();

        builder.HasData(
            new Badge
            {
                Id = Guid.Parse("b1000000-0000-0000-0000-000000000001"),
                Code = "FIRST_STEP",
                Name = "İlk Adım",
                Description = "İlk öğrenme etkinliğini tamamlayarak PedagoAI yolculuğuna başladın.",
                IconKey = "footprints",
                Category = "Başlangıç",
                XpBonus = 20,
                CoinBonus = 10,
                DisplayOrder = 1,
                IsActive = true,
                CreatedAt = SeedDate
            },
            new Badge
            {
                Id = Guid.Parse("b1000000-0000-0000-0000-000000000002"),
                Code = "SHARP_MIND",
                Name = "Keskin Zekâ",
                Description = "Bir quizde %85 ve üzeri başarı oranına ulaştın.",
                IconKey = "zap",
                Category = "Başarı",
                XpBonus = 40,
                CoinBonus = 20,
                DisplayOrder = 2,
                IsActive = true,
                CreatedAt = SeedDate
            },
            new Badge
            {
                Id = Guid.Parse("b1000000-0000-0000-0000-000000000003"),
                Code = "BLOOM_MASTER",
                Name = "Bloom Ustası",
                Description = "Analiz, Değerlendirme veya Yaratma düzeyinde en az 3 soruyu doğru yanıtladın.",
                IconKey = "crown",
                Category = "Pedagoji",
                XpBonus = 50,
                CoinBonus = 25,
                DisplayOrder = 3,
                IsActive = true,
                CreatedAt = SeedDate
            },
            new Badge
            {
                Id = Guid.Parse("b1000000-0000-0000-0000-000000000004"),
                Code = "CONCEPT_DETECTIVE",
                Name = "Kavram Dedektifi",
                Description = "Kavram yanılgısı geri bildirimini inceleyerek öğrenme boşluklarını keşfettin.",
                IconKey = "search",
                Category = "Geri Bildirim",
                XpBonus = 30,
                CoinBonus = 15,
                DisplayOrder = 4,
                IsActive = true,
                CreatedAt = SeedDate
            },
            new Badge
            {
                Id = Guid.Parse("b1000000-0000-0000-0000-000000000005"),
                Code = "SOCRATIC_THINKER",
                Name = "Sokratik Düşünür",
                Description = "Sokratik Asistan ile en az 3 etkileşimli sorgulama adımı tamamladın.",
                IconKey = "message-circle",
                Category = "Sorgulama",
                XpBonus = 35,
                CoinBonus = 20,
                DisplayOrder = 5,
                IsActive = true,
                CreatedAt = SeedDate
            },
            new Badge
            {
                Id = Guid.Parse("b1000000-0000-0000-0000-000000000006"),
                Code = "STREAK_3",
                Name = "3 Günlük Seri",
                Description = "Üst üste 3 gün boyunca düzenli öğrenme etkinliği gerçekleştirdin.",
                IconKey = "flame",
                Category = "İstikrar",
                XpBonus = 45,
                CoinBonus = 25,
                DisplayOrder = 6,
                IsActive = true,
                CreatedAt = SeedDate
            },
            new Badge
            {
                Id = Guid.Parse("b1000000-0000-0000-0000-000000000007"),
                Code = "DUEL_CHAMPION",
                Name = "Arena Şampiyonu",
                Description = "İlk 1v1 bilgi düellosunu kazanarak arenada adını duyurdun.",
                IconKey = "swords",
                Category = "Rekabet",
                XpBonus = 50,
                CoinBonus = 0,
                DisplayOrder = 7,
                IsActive = true,
                CreatedAt = SeedDate
            });
    }
}
