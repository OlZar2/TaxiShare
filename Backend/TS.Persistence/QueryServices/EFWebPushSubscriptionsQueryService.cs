using Microsoft.EntityFrameworkCore;
using TS.App.Interfaces.QueryServices;
using TS.App.WebPushSubscriptionsLogic.DTOs;
using TS.Persistence.Context;
using TS.Persistence.Entities;

namespace TS.Persistence.QueryServices;

public class EFWebPushSubscriptionsQueryService(ApplicationDbContext context) : IWebPushSubscriptionsQueryService
{
    public async Task<WebPushSubscriptionData[]> GetActiveWebPushSubscriptionsByUserIdAsync(Guid userId, CancellationToken ct)
    {
        var subscriptions = await context.WebPushSubscriptions
            .Where(u => u.UserId == userId && u.IsActive)
            .Select(wps => new WebPushSubscriptionData(
                wps.Endpoint,
                wps.P256dh,
                wps.Auth))
            .ToArrayAsync(ct);
        
        return subscriptions;
    }

    public async Task CreateWebPushSubscriptionAsync(
        Guid userId,
        WebPushSubscriptionData createData,
        CancellationToken ct)
    {
        var existing = await context.WebPushSubscriptions
            .SingleOrDefaultAsync(x => x.Endpoint == createData.Endpoint, ct);

        if (existing is null)
        {
            context.WebPushSubscriptions.Add(new WebPushSubscription
            {
                UserId = userId,
                Endpoint = createData.Endpoint,
                P256dh = createData.P256dh,
                Auth = createData.Auth,
                IsActive = true
            });
        }
        else
        {
            existing.UserId = userId;
            existing.P256dh = createData.P256dh;
            existing.Auth = createData.Auth;
            existing.IsActive = true;
        }

        await context.SaveChangesAsync(ct);
    }

    public async Task DeactivateWebPushSubscriptionAsync(string endpoint, CancellationToken ct)
    {
        await context.WebPushSubscriptions
            .Where(wps => wps.Endpoint == endpoint)
            .ExecuteUpdateAsync(setters => setters.SetProperty(wps => wps.IsActive, false), ct);
    }

    public async Task<bool> IsSubscriptionForUserAsync(Guid userId, string endpoint, CancellationToken ct)
    {
        return await context.WebPushSubscriptions
            .AnyAsync(wps => wps.Endpoint == endpoint && wps.UserId == userId, cancellationToken: ct);
    }
}