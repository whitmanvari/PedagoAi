using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PedagoAI.Entities.Enums;
using PedagoAI.Entities.Gamification;

namespace PedagoAI.DataAccess.Configurations;

public class RewardItemConfiguration : IEntityTypeConfiguration<RewardItem>
{
    private static readonly DateTime SeedDate = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public void Configure(EntityTypeBuilder<RewardItem> builder)
    {
        builder.ToTable("RewardItems");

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

        builder.Property(x => x.Category)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(x => x.PreviewKey)
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(x => x.IsActive)
            .HasDefaultValue(true);

        builder.HasIndex(x => x.Code)
            .IsUnique();

        builder.HasData(
            new RewardItem
            {
                Id = Guid.Parse("d1000000-0000-0000-0000-000000000001"),
                Code = "GOLDEN_FRAME",
                Name = "Altın Çerçeve",
                Description = "Profil kartına sıcak altın parıltılı başarı çerçevesi ekler.",
                Category = RewardCategory.ProfileFrame,
                PreviewKey = "golden-frame",
                CoinCost = 60,
                DisplayOrder = 1,
                IsActive = true,
                CreatedAt = SeedDate
            },
            new RewardItem
            {
                Id = Guid.Parse("d1000000-0000-0000-0000-000000000002"),
                Code = "SPACE_MASCOT",
                Name = "Uzay Maskot",
                Description = "Pedago maskotunu yıldız kaşifi kozmik temasıyla özelleştirir.",
                Category = RewardCategory.MascotTheme,
                PreviewKey = "space-mascot",
                CoinCost = 100,
                DisplayOrder = 2,
                IsActive = true,
                CreatedAt = SeedDate
            },
            new RewardItem
            {
                Id = Guid.Parse("d1000000-0000-0000-0000-000000000003"),
                Code = "WISE_GLASSES",
                Name = "Bilge Gözlük",
                Description = "Maskotuna Sokratik düşünür simgesi klasik gözlük aksesuarı ekler.",
                Category = RewardCategory.Accessory,
                PreviewKey = "wise-glasses",
                CoinCost = 50,
                DisplayOrder = 3,
                IsActive = true,
                CreatedAt = SeedDate
            },
            new RewardItem
            {
                Id = Guid.Parse("d1000000-0000-0000-0000-000000000004"),
                Code = "FOREST_SCHOLAR",
                Name = "Doğa Bilgini",
                Description = "Odaklanmayı destekleyen zümrüt yeşili maskot teması sunar.",
                Category = RewardCategory.MascotTheme,
                PreviewKey = "forest-scholar",
                CoinCost = 80,
                DisplayOrder = 4,
                IsActive = true,
                CreatedAt = SeedDate
            },
            new RewardItem
            {
                Id = Guid.Parse("d1000000-0000-0000-0000-000000000005"),
                Code = "AURORA_FRAME",
                Name = "Kutup Işığı Çerçevesi",
                Description = "Üst düzey başarılar için kuzey ışıkları temalı profil çerçevesi.",
                Category = RewardCategory.ProfileFrame,
                PreviewKey = "aurora-frame",
                CoinCost = 120,
                DisplayOrder = 5,
                IsActive = true,
                CreatedAt = SeedDate
            });
    }
}
