using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PedagoAI.Entities.Gamification;

namespace PedagoAI.DataAccess.Configurations;

public class StudentQuestConfiguration : IEntityTypeConfiguration<StudentQuest>
{
    public void Configure(EntityTypeBuilder<StudentQuest> builder)
    {
        builder.ToTable("StudentQuests");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.PeriodKey)
            .HasMaxLength(32)
            .IsRequired();

        builder.HasIndex(x => new { x.StudentId, x.QuestId, x.PeriodKey })
            .IsUnique();

        builder.HasIndex(x => new { x.StudentId, x.PeriodKey });

        builder.HasOne(x => x.Student)
            .WithMany()
            .HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Quest)
            .WithMany(q => q.StudentQuests)
            .HasForeignKey(x => x.QuestId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
