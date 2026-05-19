using Microsoft.Extensions.DependencyInjection;
using TS.App.Interfaces.WebPush;

namespace TS.WebPush;

public static class DependencyInjection
{
    public static IServiceCollection AddWebPush(this IServiceCollection services)
    {
        services.AddScoped<IWebPushSender, WebPushSender>();
        
        return services;
    }
}