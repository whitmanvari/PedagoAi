using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PedagoAI.Entities.Gamification;

namespace PedagoAI.DataAccess.Configurations;

public class StudentGamificationProfileConfiguration : IEntityTypeConfiguration<StudentGamificationProfile>
{
    public void Configure(EntityTypeBuilder<StudentGamificationProfile> builder)
    {
        builder.ToTable("StudentGamificationProfiles");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Title)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.League)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.Property(x => x.LearningGoal)
            .HasMaxLength(200);

        builder.Property(x => x.StudyStyle)
            .HasMaxLength(100);

        builder.Property(x => x.SelectedMascotTheme)
            .HasMaxLength(100)
            .HasDefaultValue("default")
            .IsRequired();

        builder.HasIndex(x => x.StudentId)
            .IsUnique();

        builder.HasIndex(x => x.TotalXp);

        builder.HasOne(x => x.Student)
            .WithMany()
            .HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
