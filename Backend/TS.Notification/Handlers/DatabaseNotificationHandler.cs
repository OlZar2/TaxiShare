using TS.App.Interfaces.Repositories;
using TS.App.Shared.DTOs.Notifications;
using TS.App.Shared.DTOs.Notifications.Abstract;
using TS.Domain.NotificationsDomain;
using TS.Notification.Abstract;
using TS.Notification.Interfaces;

namespace TS.Notification.Handlers;

public class DatabaseNotificationHandler(
    INotificationHandler inner,
    ITaxiShareNotificationRepository taxiShareNotificationRepository) :
    NotificationHandlerBase<DatabaseNotification>
{
    public override async Task HandleAsync(NotificationBase notification, CancellationToken ct)
    {
        if (!CanHandle(notification))
        {
            await inner.HandleAsync(notification, ct);
            return;
        }
        var databaseNotification = (DatabaseNotification)notification;

        var taxiShareNotification = TaxiShareNotification.Create(
            userId: databaseNotification.UserId,
            type: databaseNotification.Type,
            entityId: databaseNotification.EntityId,
            published: databaseNotification.Published,
            plannedAt: databaseNotification.PlannedAt);
        
        await taxiShareNotificationRepository.AddAsync(taxiShareNotification, ct);
    }
}