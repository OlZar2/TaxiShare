using TS.Redis;
using TS.Redis.Options;

namespace TS.API.Configurations.Redis;

public static class RedisConfiguration
{
    public static IServiceCollection AddRedis(this IServiceCollection services, IConfiguration configuration)
    {
        var redisOptions = configuration.GetSection(nameof(RedisOptions)).Get<RedisOptions>();
        if(redisOptions == null)
            throw new InvalidOperationException("RedisOptions is null");
        
        services.AddRedis(redisOptions);
        return services;
    }
}