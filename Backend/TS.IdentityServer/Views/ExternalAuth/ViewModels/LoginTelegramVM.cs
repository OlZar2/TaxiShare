namespace TS.IdentityServer.Views.ExternalAuth.ViewModels;

public class LoginTelegramVM
{
    public required string CallbackUrl { get; init; }
    public required string BotName { get; init; }
}