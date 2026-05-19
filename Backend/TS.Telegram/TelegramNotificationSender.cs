using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Types.Enums;
using TS.App.Interfaces.Telegram;
using TS.App.Shared.Exceptions;

namespace TS.Telegram;

public class TelegramNotificationSender(ITelegramBotClient bot) : ITelegramSender
{
    public async Task SendAsync(long chatId, string text, CancellationToken ct)
    {
        try
        {
            await bot.SendMessage(chatId, text, parseMode: ParseMode.Html, cancellationToken: ct);
        }
        catch (RequestException requestException)
        {
            throw new SendingException($"error sending message to chat {chatId}", requestException);
        }
    }
}