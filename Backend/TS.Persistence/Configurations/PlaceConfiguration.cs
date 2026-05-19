using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TS.Domain.PlaceDomain;

namespace TS.Persistence.Configurations;

public class PlaceConfiguration : IEntityTypeConfiguration<Place>
{
    public void Configure(EntityTypeBuilder<Place> builder)
    {
        builder.ToTable("Places");
        
        builder.HasKey(p => p.Id);
        
        builder.Property(p => p.Area)
            .HasColumnType("geography");
    }
}