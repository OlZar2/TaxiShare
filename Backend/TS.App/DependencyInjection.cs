using Microsoft.Extensions.DependencyInjection;
using NetTopologySuite;
using NetTopologySuite.Geometries;
using TS.App.AuthLogic.Implementations;
using TS.App.AuthLogic.Interfaces;
using TS.App.CarModelLogic.Implementations;
using TS.App.CarModelLogic.Interfaces;
using TS.App.ImageLogic.Implementations;
using TS.App.ImageLogic.Interfaces;
using TS.App.PlaceLogic.Implementation;
using TS.App.PlaceLogic.Interfaces;
using TS.App.RequestLogic.Implementations;
using TS.App.RequestLogic.Interfaces;
using TS.App.UserLogic.Implementations;
using TS.App.UserLogic.Interfaces;
using TS.App.WebPushSubscriptionsLogic.Implementations;
using TS.App.WebPushSubscriptionsLogic.Interfaces;

namespace TS.App;

public static class DependencyInjection
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<IRequestService, RequestService>();
        
        services.AddScoped<PlaceService>();
        services.AddScoped<IPlaceService>(sp =>
        {
            var cached = ActivatorUtilities.CreateInstance<CachedPlaceService>(
                sp,
                sp.GetRequiredService<PlaceService>());
            
            return cached;
        });

        services
            .AddScoped<IAuthService, AuthService>()
            .AddScoped<IImageService, ImageService>()
            .AddScoped<IUserService, UserService>()
            .AddScoped<IWebPushService, WebPushService>()
            .AddScoped<ICarModelService, CarModelService>();
        
        services.AddSingleton<GeometryFactory>(_ =>
            NtsGeometryServices.Instance.CreateGeometryFactory(srid: 4326));
        
        return services;
    }
}