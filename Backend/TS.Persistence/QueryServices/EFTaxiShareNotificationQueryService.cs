using Microsoft.EntityFrameworkCore;
using TS.App.Interfaces.QueryServices;
using TS.App.Shared.DTOs.Notifications;
using TS.Persistence.Context;

namespace TS.Persistence.QueryServices;

public class EFTaxiShareNotificationQueryService(ApplicationDbContext context) : ITaxiShareNotificationQueryService
{
    public async Task<NotificationInfo[]> GetPublishedNotificationsForUserLastDaysAsync(
        Guid userId,
        int days,
        CancellationToken ct)
    {
        var notifications = await context.TaxiShareNotifications
            .Where(tsn => tsn.Published && tsn.UserId == userId &&
                          tsn.PublishedAt >= DateTime.UtcNow.AddDays(-days))
            .Select(tsn => new NotificationInfo
            {
                Id = tsn.Id,
                EntityId = tsn.EntityId,
                IsRead = tsn.IsRead,
                Type = tsn.Type,
                PublishedAt = tsn.PublishedAt!.Value,
            })
            .ToArrayAsync(ct);
        
        return notifications;
    }
}