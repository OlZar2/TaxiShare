using TS.App.WebPushSubscriptionsLogic.DTOs;

namespace TS.App.WebPushSubscriptionsLogic.Interfaces;

public interface IWebPushService
{
    Task CreateWebPushSubscriptionAsync(Guid userId, WebPushSubscriptionData subscriptionData, CancellationToken ct);

    Task Unsubscribe(Guid userId, string endpoint, CancellationToken ct);
}