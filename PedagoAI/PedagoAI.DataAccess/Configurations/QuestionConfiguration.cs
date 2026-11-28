using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PedagoAI.Entities.Assessment;

namespace PedagoAI.DataAccess.Configurations;

public class QuestionConfiguration : IEntityTypeConfiguration<Question>
{
    public void Configure(EntityTypeBuilder<Question> builder)
    {
        builder.ToTable("Questions");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.QuestionText).IsRequired().HasMaxLength(1500);
        builder.Property(x => x.QuestionType).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(x => x.Difficulty).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(x => x.BloomLevel).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(x => x.CorrectAnswer).IsRequired().HasMaxLength(1000);
        builder.Property(x => x.Points).HasPrecision(8, 2);
        builder.Property(x => x.Explanation).HasMaxLength(1500);

        builder.HasIndex(x => new { x.QuizId, x.OrderIndex });

        builder.HasOne(x => x.Quiz)
            .WithMany(q => q.Questions)
            .HasForeignKey(x => x.QuizId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
