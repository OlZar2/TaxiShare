namespace TS.IdentityServer.Options;

public class RefreshTokenOptions
{
    public required string CookieName  { get; set; }
    
    public int DaysLifeTime  { get; set; }
}