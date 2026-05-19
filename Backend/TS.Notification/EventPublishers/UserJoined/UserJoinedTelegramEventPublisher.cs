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

namespace TS.Notification.EventPublishers.UserJoined;

public class UserJoinedTelegramEventPublisher(
    IEventPublisher inner,
    IUserQueryService userQueryService,
    IOptions<FrontendAddressesOptions> frontendAddressesOptions,
    IOptions<NotificationsContentOptions> notificationsContentOptions,
    INotificationQueue notificationQueue) : IEventPublisher
{
    private readonly FrontendAddressesOptions _frontendAddressesOptions = frontendAddressesOptions.Value;
    private readonly NotificationsContentOptions _notificationsContentOptions = notificationsContentOptions.Value;
    
    private async Task<PublishData<long?, UserJoinedEvent>> GetPublishData(BaseEvent @event, CancellationToken ct)
    {
        if (@event is not UserJoinedEvent userJoinedRequestEvent)
        {
            return new PublishData<long?, UserJoinedEvent>(null, null);
        }

        var leaderExternalProviders =
            await userQueryService.GetUserProvidersByUserIdAsync(userJoinedRequestEvent.Request.LeaderId, ct);
        var leaderTelegramIdString = leaderExternalProviders
            .FirstOrDefault(lep => lep.ProviderType == ProviderType.Telegram)?.ProviderKey;
        if (long.TryParse(leaderTelegramIdString, out var leaderTelegramId))
        {
            return new PublishData<long?, UserJoinedEvent>(leaderTelegramId, userJoinedRequestEvent);
        }
        return new PublishData<long?, UserJoinedEvent>(null, null);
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
        var notificationContent = _notificationsContentOptions.UserJoinedNotificationContentOptions.TelegramContentOptions;
        if (notificationContent == null)
        {
            throw new EmptyNotificationContentExceptions(nameof(UserJoinedTelegramEventPublisher));
        }
        
        var joinedUserTelegramLink = userJoinedEvent.JoinedUser.ExternalIdentityLinks
            .FirstOrDefault(eil => eil.ProviderType == ProviderType.Telegram)?.Link;

        var joinedUserVkLink = userJoinedEvent.JoinedUser.ExternalIdentityLinks
            .FirstOrDefault(eil => eil.ProviderType == ProviderType.Vk)?.Link;

        var contacts = new List<string>();

        if (!string.IsNullOrWhiteSpace(joinedUserVkLink))
            contacts.Add($"""<a href="https://vk.com/id{joinedUserVkLink}">VK</a>""");

        if (!string.IsNullOrWhiteSpace(joinedUserTelegramLink))
            contacts.Add($"""<a href="https://t.me/{joinedUserTelegramLink}">Tg</a>""");

        var contactsText = contacts.Count > 0
            ? $"Контакты: {string.Join(" ", contacts)}."
            : "Контакты: не указаны.";
        
        var fullname =
            $"{userJoinedEvent.JoinedUser.FullName.Surname} {userJoinedEvent.JoinedUser.FullName.Name}";

        var telegramNotification = new TelegramNotification
        {
            ChatId = publishData.Value,
            Text = string.Format(notificationContent.Text, requestLink, fullname, contactsText)
        };
            
        var telegramNotificationJob = new NotificationJob
        {
            Notification = telegramNotification,
            Attempt = 0,
        };
        notificationQueue.Enqueue(telegramNotificationJob);
        
        await inner.PublishAsync(@event, ct);
    }
}