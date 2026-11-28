using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PedagoAI.Entities.Analytics;

namespace PedagoAI.DataAccess.Configurations;

public class ExitTicketResponseConfiguration : IEntityTypeConfiguration<ExitTicketResponse>
{
    public void Configure(EntityTypeBuilder<ExitTicketResponse> builder)
    {
        builder.ToTable("ExitTicketResponses");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.ResponsesJson).IsRequired();
        builder.Property(x => x.ConfidenceRating).IsRequired();

        builder.HasOne(x => x.ExitTicket)
            .WithMany(t => t.Responses)
            .HasForeignKey(x => x.ExitTicketId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Student)
            .WithMany()
            .HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.ExitTicketId, x.StudentId }).IsUnique();
        builder.HasIndex(x => new { x.StudentId, x.SubmittedAt });
    }
}
