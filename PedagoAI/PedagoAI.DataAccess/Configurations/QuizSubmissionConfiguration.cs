using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PedagoAI.Entities.Assessment;

namespace PedagoAI.DataAccess.Configurations;

public class QuizSubmissionConfiguration : IEntityTypeConfiguration<QuizSubmission>
{
    public void Configure(EntityTypeBuilder<QuizSubmission> builder)
    {
        builder.ToTable("QuizSubmissions");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.AutoScore).HasPrecision(8, 2);
        builder.Property(x => x.FinalScore).HasPrecision(8, 2);
        builder.Property(x => x.MaxScore).HasPrecision(8, 2);
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(x => x.TeacherFeedback).HasMaxLength(2000);

        builder.HasIndex(x => new { x.QuizId, x.StudentId }).IsUnique();
        builder.HasIndex(x => new { x.ClassroomId, x.SubmittedAt });

        builder.HasOne(x => x.Quiz)
            .WithMany(q => q.Submissions)
            .HasForeignKey(x => x.QuizId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Classroom)
            .WithMany()
            .HasForeignKey(x => x.ClassroomId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Student)
            .WithMany()
            .HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
