namespace TS.IdentityServer.Options;

public class RedirectOptions
{
    public required string LogoutRedirect { get; init; }
    public required string SpaMainPage { get; init; }
    public required string VkCallback { get; init; }
    public required string TgCallback { get; init; }
    public required string LoginPath { get; init; }
}