using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TS.Domain.ImageDomain;

namespace TS.Persistence.Configurations;

public class ImageLinkConfiguration : IEntityTypeConfiguration<ImageLink>
{
    public void Configure(EntityTypeBuilder<ImageLink> builder)
    {
        builder.ToTable("ImageLinks");
        
        builder.HasKey(p => p.Id);
    }
}