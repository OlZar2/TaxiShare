using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TS.App.Interfaces.QueryServices;
using TS.App.Interfaces.Repositories;
using TS.IdentityServices.Interfaces;
using TS.Persistence.Context;
using TS.Persistence.QueryServices;
using TS.Persistence.Repositories;

namespace TS.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddDatabase(this IServiceCollection services, string connectionString)
    {
        services
            .AddScoped<IIdentityUserRepository, EFIdentityUserRepository>()
            .AddScoped<IUserRepository, EFUserRepository>()
            .AddScoped<IPlaceRepository, EFPlaceRepository>()
            .AddScoped<IRequestRepository, EFRequestRepository>()
            .AddScoped<IIdentityRoleRepository, EFRolesRepository>()
            .AddScoped<IImageRepository, EFImageRepository>()
            .AddScoped<IUserBlocksRepository, EFUserBlocksRepository>()
            .AddScoped<ITaxiShareNotificationRepository, EFTaxiShareNotificationRepository>()
            .AddScoped<IRequestDriverCandidatesRepository, EFRequestDriverCandidatesRepository>();

        services
            .AddScoped<IIdentityUserQueryService, EFIdentityUserQueryService>()
            .AddScoped<IRequestQueryService, EFRequestQueryService>()
            .AddScoped<IPlaceQueryService, EFPlaceQueryService>()
            .AddScoped<IUserQueryService, EFUserQueryService>()
            .AddScoped<IUserBlockQueryService, EfUserBlockQueryService>()
            .AddScoped<IIdentityUserBlockQueryService, EFIdentityUserBlockQueryService>()
            .AddScoped<IIdentityExternalProvidersQueryService, EFIdentityExternalProvidersQueryService>()
            .AddScoped<IWebPushSubscriptionsQueryService, EFWebPushSubscriptionsQueryService>()
            .AddScoped<ICarModelQueryService, EFCarModelQueryService>()
            .AddScoped<ITaxiShareNotificationQueryService, EFTaxiShareNotificationQueryService>()
            .AddScoped<
                IParticipantToParticipantRequestRateQueryService,
                EFParticipantToParticipantRequestRateQueryService>();
        
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseSqlServer(
                connectionString,
                x => x.UseNetTopologySuite());
            options.UseOpenIddict();
        });
        
        return services;
    }
}