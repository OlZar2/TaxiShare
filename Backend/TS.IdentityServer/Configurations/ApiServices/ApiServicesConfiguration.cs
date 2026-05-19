using TS.IdentityServer.Handlers.AccessToken;
using TS.IdentityServer.Handlers.RefreshToken;
using TS.IdentityServer.Services.ClaimLogic.Implementations;
using TS.IdentityServer.Services.ClaimLogic.Interfaces;
using TS.IdentityServices.ExternalAPI.VK;
using TS.IdentityServices.Services.UserLogic.Implementations;
using TS.IdentityServices.Services.UserLogic.Interfaces;

namespace TS.IdentityServer.Configurations.ApiServices;

public static class ApiServicesConfiguration
{
    public static IServiceCollection AddApiServices(this IServiceCollection services)
    {
        services
            .AddScoped<WriteRefreshTokenToCookie>()
            .AddScoped<ReadRefreshTokenFromCookie>()
            .AddScoped<WriteAccessTokenToCookie>()
            .AddScoped<IIdentityUserService, IdentityUserService>()
            .AddScoped<VkApiService>()
            .AddScoped<IClaimService, ClaimService>();
        
        return services;
    }
}