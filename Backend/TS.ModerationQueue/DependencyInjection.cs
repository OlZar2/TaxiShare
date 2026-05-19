using Microsoft.Extensions.DependencyInjection;
using TS.Notification.Interfaces;

namespace TS.ModerationQueue;

public static class DependencyInjection
{
    public static IServiceCollection AddModerationQueue(this IServiceCollection services)
    {
        services.AddSingleton<IModerationQueue, InMemoryModerationQueue>();
        
        return services;
    }
}