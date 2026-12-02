using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PedagoAI.Entities.Gamification;

namespace PedagoAI.DataAccess.Configurations;

public class StudentBadgeConfiguration : IEntityTypeConfiguration<StudentBadge>
{
    public void Configure(EntityTypeBuilder<StudentBadge> builder)
    {
        builder.ToTable("StudentBadges");

        builder.HasKey(x => x.Id);

        builder.HasIndex(x => new { x.StudentId, x.BadgeId })
            .IsUnique();

        builder.HasOne(x => x.Student)
            .WithMany()
            .HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Badge)
            .WithMany(b => b.StudentBadges)
            .HasForeignKey(x => x.BadgeId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
