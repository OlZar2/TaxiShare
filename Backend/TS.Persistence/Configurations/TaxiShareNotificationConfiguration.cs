using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TS.Domain.NotificationsDomain;

namespace TS.Persistence.Configurations;

public class TaxiShareNotificationConfiguration : IEntityTypeConfiguration<TaxiShareNotification>
{
    public void Configure(EntityTypeBuilder<TaxiShareNotification> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).ValueGeneratedNever();
        
        builder.ToTable("TaxiShareNotifications");
    }
}