using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PedagoAI.Entities.TeachingStudio;

namespace PedagoAI.DataAccess.Configurations;

public class LearningMaterialConfiguration : IEntityTypeConfiguration<LearningMaterial>
{
    public void Configure(EntityTypeBuilder<LearningMaterial> builder)
    {
        builder.ToTable("LearningMaterials");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Title)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Subject)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.GradeLevel)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.Topic)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.MaterialType)
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(x => x.ContentJson)
            .IsRequired();

        builder.HasIndex(x => new { x.TeacherId, x.CreatedAt });
        builder.HasIndex(x => new { x.ClassroomId, x.Status });

        builder.HasOne(x => x.Teacher)
            .WithMany()
            .HasForeignKey(x => x.TeacherId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.LessonPlan)
            .WithMany(lp => lp.Materials)
            .HasForeignKey(x => x.LessonPlanId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Classroom)
            .WithMany()
            .HasForeignKey(x => x.ClassroomId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
