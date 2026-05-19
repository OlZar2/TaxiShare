using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using NetTopologySuite.Geometries;
using TS.Domain.RequestDomain;
using TS.Domain.RequestDomain.ValueObjects;

namespace TS.Persistence.Configurations;

public class RequestConfiguration : IEntityTypeConfiguration<Request>
{
    public void Configure(EntityTypeBuilder<Request> builder)
    {
        var converter = new ValueConverter<CoordinateVO, Point>(
            coord => new Point(coord.Longitude, coord.Latitude) { SRID = 4326 },
            point => CoordinateVO.Create(point.Y, point.X)
        );
        
        builder.ToTable("Requests");
        
        builder.HasKey(i => i.Id);

        builder
            .HasOne(r => r.Leader)
            .WithMany()
            .HasForeignKey(r => r.LeaderId);

        builder.Property(loc => loc.StartCoordinate)
            .HasConversion(converter)
            .HasColumnType("geography");
        
        builder.Property(loc => loc.EndCoordinate)
            .HasConversion(converter)
            .HasColumnType("geography");
        
        builder
            .HasOne(r => r.StartPlace)
            .WithMany()
            .HasForeignKey(r => r.StartPlaceId)
            .OnDelete(DeleteBehavior.ClientSetNull);
        
        builder
            .HasOne(r => r.EndPlace)
            .WithMany()
            .HasForeignKey(r => r.EndPlaceId)
            .OnDelete(DeleteBehavior.ClientSetNull);

        builder.HasOne(r => r.Image)
            .WithMany()
            .HasForeignKey(r => r.ImageId);
    }
}