using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PedagoAI.Entities.Socratic;

namespace PedagoAI.DataAccess.Configurations;

public class SocraticSessionConfiguration : IEntityTypeConfiguration<SocraticSession>
{
    public void Configure(EntityTypeBuilder<SocraticSession> builder)
    {
        builder.ToTable("SocraticSessions");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.TopicContext).HasMaxLength(300).IsRequired();

        builder.HasOne(x => x.Classroom)
            .WithMany()
            .HasForeignKey(x => x.ClassroomId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Student)
            .WithMany()
            .HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.ClassroomId, x.LastMessageAt });
        builder.HasIndex(x => new { x.StudentId, x.LastMessageAt });
    }
}
