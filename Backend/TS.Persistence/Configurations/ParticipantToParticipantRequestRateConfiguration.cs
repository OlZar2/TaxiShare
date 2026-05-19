using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TS.Domain.RequestDomain;

namespace TS.Persistence.Configurations;

public class ParticipantToParticipantRequestRateConfiguration : IEntityTypeConfiguration<ParticipantToParticipantRequestRate>
{
    public void Configure(EntityTypeBuilder<ParticipantToParticipantRequestRate> builder)
    {
        builder.ToTable("ParticipantToParticipantRequestRates");
        
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.HasIndex(x => new { Rater = x.RaterId, x.RatedParticipantId, x.RequestId })
            .IsUnique();
        
        builder.OwnsOne(u => u.Rating, b =>
        {
            b.Property(fn => fn.Rating).HasColumnName("Rating");
            b.Property(fn => fn.Comment).HasColumnName("Comment");
        });
    }
}