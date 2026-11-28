using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PedagoAI.Entities.Analytics;

namespace PedagoAI.DataAccess.Configurations;

public class PedagogicalRecommendationConfiguration : IEntityTypeConfiguration<PedagogicalRecommendation>
{
    public void Configure(EntityTypeBuilder<PedagogicalRecommendation> builder)
    {
        builder.ToTable("PedagogicalRecommendations");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.SummaryMetricsJson).IsRequired();
        builder.Property(x => x.RecommendationsJson).IsRequired();
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(x => x.ModelName).HasMaxLength(100).IsRequired();

        builder.HasOne(x => x.Classroom)
            .WithMany()
            .HasForeignKey(x => x.ClassroomId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Teacher)
            .WithMany()
            .HasForeignKey(x => x.TeacherId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.ClassroomId, x.CreatedAt });
    }
}
