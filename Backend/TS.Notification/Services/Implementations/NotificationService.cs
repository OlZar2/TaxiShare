using Microsoft.Extensions.Options;
using TS.App.Interfaces.QueryServices;
using TS.App.Interfaces.Repositories;
using TS.App.Shared.DTOs.Notifications;
using TS.Domain.Shared.Exceptions;
using TS.Notification.Options;
using TS.Notification.Services.Interfaces;

namespace TS.Notification.Services.Implementations;

public class NotificationService(
    ITaxiShareNotificationRepository taxiShareNotificationRepository,
    ITaxiShareNotificationQueryService taxiShareNotificationQueryService,
    IOptions<NotificationOptions> notificationOptions) : INotificationService
{
    private readonly NotificationOptions _notificationOptions = notificationOptions.Value;
    
    public Task<NotificationInfo[]> GetPublishedNotifications(Guid userId, CancellationToken ct) =>
        taxiShareNotificationQueryService.GetPublishedNotificationsForUserLastDaysAsync(
            userId,
            _notificationOptions.DaysForShow,
            ct);

    public Task MarkPublishedAsRead(Guid userId, CancellationToken ct) =>
        taxiShareNotificationRepository.MarkAllPublishedAsReadByUserId(userId, ct);

    public async Task MarkAsRead(Guid currentUserId, Guid notificationId, CancellationToken ct)
    {
        var notification = await taxiShareNotificationRepository.GetByIdAsync(notificationId, ct);
        if (notification.UserId != currentUserId)
        {
            throw new NotEnoughRightsException();
        }
        notification.Read();

        await taxiShareNotificationRepository.SaveChangesAsync(ct);
    }
}