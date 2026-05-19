using TS.IdentityServer.Options;
using TS.IdentityServer.Secrets;
using TS.IdentityServices.Options;

namespace TS.IdentityServer.Configurations.OpenIdDict;

public static class OpenIddictClientConfiguration
{
    public static OpenIddictBuilder AddOpenIddictClient(
        this OpenIddictBuilder builder,
        IConfiguration configuration)
    {
        var vkAuthOptions = configuration.GetSection(nameof(VkAuthOptions)).Get<VkAuthOptions>();
        var secretsOptions = configuration.GetSection(nameof(SecretsOptions)).Get<SecretsOptions>();
        
        if(secretsOptions == null)
            throw new InvalidOperationException("secretsOptions is null");
        if (vkAuthOptions == null)
            throw new InvalidOperationException("VK auth options not found");
        
        builder.AddClient(options =>
        {
            options.AllowAuthorizationCodeFlow();
         
            var certificate = SelectelSigningCertBuilder.BuildSigningCert(secretsOptions).Result;
            var key = SelectelSigningCertBuilder.BuildEncryptionKey(secretsOptions).Result;
            options.AddSigningCertificate(certificate);
            options.AddEncryptionKey(key);

            options.UseAspNetCore()
                .EnableStatusCodePagesIntegration()
                .EnableRedirectionEndpointPassthrough()
                .DisableTransportSecurityRequirement();

            options.UseSystemNetHttp()
                .SetProductInformation(typeof(Program).Assembly);
            
            options.SetRedirectionEndpointUris(
                "/callback/login/vk",
                "/callback/link/vk"
            );

            options.UseWebProviders()
                .AddVkId(vk =>
                {
                    vk
                        .SetClientSecret(vkAuthOptions.ClientSecret)
                        .SetClientId(vkAuthOptions.ClientId)
                        .SetRedirectUri("callback/login/vk");
                });
        });
        
        return builder;
    }
}