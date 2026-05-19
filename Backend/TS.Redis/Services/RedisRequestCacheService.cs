using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using TS.App.Interfaces.Cache;
using TS.App.RequestLogic.DTOs;

namespace TS.Redis.Services;

public class RedisRequestCacheService(IDistributedCache cache) : IRequestCacheService
{
    private static readonly TimeSpan CacheTtl = TimeSpan.FromSeconds(60);

    private const string MainListCacheKey = "requests";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };
    
    public async Task<RequestMainListItemWithParticipantsId[]?> GetAsync(
        CancellationToken ct = default)
    {
        var json = await cache.GetStringAsync(MainListCacheKey, ct);
        if (string.IsNullOrEmpty(json))
            return null;

        return JsonSerializer.Deserialize<RequestMainListItemWithParticipantsId[]>(json, JsonOptions);
    }

    public async Task SetAsync(
        RequestMainListItemWithParticipantsId[] items,
        CancellationToken ct = default)
    {
        var json = JsonSerializer.Serialize(items, JsonOptions);

        var options = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = CacheTtl
        };

        await cache.SetStringAsync(MainListCacheKey, json, options, ct);
    }

    public async Task InvalidateAsync(CancellationToken ct = default)
    {
        await cache.RemoveAsync(MainListCacheKey, ct);
    }
}