using Microsoft.EntityFrameworkCore;
using TS.Domain.ImageDomain;
using TS.Domain.NotificationsDomain;
using TS.Domain.PlaceDomain;
using TS.Domain.RequestDomain;
using TS.Domain.UserDomain;
using TS.Persistence.Configurations;
using WebPushSubscription = TS.Persistence.Entities.WebPushSubscription;

namespace TS.Persistence.Context;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new PlaceConfiguration());
        modelBuilder.ApplyConfiguration(new RequestConfiguration());
        modelBuilder.ApplyConfiguration(new UserConfiguration());
        modelBuilder.ApplyConfiguration(new UserProviderConfiguration());
        modelBuilder.ApplyConfiguration(new RoleConfiguration());
        modelBuilder.ApplyConfiguration(new ImageLinkConfiguration());
        modelBuilder.ApplyConfiguration(new UserBlockConfiguration());
        modelBuilder.ApplyConfiguration(new RequestParticipantConfiguration());
        modelBuilder.ApplyConfiguration(new WebPushSubscriptionConfiguration());
        modelBuilder.ApplyConfiguration(new CarModelConfiguration());
        modelBuilder.ApplyConfiguration(new ParticipantToParticipantRequestRateConfiguration());
        modelBuilder.ApplyConfiguration(new TaxiShareNotificationConfiguration());
        modelBuilder.ApplyConfiguration(new RequestDriverCandidateConfiguration());
        
        base.OnModelCreating(modelBuilder);
    }
    
    public DbSet<Request> Requests { get; set; }
    
    public DbSet<Place> Places { get; set; }
    
    public DbSet<User> Users { get; set; }
    public DbSet<CarModel> CarModels { get; set; }
    
    public DbSet<ExternalIdentityLink> ExternalIdentityLinks { get; set; }
    public DbSet<UserBlock> UserBlocks { get; set; }
    
    public DbSet<Role> Roles { get; set; }
    public DbSet<ImageLink> ImageLinks { get; set; }
    
    public DbSet<RequestParticipant> RequestParticipants { get; set; }
    
    public DbSet<WebPushSubscription> WebPushSubscriptions { get; set; }
    public DbSet<ParticipantToParticipantRequestRate> ParticipantToParticipantRequestRates { get; set; }
    public DbSet<TaxiShareNotification> TaxiShareNotifications { get; set; }
    public DbSet<RequestDriverCandidate> RequestDriverCandidates { get; set; }
}