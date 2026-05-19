using TS.Persistence.Context;

namespace TS.IdentityServer.Configurations.OpenIdDict;

public static class OpenIddictCoreConfiguration
{
    public static OpenIddictBuilder AddOpenIddictCore(this IServiceCollection services)
    {
        var builder = services.AddOpenIddict()
            .AddCore(options =>
            {
                options.UseEntityFrameworkCore()
                    .UseDbContext<ApplicationDbContext>();
            });
        
        return builder;
    }
}