using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TS.Domain.RequestDomain;

namespace TS.Persistence.Configurations;

public class RequestParticipantConfiguration : IEntityTypeConfiguration<RequestParticipant>
{
    public void Configure(EntityTypeBuilder<RequestParticipant> builder)
    {
        builder.ToTable("RequestParticipants");
        
        builder.HasKey(rp => new { rp.RequestId, rp.UserId });
        
        builder
            .HasOne(rp => rp.User)
            .WithMany()
            .HasForeignKey(rp => rp.UserId)
            .OnDelete(DeleteBehavior.NoAction);
        
        builder
            .HasOne(rp => rp.Request)
            .WithMany(r => r.Participants)
            .HasForeignKey(rp => rp.RequestId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}