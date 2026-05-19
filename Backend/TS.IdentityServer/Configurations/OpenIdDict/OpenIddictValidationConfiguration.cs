namespace TS.IdentityServer.Configurations.OpenIdDict;

public static class OpenIddictValidationConfiguration
{
    public static OpenIddictBuilder AddOpenIddictValidation(this OpenIddictBuilder builder)
    {
        builder.AddValidation(options =>
        {
            options.UseLocalServer();

            options.UseAspNetCore();
        });
        
        return builder;
    }
}