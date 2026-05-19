using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TS.Domain.NotificationsDomain;
using TS.Domain.UserDomain;
using TS.Persistence.Entities;

namespace TS.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        
        builder.HasKey(i => i.Id);

        builder
            .HasMany(u => u.ExternalIdentityLinks);
        
        builder.OwnsOne(u => u.FullName, b =>
        {
            b.Property(fn => fn.Name).HasColumnName("Name");
            b.Property(fn => fn.Surname).HasColumnName("Surname");
        });

        builder
            .HasMany<UserBlock>()
            .WithOne()
            .HasForeignKey(ub => ub.UserId);
        
        builder.HasMany(u => u.Roles)
            .WithMany()
            .UsingEntity(
                "UserRoles",
                r => r.HasOne(typeof(Role))
                    .WithMany()
                    .HasForeignKey("RoleId")
                    .OnDelete(DeleteBehavior.NoAction),
                l => l.HasOne(typeof(User))
                    .WithMany()
                    .HasForeignKey("UserId")
                    .OnDelete(DeleteBehavior.NoAction)
            );
        
        builder.HasMany<WebPushSubscription>()
            .WithOne()
            .HasForeignKey(ub => ub.UserId);
        
        builder.HasOne(u => u.Image)
            .WithOne()
            .HasForeignKey<User>(u => u.ImageId);

        builder.HasOne(u => u.CarModel)
            .WithMany();
        
        builder.HasMany<TaxiShareNotification>()
            .WithOne()
            .HasForeignKey(tsn => tsn.UserId);
    }
}