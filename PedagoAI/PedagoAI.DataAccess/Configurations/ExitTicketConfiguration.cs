using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PedagoAI.Entities.Analytics;

namespace PedagoAI.DataAccess.Configurations;

public class ExitTicketConfiguration : IEntityTypeConfiguration<ExitTicket>
{
    public void Configure(EntityTypeBuilder<ExitTicket> builder)
    {
        builder.ToTable("ExitTickets");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Title).HasMaxLength(200).IsRequired();
        builder.Property(x => x.PromptsJson).IsRequired();
        builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(32).IsRequired();

        builder.HasOne(x => x.Teacher)
            .WithMany()
            .HasForeignKey(x => x.TeacherId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Classroom)
            .WithMany()
            .HasForeignKey(x => x.ClassroomId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.LessonPlan)
            .WithMany()
            .HasForeignKey(x => x.LessonPlanId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.ClassroomId, x.Status, x.CreatedAt });
        builder.HasIndex(x => new { x.TeacherId, x.CreatedAt });
    }
}
