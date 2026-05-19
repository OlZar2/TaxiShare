using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using TS.App.Interfaces.Cache;
using TS.App.PlaceLogic.DTOs;

namespace TS.Redis.Services;

public class RedisPlacesCacheService(IDistributedCache cache) : IPlacesCacheService
{
    private static readonly TimeSpan CacheTtl = TimeSpan.FromSeconds(60);

    private const string CacheKey = "places";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    };
    
    public async Task<PlaceOnMap[]?> GetAsync(CancellationToken ct = default)
    {
        var json = await cache.GetStringAsync(CacheKey, ct);
        if (string.IsNullOrEmpty(json))
            return null;

        return JsonSerializer.Deserialize<PlaceOnMap[]>(json, JsonOptions);
    }

    public async Task SetAsync(PlaceOnMap[] places, CancellationToken ct = default)
    {
        var json = JsonSerializer.Serialize(places, JsonOptions);
        
        var options = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = CacheTtl
        };

        await cache.SetStringAsync(CacheKey, json, options, ct);
    }

    public async Task InvalidateAsync(CancellationToken ct = default)
    {
        await cache.RemoveAsync(CacheKey, ct);
    }
}