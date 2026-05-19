namespace TS.IdentityServer.Options;

public class LocalAuthorizationOptions
{
    public required string CookieName { get; init; }
    public required string SchemeName { get; init; }
}