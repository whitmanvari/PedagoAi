using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PedagoAI.Entities.Gamification;

namespace PedagoAI.DataAccess.Configurations;

public class StudentRewardConfiguration : IEntityTypeConfiguration<StudentReward>
{
    public void Configure(EntityTypeBuilder<StudentReward> builder)
    {
        builder.ToTable("StudentRewards");

        builder.HasKey(x => x.Id);

        builder.HasIndex(x => new { x.StudentId, x.RewardItemId })
            .IsUnique();

        builder.HasOne(x => x.Student)
            .WithMany()
            .HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.RewardItem)
            .WithMany(r => r.StudentRewards)
            .HasForeignKey(x => x.RewardItemId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
