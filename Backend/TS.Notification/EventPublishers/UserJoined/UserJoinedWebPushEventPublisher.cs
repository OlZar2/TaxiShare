using Microsoft.Extensions.Options;
using TS.App.Interfaces.Notifications;
using TS.App.RequestLogic.Events;
using TS.App.Shared.DTOs.Notifications;
using TS.App.Shared.Events;
using TS.App.Shared.Options;
using TS.App.UserLogic.Interfaces;
using TS.App.WebPushSubscriptionsLogic.DTOs;
using TS.Notification.EventPublishers.DTOs;
using TS.Notification.EventPublishers.Shared.Exceptions;
using TS.Notification.EventPublishers.Shared.Options;
using TS.Notification.Interfaces;
using TS.Notification.Models;

namespace TS.Notification.EventPublishers.UserJoined;

public class UserJoinedWebPushEventPublisher(
    IEventPublisher inner,
    IUserService userService,
    IOptions<FrontendAddressesOptions> frontendAddressesOptions,
    IOptions<NotificationsContentOptions> notificationsContentOptions,
    INotificationQueue notificationQueue) : IEventPublisher
{
    private readonly FrontendAddressesOptions _frontendAddressesOptions = frontendAddressesOptions.Value;
    private readonly NotificationsContentOptions _notificationsContentOptions = notificationsContentOptions.Value;
    
    private async Task<PublishData<WebPushSubscriptionData[], UserJoinedEvent>> GetPublishData(BaseEvent @event, CancellationToken ct)
    {
        if (@event is not UserJoinedEvent userJoinedRequestEvent)
        {
            return new PublishData<WebPushSubscriptionData[], UserJoinedEvent>(null, null);
        }
        
        var storedSubscriptions = await 
            userService.GetActiveWebPushSubscriptionsByUserIdAsync(userJoinedRequestEvent.Request.LeaderId, ct);
        if (storedSubscriptions.Length == 0)
        {
            return new PublishData<WebPushSubscriptionData[], UserJoinedEvent>(null, null);
        }
        return new PublishData<WebPushSubscriptionData[], UserJoinedEvent>(storedSubscriptions, userJoinedRequestEvent);
    }
    
    public async Task PublishAsync(BaseEvent @event, CancellationToken ct)
    {
        var (publishData, userJoinedEvent) = await GetPublishData(@event, ct);
        if (publishData is null || userJoinedEvent is null)
        {
            await inner.PublishAsync(@event, ct);
            return;
        }
        
        var requestLink = string.Format(_frontendAddressesOptions.RequestPageAddress, userJoinedEvent.Request.Id);
        var notificationContent = _notificationsContentOptions.UserJoinedNotificationContentOptions.WebPushContentOptions;
        if (notificationContent == null)
        {
            throw new EmptyNotificationContentExceptions(nameof(UserJoinedTelegramEventPublisher));
        }
        
        foreach (var subscription in publishData)
        {
            var notification = new WebPushNotification
            {
                Endpoint = subscription.Endpoint,
                P256dh = subscription.P256dh,
                Auth = subscription.Auth,
                Payload = new WebPushPayload
                {
                    Title = notificationContent.Title,
                    Body = notificationContent.Body,
                    Url = requestLink
                }
            };
            var notificationJob = new NotificationJob
            {
                Notification = notification,
                Attempt = 0
            };
            notificationQueue.Enqueue(notificationJob);
        }
        
        await inner.PublishAsync(@event, ct);
    }
}