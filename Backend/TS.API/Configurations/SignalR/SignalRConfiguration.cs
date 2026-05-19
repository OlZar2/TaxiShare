using Microsoft.AspNetCore.SignalR;
using TS.API.WebSocket.Providers;
using TS.API.WebSocket.Senders;
using TS.Notification.Interfaces;

namespace TS.API.Configurations.SignalR;

public static class SignalRConfiguration
{
    public static IServiceCollection ConfigureSignalR(this IServiceCollection services)
    {
        services.AddSignalR();
        services.AddSingleton<IUserIdProvider, SignalRUserIdProvider>();
        services.AddScoped<IWebSocketNotificationSender, SignalRNotificationSender>();

        return services;
    }
}