using Microsoft.Extensions.DependencyInjection;
using RedLockNet;
using RedLockNet.SERedis;
using RedLockNet.SERedis.Configuration;
using StackExchange.Redis;
using TS.App.Interfaces.Cache;
using TS.App.Interfaces.Locks;
using TS.Redis.Locks;
using TS.Redis.Options;
using TS.Redis.Services;

namespace TS.Redis;

public static class DependencyInjection
{
    public static IServiceCollection AddRedis(this IServiceCollection services, RedisOptions redisOptions)
    {
        var connMux = ConnectionMultiplexer.Connect(redisOptions.ServerUri);

        var rlMultiplexer = new List<RedLockMultiplexer> {
            connMux
        };
        var redlockFactory = RedLockFactory.Create(rlMultiplexer);
        
        services.AddSingleton<IDistributedLockFactory>(redlockFactory);
        services.AddSingleton<ILockService, RedisLockService>();
        
        services.AddStackExchangeRedisCache(options =>
        {
            options.ConnectionMultiplexerFactory = () => 
                Task.FromResult<IConnectionMultiplexer>(connMux);
        });

        services
            .AddScoped<IRequestCacheService, RedisRequestCacheService>()
            .AddScoped<IPlacesCacheService, RedisPlacesCacheService>();
        
        return services;
    }
}