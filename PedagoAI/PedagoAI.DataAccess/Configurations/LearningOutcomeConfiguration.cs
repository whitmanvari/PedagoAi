using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PedagoAI.Entities.TeachingStudio;

namespace PedagoAI.DataAccess.Configurations;

public class LearningOutcomeConfiguration : IEntityTypeConfiguration<LearningOutcome>
{
    public void Configure(EntityTypeBuilder<LearningOutcome> builder)
    {
        builder.ToTable("LearningOutcomes");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Description)
            .IsRequired()
            .HasMaxLength(500);

        builder.HasIndex(x => new { x.LessonPlanId, x.OrderIndex });

        builder.HasOne(x => x.LessonPlan)
            .WithMany(lp => lp.LearningOutcomes)
            .HasForeignKey(x => x.LessonPlanId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
