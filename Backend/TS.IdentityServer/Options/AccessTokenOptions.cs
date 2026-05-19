namespace TS.IdentityServer.Options;

public class AccessTokenOptions
{
    public string CookieName { get; set; }
    public int MinutesLifeTime  { get; set; }
}