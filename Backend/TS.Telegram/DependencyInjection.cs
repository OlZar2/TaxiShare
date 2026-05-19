using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Telegram.Bot;
using TS.App.Interfaces.Telegram;

namespace TS.Telegram;

public static class DependencyInjection
{
    public static IServiceCollection AddTelegram(this IServiceCollection services)
    {
        services.AddScoped<ITelegramSender, TelegramNotificationSender>();
        services.AddSingleton<ITelegramBotClient>(sp =>
        {
            var cfg = sp.GetRequiredService<IConfiguration>();
            var token = cfg[$"{nameof(BotConfiguration)}:BotToken"];
            return new TelegramBotClient(token!);
        });
        
        return services;
    }
}