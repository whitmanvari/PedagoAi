using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PedagoAI.Entities.Assessment;

namespace PedagoAI.DataAccess.Configurations;

public class StudentAnswerConfiguration : IEntityTypeConfiguration<StudentAnswer>
{
    public void Configure(EntityTypeBuilder<StudentAnswer> builder)
    {
        builder.ToTable("StudentAnswers");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.AnswerText).IsRequired().HasMaxLength(2000);
        builder.Property(x => x.AwardedPoints).HasPrecision(8, 2);
        builder.Property(x => x.TeacherFinalPoints).HasPrecision(8, 2);
        builder.Property(x => x.TeacherFeedback).HasMaxLength(1000);

        builder.HasIndex(x => new { x.QuizSubmissionId, x.QuestionId }).IsUnique();

        builder.HasOne(x => x.QuizSubmission)
            .WithMany(s => s.Answers)
            .HasForeignKey(x => x.QuizSubmissionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Question)
            .WithMany()
            .HasForeignKey(x => x.QuestionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
