using Microsoft.IdentityModel.Tokens;
using TS.API.Options;
using TS.API.Options.AuthorizationOptions;

namespace TS.API.Configurations.OpenIdDict;

public static class OpenIddictValidationConfiguration
{
    public static OpenIddictBuilder AddOpenIddictValidation(this OpenIddictBuilder builder, IConfiguration configuration)
    {
        var jweOptions = configuration.GetSection(nameof(JweOptions)).Get<JweOptions>();
        if(jweOptions == null)
            throw new InvalidOperationException("JweOptions is null");
        var authorizationOptions = configuration.GetSection(nameof(AuthorizationOptions)).Get<AuthorizationOptions>();
        if(authorizationOptions == null)
            throw new InvalidOperationException("AuthorizationOptions is null");

        builder.AddValidation(options =>
        {
            options.SetIssuer(authorizationOptions.IssuerUri);

            options.UseAspNetCore();

            options.AddEncryptionKey(new SymmetricSecurityKey(
                Convert.FromBase64String(jweOptions.EncryptionKey)));

            options.UseSystemNetHttp();
        });
        
        return builder;
    }
}