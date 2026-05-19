namespace TS.App.Interfaces.Telegram;

public interface ITelegramSender
{
    Task SendAsync(long chatId, string text, CancellationToken ct);
}