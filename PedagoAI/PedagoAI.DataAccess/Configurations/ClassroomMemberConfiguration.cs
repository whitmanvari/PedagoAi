using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PedagoAI.Entities.Classrooms;

namespace PedagoAI.DataAccess.Configurations;

public class ClassroomMemberConfiguration : IEntityTypeConfiguration<ClassroomMember>
{
    public void Configure(EntityTypeBuilder<ClassroomMember> builder)
    {
        builder.ToTable("ClassroomMembers");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.EnrolledAt)
            .IsRequired();

        builder.Property(x => x.IsActive)
            .HasDefaultValue(true);

        builder.HasIndex(x => new { x.ClassroomId, x.StudentId })
            .IsUnique();

        builder.HasIndex(x => x.StudentId);

        builder.HasOne(x => x.Classroom)
            .WithMany(c => c.Members)
            .HasForeignKey(x => x.ClassroomId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Student)
            .WithMany()
            .HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
