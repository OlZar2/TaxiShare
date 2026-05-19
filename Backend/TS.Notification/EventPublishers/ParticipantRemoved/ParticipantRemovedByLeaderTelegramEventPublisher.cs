using Microsoft.Extensions.Options;
using TS.App.Interfaces.Notifications;
using TS.App.RequestLogic.Events;
using TS.App.Shared.DTOs.Notifications;
using TS.App.Shared.Events;
using TS.App.Shared.Options;
using TS.Domain.UserDomain.Enums;
using TS.Notification.EventPublishers.DTOs;
using TS.Notification.EventPublishers.Shared.Exceptions;
using TS.Notification.EventPublishers.Shared.Options;
using TS.Notification.Interfaces;
using TS.Notification.Models;

namespace TS.Notification.EventPublishers.ParticipantRemoved;

public class ParticipantRemovedByLeaderTelegramEventPublisher(
    IOptions<FrontendAddressesOptions> frontendAddressesOptions,
    IOptions<NotificationsContentOptions> notificationsContentOptions,
    INotificationQueue notificationQueue) : IEventPublisher
{
    private readonly FrontendAddressesOptions _frontendAddressesOptions = frontendAddressesOptions.Value;
    private readonly NotificationsContentOptions _notificationsContentOptions = notificationsContentOptions.Value;
    
    private PublishData<long?, ParticipantRemovedEvent> GetPublishData(BaseEvent @event)
    {
        if (@event is not ParticipantRemovedEvent participantRemovedEvent 
            || participantRemovedEvent.CurrentUserId == participantRemovedEvent.RemovedUser.Id)
        {
            return new PublishData<long?, ParticipantRemovedEvent>(null, null);
        }
        
        var telegramIdString = participantRemovedEvent.RemovedUser
            .ExternalIdentityLinks
            .FirstOrDefault(ep => ep.ProviderType == ProviderType.Telegram)?.
            ProviderKey;
        if (long.TryParse(telegramIdString, out var telegramId))
        {
            return new PublishData<long?, ParticipantRemovedEvent>(telegramId, participantRemovedEvent);
        }
        
        return new PublishData<long?, ParticipantRemovedEvent>(null, null);
    }
    
    public async Task PublishAsync(BaseEvent @event, CancellationToken ct)
    {
        var (publishData, participantRemovedEvent) = GetPublishData(@event);
        if (publishData is null || participantRemovedEvent is null)
        {
            return;
        }
        
        var requestLink = string.Format(_frontendAddressesOptions.RequestPageAddress, participantRemovedEvent.Request.Id);
        var notificationContent = _notificationsContentOptions.ParticipantRemovedByLeaderNotificationContentOptions.TelegramContentOptions;
        if (notificationContent == null)
        {
            throw new EmptyNotificationContentExceptions(nameof(ParticipantRemovedByLeaderTelegramEventPublisher));
        }
        
        var telegramNotification = new TelegramNotification
        {
            ChatId = publishData.Value,
            Text = string.Format(notificationContent.Text, requestLink),
        };
                
        var notificationJob = new NotificationJob
        {
            Notification = telegramNotification,
            Attempt = 0,
        };
        
        notificationQueue.Enqueue(notificationJob);
    }
}