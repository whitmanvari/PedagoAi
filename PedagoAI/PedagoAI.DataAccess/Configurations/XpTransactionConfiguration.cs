using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PedagoAI.Entities.Gamification;

namespace PedagoAI.DataAccess.Configurations;

public class XpTransactionConfiguration : IEntityTypeConfiguration<XpTransaction>
{
    public void Configure(EntityTypeBuilder<XpTransaction> builder)
    {
        builder.ToTable("XpTransactions");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.SourceType)
            .HasConversion<string>()
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(x => x.Reason)
            .HasMaxLength(300)
            .IsRequired();

        builder.HasIndex(x => new { x.StudentId, x.CreatedAt });
        builder.HasIndex(x => new { x.StudentId, x.SourceType, x.ReferenceId });
        builder.HasIndex(x => new { x.ClassroomId, x.CreatedAt });

        builder.HasOne(x => x.Student)
            .WithMany()
            .HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.AwardedByUser)
            .WithMany()
            .HasForeignKey(x => x.AwardedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Classroom)
            .WithMany()
            .HasForeignKey(x => x.ClassroomId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
