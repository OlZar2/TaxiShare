using TS.IdentityServer.Options;
using TS.IdentityServer.Secrets;
using TS.IdentityServices.Options;

namespace TS.IdentityServer.Configurations.Options;

public static class OptionsConfiguration
{
    public static IServiceCollection ConfigureApplicationOptions(
        this IServiceCollection services,
        ConfigurationManager configuration)
    {
        var secretsOptions = configuration.GetSection(nameof(SecretsOptions)).Get<SecretsOptions>();
        if (secretsOptions == null)
            throw new InvalidOperationException("Secrets options is null");
        
        var vkApiToken = SecretsManager.GetSecret(secretsOptions.VkApiTokenName, secretsOptions.Token).Result;
        var vkClientId = SecretsManager.GetSecret(secretsOptions.VkClientIdName, secretsOptions.Token).Result;
        var vkClientSecretName = SecretsManager.GetSecret(secretsOptions.VkClientSecretName, secretsOptions.Token).Result;
        var jweEncryptionKey = SecretsManager.GetSecret(secretsOptions.JweEncryptionKeyName, secretsOptions.Token).Result;
        
        configuration.AddInMemoryCollection([
            new KeyValuePair<string,string?>($"{nameof(VkAuthOptions)}:{nameof(VkAuthOptions.ApiToken)}", vkApiToken),
            new KeyValuePair<string,string?>($"{nameof(VkAuthOptions)}:{nameof(VkAuthOptions.ClientId)}", vkClientId),
            new KeyValuePair<string,string?>($"{nameof(VkAuthOptions)}:{nameof(VkAuthOptions.ClientSecret)}", vkClientSecretName),
            new KeyValuePair<string,string?>($"{nameof(JweOptions)}:{nameof(JweOptions.EncryptionKey)}", jweEncryptionKey)
        ]);

        services.Configure<AccessTokenOptions>(configuration.GetSection(nameof(AccessTokenOptions)))
            .Configure<RefreshTokenOptions>(configuration.GetSection(nameof(RefreshTokenOptions)))
            .Configure<JweOptions>(configuration.GetSection(nameof(JweOptions)))
            .Configure<RedirectOptions>(configuration.GetSection(nameof(RedirectOptions)))
            .Configure<MyCookieOptions>(configuration.GetSection(nameof(MyCookieOptions)))
            .Configure<VkAuthOptions>(configuration.GetSection(nameof(VkAuthOptions)))
            .Configure<OpenIddictOptions>(configuration.GetSection(nameof(OpenIddictOptions)))
            .Configure<SecretsOptions>(configuration.GetSection(nameof(SecretsOptions)))
            .Configure<LocalAuthorizationOptions>(configuration.GetSection(nameof(LocalAuthorizationOptions)))
            .Configure<TelegramOptions>(configuration.GetSection(nameof(TelegramOptions)));
        
        return services;
    }
}