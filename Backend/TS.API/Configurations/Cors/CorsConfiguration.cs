using TS.API.Options.Cors;

namespace TS.API.Configurations.Cors;

public static class CorsConfiguration
{
    public static IServiceCollection AddSpaCors(this IServiceCollection services, IConfiguration configuration)
    {
        var corsOptions = configuration.GetSection(nameof(CorsOptions)).Get<CorsOptions>();
        if (corsOptions == null)
            throw new InvalidOperationException("Cors options not found");
        
        services.AddCors(o =>
        {
            o.AddPolicy(corsOptions.Spa.Name, p => p
                .WithOrigins(corsOptions.Spa.Uri)
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials()
            );
        });
        
        return services;
    }
}