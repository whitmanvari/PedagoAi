using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PedagoAI.Entities.Assessment;

namespace PedagoAI.DataAccess.Configurations;

public class MisconceptionAnalysisConfiguration : IEntityTypeConfiguration<MisconceptionAnalysis>
{
    public void Configure(EntityTypeBuilder<MisconceptionAnalysis> builder)
    {
        builder.ToTable("MisconceptionAnalyses");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.AnalysisJson).IsRequired();
        builder.Property(x => x.ModelName).IsRequired().HasMaxLength(100);

        builder.HasIndex(x => new { x.QuizSubmissionId, x.AnalyzedAt });
        builder.HasIndex(x => new { x.ClassroomId, x.QuizId });

        builder.HasOne(x => x.QuizSubmission)
            .WithMany(s => s.MisconceptionAnalyses)
            .HasForeignKey(x => x.QuizSubmissionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Quiz)
            .WithMany()
            .HasForeignKey(x => x.QuizId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Classroom)
            .WithMany()
            .HasForeignKey(x => x.ClassroomId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
