using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PedagoAI.Entities.Gamification;

namespace PedagoAI.DataAccess.Configurations;

public class DuelChallengeConfiguration : IEntityTypeConfiguration<DuelChallenge>
{
    public void Configure(EntityTypeBuilder<DuelChallenge> builder)
    {
        builder.ToTable("DuelChallenges");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.TopicTitle)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.QuestionsJson)
            .IsRequired();

        builder.Property(x => x.StakeXp)
            .HasDefaultValue(40);

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(32)
            .IsRequired();

        builder.HasIndex(x => new { x.ClassroomId, x.Status, x.CreatedAt });
        builder.HasIndex(x => new { x.OpponentId, x.Status });
        builder.HasIndex(x => new { x.ChallengerId, x.Status });
        builder.HasIndex(x => new { x.ClassroomId, x.WinnerId });

        builder.HasOne(x => x.Classroom)
            .WithMany()
            .HasForeignKey(x => x.ClassroomId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Challenger)
            .WithMany()
            .HasForeignKey(x => x.ChallengerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Opponent)
            .WithMany()
            .HasForeignKey(x => x.OpponentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Winner)
            .WithMany()
            .HasForeignKey(x => x.WinnerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
