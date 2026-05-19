using TS.API.Services.ClaimLogic.Implementations;
using TS.API.Services.ClaimLogic.Interfaces;

namespace TS.API.Configurations.DependencyInjection;

public static class ApiServicesDependencyInjection
{
    public static IServiceCollection AddApiServices(this IServiceCollection services)
    {
        services.AddScoped<IClaimService, ClaimService>();
        
        return services;
    }
}