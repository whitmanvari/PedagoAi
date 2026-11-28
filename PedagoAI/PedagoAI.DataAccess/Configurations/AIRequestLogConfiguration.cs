using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PedagoAI.Entities.Governance;

namespace PedagoAI.DataAccess.Configurations;

public class AIRequestLogConfiguration : IEntityTypeConfiguration<AIRequestLog>
{
    public void Configure(EntityTypeBuilder<AIRequestLog> builder)
    {
        builder.ToTable("AIRequestLogs");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.FeatureType)
            .HasConversion<string>()
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(x => x.PromptTemplateName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.PromptTemplateVersion)
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(x => x.Provider)
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(x => x.ModelName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.ErrorCode)
            .HasMaxLength(100);

        builder.Property(x => x.ErrorSummary)
            .HasMaxLength(300);

        builder.HasOne(x => x.User)
            .WithMany()
            .HasForeignKey(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.UserId, x.CreatedAt });
        builder.HasIndex(x => new { x.FeatureType, x.CreatedAt });
    }
}
