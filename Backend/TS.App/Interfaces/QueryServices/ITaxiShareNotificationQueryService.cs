using TS.App.Shared.DTOs.Notifications;

namespace TS.App.Interfaces.QueryServices;

public interface ITaxiShareNotificationQueryService
{
    Task<NotificationInfo[]> GetPublishedNotificationsForUserLastDaysAsync(Guid userId, int days, CancellationToken ct);
}