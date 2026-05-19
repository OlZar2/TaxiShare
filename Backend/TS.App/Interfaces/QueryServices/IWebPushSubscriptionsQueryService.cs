using TS.App.WebPushSubscriptionsLogic.DTOs;

namespace TS.App.Interfaces.QueryServices;

public interface IWebPushSubscriptionsQueryService
{
    Task<WebPushSubscriptionData[]> GetActiveWebPushSubscriptionsByUserIdAsync(Guid userId, CancellationToken ct);
    
    Task DeactivateWebPushSubscriptionAsync(string endpoint, CancellationToken ct);

    Task CreateWebPushSubscriptionAsync(
        Guid userId,
        WebPushSubscriptionData createData,
        CancellationToken ct);

    Task<bool> IsSubscriptionForUserAsync(Guid userId, string endpoint, CancellationToken ct);
}