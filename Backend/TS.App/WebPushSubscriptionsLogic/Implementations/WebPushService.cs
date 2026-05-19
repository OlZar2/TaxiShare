using TS.App.Interfaces.QueryServices;
using TS.App.WebPushSubscriptionsLogic.DTOs;
using TS.App.WebPushSubscriptionsLogic.Interfaces;
using TS.Domain.Shared.Exceptions;

namespace TS.App.WebPushSubscriptionsLogic.Implementations;

public class WebPushService(IWebPushSubscriptionsQueryService webPushSubscriptionsQueryService) :
    IWebPushService
{
    public async Task CreateWebPushSubscriptionAsync(
        Guid userId,
        WebPushSubscriptionData subscriptionData,
        CancellationToken ct) =>
        await webPushSubscriptionsQueryService.CreateWebPushSubscriptionAsync(userId, subscriptionData, ct);

    public async Task Unsubscribe(Guid userId, string endpoint, CancellationToken ct)
    {
        var isSubscriptionForUserExists =
            await webPushSubscriptionsQueryService.IsSubscriptionForUserAsync(userId, endpoint, ct);
        if (!isSubscriptionForUserExists)
        {
            throw new NotEnoughRightsException();
        }
        await webPushSubscriptionsQueryService.DeactivateWebPushSubscriptionAsync(endpoint, ct);
    }
}