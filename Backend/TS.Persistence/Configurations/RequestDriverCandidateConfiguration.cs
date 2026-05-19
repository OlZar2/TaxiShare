using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TS.Domain.RequestDomain;

namespace TS.Persistence.Configurations;

public class RequestDriverCandidateConfiguration : IEntityTypeConfiguration<RequestDriverCandidate>
{
    public void Configure(EntityTypeBuilder<RequestDriverCandidate> builder)
    {
        builder.ToTable("RequestDriverCandidates");
        
        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).ValueGeneratedNever();
        
        builder.HasIndex(x => new { x.RequestId, x.DriverId })
            .IsUnique();
        
        builder.HasOne(x => x.Request)
            .WithMany(x => x.RequestDriverCandidates)
            .HasForeignKey(x => x.RequestId)
            .OnDelete(DeleteBehavior.ClientCascade);
        
        builder.HasOne(x => x.Driver)
            .WithMany()
            .HasForeignKey(x => x.DriverId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}