using TS.API.Options;
using TS.API.Secrets;
using TS.App.Shared.Options;
using TS.Notification.EventPublishers.Shared.Options;
using TS.Notification.Options;
using TS.Ollama.Options;
using TS.Telegram;
using TS.WebPush.Options;

namespace TS.API.Configurations.Options;

public static class OptionsConfiguration
{
    public static IServiceCollection ConfigureAppOptions(
        this IServiceCollection services,
        ConfigurationManager configuration)
    {
        var secretsOptions = configuration.GetSection(nameof(SecretsOptions)).Get<SecretsOptions>();
        if (secretsOptions == null)
            throw new InvalidOperationException("Secrets options is null");
        
        var jweEncryptionKey = SecretsManager.GetSecret(secretsOptions.JweEncryptionKeyName, secretsOptions.Token).Result;
        
        configuration.AddInMemoryCollection([
            new KeyValuePair<string,string?>($"{nameof(JweOptions)}:{nameof(JweOptions.EncryptionKey)}", jweEncryptionKey),
        ]);

        services
            .Configure<JweOptions>(configuration.GetSection(nameof(JweOptions)))
            .Configure<ClaimOptions>(configuration.GetSection(nameof(ClaimOptions)))
            .Configure<LockNamesOptions>(configuration.GetSection(nameof(LockNamesOptions)))
            .Configure<S3StorageOptions>(configuration.GetSection(nameof(S3StorageOptions)))
            .Configure<BotConfiguration>(configuration.GetSection(nameof(BotConfiguration)))
            .Configure<NotificationWorkerOptions>(configuration.GetSection(nameof(NotificationWorkerOptions)))
            .Configure<FrontendAddressesOptions>(configuration.GetSection(nameof(FrontendAddressesOptions)))
            .Configure<WebPushOptions>(configuration.GetSection(nameof(WebPushOptions)))
            .Configure<PublishNotificationsWorkerOptions>(configuration.GetSection(nameof(PublishNotificationsWorkerOptions)))
            .Configure<PlannedNotificationOptions>(configuration.GetSection(nameof(PlannedNotificationOptions)))
            .Configure<NotificationOptions>(configuration.GetSection(nameof(NotificationOptions)))
            .Configure<NotificationsContentOptions>(configuration.GetSection(nameof(NotificationsContentOptions)))
            .Configure<OllamaOptions>(configuration.GetSection(nameof(OllamaOptions)));
        
        return services;
    }
}