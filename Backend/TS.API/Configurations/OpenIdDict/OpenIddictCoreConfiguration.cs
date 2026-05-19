namespace TS.API.Configurations.OpenIdDict;

public static class OpenIddictCoreConfiguration
{
    public static OpenIddictBuilder AddOpenIddictCore(this IServiceCollection services)
    {
        var builder = services.AddOpenIddict();
        
        return builder;
    }
}