using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TS.Domain.UserDomain;

namespace TS.Persistence.Configurations;

public class UserBlockConfiguration : IEntityTypeConfiguration<UserBlock>
{
    public void Configure(EntityTypeBuilder<UserBlock> builder)
    {
        builder.ToTable("UserBlocks");
        
        builder.HasKey(i => i.Id);
        
        builder.HasIndex(b => new { b.UserId, b.UnblockedAt })
            .HasFilter("[UnblockedAt] IS NULL")
            .IsUnique();
    }
}