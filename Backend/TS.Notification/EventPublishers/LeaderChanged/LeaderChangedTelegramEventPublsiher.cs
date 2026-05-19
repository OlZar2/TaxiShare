using Microsoft.Extensions.Options;
using TS.App.Interfaces.Notifications;
using TS.App.Interfaces.QueryServices;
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

namespace TS.Notification.EventPublishers.LeaderChanged;

public class LeaderChangedTelegramEventPublisher(
    IEventPublisher inner,
    INotificationQueue notificationQueue,
    IOptions<FrontendAddressesOptions> frontendAddressesOptions,
    IOptions<NotificationsContentOptions> notificationsContentOptions,
    IUserQueryService userQueryService) : IEventPublisher
{
    private readonly FrontendAddressesOptions _frontendAddressesOptions = frontendAddressesOptions.Value;
    private readonly NotificationsContentOptions _notificationsContentOptions = notificationsContentOptions.Value;
    
    private async Task<PublishData<long?, LeaderChangedEvent>> GetPublishData(BaseEvent @event, CancellationToken ct)
    {
        if (@event is not LeaderChangedEvent leaderChangedEvent)
        {
            return new PublishData<long?, LeaderChangedEvent>(null, null);
        }

        var userExternalProviders
            = await userQueryService.GetUserProvidersByUserIdAsync(leaderChangedEvent.Request.LeaderId, ct);
        var telegramIdString = userExternalProviders
            .FirstOrDefault(lep => lep.ProviderType == ProviderType.Telegram)?.ProviderKey;
        if (long.TryParse(telegramIdString, out var telegramId))
        {
            return new PublishData<long?, LeaderChangedEvent>(telegramId, leaderChangedEvent);
        }
        
        return new PublishData<long?, LeaderChangedEvent>(null, null);
    }
    
    public async Task PublishAsync(BaseEvent @event, CancellationToken ct)
    {
        var (publishData, leaderChangedEvent) = await GetPublishData(@event, ct);
        if (publishData is null || leaderChangedEvent is null)
        {
            await inner.PublishAsync(@event, ct);
            return;
        }
        
        var requestLink = string.Format(_frontendAddressesOptions.RequestPageAddress, leaderChangedEvent.Request.Id);
        var notificationContent = _notificationsContentOptions.LeaderChangedNotificationContentOptions.TelegramContentOptions;
        if (notificationContent == null)
        {
            throw new EmptyNotificationContentExceptions(nameof(LeaderChangedTelegramEventPublisher));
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
        
        await inner.PublishAsync(@event, ct);
    }
}