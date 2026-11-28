using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PedagoAI.Entities.Socratic;

namespace PedagoAI.DataAccess.Configurations;

public class SocraticMessageConfiguration : IEntityTypeConfiguration<SocraticMessage>
{
    public void Configure(EntityTypeBuilder<SocraticMessage> builder)
    {
        builder.ToTable("SocraticMessages");
        builder.HasKey(x => x.Id);

        builder.Property(x => x.SenderRole).HasConversion<string>().HasMaxLength(32).IsRequired();
        builder.Property(x => x.MessageText).HasMaxLength(2500).IsRequired();
        builder.Property(x => x.GuidingQuestion).HasMaxLength(1000);

        builder.HasOne(x => x.SocraticSession)
            .WithMany(s => s.Messages)
            .HasForeignKey(x => x.SocraticSessionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.SocraticSessionId, x.CreatedAt });
    }
}
