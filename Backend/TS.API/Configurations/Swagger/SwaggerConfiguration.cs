using Microsoft.OpenApi.Models;

namespace TS.API.Configurations.Swagger;

public static class SwaggerConfiguration
{
    public static IServiceCollection ConfigureMySwagger(
        this IServiceCollection services,
        IWebHostEnvironment environment)
    {
        if (environment.IsDevelopment())
        {
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(config =>
            {
                config.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "TaxiShare API",
                    Version = "v1"
                });
            });
        }
        
        return services;
    }
}