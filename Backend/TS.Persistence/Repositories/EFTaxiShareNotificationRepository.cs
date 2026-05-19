using Microsoft.EntityFrameworkCore;
using TS.App.Interfaces.Repositories;
using TS.Domain.NotificationsDomain;
using TS.Domain.Shared.Exceptions;
using TS.Persistence.Context;

namespace TS.Persistence.Repositories;

public class EFTaxiShareNotificationRepository(ApplicationDbContext context) : ITaxiShareNotificationRepository
{
    public async Task AddAsync(TaxiShareNotification notification, CancellationToken ct)
    {
        context.TaxiShareNotifications.Add(notification);
        await context.SaveChangesAsync(ct);
    }

    public async Task SaveChangesAsync(CancellationToken ct)
    {
        await context.SaveChangesAsync(ct);
    }

    public async Task<TaxiShareNotification[]> GetReadyToProcessAsync(CancellationToken ct)
    {
        var readyToProcess = await context.TaxiShareNotifications
            .Where(tsn => tsn.IsProcessed == false && tsn.PlannedAt < DateTime.UtcNow)
            .ToArrayAsync(ct);
        
        return readyToProcess;
    }

    public async Task MarkAllPublishedAsReadByUserId(Guid userId, CancellationToken ct)
    {
        await context.TaxiShareNotifications
            .Where(tsn => tsn.Published && !tsn.IsRead && tsn.UserId == userId)
            .ExecuteUpdateAsync(setters => setters.SetProperty(tsn => tsn.IsRead, true), ct);
    }
    
    public async Task<TaxiShareNotification> GetByIdAsync(Guid notificationId, CancellationToken ct)
    {
        return await context.TaxiShareNotifications.FirstOrDefaultAsync(tsn => tsn.Id == notificationId, ct) 
            ?? throw new NotFoundException(nameof(TaxiShareNotification));
    }
}