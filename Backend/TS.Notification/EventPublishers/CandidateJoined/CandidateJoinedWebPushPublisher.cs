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

namespace TS.Notification.EventPublishers.CandidateJoined;

public class CandidateJoinedWebPushPublisher(
    IEventPublisher inner,
    IUserService userService,
    IOptions<FrontendAddressesOptions> frontendAddressesOptions,
    IOptions<NotificationsContentOptions> notificationsContentOptions,
    INotificationQueue notificationQueue) : IEventPublisher
{
    private readonly FrontendAddressesOptions _frontendAddressesOptions = frontendAddressesOptions.Value;
    private readonly NotificationsContentOptions _notificationsContentOptions = notificationsContentOptions.Value;
    
    private async Task<PublishData<WebPushSubscriptionData[], CandidateJoinedEvent>> 
        GetPublishDataAsync(BaseEvent @event, CancellationToken ct)
    {
        if (@event is not CandidateJoinedEvent candidateJoinedEvent)
        {
            return new PublishData<WebPushSubscriptionData[], CandidateJoinedEvent>(null, null);
        }
        
        var storedSubscriptions = await 
            userService.GetActiveWebPushSubscriptionsByUserIdAsync(candidateJoinedEvent.Request.LeaderId, ct);
        if (storedSubscriptions.Length == 0)
        {
            return new PublishData<WebPushSubscriptionData[], CandidateJoinedEvent>(null, candidateJoinedEvent);
        }
        
        return new PublishData<WebPushSubscriptionData[], CandidateJoinedEvent>(storedSubscriptions, candidateJoinedEvent);
    }
    
    public async Task PublishAsync(BaseEvent @event, CancellationToken ct)
    {
        var (publishData, candidateJoinedEvent) = await GetPublishDataAsync(@event, ct);
        if (candidateJoinedEvent is null || publishData is null)
        {
            await inner.PublishAsync(@event, ct);
            return;
        }
        
        var requestLink = string.Format(_frontendAddressesOptions.RequestPageAddress, candidateJoinedEvent.Request.Id);
        var notificationContent = _notificationsContentOptions.CandidateJoinedNotificationContentOptions.WebPushContentOptions;
        if (notificationContent == null)
        {
            throw new EmptyNotificationContentExceptions(nameof(CandidateJoinedWebPushPublisher));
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