using Microsoft.Extensions.DependencyInjection;
using TS.Notification.Interfaces;

namespace TS.NotificationsQueue;

public static class DependencyInjection
{
    public static IServiceCollection AddNotificationQueue(this IServiceCollection services)
    {
        services.AddSingleton<INotificationQueue, InMemoryNotificationQueue>();
        
        return services;
    }
}