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

namespace TS.Notification.EventPublishers.ParticipantRemoved;

public class UserLeaveWebPushEventPublisher(
    IEventPublisher inner,
    IUserService userService,
    IOptions<FrontendAddressesOptions> frontendAddressesOptions,
    IOptions<NotificationsContentOptions> notificationsContentOptions,
    INotificationQueue notificationQueue) : IEventPublisher
{
    private readonly FrontendAddressesOptions _frontendAddressesOptions = frontendAddressesOptions.Value;
    private readonly NotificationsContentOptions _notificationsContentOptions = notificationsContentOptions.Value;
    
    private async Task<PublishData<WebPushSubscriptionData[], ParticipantRemovedEvent>> 
        GetPublishData(BaseEvent @event, CancellationToken ct)
    {
        if (@event is not ParticipantRemovedEvent participantRemovedEvent
            || participantRemovedEvent.CurrentUserId == participantRemovedEvent.Request.LeaderId
            || participantRemovedEvent.RemovedUser.Id == participantRemovedEvent.Request.LeaderId)
        {
            return new PublishData<WebPushSubscriptionData[], ParticipantRemovedEvent>(null, null);
        }
        
        var storedSubscriptions = await 
            userService.GetActiveWebPushSubscriptionsByUserIdAsync(participantRemovedEvent.Request.LeaderId, ct);
        if (storedSubscriptions.Length == 0)
        {
            return new PublishData<WebPushSubscriptionData[], ParticipantRemovedEvent>(null, null);
        }
        return new PublishData<WebPushSubscriptionData[], ParticipantRemovedEvent>(null, participantRemovedEvent);
    }
    
    public async Task PublishAsync(BaseEvent @event, CancellationToken ct)
    {
        var (publishData, participantRemovedEvent) = await GetPublishData(@event, ct);
        if (publishData is null || participantRemovedEvent is null)
        {
            await inner.PublishAsync(@event, ct);
            return;
        }
        
        var requestLink = string.Format(_frontendAddressesOptions.RequestPageAddress, participantRemovedEvent.Request.Id);
        var notificationContent = _notificationsContentOptions.UserLeaveNotificationContentOptions.WebPushContentOptions;
        if (notificationContent == null)
        {
            throw new EmptyNotificationContentExceptions(nameof(UserLeaveTelegramEventPublisher));
        }
        
        var fullname =
            $"{participantRemovedEvent.RemovedUser.FullName.Surname} {participantRemovedEvent.RemovedUser.FullName.Name}";
        foreach (var subscription in publishData)
        {
            var notification = new WebPushNotification
            {
                Endpoint = subscription.Endpoint,
                P256dh = subscription.P256dh,
                Auth = subscription.Auth,
                Payload = new WebPushPayload
                {
                    Title = string.Format(notificationContent.Title, fullname),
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