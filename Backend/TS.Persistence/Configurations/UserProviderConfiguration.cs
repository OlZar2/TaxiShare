using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TS.Domain.UserDomain;

namespace TS.Persistence.Configurations;

public class UserProviderConfiguration : IEntityTypeConfiguration<ExternalIdentityLink>
{
    public void Configure(EntityTypeBuilder<ExternalIdentityLink> builder)
    {
        builder.ToTable("UserProviders");
        
        builder.HasKey(i => i.Id);
    }
}